namespace COSXML.Model.CI
{
	[XmlRoot("Request")]
	public sealed class CreateFileZipProcessJobs
	{
		public sealed class CreateFileZipProcessJobsOperation
		{
			[XmlElement("FileCompressConfig")]
			public FileCompressConfig fileCompressConfig;

			[XmlElement("UserData")]
			public string userData;

			[XmlElement("Output")]
			public CreateFileZipProcessJobsOutput output;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Request:\n");
				if (fileCompressConfig != null)
				{
					stringBuilder.Append(fileCompressConfig.GetInfo()).Append("\n");
				}
				if (userData != null)
				{
					stringBuilder.Append(userData.ToString()).Append("\n");
				}
				if (output != null)
				{
					stringBuilder.Append(output.GetInfo()).Append("\n");
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class CallBackMqConfig
		{
			[XmlElement("MqRegion")]
			public string mqRegion;

			[XmlElement("MqMode")]
			public string mqMode;

			[XmlElement("MqName")]
			public string mqName;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Request:\n");
				if (mqRegion != null)
				{
					stringBuilder.Append(mqRegion.ToString()).Append("\n");
				}
				if (mqMode != null)
				{
					stringBuilder.Append(mqMode.ToString()).Append("\n");
				}
				if (mqName != null)
				{
					stringBuilder.Append(mqName.ToString()).Append("\n");
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class CreateFileZipProcessJobsOutput
		{
			[XmlElement("Region")]
			public string region;

			[XmlElement("Bucket")]
			public string bucket;

			[XmlElement("Object")]
			public string objectInfo;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Request:\n");
				if (region != null)
				{
					stringBuilder.Append(region.ToString()).Append("\n");
				}
				if (bucket != null)
				{
					stringBuilder.Append(bucket.ToString()).Append("\n");
				}
				if (objectInfo != null)
				{
					stringBuilder.Append(objectInfo.ToString()).Append("\n");
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class FileCompressConfig
		{
			[XmlElement("Flatten")]
			public string flatten;

			[XmlElement("Format")]
			public string format;

			[XmlElement("Type")]
			public string type;

			[XmlElement("CompressKey")]
			public string compressKey;

			[XmlElement("UrlList")]
			public string urlList;

			[XmlElement("Prefix")]
			public string prefix;

			[XmlElement("IgnoreError ")]
			public string ignoreError;

			[XmlElement("KeyConfig")]
			public List<KeyConfig> keyConfig;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Request:\n");
				if (flatten != null)
				{
					stringBuilder.Append(flatten.ToString()).Append("\n");
				}
				if (format != null)
				{
					stringBuilder.Append(format.ToString()).Append("\n");
				}
				if (type != null)
				{
					stringBuilder.Append(type.ToString()).Append("\n");
				}
				if (compressKey != null)
				{
					stringBuilder.Append(compressKey.ToString()).Append("\n");
				}
				if (urlList != null)
				{
					stringBuilder.Append(urlList.ToString()).Append("\n");
				}
				if (prefix != null)
				{
					stringBuilder.Append(prefix.ToString()).Append("\n");
				}
				if (ignoreError != null)
				{
					stringBuilder.Append(ignoreError.ToString()).Append("\n");
				}
				if (keyConfig != null)
				{
					foreach (KeyConfig item in keyConfig)
					{
						stringBuilder.Append(item.GetInfo()).Append("\n");
					}
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class KeyConfig
		{
			[XmlElement("Key")]
			public string key;

			[XmlElement("Rename")]
			public string rename;

			[XmlElement("ImageParams")]
			public string imageParams;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Request:\n");
				if (key != null)
				{
					stringBuilder.Append(key.ToString()).Append("\n");
				}
				if (rename != null)
				{
					stringBuilder.Append(rename.ToString()).Append("\n");
				}
				if (imageParams != null)
				{
					stringBuilder.Append(imageParams.ToString()).Append("\n");
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		[XmlElement("Tag")]
		public string tag;

		[XmlElement("Operation")]
		public CreateFileZipProcessJobsOperation operation;

		[XmlElement("CallBackFormat")]
		public string callBackFormat;

		[XmlElement("CallBackType")]
		public string callBackType;

		[XmlElement("CallBack")]
		public string callBack;

		[XmlElement("CallBackMqConfig")]
		public CallBackMqConfig callBackMqConfig;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{Request:\n");
			if (tag != null)
			{
				stringBuilder.Append(tag.ToString()).Append("\n");
			}
			if (operation != null)
			{
				stringBuilder.Append(operation.GetInfo()).Append("\n");
			}
			if (callBackFormat != null)
			{
				stringBuilder.Append(callBackFormat.ToString()).Append("\n");
			}
			if (callBackType != null)
			{
				stringBuilder.Append(callBackType.ToString()).Append("\n");
			}
			if (callBack != null)
			{
				stringBuilder.Append(callBack.ToString()).Append("\n");
			}
			if (callBackMqConfig != null)
			{
				stringBuilder.Append(callBackMqConfig.GetInfo()).Append("\n");
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
