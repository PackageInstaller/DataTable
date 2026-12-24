namespace cfg.CommonEffect
{
	[Serializable]
	[Name("直播大成功率变更", 0)]
	public sealed class LiveExralPercentModification : CultivationEffectBase
	{
		[fsSerializeAs("LiveType")]
		[LubanName("LiveType")]
		private cfg.Cultivation.ELiveType __LiveType;

		public const int __ID__ = 1596753397;

		public cfg.Cultivation.ELiveType LiveType
		{
			get
			{
				return __LiveType;
			}
			set
			{
				__LiveType = value;
			}
		}

		public LiveExralPercentModification(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.LiveExralPercentModification)(this)).LiveType = (cfg.Cultivation.ELiveType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.LiveExralPercentModification)(this)).LiveType = (cfg.Cultivation.ELiveType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static LiveExralPercentModification DeserializeLiveExralPercentModification(ByteBuf _buf)
		{
			return new LiveExralPercentModification(_buf);
		}

		public override int GetTypeId()
		{
			return 1596753397;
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
			return "{ LiveType:" + ((cfg.CommonEffect.LiveExralPercentModification)(this)).LiveType.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
