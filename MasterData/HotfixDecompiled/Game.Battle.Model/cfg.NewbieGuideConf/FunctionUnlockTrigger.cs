namespace cfg.NewbieGuideConf
{
	[Serializable]
	[Name("功能解锁", 0)]
	public sealed class FunctionUnlockTrigger : GuideTriggerBase
	{
		[fsSerializeAs("FunctionType")]
		[LubanName("FunctionType")]
		private cfg.SysCommon.ESystemType __FunctionType;

		public const int __ID__ = -568481232;

		public cfg.SysCommon.ESystemType FunctionType
		{
			get
			{
				return __FunctionType;
			}
			set
			{
				__FunctionType = value;
			}
		}

		public FunctionUnlockTrigger(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.NewbieGuideConf.FunctionUnlockTrigger)(this)).FunctionType = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.NewbieGuideConf.FunctionUnlockTrigger)(this)).FunctionType = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static FunctionUnlockTrigger DeserializeFunctionUnlockTrigger(ByteBuf _buf)
		{
			return new FunctionUnlockTrigger(_buf);
		}

		public override int GetTypeId()
		{
			return -568481232;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.NewbieGuideConf.GuideTriggerBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.NewbieGuideConf.GuideTriggerBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ FunctionType:" + ((cfg.NewbieGuideConf.FunctionUnlockTrigger)(this)).FunctionType.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
