using System;
using System.Collections.Generic;
using Services.MHPCommon.Helpers;
using SourceCode.SmartObjects.Client;

namespace Controls.FileGallery
{
    public static class SMOHelper
    {
        public static List<GalleryFileRequiredData> GetFilesFromSMO(Guid guid)
        {
            var files = new List<GalleryFileRequiredData>();
            using (var smConn = new SmartObjectConnection())
            {
                SmartObject sm = smConn.GetSmartObject(guid);
                sm.MethodToExecute = "List";
                var smList = smConn.ExecuteList(sm);

                foreach (SmartObject fileData in smList.SmartObjectsList)
                {
                    files.Add(new GalleryFileRequiredData
                    {
                        ID = fileData.Properties["ID"].Value,
                        FileName = fileData.Properties["FileName"].Value
                    });
                }

                return files;
            }
        }

        public static (string FileName, string FileContent) ReadFileContentByID(Guid guid, string ID)
        {
            using(var smConn = new SmartObjectConnection())
            {
                var sm = smConn.GetSmartObject(guid);
                sm.MethodToExecute = "Read";
                sm.Properties["ID"].Value = ID;

                var resultSMO = smConn.ExecuteScalar(sm);
                var fileContent = resultSMO.Properties["FileContent"].Value;

                var startPos = fileContent.IndexOf("<content>") + "<content>".Length;
                var length = fileContent.IndexOf("</content>") - startPos;

                return (resultSMO.Properties["FileName"].Value, fileContent.Substring(startPos, length));
            }
        }
    }
}
