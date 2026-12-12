using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Services.MHPCommon.Helpers;
using SourceCode.Forms.Controls.Web.SDK.Attributes;
using SourceCode.SmartObjects.Client;
using System;
using System.Web;

namespace Controls.FileGallery.Handlers
{
    [ClientAjaxHandler("GalleryFrame.GetContent.Handler")]
    public partial class GetContentHandler : IHttpHandler
    {
        /// <summary>
        /// Gets a value indicating whether another request can use the System.Web.IHttpHandler instance.
        /// </summary>
        public bool IsReusable => true;

        public void ProcessRequest(HttpContext context)
        {
            if (!Guid.TryParse(context.Request["AssociationSO"], out Guid associatedSO))
                throw new InvalidCastException("AssociationSO");

            var method = context.Request["AssociationMethod"];
            try
            {
                using (var connection = new SmartObjectConnection())
                {
                    var smo = connection.GetSmartObject(associatedSO);
                    if (smo == null)
                        throw new ArgumentNullException($"{nameof(smo)} - {associatedSO}");
                    //if (!smo.Methods.Contains(method))
                    //    throw new MissingFieldException(method);

                    smo.MethodToExecute = method;
                    var data = connection.ExecuteList(smo);

                    var jResult = new JObject();
                    var jsonData = new JObject();
                    var jCollection = new JArray();

                    foreach (SmartObject item in data.SmartObjectsList)
                    {
                        var jObject = new JObject();
                        foreach (SmartProperty property in item.Properties)
                        {
                            var jProperty = new JProperty(property.Name, new JObject(new JProperty("value", property.Value)));
                            jObject.Add(jProperty);
                        }
                        var jFields = new JProperty("fields", jObject);
                        jCollection.Add(new JObject(jFields));
                    }
                    jsonData.Add("collection", jCollection);
                    jResult.Add("JsonData", jsonData);

                    context.Response.StatusCode = 200;
                    context.Response.ContentType = "application/json";
                    context.Response.Write(jResult.ToString(Formatting.None));
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                context.Response.Write(ex.Message);
            }
        }
    }
}
