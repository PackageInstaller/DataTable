namespace cfg.CommonEffect
{
	[Serializable]
	[Name("光环自身获得状态时复制给别人", 0)]
	public sealed class AuraCopyStatusWhenGetNewToOther : CultivationEffectBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private cfg.Cultivation.CopyStatusType __Type;

		[fsSerializeAs("ParamTag")]
		[LubanName("ParamTag")]
		private List<cfg.Cultivation.StatusTagType> __ParamTag;

		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		public const int __ID__ = 1114615669;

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

		public int Num
		{
			get
			{
				return __Num;
			}
			set
			{
				__Num = value;
			}
		}

		public AuraCopyStatusWhenGetNewToOther(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor(_buf);
					((cfg.CommonEffect.AuraCopyStatusWhenGetNewToOther)(this)).Type = (cfg.Cultivation.CopyStatusType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.AuraCopyStatusWhenGetNewToOther)(this)).ParamTag = (List<cfg.Cultivation.StatusTagType>)(new List<cfg.Cultivation.StatusTagType>(num3));
					num2 = 0;
					goto IL_002e;
				case 2:
				{
					cfg.Cultivation.StatusTagType item = (cfg.Cultivation.StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AuraCopyStatusWhenGetNewToOther)(this)).ParamTag.Add(item);
					num2 += 1;
					goto IL_002e;
				}
				case 1:
					num = ((num2 < num3) ? 2 : 0);
					break;
				case 0:
					{
						((cfg.CommonEffect.AuraCopyStatusWhenGetNewToOther)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_002e:
					num = 1;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.CommonEffect.AuraCopyStatusWhenGetNewToOther)(this)).Type = (cfg.Cultivation.CopyStatusType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.AuraCopyStatusWhenGetNewToOther)(this)).ParamTag = (List<cfg.Cultivation.StatusTagType>)(new List<cfg.Cultivation.StatusTagType>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_001e;
				case 1:
				{
					cfg.Cultivation.StatusTagType item = (cfg.Cultivation.StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AuraCopyStatusWhenGetNewToOther)(this)).ParamTag.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001e;
				}
				case 0:
					num = ((num2 < num3) ? 1 : 2);
					break;
				case 2:
					{
						((cfg.CommonEffect.AuraCopyStatusWhenGetNewToOther)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_001e:
					num = 0;
					break;
				}
			}
		}

		public static AuraCopyStatusWhenGetNewToOther DeserializeAuraCopyStatusWhenGetNewToOther(ByteBuf _buf)
		{
			return new AuraCopyStatusWhenGetNewToOther(_buf);
		}

		public override int GetTypeId()
		{
			return 1114615669;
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
			string[] array = new string[7];
			array[0] = "{ Type:";
			array[1] = ((cfg.CommonEffect.AuraCopyStatusWhenGetNewToOther)(this)).Type.ToString();
			array[2] = ",ParamTag:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.StatusTagType>)(((cfg.CommonEffect.AuraCopyStatusWhenGetNewToOther)(this)).ParamTag));
			array[4] = ",Num:";
			array[5] = ((cfg.CommonEffect.AuraCopyStatusWhenGetNewToOther)(this)).Num.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
