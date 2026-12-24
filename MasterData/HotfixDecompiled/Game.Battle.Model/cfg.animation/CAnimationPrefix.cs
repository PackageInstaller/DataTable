namespace cfg.animation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAnimationPrefix : BeanBase
	{
		public Dictionary<int, AnimationMeta> AnimMeta;

		public bool bLoadMetaFinish;

		private Dictionary<int, string> animKeys;

		[fsSerializeAs("chara_id")]
		[LubanName("chara_id")]
		private int __chara_id;

		[fsSerializeAs("addr_prefix")]
		[LubanName("addr_prefix")]
		private string __addr_prefix;

		[fsSerializeAs("avatar_prefix")]
		[LubanName("avatar_prefix")]
		private string __avatar_prefix;

		public const int __ID__ = -2023255651;

		private string cfgPath => GameCfgPath.Key((string)(GameCfgPath.AnimMeta((string)(ZString.Concat((string)(((CAnimationPrefix)(this)).AddrPrefix), (string)(".json"))))));

		public int CharaId
		{
			get
			{
				return __chara_id;
			}
			set
			{
				__chara_id = value;
			}
		}

		public string AddrPrefix
		{
			get
			{
				return __addr_prefix;
			}
			set
			{
				__addr_prefix = value;
			}
		}

		public string AvatarPrefix
		{
			get
			{
				return __avatar_prefix;
			}
			set
			{
				__avatar_prefix = value;
			}
		}

		public void PrepareAnimKeys()
		{
			int num = 1;
			List<CAnimation> list = default;
			int num2 = default;
			Dictionary<int, string> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					CAnimation cAnimation = list[num2];
					dictionary[((CAnimation)(cAnimation)).AnimId] = ((CAnimationPrefix)(this)).BuildAnimKey((CAnimation)(cAnimation));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00cf;
				}
				case 2:
					num = ((num2 >= list.Count) ? 0 : 3);
					continue;
				case 4:
					list = ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).DataList;
					dictionary = new Dictionary<int, string>(list.Count);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00cf;
				case 0:
					{
						animKeys = dictionary;
						return;
					}
					IL_00cf:
					num = 2;
					continue;
				}
				if (animKeys != null)
				{
					return;
				}
				num = 4;
			}
		}

		internal string GetAnimPath(CAnimation anim)
		{
			Dictionary<int, string> dictionary = default;
						goto __obf_state_1943_default;
			__obf_state_1943_default:
				dictionary = animKeys;
				if (dictionary != null)
				{
					goto __obf_state_1943_0;
				}
				goto IL_0038;
			__obf_state_1943_0:
				{
					if (dictionary.TryGetValue(((CAnimation)(anim)).AnimId, out var value))
					{
						return value;
					}
					goto IL_0038;
				}
			__obf_state_1943_1:
				{
					return ((CAnimationPrefix)(this)).BuildAnimKey((CAnimation)(anim));
				}
			IL_0038:
				goto __obf_state_1943_1;


		}

		private string BuildAnimKey(CAnimation anim)
		{
			int num = 3;
			object obj = default;
			string text = default;
			CAnimationOverride cAnimationOverride = default;
			object obj3 = default;
			while (true)
			{
				string text2;
				object obj2;
				switch (num)
				{
				case 1:
					text2 = ((CAnimationPrefix)(this)).AvatarPrefix;
					goto IL_00ef;
				case 5:
					obj2 = obj;
					text = ((CAnimationOverride)(cAnimationOverride)).AddressableKey;
					goto IL_0109;
				case 0:
				{
					obj2 = obj3;
					int num2 = ((CAnimation)(anim)).AnimId;
					text = ((CAnimation)(((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((num2)))).AddressableKey;
					cAnimationOverride = ((TbAnimationOverride)(((Tables)(CfgManager.tables)).TbAnimationOverride)).Get((((CAnimationPrefix)(this)).CharaId), (num2));
					if (cAnimationOverride != null)
					{
						obj = obj2;
						num = 5;
						break;
					}
					goto IL_0109;
				}
				case 2:
					text2 = ((CAnimationPrefix)(this)).AddrPrefix;
					goto IL_00ef;
				default:
					num = ((!((CAnimation)(anim)).IsAvatarAnim((CAnimationPrefix)(this))) ? 2 : 1);
					break;
				case 4:
					{
						return ZString.Concat((string)(obj), (string)("_"), (string)(text));
					}
					IL_0109:
					obj = obj2;
					num = 4;
					break;
					IL_00ef:
					obj3 = text2;
					num = 0;
					break;
				}
			}
		}

		public AnimTag HasTagAtTime(int animId, FP time, EAnimTag tag)
		{
			int num = 0;
			AnimationMeta animationMeta = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return null;
				default:
					num = ((tag != ((CAnimation)(((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((animId)))).MainTag) ? 2 : 4);
					break;
				case 2:
				{
					AnimationMeta animationMeta2 = ((CAnimationPrefix)(this)).GetAnimMeta((animId));
					if (animationMeta2 == null)
					{
						animationMeta = animationMeta2;
						num = 3;
					}
					else
					{
						animationMeta = animationMeta2;
						num = 1;
					}
					break;
				}
				case 4:
					return ((EAnimTag)((int)tag)).GetMainTag();
				case 1:
					return ((AnimationMeta)(animationMeta)).HasTagAtTime((time), (EAnimTag)((int)tag));
				}
			}
		}

		public unsafe void GetAllTag(int animId, ref List<EAnimTag> result)
		{
			int num = 0;
			AnimationMeta animationMeta = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 1;
					continue;
				case 2:
					((AnimationMeta)(animationMeta)).GetAllTag(ref result);
					goto case 3;
				case 1:
					result.Add(((CAnimation)(((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((animId)))).MainTag);
					return;
				}
				AnimationMeta animationMeta2 = ((CAnimationPrefix)(this)).GetAnimMeta((animId));
				if (animationMeta2 == null)
				{
					animationMeta = animationMeta2;
					num = 3;
				}
				else
				{
					animationMeta = animationMeta2;
					num = 2;
				}
			}
		}

		public unsafe void GetActiveTagList(int animId, FP time, ref List<EAnimTag> result)
		{
			int num = 3;
			AnimationMeta animationMeta = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					((AnimationMeta)(animationMeta)).GetActiveList((time), ref result);
					goto case 0;
				case 2:
					result.Add(((CAnimation)(((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((animId)))).MainTag);
					return;
				}
				AnimationMeta animationMeta2 = ((CAnimationPrefix)(this)).GetAnimMeta((animId));
				if (animationMeta2 == null)
				{
					animationMeta = animationMeta2;
					num = 0;
				}
				else
				{
					animationMeta = animationMeta2;
					num = 1;
				}
			}
		}

		public AnimationMeta GetAnimMeta(int animId)
		{
			((CAnimationPrefix)(this)).TryLoadMeta();
			return AnimMeta.GetValueOrDefault(animId);
		}

		public bool HasMeta()
		{
			int num = 0;
			cfg.character.CCharacter cCharacter = default;
			cfg.unit.CUnit cUnit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((IEnumerable<cfg.character.ECharacterTag>)(((cfg.character.CCharacter)(cCharacter)).CharacterTags)).Contains((cfg.character.ECharacterTag)(90000000));
				case 1:
					return cUnit is cfg.character.CPuppet;
				}
				cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((((CAnimationPrefix)(this)).CharaId));
				cCharacter = cUnit as cfg.character.CCharacter;
				num = ((cCharacter == null) ? 1 : 2);
			}
		}

		public void ReloadMeta()
		{
			AnimMeta = null;
			bLoadMetaFinish = (byte)(0) != 0;
			((CAnimationPrefix)(this)).TryLoadMeta();
		}

		public unsafe void TryLoadMeta()
		{
			switch (0)
			{
			}
			if (bLoadMetaFinish)
			{
				return;
			}
			AnimTagUtils.TryInit();
			try
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						AnimMeta = new Dictionary<int, AnimationMeta>();
						return;
					}
					AnimMeta = GameCfgDataCache.Load<Dictionary<int, AnimationMeta>>((string)(PathUtil.GetAnimMetaPath((string)(((CAnimationPrefix)(this)).AddrPrefix))), ref bLoadMetaFinish);
					if (AnimMeta == null)
					{
						num = 0;
						continue;
					}
					return;
				}
			}
			catch (Exception)
			{
				switch (0)
				{
				}
				AnimMeta = new Dictionary<int, AnimationMeta>();
			}
		}

		public void SaveMeta()
		{
		}

		public CAnimationPrefix(ByteBuf _buf)
		{
			((CAnimationPrefix)(this)).CharaId = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationPrefix)(this)).AddrPrefix = (string)(((ByteBuf)(_buf)).ReadString());
			((CAnimationPrefix)(this)).AvatarPrefix = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CAnimationPrefix)(this)).CharaId = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationPrefix)(this)).AddrPrefix = (string)(((ByteBuf)(_buf)).ReadString());
			((CAnimationPrefix)(this)).AvatarPrefix = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CAnimationPrefix DeserializeCAnimationPrefix(ByteBuf _buf)
		{
			return new CAnimationPrefix(_buf);
		}

		public override int GetTypeId()
		{
			return -2023255651;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ CharaId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CAnimationPrefix)(this)).CharaId.ToString();
			array[2] = ",AddrPrefix:";
			array[3] = ((CAnimationPrefix)(this)).AddrPrefix;
			array[4] = ",AvatarPrefix:";
			array[5] = ((CAnimationPrefix)(this)).AvatarPrefix;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
