namespace GCloud
{
	public class Tdir : ApolloObject, ITdir
	{
		private static Tdir instance;

		public static Tdir Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new Tdir();
				}
				return instance;
			}
		}

		public event QueryAllHandler QueryAllEvent;

		public event QueryTreeHandler QueryTreeEvent;

		public event QueryLeafHandler QueryLeafEvent;

		public event GetAccountBatchHandler GetAccountBatchEvent;

		public bool Initialize(TdirInitInfo initInfo)
		{
			if (initInfo != null)
			{
				if (!initInfo.Encode(out var buffer))
				{
					return false;
				}
				return gcloud_tdir_initialize(buffer, buffer.Length);
			}
			return false;
		}

		public new void Update()
		{
			gcloud_tdir_update();
		}

		public bool IsConnected()
		{
			return gcloud_tdir_isconnected();
		}

		public int QueryAll()
		{
			return gcloud_tdir_queryall();
		}

		public int QueryTree(int treeId)
		{
			return gcloud_tdir_querytree(treeId);
		}

		public int QueryLeaf(int treeId, int leafId)
		{
			return gcloud_tdir_queryleaf(treeId, leafId);
		}

		public void Close()
		{
			gcloud_tdir_close();
		}

		public int GetAccountBatch(int treeId, OpenIdList openIds)
		{
			if (openIds != null)
			{
				openIds.Encode(out var buffer);
				if (buffer != null)
				{
					return gcloud_tdir_get_account_batch(treeId, buffer, buffer.Length);
				}
			}
			return -1;
		}

		private void OnQueryAllProc(int error, byte[] data)
		{
			Result result = new Result();
			result.ErrorCode = (ErrorCode)error;
			TreeCollection treeCollection = null;
			if (result.ErrorCode == ErrorCode.Success)
			{
				treeCollection = new TreeCollection();
				treeCollection.Decode(data);
			}
			if (QueryAllEvent != null)
			{
				QueryAllEvent(result, treeCollection);
			}
		}

		private void OnQueryTreeProc(int error, byte[] data)
		{
			Result result = new Result();
			result.ErrorCode = (ErrorCode)error;
			TreeInfo treeInfo = null;
			if (result.ErrorCode == ErrorCode.Success)
			{
				treeInfo = new TreeInfo();
				treeInfo.Decode(data);
			}
			if (QueryTreeEvent != null)
			{
				QueryTreeEvent(result, treeInfo);
			}
		}

		private void OnQueryLeafProc(int error, byte[] data)
		{
			Result result = new Result();
			result.ErrorCode = (ErrorCode)error;
			NodeWrapper nodeWrapper = null;
			if (result.ErrorCode == ErrorCode.Success)
			{
				nodeWrapper = new NodeWrapper();
				nodeWrapper.Decode(data);
			}
			if (QueryLeafEvent != null)
			{
				QueryLeafEvent(result, nodeWrapper);
			}
		}

		private void OnGetAccountBatch(int error, byte[] data)
		{
			Result result = new Result();
			result.ErrorCode = (ErrorCode)error;
			DirAccountInfoList dirAccountInfoList = null;
			if (result.ErrorCode == ErrorCode.Success)
			{
				dirAccountInfoList = new DirAccountInfoList();
				dirAccountInfoList.Decode(data);
			}
			if (GetAccountBatchEvent != null)
			{
				GetAccountBatchEvent(result, dirAccountInfoList);
			}
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_tdir_initialize(byte[] data, int len);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_tdir_update();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_tdir_isconnected();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_tdir_queryall();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_tdir_querytree(int treeId);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_tdir_queryleaf(int treeId, int leafId);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_tdir_close();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_tdir_get_account_batch(int treeId, byte[] data, int len);
	}
}
