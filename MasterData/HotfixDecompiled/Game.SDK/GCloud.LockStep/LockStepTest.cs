namespace GCloud.LockStep
{
	public class LockStepTest
	{
		public void Initialize(string url, LockStepCreateRoomInitInfo initInfo)
		{
			if (initInfo.Encode(out var buffer))
			{
				gcloud_lockstep_test_init_create_room(url, buffer, buffer.Length);
				string commonConfig = "{" + $"\"SyncTimeoutMS\":{500}, \"SyncPredictTimeMS\":{60}" + "}";
				LockSteper.Instance.SetCommonConfig(commonConfig);
			}
		}

		public bool IsCreatingRoom()
		{
			return gcloud_lockstep_test_is_creating_room();
		}

		public bool IsFinishedCreated()
		{
			return gcloud_lockstep_test_finished_created_room();
		}

		public LockStepRoomUserCollection GetRoomUserCollection()
		{
			byte[] array = new byte[102400];
			int size = array.Length;
			if (gcloud_lockstep_test_get_room_detail_info(array, ref size))
			{
				LockStepRoomUserCollection lockStepRoomUserCollection = new LockStepRoomUserCollection();
				if (lockStepRoomUserCollection.Decode(array))
				{
					return lockStepRoomUserCollection;
				}
			}
			return null;
		}

		public void Update()
		{
			gcloud_loackstep_test_update();
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern void gcloud_lockstep_test_init_create_room(string url, byte[] buf, int len);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern bool gcloud_lockstep_test_is_creating_room();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern bool gcloud_lockstep_test_finished_created_room();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern bool gcloud_lockstep_test_get_room_detail_info(byte[] buf, ref int size);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern void gcloud_loackstep_test_update();
	}
}
