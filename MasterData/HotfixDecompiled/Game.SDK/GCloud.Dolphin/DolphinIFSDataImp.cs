namespace GCloud.Dolphin
{
	public class DolphinIFSDataImp : IDolphinIFSDataInterface
	{
		private IIPSMobileData mFactory;

		private IIPSMobileDataMgrInterface mgr;

		private IIPSMobileDataReaderInterface mReader;

		private IIPSMobileDataQueryInterface mFinder;

		private DataIFSInitInfo mInitinfo = new DataIFSInitInfo();

		public bool Init(DataIFSInitInfo initinfo)
		{
			mFactory = new IIPSMobileData();
			mInitinfo.ifsname = initinfo.ifsname;
			mInitinfo.ifspath = initinfo.ifspath;
			mInitinfo.ifsFileSize = initinfo.ifsFileSize;
			mInitinfo.isHasPwd = initinfo.isHasPwd;
			mInitinfo.password = initinfo.password;
			if (mFactory == null)
			{
				return false;
			}
			string iFSConfig = getIFSConfig();
			mgr = mFactory.CreateDataMgr(iFSConfig);
			if (mgr == null)
			{
				return false;
			}
			mReader = mgr.GetDataReader();
			if (mReader == null)
			{
				return false;
			}
			mFinder = mgr.GetDataQuery();
			if (mFinder == null)
			{
				return false;
			}
			return true;
		}

		public uint GetLastError()
		{
			if (mgr != null)
			{
				return mgr.MgrGetDataMgrLastError();
			}
			return uint.MaxValue;
		}

		public bool Uninit()
		{
			if (mgr == null)
			{
				return false;
			}
			bool result = mgr.Uninit();
			mgr = null;
			return result;
		}

		public string GetIFSPath(bool bIfsInAPK)
		{
			return DolphinFunction.GetFirstExtractIfsPath(bIfsInAPK, bObb_type: true);
		}

		public bool Read(uint fileId, ulong offsetInFile, byte[] buff, ref uint readlength)
		{
			if (mReader == null || mgr == null)
			{
				return false;
			}
			return mReader.Read(fileId, offsetInFile, buff, ref readlength);
		}

		public string GetFileName(uint fileId)
		{
			if (mFinder == null || mgr == null)
			{
				return null;
			}
			return mFinder.GetFileName(fileId);
		}

		public uint GetFileId(string fileName)
		{
			if (mFinder == null || mgr == null)
			{
				return uint.MaxValue;
			}
			return mFinder.GetFileId(fileName);
		}

		public uint GetFileSize(uint fileId)
		{
			if (mFinder == null || mgr == null)
			{
				return uint.MaxValue;
			}
			return mFinder.GetFileSize(fileId);
		}

		public bool IsDirectory(uint fileId)
		{
			if (mFinder == null || mgr == null)
			{
				return false;
			}
			return mFinder.IsDirectory(fileId);
		}

		private string getIFSConfig()
		{
			if (mInitinfo == null)
			{
				return null;
			}
			string text = "false";
			if (mInitinfo.isHasPwd)
			{
				text = "true";
			}
			return string.Format("\n\t\t        {{\n\t\t            \"ifs\" : \n\t\t            {{\n\t\t                \"filelist\" : \n\t\t                [\n\t\t                   {{\n\t\t                        \"filemetaurl\" : \"\",\n\t\t                        \"filename\" : \"{1}\",\n\t\t                        \"filepath\" : \"{0}\",\n\t\t                        \"filesize\" : {2},\n\t\t                        \"readonly\" : true,\n\t\t                        \"resfilename\" : \"\",\n\t\t                        \"url\" : \"{0}\"\n\t\t                    }}\n\t\t                 ],\n\t\t                  \"hasifs\" : true,\n\t\t                  \"password\" : \n\t\t\t              {{\n\t\t                     \"haspassword\" : {3},\n\t\t                     \"value\" : \"{4}\"\n\t\t                  }}\n\t\t             }}\n\t\t         }}", mInitinfo.ifspath, mInitinfo.ifsname, mInitinfo.ifsFileSize, text, mInitinfo.password);
		}

		public bool IsFileNewestInIFS(string fileName)
		{
			return true;
		}
	}
}
