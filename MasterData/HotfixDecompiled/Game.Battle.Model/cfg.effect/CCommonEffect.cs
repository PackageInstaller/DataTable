namespace cfg.effect
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCommonEffect : BeanBase
	{
		[fsSerializeAs("vTypeId")]
		[LubanName("vTypeId")]
		private int __vTypeId;

		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("effect_prefab")]
		[LubanName("effect_prefab")]
		private string __effect_prefab;

		[fsSerializeAs("EffectSoundId")]
		[LubanName("EffectSoundId")]
		private int __EffectSoundId;

		public const int __ID__ = 1728503202;

		public int VTypeId
		{
			get
			{
				return __vTypeId;
			}
			set
			{
				__vTypeId = value;
			}
		}

		public cfg.unit.CUnit VTypeId_Ref { get; private set; }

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

		public CCommonEffect(ByteBuf _buf)
		{
			((CCommonEffect)(this)).VTypeId = (((ByteBuf)(_buf)).ReadInt());
			((CCommonEffect)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CCommonEffect)(this)).EffectPrefab = (string)(((ByteBuf)(_buf)).ReadString());
			((CCommonEffect)(this)).EffectSoundId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCommonEffect)(this)).VTypeId = (((ByteBuf)(_buf)).ReadInt());
			((CCommonEffect)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CCommonEffect)(this)).EffectPrefab = (string)(((ByteBuf)(_buf)).ReadString());
			((CCommonEffect)(this)).EffectSoundId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCommonEffect DeserializeCCommonEffect(ByteBuf _buf)
		{
			return new CCommonEffect(_buf);
		}

		public override int GetTypeId()
		{
			return 1728503202;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CCommonEffect)(this)).VTypeId_Ref = (cfg.unit.CUnit)(((TbCharacter)(_tables["character.TbCharacter"] as TbCharacter)).GetOrDefault((((CCommonEffect)(this)).VTypeId)));
			((CCommonEffect)(this)).Id_Ref = (Effect)(((TbEffect)(_tables["effect.TbEffect"] as TbEffect)).GetOrDefault((((CCommonEffect)(this)).Id)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ VTypeId:";
			array[1] = ((CCommonEffect)(this)).VTypeId.ToString();
			array[2] = ",Id:";
			array[3] = ((CCommonEffect)(this)).Id.ToString();
			array[4] = ",EffectPrefab:";
			array[5] = ((CCommonEffect)(this)).EffectPrefab;
			array[6] = ",EffectSoundId:";
			array[7] = ((CCommonEffect)(this)).EffectSoundId.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
