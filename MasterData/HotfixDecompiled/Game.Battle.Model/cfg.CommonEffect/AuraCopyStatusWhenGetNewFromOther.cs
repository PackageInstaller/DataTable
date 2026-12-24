namespace cfg.CommonEffect
{
	[Serializable]
	[Name("光环别人获得状态时复制给自己", 0)]
	public sealed class AuraCopyStatusWhenGetNewFromOther : CultivationEffectBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private cfg.Cultivation.CopyStatusType __Type;

		[fsSerializeAs("ParamTag")]
		[LubanName("ParamTag")]
		private List<cfg.Cultivation.StatusTagType> __ParamTag;

		public const int __ID__ = 279118758;

		public cfg.Cultivation.CopyStatusType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public List<cfg.Cultivation.StatusTagType> ParamTag
		{
			get
			{
				return __ParamTag;
			}
			set
			{
				__ParamTag = value;
			}
		}

		public AuraCopyStatusWhenGetNewFromOther(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					cfg.Cultivation.StatusTagType item = (cfg.Cultivation.StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AuraCopyStatusWhenGetNewFromOther)(this)).ParamTag.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				default:
					base..ctor(_buf);
					((cfg.CommonEffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type = (cfg.Cultivation.CopyStatusType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.AuraCopyStatusWhenGetNewFromOther)(this)).ParamTag = (List<cfg.Cultivation.StatusTagType>)(new List<cfg.Cultivation.StatusTagType>(num3));
					num2 = 0;
					break;
				case 0:
					if (num2 < num3)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1651_default;
			__obf_state_1651_default:
				((cfg.CommonEffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type = (cfg.Cultivation.CopyStatusType)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonEffect.AuraCopyStatusWhenGetNewFromOther)(this)).ParamTag = (List<cfg.Cultivation.StatusTagType>)(new List<cfg.Cultivation.StatusTagType>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1651_0:
				if (num2 < num3)
				{
					goto __obf_state_1651_1;
				}
				return;
			__obf_state_1651_1:
				{
					cfg.Cultivation.StatusTagType item = (cfg.Cultivation.StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AuraCopyStatusWhenGetNewFromOther)(this)).ParamTag.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1651_0;


		}

		public static AuraCopyStatusWhenGetNewFromOther DeserializeAuraCopyStatusWhenGetNewFromOther(ByteBuf _buf)
		{
			return new AuraCopyStatusWhenGetNewFromOther(_buf);
		}

		public override int GetTypeId()
		{
			return 279118758;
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
			array[0] = "{ Type:";
			array[1] = ((cfg.CommonEffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type.ToString();
			array[2] = ",ParamTag:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.StatusTagType>)(((cfg.CommonEffect.AuraCopyStatusWhenGetNewFromOther)(this)).ParamTag));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
