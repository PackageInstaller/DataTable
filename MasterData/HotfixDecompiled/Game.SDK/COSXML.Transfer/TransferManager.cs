namespace COSXML.Transfer
{
	public sealed class TransferManager
	{
		private TransferConfig transferConfig;

		private CosXml cosXml;

		public TransferManager(CosXml cosXmlServer, TransferConfig transferConfig)
		{
			if (cosXmlServer == null)
			{
				throw new ArgumentNullException("CosXmlServer = null");
			}
			if (transferConfig == null)
			{
				throw new ArgumentNullException("TransferConfig = null");
			}
			this.transferConfig = transferConfig;
			cosXml = cosXmlServer;
		}

		[Obsolete("方法已废弃，请使用 UploadAsync 方法实现异步调用。")]
		public void Upload(COSXMLUploadTask uploader)
		{
			uploader.InitCosXmlServer(cosXml);
			uploader.SetDivision(transferConfig.DivisionForUpload, transferConfig.SliceSizeForUpload);
			uploader.Upload();
		}

		public Task<COSXMLUploadTask.UploadTaskResult> UploadAsync(COSXMLUploadTask uploader)
		{
			Task<COSXMLUploadTask.UploadTaskResult> result = uploader.AsyncTask<COSXMLUploadTask.UploadTaskResult>();
			Upload(uploader);
			return result;
		}

		[Obsolete("方法已废弃，请使用 DownloadAsync 方法实现异步调用。")]
		public void Download(COSXMLDownloadTask downloader)
		{
			downloader.InitCosXmlServer(cosXml);
			downloader.SetSliceSize(transferConfig.SliceSizeForDownload);
			downloader.SetDivisionSize(transferConfig.DivisionForDownload);
			if (transferConfig.ByNewFunc)
			{
				downloader.DownloadNew();
			}
			else
			{
				downloader.Download();
			}
		}

		public Task<COSXMLDownloadTask.DownloadTaskResult> DownloadAsync(COSXMLDownloadTask downloader)
		{
			Task<COSXMLDownloadTask.DownloadTaskResult> result = downloader.AsyncTask<COSXMLDownloadTask.DownloadTaskResult>();
			Download(downloader);
			return result;
		}

		[Obsolete("方法已废弃，请使用 CopyAsync 方法实现异步调用。")]
		public void Copy(COSXMLCopyTask copy)
		{
			copy.InitCosXmlServer(cosXml);
			copy.SetDivision(transferConfig.DdivisionForCopy, transferConfig.SliceSizeForCopy);
			copy.Copy();
		}

		public Task<COSXMLCopyTask.CopyTaskResult> CopyAsync(COSXMLCopyTask copyTask)
		{
			Task<COSXMLCopyTask.CopyTaskResult> result = copyTask.AsyncTask<COSXMLCopyTask.CopyTaskResult>();
			Copy(copyTask);
			return result;
		}
	}
}
