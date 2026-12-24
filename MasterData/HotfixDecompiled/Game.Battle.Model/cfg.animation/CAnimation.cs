namespace cfg.animation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAnimation : BeanBase
	{
		[fsSerializeAs("anim_id")]
		[LubanName("anim_id")]
		private int __anim_id;

		[fsSerializeAs("anim_name")]
		[LubanName("anim_name")]
		private string __anim_name;

		[fsSerializeAs("addressable_key")]
		[LubanName("addressable_key")]
		private string __addressable_key;

		[fsSerializeAs("MainTag")]
		[LubanName("MainTag")]
		private EAnimTag __MainTag;

		[fsSerializeAs("related_character")]
		[LubanName("related_character")]
		private string __related_character;

		[fsSerializeAs("is_common")]
		[LubanName("is_common")]
		private bool __is_common;

		[fsSerializeAs("ignore_common_character")]
		[LubanName("ignore_common_character")]
		private List<string> __ignore_common_character;

		public const int __ID__ = 317538091;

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

		public string AnimName
		{
			get
			{
				return __anim_name;
			}
			set
			{
				__anim_name = value;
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

		public EAnimTag MainTag
		{
			get
			{
				return __MainTag;
			}
			set
			{
				__MainTag = value;
			}
		}

		public string RelatedCharacter
		{
			get
			{
				return __related_character;
			}
			set
			{
				__related_character = value;
			}
		}

		public bool IsCommon
		{
			get
			{
				return __is_common;
			}
			set
			{
				__is_common = value;
			}
		}

		public List<string> IgnoreCommonCharacter
		{
			get
			{
				return __ignore_common_character;
			}
			set
			{
				__ignore_common_character = value;
			}
		}

		public bool IsAvatarAnim(CAnimationPrefix chr)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				default:
					num = (((CAnimation)(this)).IsCommon ? 1 : 2);
					break;
				case 0:
					return (((CAnimation)(this)).IgnoreCommonCharacter.Contains(((CAnimationPrefix)(chr)).AddrPrefix) ? 1 : 0) == 0;
				case 1:
					num = ((((CAnimation)(this)).IgnoreCommonCharacter == null) ? 4 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public string GetAnimFinalKey(CAnimationPrefix chr)
		{
			return ((CAnimationPrefix)(chr)).GetAnimPath((CAnimation)(this));
		}

		public CAnimation(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1941_default;
			__obf_state_1941_default:
				base..ctor();
				((CAnimation)(this)).AnimId = (((ByteBuf)(_buf)).ReadInt());
				((CAnimation)(this)).AnimName = (string)(((ByteBuf)(_buf)).ReadString());
				((CAnimation)(this)).AddressableKey = (string)(((ByteBuf)(_buf)).ReadString());
				((CAnimation)(this)).MainTag = (EAnimTag)(((ByteBuf)(_buf)).ReadInt());
				((CAnimation)(this)).RelatedCharacter = (string)(((ByteBuf)(_buf)).ReadString());
				((CAnimation)(this)).IsCommon = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CAnimation)(this)).IgnoreCommonCharacter = (List<string>)(new List<string>(num3));
				num2 = 0;
				goto IL_002a;
			__obf_state_1941_2:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CAnimation)(this)).IgnoreCommonCharacter.Add(item);
					num2 += 1;
					goto IL_002a;
				}
			__obf_state_1941_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1941_2;
					}
					return;
				}
			IL_002a:
				goto __obf_state_1941_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1942_default;
			__obf_state_1942_2:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CAnimation)(this)).IgnoreCommonCharacter.Add(item);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0069;
				}
			__obf_state_1942_0:
				if (num3 < num2)
				{
					goto __obf_state_1942_2;
				}
				return;
			__obf_state_1942_default:
				{
					((CAnimation)(this)).AnimId = (((ByteBuf)(_buf)).ReadInt());
					((CAnimation)(this)).AnimName = (string)(((ByteBuf)(_buf)).ReadString());
					((CAnimation)(this)).AddressableKey = (string)(((ByteBuf)(_buf)).ReadString());
					((CAnimation)(this)).MainTag = (EAnimTag)(((ByteBuf)(_buf)).ReadInt());
					((CAnimation)(this)).RelatedCharacter = (string)(((ByteBuf)(_buf)).ReadString());
					((CAnimation)(this)).IsCommon = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAnimation)(this)).IgnoreCommonCharacter = (List<string>)(new List<string>(num2));
					num3 = 0;
					goto IL_0069;
				}
			IL_0069:
				goto __obf_state_1942_0;


		}

		public static CAnimation DeserializeCAnimation(ByteBuf _buf)
		{
			return new CAnimation(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1802964229), (-1727573393));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((2145438344), (2145438343))];
			array[0] = "{ AnimId:";
			array[1] = ((CAnimation)(this)).AnimId.ToString();
			array[2] = ",AnimName:";
			array[3] = ((CAnimation)(this)).AnimName;
			array[4] = ",AddressableKey:";
			array[5] = ((CAnimation)(this)).AddressableKey;
			array[6] = ",MainTag:";
			array[7] = ((CAnimation)(this)).MainTag.ToString();
			array[8] = ",RelatedCharacter:";
			array[9] = ((CAnimation)(this)).RelatedCharacter;
			array[10] = ",IsCommon:";
			array[11] = ((CAnimation)(this)).IsCommon.ToString();
			array[12] = ",IgnoreCommonCharacter:";
			array[13] = StringUtil.CollectionToString((IEnumerable<string>)(((CAnimation)(this)).IgnoreCommonCharacter));
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CAnimation)(this)).AnimName.ToString();
		}
	}
}
