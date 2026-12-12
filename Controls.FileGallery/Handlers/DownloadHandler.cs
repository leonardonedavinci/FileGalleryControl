using Services.MHPCommon.Helpers;
using System;
using System.IO;
using System.Web;
using System.Xml;

namespace Controls.FileGallery.Handlers
{
    public class DownloadHandler : IHttpHandler
    {
        #region Methods

        public void ProcessRequest(HttpContext context)
        {
            if (!Guid.TryParse(context.Request["AssociationSO"], out Guid associatedSO))
                throw new InvalidCastException("AssociationSO");

            try
            {
                using (var connection = new SmartObjectConnection())
                {
                    var smo = connection.GetSmartObject(associatedSO);
                    if (smo == null)
                        throw new ArgumentNullException($"{nameof(smo)} - {associatedSO}");
                    //if (!smo.Methods.Contains(method))
                    //    throw new MissingFieldException(method);

                    smo.MethodToExecute = "Read";
                    var data = connection.ExecuteScalar(smo);
                    var content = data.Properties["FileContent"].Value;
                    var fileName = data.Properties["FileName"].Value;
                    if (string.IsNullOrEmpty(content))
                        throw new ArgumentNullException(content);

                    var xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(content);
                    var contentElement = xmlDocument.GetElementsByTagName("content");
                    if(contentElement == null)
                        throw new ArgumentNullException("contentElement");

                    var dataBase64 = contentElement[0].InnerXml;
                    var bytes = Convert.FromBase64String(dataBase64);
                    context.Response.ContentType = $"application/{Path.GetExtension(fileName).Substring(1)}";
                    context.Response.AppendHeader("Content-Disposition", $"attachment;filename={fileName}");
                    context.Response.Clear();
                    context.Response.StatusCode = 200;
                    context.Response.OutputStream.Write(bytes, 0, bytes.Length);
                    context.Response.Flush();
                    context.Response.Close();
                    context.Response.End();
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                context.Response.Write(ex.Message);
            }
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets a value indicating whether another request can use the System.Web.IHttpHandler instance.
        /// </summary>
        public bool IsReusable => true;

        #endregion
    }
}
