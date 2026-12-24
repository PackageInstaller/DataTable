namespace cfg.CommonEffect
{
	[Serializable]
	[Name("训练大成功率变更", 0)]
	public sealed class TraningExralPercentModification : CultivationEffectBase
	{
		[fsSerializeAs("TraningType")]
		[LubanName("TraningType")]
		private cfg.Cultivation.ETrainingType __TraningType;

		public const int __ID__ = -59784964;

		public cfg.Cultivation.ETrainingType TraningType
		{
			get
			{
				return __TraningType;
			}
			set
			{
				__TraningType = value;
			}
		}

		public TraningExralPercentModification(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.TraningExralPercentModification)(this)).TraningType = (cfg.Cultivation.ETrainingType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.TraningExralPercentModification)(this)).TraningType = (cfg.Cultivation.ETrainingType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static TraningExralPercentModification DeserializeTraningExralPercentModification(ByteBuf _buf)
		{
			return new TraningExralPercentModification(_buf);
		}

		public override int GetTypeId()
		{
			return -59784964;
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
			return "{ TraningType:" + ((cfg.CommonEffect.TraningExralPercentModification)(this)).TraningType.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
