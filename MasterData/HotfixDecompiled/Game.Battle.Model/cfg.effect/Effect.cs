namespace cfg.effect
{
	[Serializable]
	[Name("", 0)]
	public sealed class Effect : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("effect_prefab")]
		[LubanName("effect_prefab")]
		private string __effect_prefab;

		[fsSerializeAs("EffectSoundId")]
		[LubanName("EffectSoundId")]
		private int __EffectSoundId;

		public const int __ID__ = 1140579502;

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

		public Effect(ByteBuf _buf)
		{
			((Effect)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((Effect)(this)).EffectPrefab = (string)(((ByteBuf)(_buf)).ReadString());
			((Effect)(this)).EffectSoundId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((Effect)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((Effect)(this)).EffectPrefab = (string)(((ByteBuf)(_buf)).ReadString());
			((Effect)(this)).EffectSoundId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static Effect DeserializeEffect(ByteBuf _buf)
		{
			return new Effect(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1334721921), (-194142419));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ Id:";
			array[1] = ((Effect)(this)).Id.ToString();
			array[2] = ",EffectPrefab:";
			array[3] = ((Effect)(this)).EffectPrefab;
			array[4] = ",EffectSoundId:";
			array[5] = ((Effect)(this)).EffectSoundId.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
