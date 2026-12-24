namespace cfg.effect
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBodyTypeEffect : BeanBase
	{
		[fsSerializeAs("BattleBodyType")]
		[LubanName("BattleBodyType")]
		private cfg.character.EBattleBodyType __BattleBodyType;

		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("effect_prefab")]
		[LubanName("effect_prefab")]
		private string __effect_prefab;

		[fsSerializeAs("EffectSoundId")]
		[LubanName("EffectSoundId")]
		private int __EffectSoundId;

		public const int __ID__ = 893338995;

		public cfg.character.EBattleBodyType BattleBodyType
		{
			get
			{
				return __BattleBodyType;
			}
			set
			{
				__BattleBodyType = value;
			}
		}

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public Effect Id_Ref { get; private set; }

		public string EffectPrefab
		{
			get
			{
				return __effect_prefab;
			}
			set
			{
				__effect_prefab = value;
			}
		}

		public int EffectSoundId
		{
			get
			{
				return __EffectSoundId;
			}
			set
			{
				__EffectSoundId = value;
			}
		}

		public CBodyTypeEffect(ByteBuf _buf)
		{
			((CBodyTypeEffect)(this)).BattleBodyType = (cfg.character.EBattleBodyType)(((ByteBuf)(_buf)).ReadInt());
			((CBodyTypeEffect)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CBodyTypeEffect)(this)).EffectPrefab = (string)(((ByteBuf)(_buf)).ReadString());
			((CBodyTypeEffect)(this)).EffectSoundId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CBodyTypeEffect)(this)).BattleBodyType = (cfg.character.EBattleBodyType)(((ByteBuf)(_buf)).ReadInt());
			((CBodyTypeEffect)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CBodyTypeEffect)(this)).EffectPrefab = (string)(((ByteBuf)(_buf)).ReadString());
			((CBodyTypeEffect)(this)).EffectSoundId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CBodyTypeEffect DeserializeCBodyTypeEffect(ByteBuf _buf)
		{
			return new CBodyTypeEffect(_buf);
		}

		public override int GetTypeId()
		{
			return 893338995;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CBodyTypeEffect)(this)).Id_Ref = (Effect)(((TbEffect)(_tables["effect.TbEffect"] as TbEffect)).GetOrDefault((((CBodyTypeEffect)(this)).Id)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ BattleBodyType:";
			array[1] = ((CBodyTypeEffect)(this)).BattleBodyType.ToString();
			array[2] = ",Id:";
			array[3] = ((CBodyTypeEffect)(this)).Id.ToString();
			array[4] = ",EffectPrefab:";
			array[5] = ((CBodyTypeEffect)(this)).EffectPrefab;
			array[6] = ",EffectSoundId:";
			array[7] = ((CBodyTypeEffect)(this)).EffectSoundId.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
