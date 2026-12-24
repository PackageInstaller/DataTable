namespace cfg.CommonCondition
{
	[Serializable]
	[Name("存在协议卡效果", 0)]
	public sealed class AssistEffectExist : CultivationStatusConditionBase
	{
		[fsSerializeAs("AssistEffectId")]
		[LubanName("AssistEffectId")]
		private int __AssistEffectId;

		public const int __ID__ = -2128900481;

		public int AssistEffectId
		{
			get
			{
				return __AssistEffectId;
			}
			set
			{
				__AssistEffectId = value;
			}
		}

		public AssistEffectExist(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.AssistEffectExist)(this)).AssistEffectId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.AssistEffectExist)(this)).AssistEffectId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static AssistEffectExist DeserializeAssistEffectExist(ByteBuf _buf)
		{
			return new AssistEffectExist(_buf);
		}

		public override int GetTypeId()
		{
			return -2128900481;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ AssistEffectId:" + ((cfg.CommonCondition.AssistEffectExist)(this)).AssistEffectId + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
