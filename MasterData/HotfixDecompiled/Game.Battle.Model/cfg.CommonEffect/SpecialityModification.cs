namespace cfg.CommonEffect
{
	[Serializable]
	[Name("勋章变化", 0)]
	public sealed class SpecialityModification : CultivationEffectBase
	{
		[fsSerializeAs("SpecialityType")]
		[LubanName("SpecialityType")]
		private cfg.Cultivation.ESpecialityType __SpecialityType;

		public const int __ID__ = -648478109;

		public cfg.Cultivation.ESpecialityType SpecialityType
		{
			get
			{
				return __SpecialityType;
			}
			set
			{
				__SpecialityType = value;
			}
		}

		public SpecialityModification(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.SpecialityModification)(this)).SpecialityType = (cfg.Cultivation.ESpecialityType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.SpecialityModification)(this)).SpecialityType = (cfg.Cultivation.ESpecialityType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static SpecialityModification DeserializeSpecialityModification(ByteBuf _buf)
		{
			return new SpecialityModification(_buf);
		}

		public override int GetTypeId()
		{
			return -648478109;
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
			return "{ SpecialityType:" + ((cfg.CommonEffect.SpecialityModification)(this)).SpecialityType.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
