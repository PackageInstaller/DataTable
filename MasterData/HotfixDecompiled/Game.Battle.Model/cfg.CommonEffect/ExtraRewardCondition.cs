namespace cfg.CommonEffect
{
	[Serializable]
	[Name("额外收益条件", 0)]
	public sealed class ExtraRewardCondition : CultivationEffectBase
	{
		[fsSerializeAs("LiveId")]
		[LubanName("LiveId")]
		private int __LiveId;

		[fsSerializeAs("Sing")]
		[LubanName("Sing")]
		private int __Sing;

		[fsSerializeAs("Dance")]
		[LubanName("Dance")]
		private int __Dance;

		[fsSerializeAs("Talk")]
		[LubanName("Talk")]
		private int __Talk;

		[fsSerializeAs("Game")]
		[LubanName("Game")]
		private int __Game;

		public const int __ID__ = -1171409970;

		public int LiveId
		{
			get
			{
				return __LiveId;
			}
			set
			{
				__LiveId = value;
			}
		}

		public int Sing
		{
			get
			{
				return __Sing;
			}
			set
			{
				__Sing = value;
			}
		}

		public int Dance
		{
			get
			{
				return __Dance;
			}
			set
			{
				__Dance = value;
			}
		}

		public int Talk
		{
			get
			{
				return __Talk;
			}
			set
			{
				__Talk = value;
			}
		}

		public int Game
		{
			get
			{
				return __Game;
			}
			set
			{
				__Game = value;
			}
		}

		public ExtraRewardCondition(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ExtraRewardCondition)(this)).LiveId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ExtraRewardCondition)(this)).Sing = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ExtraRewardCondition)(this)).Dance = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ExtraRewardCondition)(this)).Talk = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ExtraRewardCondition)(this)).Game = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ExtraRewardCondition)(this)).LiveId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ExtraRewardCondition)(this)).Sing = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ExtraRewardCondition)(this)).Dance = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ExtraRewardCondition)(this)).Talk = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ExtraRewardCondition)(this)).Game = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ExtraRewardCondition DeserializeExtraRewardCondition(ByteBuf _buf)
		{
			return new ExtraRewardCondition(_buf);
		}

		public override int GetTypeId()
		{
			return -1171409970;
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
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ LiveId:";
			array[1] = ((cfg.CommonEffect.ExtraRewardCondition)(this)).LiveId.ToString();
			array[2] = ",Sing:";
			array[3] = ((cfg.CommonEffect.ExtraRewardCondition)(this)).Sing.ToString();
			array[4] = ",Dance:";
			array[5] = ((cfg.CommonEffect.ExtraRewardCondition)(this)).Dance.ToString();
			array[6] = ",Talk:";
			array[7] = ((cfg.CommonEffect.ExtraRewardCondition)(this)).Talk.ToString();
			array[8] = ",Game:";
			array[9] = ((cfg.CommonEffect.ExtraRewardCondition)(this)).Game.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
