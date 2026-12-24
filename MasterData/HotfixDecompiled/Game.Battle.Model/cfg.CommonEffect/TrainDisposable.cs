namespace cfg.CommonEffect
{
	[Serializable]
	[Name("训练一次性的效果", 0)]
	public sealed class TrainDisposable : CultivationEffectBase
	{
		[fsSerializeAs("TraningType")]
		[LubanName("TraningType")]
		private cfg.Cultivation.ETrainingType __TraningType;

		public const int __ID__ = -1054497034;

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

		public TrainDisposable(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.TrainDisposable)(this)).TraningType = (cfg.Cultivation.ETrainingType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.TrainDisposable)(this)).TraningType = (cfg.Cultivation.ETrainingType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static TrainDisposable DeserializeTrainDisposable(ByteBuf _buf)
		{
			return new TrainDisposable(_buf);
		}

		public override int GetTypeId()
		{
			return -1054497034;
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
			return "{ TraningType:" + ((cfg.CommonEffect.TrainDisposable)(this)).TraningType.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
