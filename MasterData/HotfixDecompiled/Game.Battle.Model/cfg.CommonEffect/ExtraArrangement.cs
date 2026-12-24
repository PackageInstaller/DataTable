namespace cfg.CommonEffect
{
	[Serializable]
	[Name("增加额外安排池", 0)]
	public sealed class ExtraArrangement : CultivationEffectBase
	{
		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.ECharacterScheduleType __ScheduleType;

		[fsSerializeAs("PoolId")]
		[LubanName("PoolId")]
		private int __PoolId;

		public const int __ID__ = -310299348;

		public cfg.Cultivation.ECharacterScheduleType ScheduleType
		{
			get
			{
				return __ScheduleType;
			}
			set
			{
				__ScheduleType = value;
			}
		}

		public int PoolId
		{
			get
			{
				return __PoolId;
			}
			set
			{
				__PoolId = value;
			}
		}

		public ExtraArrangement(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ExtraArrangement)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ExtraArrangement)(this)).PoolId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ExtraArrangement)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ExtraArrangement)(this)).PoolId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ExtraArrangement DeserializeExtraArrangement(ByteBuf _buf)
		{
			return new ExtraArrangement(_buf);
		}

		public override int GetTypeId()
		{
			return -310299348;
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
			array[0] = "{ ScheduleType:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonEffect.ExtraArrangement)(this)).ScheduleType.ToString();
			array[2] = ",PoolId:";
			array[3] = ((cfg.CommonEffect.ExtraArrangement)(this)).PoolId.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
