namespace cfg.CommonCondition
{
	[Serializable]
	[Name("客户端UI界面关闭", 0)]
	public sealed class UIClose : CultivationStatusConditionBase
	{
		[fsSerializeAs("UIId")]
		[LubanName("UIId")]
		private int __UIId;

		public const int __ID__ = -539741402;

		public int UIId
		{
			get
			{
				return __UIId;
			}
			set
			{
				__UIId = value;
			}
		}

		public UIClose(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.UIClose)(this)).UIId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.UIClose)(this)).UIId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static UIClose DeserializeUIClose(ByteBuf _buf)
		{
			return new UIClose(_buf);
		}

		public override int GetTypeId()
		{
			return -539741402;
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
			return "{ UIId:" + ((cfg.CommonCondition.UIClose)(this)).UIId + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
