namespace cfg.CommonCondition
{
	[Serializable]
	[Name("本次剧本完成剧情StoryID", 0)]
	public sealed class CompleteStoryIDInScript : CultivationStatusConditionBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		public const int __ID__ = 855391241;

		public int StoryID
		{
			get
			{
				return __StoryID;
			}
			set
			{
				__StoryID = value;
			}
		}

		public CompleteStoryIDInScript(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CompleteStoryIDInScript)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CompleteStoryIDInScript)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CompleteStoryIDInScript DeserializeCompleteStoryIDInScript(ByteBuf _buf)
		{
			return new CompleteStoryIDInScript(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1512200882), (-656809641));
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
			return "{ StoryID:" + ((cfg.CommonCondition.CompleteStoryIDInScript)(this)).StoryID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
