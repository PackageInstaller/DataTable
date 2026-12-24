namespace cfg.animation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAnimationOverride : BeanBase
	{
		[fsSerializeAs("character_id")]
		[LubanName("character_id")]
		private int __character_id;

		[fsSerializeAs("anim_id")]
		[LubanName("anim_id")]
		private int __anim_id;

		[fsSerializeAs("addressable_key")]
		[LubanName("addressable_key")]
		private string __addressable_key;

		public const int __ID__ = -1204919273;

		public int CharacterId
		{
			get
			{
				return __character_id;
			}
			set
			{
				__character_id = value;
			}
		}

		public int AnimId
		{
			get
			{
				return __anim_id;
			}
			set
			{
				__anim_id = value;
			}
		}

		public string AddressableKey
		{
			get
			{
				return __addressable_key;
			}
			set
			{
				__addressable_key = value;
			}
		}

		public CAnimationOverride(ByteBuf _buf)
		{
			((CAnimationOverride)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationOverride)(this)).AnimId = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationOverride)(this)).AddressableKey = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CAnimationOverride)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationOverride)(this)).AnimId = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationOverride)(this)).AddressableKey = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CAnimationOverride DeserializeCAnimationOverride(ByteBuf _buf)
		{
			return new CAnimationOverride(_buf);
		}

		public override int GetTypeId()
		{
			return -1204919273;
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
			array[0] = "{ CharacterId:";
			array[1] = ((CAnimationOverride)(this)).CharacterId.ToString();
			array[2] = ",AnimId:";
			array[3] = ((CAnimationOverride)(this)).AnimId.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",AddressableKey:";
			array[5] = ((CAnimationOverride)(this)).AddressableKey;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
