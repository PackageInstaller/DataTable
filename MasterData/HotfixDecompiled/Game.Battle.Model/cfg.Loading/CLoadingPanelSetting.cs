namespace cfg.Loading
{
	[Serializable]
	[Name("", 0)]
	public sealed class CLoadingPanelSetting : BeanBase
	{
		[fsSerializeAs("LoadingPanelName")]
		[LubanName("LoadingPanelName")]
		private string __LoadingPanelName;

		[fsSerializeAs("IgnoreHideWait")]
		[LubanName("IgnoreHideWait")]
		private int __IgnoreHideWait;

		[fsSerializeAs("IgnoreMinTimeWait")]
		[LubanName("IgnoreMinTimeWait")]
		private int __IgnoreMinTimeWait;

		[fsSerializeAs("MinWaitTime")]
		[LubanName("MinWaitTime")]
		private int __MinWaitTime;

		public const int __ID__ = -1165698217;

		public string LoadingPanelName
		{
			get
			{
				return __LoadingPanelName;
			}
			set
			{
				__LoadingPanelName = value;
			}
		}

		public int IgnoreHideWait
		{
			get
			{
				return __IgnoreHideWait;
			}
			set
			{
				__IgnoreHideWait = value;
			}
		}

		public int IgnoreMinTimeWait
		{
			get
			{
				return __IgnoreMinTimeWait;
			}
			set
			{
				__IgnoreMinTimeWait = value;
			}
		}

		public int MinWaitTime
		{
			get
			{
				return __MinWaitTime;
			}
			set
			{
				__MinWaitTime = value;
			}
		}

		public CLoadingPanelSetting(ByteBuf _buf)
		{
			((CLoadingPanelSetting)(this)).LoadingPanelName = (string)(((ByteBuf)(_buf)).ReadString());
			((CLoadingPanelSetting)(this)).IgnoreHideWait = (((ByteBuf)(_buf)).ReadInt());
			((CLoadingPanelSetting)(this)).IgnoreMinTimeWait = (((ByteBuf)(_buf)).ReadInt());
			((CLoadingPanelSetting)(this)).MinWaitTime = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CLoadingPanelSetting)(this)).LoadingPanelName = (string)(((ByteBuf)(_buf)).ReadString());
			((CLoadingPanelSetting)(this)).IgnoreHideWait = (((ByteBuf)(_buf)).ReadInt());
			((CLoadingPanelSetting)(this)).IgnoreMinTimeWait = (((ByteBuf)(_buf)).ReadInt());
			((CLoadingPanelSetting)(this)).MinWaitTime = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CLoadingPanelSetting DeserializeCLoadingPanelSetting(ByteBuf _buf)
		{
			return new CLoadingPanelSetting(_buf);
		}

		public override int GetTypeId()
		{
			return -1165698217;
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
			array[0] = "{ LoadingPanelName:";
			array[1] = ((CLoadingPanelSetting)(this)).LoadingPanelName;
			array[2] = ",IgnoreHideWait:";
			array[3] = ((CLoadingPanelSetting)(this)).IgnoreHideWait.ToString();
			array[4] = ",IgnoreMinTimeWait:";
			array[5] = ((CLoadingPanelSetting)(this)).IgnoreMinTimeWait.ToString();
			array[6] = ",MinWaitTime:";
			array[7] = ((CLoadingPanelSetting)(this)).MinWaitTime.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CLoadingPanelSetting)(this)).LoadingPanelName.ToString();
		}
	}
}
