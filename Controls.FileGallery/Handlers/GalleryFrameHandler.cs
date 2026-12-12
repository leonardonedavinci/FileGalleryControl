using System;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SourceCode.Forms.Controls.Web.SDK.Attributes;

namespace Controls.FileGallery
{
    [ClientAjaxHandler("GalleryFrame.Handler")]
    public class GalleryFrameHandler : IHttpHandler
    {
        public bool IsReusable => true;

        void IHttpHandler.ProcessRequest(HttpContext context)
        {
            try
            {
                object result = string.Empty;
                var jObject = JObject.Parse(context.Request.Form.Get(0));
                var action = jObject["Action"].Value<string>();


                if (action == "DownloadFile")
                {
                    var smoGuid = Guid.Parse(jObject["Options"]["associationSO"].Value<string>());
                    var fileID = jObject["AdditionalData"].Value<string>();
                    result = SMOHelper.ReadFileContentByID(smoGuid, fileID);
                }

                //  var decoded_guid = context.Request.Form.Get(0);
                //  SMOFiles = GetFilesFromSMO(Guid.Parse(decoded_guid));

                //var html = CreateHtmlFilesStructureFromFiles(SMOFiles);
                context.Response.StatusCode = 200;
                context.Response.Write(result);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 404;
                context.Response.Write($"{ex.Message}{"test"}");
            }
        }
    }
}
