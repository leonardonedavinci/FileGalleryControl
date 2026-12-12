document.addEventListener('DOMContentLoaded', () => {
    if (typeof Controls === "undefined" || Controls == null) Controls = {};
    Controls.FileGallery =
    {
        getControlId: function (objInfo) {
            let value = '#' + objInfo.CurrentControlId;
            return value;
        },
        getInstance: function (objInfo) {
            return $(Controls.FileGallery.getControlId(objInfo));
        },
        getOptions: function (objInfo) {
            let controlId = Controls.FileGallery.getControlId(objInfo);
            let options = $(controlId).data("options");
            if (options === undefined || options === null)
                options = {};

            return options;
        },
        setWidth: function (wrapper, value, target) {
            let isRuntime = (wrapper == null);
            Console.log(wrapper);
            Console.log(value);
            Console.log(target);

            let element = isRuntime ? document.querySelector(target) : wrapper[0];
            element.style.width = value;
        },
        getValue: function (objInfo) {
            let control = document.getElementById(objInfo.CurrentControlId);
            return control.dataset.eventFileId;
        },
        setValue: function (objInfo) {
            let control = document.getElementById(objInfo.CurrentControlId);
            control.dataset.eventFileId = objInfo.Value;
        },
        getItems: function (objInfo) {
            Console.log('getItems. runs');
            Console.log('getItems: ', objInfo);
            return [];
        },
        setItems: function (objInfo) {
            Console.log('setItems. objInfo: ', objInfo);

            let instance = Controls.FileGallery.getInstance(objInfo);
            let options = Controls.FileGallery.getOptions(objInfo);
            let valueProperty = options.ValueProperty;
            let displayTemplate = options.DisplayTemplate;
            let fileNameOption = options.FileNameProperty;
            let hyperlinkProperty = options.HyperlinkProperty;
            let sourceType = options.SourceType;

            if (valueProperty == undefined || valueProperty == null || valueProperty == '')
                Console.error("'Value property' aren't set");

            if (fileNameOption == undefined || fileNameOption == null || fileNameOption == '')
                Console.error("'FileName' aren't set");

            if (sourceType == 'hyperlink' && !General.isNotEmpty(hyperlinkProperty)) {
                Console.error("'Hyperlink' property aren't set");
                return;
            }

            Console.log("setItems. Options: ", options);
            let data = {
                itemsPerRow: options.rowLimit === undefined ? 5 : options.rowLimit,
                width: options.width === undefined ? "100%" : options.width,
                collection: []
            };

            objInfo.JsonData.collection.forEach(function (value, index, array) {
                let fileName = value.fields[fileNameOption].value;
                let item = {
                    value: value.fields[valueProperty].value,
                    display: UtilitiesHelper.setDisplayTemplateValueFromJson(displayTemplate, value.fields),
                    fileName: fileName,
                    hyperlink: General.isNotEmpty(sourceType) && sourceType == 'hyperlink' && General.isNotEmpty(hyperlinkProperty) ? value.fields[hyperlinkProperty].value : null
                };
                data.collection.push(item);
            });

            let content = Controls.FileGallery.prepareMainSection(data, options);
            instance.html(content);
        },
        getProperty: function (objInfo) {
            let options = Controls.FileGallery.getOptions(objInfo);
            let property = objInfo.property;
            let value = null;
            for (let name in options)
                if (name.toLowerCase() == property.toLowerCase()) {
                    value = options[name];
                    break;
                }
            return value;
        },
        setProperty: function (objInfo) {
            Console.log('setProperty. ObjInfo: ', objInfo);
            let instance = Controls.FileGallery.getInstance(objInfo);
            let options = Controls.FileGallery.getOptions(objInfo);
            let property = objInfo.property;

            for (const name in options) {
                if (name.toLowerCase() == property.toLowerCase()) {
                    property = name;
                    break;
                }
            }


            Console.log('setProperty. Before switch. ObjInfo: ', objInfo);
            switch (property) {
                case 'isvisible':
                    if (objInfo.Value == 'true') {
                        instance.removeClass("hidden");
                    } else {
                        instance.addClass("hidden");
                    }
                    break;
                case 'isreadonly':
                    if (objInfo.Value == 'true') {
                        instance.find('.FileGallery-FileDelete').remove();
                    } else {
                        instance.find('.FileGallery-FileContainer').prepend("<span class='FileGallery-FileDelete'>&#10006;</span>");
                    }
                    break;
                default:
                    break;
            }

            options[General.isNotEmpty(property) ? objInfo.property : property] = objInfo.Value;
            instance.data("options", options);
        },
        prepareMainSection: function (data, options) {
            let mainSection = $("<div class='FileGallery-MainSection'>");
            let fileSection = null;
            let itemsPerRow = data.itemsPerRow;
            let readonly = options.isreadonly == true;
            data.collection.forEach(function (file, index, array) {
                if (index % itemsPerRow == 0) {
                    fileSection = $("<div data-id=" + index + " class='FileGallery-FileSection'>");
                    mainSection.append(fileSection);
                }
                let fileContaiter = Controls.FileGallery.prepareFileContiner(file, readonly);
                fileSection.append(fileContaiter);
            });

            return mainSection;
        },
        prepareFileContiner: function (item, readonly) {
            let fileExtension = FileTypeManager.getFileExtension(item.fileName);
            let styleName = FileTypeManager.getFileStyle(fileExtension);
            let fileContainer = $("<div class='FileGallery-FileContainer just_around' title='" + item.display + "' data-id='" + item.value + "'>");
            let fileDelete = $("<span class='FileGallery-FileDelete'>&#10006;</span>");
            let fileImage = $("<div class='FileGallery-FileImage FileGallery-FileSettings FileGallery-FileType-" + styleName + " just_around'></div>");
            let fileName = $("<p class='FileGallery-FileName'>" + item.display + "</p>");
            if (General.isNotEmpty(item.hyperlink))
                fileContainer.attr("data-hyperlink", item.hyperlink);

            if (!readonly)
                fileContainer.append(fileDelete);
            fileContainer.append(fileImage);
            fileContainer.append(fileName);
            return fileContainer;
        },
        settingItems: function (objInfo) {
            Console.log('settingItems: ', objInfo);
        },
        setRulesMethodForOnSet: function (objInfo) {

            //Console.log('setRulesMethodForOnSet: ', objInfo);
        },
        validate: function (objInfo) {
            Console.log('validate: ', objInfo);
        },
        executeMethods: function (objInfo) {
            let result = null;
            let control = Controls.FileGallery.getInstance(objInfo);
            let options = Controls.FileGallery.getOptions(objInfo);

            switch (objInfo.methodName) {
                case "DownloadFile": {
                    Console.log("DownloadFile. objInfo:", objInfo);

                    let downloadControlName = Controls.FileGallery.getParameter(objInfo, "fileattachmentcontrolwatermark");
                    let downloadControlInstance = $('div[data-watermark="' + downloadControlName + '"] label');
                    let downloadTitle = downloadControlInstance.attr('title');
                    Console.log("DownloadFile. title: " + downloadTitle);

                    downloadControlInstance.click();
                    Console.log("DownloadFile. clicked");
                    break;
                }
            }

            return result;
        },
        getParameter: function (objInfo, name) {
            let value = objInfo.methodParameters[name];
            Console.log("getParameter. value: " + value);
            return value;
        }
    }

    FileTypeManager = {
        getFileExtension: function (fileName) {
            let fileExtension = fileName.split('.').pop();
            return fileExtension;
        },
        getFileStyle: function (fileExtension) {
            var result = null;
            switch (fileExtension) {
                case 'zip':
                case 'zipx':
                case 'rar':
                case '7z':
                case 'cab':
                case 'arj':
                case 'jar':
                case 'tar':
                    result = 'compressed';
                    break;
                case 'xls':
                case 'xlsx':
                case 'ods':
                    result = 'excel';
                    break;
                case 'txt':
                    result = 'notepad';
                    break;
                case 'pdf':
                    result = 'pdf';
                    break;
                case 'apng':
                case 'avif':
                case 'bmp':
                case 'ico':
                case 'jpg':
                case 'jpeg':
                case 'gif':
                case 'tiff':
                case 'png':
                case 'svg':
                case 'webp':
                    result = 'picture';
                    break;
                case 'ppt':
                case 'odp':
                    result = 'slide';
                    break;
                case 'wav':
                case 'mp3':
                case 'flac':
                case 'm4a':
                case 'wma':
                    result = 'sound';
                    break;
                case 'avi':
                case 'avchd':
                case 'mkv':
                case 'mov':
                case 'mpeg':
                case 'mp4':
                case 'wmv':
                    result = 'video';
                    break;
                case 'doc':
                case 'docx':
                case 'odt':
                    result = 'word';
                    break;
                default:
                    result = 'unknown';
                    break;
            }

            return result;
        }
    }

    General = {
        isNotEmpty: function (value) {
            return value !== undefined && value !== null && value !== "";
        }
    }

    Console = {
        log: function (message, item) {
            var itemJson = item === undefined ? '' : JSON.stringify(item)
            console.log(message + itemJson);
        },
        error: function (message, item) {
            var itemJson = item === undefined ? '' : JSON.stringify(item)
            console.error(message + itemJson);
        }
    }

    let GetFileGalleryControlFromElement = function (element) {
        return element.closest('.SFC.Controls-FileGallery-GalleryFrame');
    }

    document.addEventListener('click', point => {
        let element = document.elementFromPoint(point.clientX, point.clientY);
        if (element == null) { // for not crush K2
            return;
        }

        let parentFrame = GetFileGalleryControlFromElement(element);
        let fileContainer = element.closest('.FileGallery-FileContainer');


        if (parentFrame != null && fileContainer != null && element.classList.contains('FileGallery-FileDelete')) {
            parentFrame.dataset.eventFileId = fileContainer.dataset.id;
            fileContainer.remove();
            raiseEvent(parentFrame.id, 'Control', 'OnDelete');
        }
        else if (parentFrame != null && fileContainer != null) {
            parentFrame.dataset.eventFileId = fileContainer.dataset.id;
            raiseEvent(parentFrame.id, 'Control', 'OnClick');
        }

    });
    $(document).ready(function () {
        $('.Controls-FileGallery-GalleryFrame').map(function (value, index, array) {
            var id = $(this).attr("id");
            var control = $("#" + id);
            var options = control.data("options");
            var fileNameProperty = options.FileNameProperty;
            let hyperlinkProperty = options.HyperlinkProperty;
            let sourceType = options.SourceType;


            if (sourceType == 'hyperlink' && !General.isNotEmpty(hyperlinkProperty)) {
                Console.error("'Hyperlink' property aren't set");
                return;
            }

            Console.log('Document. Ready:', options);
            if (fileNameProperty == undefined || fileNameProperty == null || fileNameProperty == '')
                Console.error("'FileName' aren't set");
            //Console.log('Initialize. options: ' + JSON.stringify(options));
            var id = $(this).attr("style", 'width:' + options.Width);
            $.ajax({
                async: false,
                url: "GalleryFrame.GetContent.Handler",
                method: 'POST',
                dataType: 'json',
                data: { "AssociationSO": options.AssociationSO, "AssociationMethod": options.AssociationMethod },
,
                success: function (response) {
                    //Console.log('Initialize. response: ' + JSON.stringify(response));
                    let valueProperty = options.ValueProperty;
                    let displayTemplate = options.DisplayTemplate;
                    let data = {
                        itemsPerRow: options.rowLimit === undefined ? 5 : options.rowLimit,
                        width: options.width === undefined ? "100%" : options.width,
                        collection: []
                    };

                    response.JsonData.collection.forEach(function (value, index, array) {
                        let fileName = value.fields[fileNameProperty].value;
                        let item = {
                            value: value.fields[valueProperty].value,
                            display: UtilitiesHelper.setDisplayTemplateValueFromJson(displayTemplate, value.fields),
                            fileName: fileName,
                            hyperlink: General.isNotEmpty(sourceType) && sourceType == 'hyperlink' && General.isNotEmpty(hyperlinkProperty) ? value.fields[hyperlinkProperty].value : null
                        };
                        data.collection.push(item);
                    });

                    let content = Controls.FileGallery.prepareMainSection(data, options);
                    control.html(content);
                },
                error: function (jqXhr, textStatus, errorThrown) {
                    Console.error(textStatus + ' ' + errorThrown);
                }
            });
        })
    })
});
