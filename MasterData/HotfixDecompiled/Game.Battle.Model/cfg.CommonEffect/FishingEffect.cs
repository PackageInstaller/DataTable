namespace cfg.CommonEffect
{
	[Serializable]
	[Name("钓鱼剧情", 0)]
	public sealed class FishingEffect : CultivationEffectBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		public const int __ID__ = 870867369;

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

		public FishingEffect(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.FishingEffect)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.FishingEffect)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static FishingEffect DeserializeFishingEffect(ByteBuf _buf)
		{
			return new FishingEffect(_buf);
		}

		public override int GetTypeId()
		{
			return 870867369;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ StoryID:" + ((cfg.CommonEffect.FishingEffect)(this)).StoryID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
