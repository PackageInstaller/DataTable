namespace cfg.CommonCondition
{
	[Serializable]
	[Name("完成指定文本气泡", 0)]
	public sealed class CompleteTxtBubble : CultivationStatusConditionBase
	{
		[fsSerializeAs("TxtBubbleID")]
		[LubanName("TxtBubbleID")]
		private int __TxtBubbleID;

		public const int __ID__ = -1874735451;

		public int TxtBubbleID
		{
			get
			{
				return __TxtBubbleID;
			}
			set
			{
				__TxtBubbleID = value;
			}
		}

		public CompleteTxtBubble(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CompleteTxtBubble)(this)).TxtBubbleID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CompleteTxtBubble)(this)).TxtBubbleID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CompleteTxtBubble DeserializeCompleteTxtBubble(ByteBuf _buf)
		{
			return new CompleteTxtBubble(_buf);
		}

		public override int GetTypeId()
		{
			return -1874735451;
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
			return "{ TxtBubbleID:" + ((cfg.CommonCondition.CompleteTxtBubble)(this)).TxtBubbleID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
