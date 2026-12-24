namespace cfg.Loading
{
	[Serializable]
	[Name("", 0)]
	public sealed class CLoadingCONST : BeanBase
	{
		[fsSerializeAs("LoadingDefautWaitTime")]
		[LubanName("LoadingDefautWaitTime")]
		private int __LoadingDefautWaitTime;

		[fsSerializeAs("CultivationScheduleWatchSwitchLoading")]
		[LubanName("CultivationScheduleWatchSwitchLoading")]
		private string __CultivationScheduleWatchSwitchLoading;

		[fsSerializeAs("DormitoryCharacterSwitchLoading")]
		[LubanName("DormitoryCharacterSwitchLoading")]
		private string __DormitoryCharacterSwitchLoading;

		[fsSerializeAs("DefaultLoading")]
		[LubanName("DefaultLoading")]
		private string __DefaultLoading;

		public const int __ID__ = 1799183896;

		public int LoadingDefautWaitTime
		{
			get
			{
				return __LoadingDefautWaitTime;
			}
			set
			{
				__LoadingDefautWaitTime = value;
			}
		}

		public string CultivationScheduleWatchSwitchLoading
		{
			get
			{
				return __CultivationScheduleWatchSwitchLoading;
			}
			set
			{
				__CultivationScheduleWatchSwitchLoading = value;
			}
		}

		public string DormitoryCharacterSwitchLoading
		{
			get
			{
				return __DormitoryCharacterSwitchLoading;
			}
			set
			{
				__DormitoryCharacterSwitchLoading = value;
			}
		}

		public string DefaultLoading
		{
			get
			{
				return __DefaultLoading;
			}
			set
			{
				__DefaultLoading = value;
			}
		}

		public CLoadingCONST(ByteBuf _buf)
		{
			((CLoadingCONST)(this)).LoadingDefautWaitTime = (((ByteBuf)(_buf)).ReadInt());
			((CLoadingCONST)(this)).CultivationScheduleWatchSwitchLoading = (string)(((ByteBuf)(_buf)).ReadString());
			((CLoadingCONST)(this)).DormitoryCharacterSwitchLoading = (string)(((ByteBuf)(_buf)).ReadString());
			((CLoadingCONST)(this)).DefaultLoading = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CLoadingCONST)(this)).LoadingDefautWaitTime = (((ByteBuf)(_buf)).ReadInt());
			((CLoadingCONST)(this)).CultivationScheduleWatchSwitchLoading = (string)(((ByteBuf)(_buf)).ReadString());
			((CLoadingCONST)(this)).DormitoryCharacterSwitchLoading = (string)(((ByteBuf)(_buf)).ReadString());
			((CLoadingCONST)(this)).DefaultLoading = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CLoadingCONST DeserializeCLoadingCONST(ByteBuf _buf)
		{
			return new CLoadingCONST(_buf);
		}

		public override int GetTypeId()
		{
			return 27179675 ^ 0x6AA3E483;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ LoadingDefautWaitTime:";
			array[1] = ((CLoadingCONST)(this)).LoadingDefautWaitTime.ToString();
			array[2] = ",CultivationScheduleWatchSwitchLoading:";
			array[3] = ((CLoadingCONST)(this)).CultivationScheduleWatchSwitchLoading;
			array[4] = ",DormitoryCharacterSwitchLoading:";
			array[5] = ((CLoadingCONST)(this)).DormitoryCharacterSwitchLoading;
			array[6] = ",DefaultLoading:";
			array[7] = ((CLoadingCONST)(this)).DefaultLoading;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
