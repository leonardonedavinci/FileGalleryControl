using SourceCode.Forms.Controls.Web.SDK;
using SourceCode.Forms.Controls.Web.SDK.Attributes;
using System;
using System.Web;
using System.Web.UI;

[assembly: WebResource("Controls.FileGallery.FileImages.icon.png", "image/png")]
[assembly: WebResource("Controls.FileGallery.FileImages.compressed-64.png", "image/png")]
[assembly: WebResource("Controls.FileGallery.FileImages.excel-64.png", "image/png")]
[assembly: WebResource("Controls.FileGallery.FileImages.notepad-64.png", "image/png")]
[assembly: WebResource("Controls.FileGallery.FileImages.pdf-64.png", "image/png")]
[assembly: WebResource("Controls.FileGallery.FileImages.picture-64.png", "image/png")]
[assembly: WebResource("Controls.FileGallery.FileImages.slide-64.png", "image/png")]
[assembly: WebResource("Controls.FileGallery.FileImages.unknown-64.png", "image/png")]
[assembly: WebResource("Controls.FileGallery.FileImages.video-64.png", "image/png")]
[assembly: WebResource("Controls.FileGallery.FileImages.word-64.png", "image/png")]
[assembly: WebResource("Controls.FileGallery.Styles.css", "text/css", PerformSubstitution = true)]
[assembly: WebResource("Controls.FileGallery.Script.js", "text/javascript", PerformSubstitution = true)]

namespace Controls.FileGallery
{
    [ControlTypeDefinition("Controls.FileGallery.Definition.xml")]
    [ClientCss("Controls.FileGallery.Styles.css")]
    [ClientScript("Controls.FileGallery.Script.js")]
    public class GalleryFrame : BaseControl
    {
        #region Properties

        public string DataType
        {
            get
            {
                return this.GetOption<string>("DataType", string.Empty);
            }
            set
            {
                this.SetOption<string>("DataType", value, string.Empty);
            }
        }

        public string Width
        {
            get
            {
                return GetOption("Width", "750px");
            }
            set
            {
                SetOption("Width", value, "750px");
            }
        }

        public int RowLimit
        {
            get
            {
                return GetOption("rowLimit", 5);
            }
            set
            {
                SetOption("rowLimit", value, 5);
            }
        }

        public string FileNameProperty
        {
            get
            {
                return GetOption("FileNameProperty", string.Empty);
            }
            set
            {
                SetOption("FileNameProperty", value, string.Empty);
            }
        }

        public string HyperlinkProperty
        {
            get
            {
                return GetOption("HyperlinkProperty", string.Empty);
            }
            set
            {
                SetOption("HyperlinkProperty", value, string.Empty);
            }
        }

        public string DataSourceType
        {
            get
            {
                return this.GetOption<string>("dataSourceType", string.Empty);
            }
            set
            {
                this.SetOption<string>("dataSourceType", value, string.Empty);
            }
        }

        //public string FixedListItems
        //{
        //    get { return GetOption<string>("FixedListItems", null); }
        //    set { SetOption<string>("FixedListItems", value, null); }
        //}

        public Guid? AssociationSO
        {
            get
            {
                return GetOption<Guid?>("AssociationSO", null);
            }
            set
            {
                SetOption("AssociationSO", value, null);
            }
        }

        public string AssociationMethod
        {
            get
            {
                return this.GetOption<string>("AssociationMethod", string.Empty);
            }
            set
            {
                this.SetOption<string>("AssociationMethod", value, string.Empty);
            }
        }

        public string ValueProperty
        {
            get { return GetOption<string>("ValueProperty", null); }
            set { SetOption<string>("ValueProperty", value, null); }
        }

        public string DisplayTemplate
        {
            get { return GetOption<string>("DisplayTemplate", null); }
            set { SetOption<string>("DisplayTemplate", value, null); }
        }

        public bool IsReadOnly
        {
            get { return GetOption<bool>("IsReadOnly", false); }
            set { SetOption<bool>("IsReadOnly", value, false); }
        }

        public bool IsVisible
        {
            get { return GetOption<bool>("IsVisible", false); }
            set { SetOption<bool>("IsVisible", value, false); }
        }

        //public string SourceType
        //{
        //    get
        //    {
        //        return this.GetOption<string>("SourceType", string.Empty);
        //    }
        //    set
        //    {
        //        this.SetOption<string>("SourceType", value, string.Empty);
        //    }
        //}

        #endregion

        #region Constructor

        public GalleryFrame() : base("div")
        {
            ((SourceCode.Forms.Controls.Web.Shared.IControl)this).DesignFormattingPaths.Add("stylecss", "Controls.FileGallery.Styles.css");
        }

        #endregion

        #region Methods

        protected override void OnInit(EventArgs e)
        {
            base.Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            base.OnInit(e);
        }

        protected override void RenderContents(HtmlTextWriter writer)
        {

            switch (State)
            {
                case SourceCode.Forms.Controls.Web.Shared.ControlState.Designtime:
                    //shows control name in design state
                    writer.Write($"<div class='just_around'>{Name}</div>");
                    Attributes["style"] = $"width: {Width}";
                    break;
                case SourceCode.Forms.Controls.Web.Shared.ControlState.Runtime:
                    writer.Write($"<div>Runtime</div>");
                    break;
            }

        }

        #endregion
    }
}
