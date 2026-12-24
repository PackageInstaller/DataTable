namespace cfg.CommonEffect
{
	[Serializable]
	[Name("回忆卡光环效果", 0)]
	public sealed class MemoryCardAura : CultivationEffectBase
	{
		[fsSerializeAs("AttrType")]
		[LubanName("AttrType")]
		private cfg.MemoryCard.StateEffectType __AttrType;

		[fsSerializeAs("Value")]
		[LubanName("Value")]
		private int __Value;

		public const int __ID__ = -677967482;

		public cfg.MemoryCard.StateEffectType AttrType
		{
			get
			{
				return __AttrType;
			}
			set
			{
				__AttrType = value;
			}
		}

		public int Value
		{
			get
			{
				return __Value;
			}
			set
			{
				__Value = value;
			}
		}

		public MemoryCardAura(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.MemoryCardAura)(this)).AttrType = (cfg.MemoryCard.StateEffectType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.MemoryCardAura)(this)).Value = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.MemoryCardAura)(this)).AttrType = (cfg.MemoryCard.StateEffectType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.MemoryCardAura)(this)).Value = (((ByteBuf)(_buf)).ReadInt());
		}

		public static MemoryCardAura DeserializeMemoryCardAura(ByteBuf _buf)
		{
			return new MemoryCardAura(_buf);
		}

		public override int GetTypeId()
		{
			return -677967482;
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
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ AttrType:";
			array[1] = ((cfg.CommonEffect.MemoryCardAura)(this)).AttrType.ToString();
			array[2] = ",Value:";
			array[3] = ((cfg.CommonEffect.MemoryCardAura)(this)).Value.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
