namespace cfg.CommonEffect
{
	[Serializable]
	[Name("修改状态持续时长(新)", 0)]
	public sealed class ModifyStatusTime : CultivationEffectBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private cfg.Cultivation.CopyStatusType __Type;

		[fsSerializeAs("ParamTag")]
		[LubanName("ParamTag")]
		private List<cfg.Cultivation.StatusTagType> __ParamTag;

		public const int __ID__ = -217560437;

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

		public ModifyStatusTime(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1654_default;
			__obf_state_1654_default:
				base..ctor(_buf);
				((cfg.CommonEffect.ModifyStatusTime)(this)).Type = (cfg.Cultivation.CopyStatusType)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonEffect.ModifyStatusTime)(this)).ParamTag = (List<cfg.Cultivation.StatusTagType>)(new List<cfg.Cultivation.StatusTagType>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0083;
			__obf_state_1654_1:
				if (num2 < num3)
				{
					goto __obf_state_1654_0;
				}
				return;
			__obf_state_1654_0:
				{
					cfg.Cultivation.StatusTagType item = (cfg.Cultivation.StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.ModifyStatusTime)(this)).ParamTag.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0083;
				}
			IL_0083:
				goto __obf_state_1654_1;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.CommonEffect.ModifyStatusTime)(this)).Type = (cfg.Cultivation.CopyStatusType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.ModifyStatusTime)(this)).ParamTag = (List<cfg.Cultivation.StatusTagType>)(new List<cfg.Cultivation.StatusTagType>(num3));
					num2 = 0;
					break;
				case 1:
					if (num2 < num3)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					cfg.Cultivation.StatusTagType item = (cfg.Cultivation.StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.ModifyStatusTime)(this)).ParamTag.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 1;
			}
		}

		public static ModifyStatusTime DeserializeModifyStatusTime(ByteBuf _buf)
		{
			return new ModifyStatusTime(_buf);
		}

		public override int GetTypeId()
		{
			return -217560437;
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
			array[1] = ((cfg.CommonEffect.ModifyStatusTime)(this)).Type.ToString();
			array[2] = ",ParamTag:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.StatusTagType>)(((cfg.CommonEffect.ModifyStatusTime)(this)).ParamTag));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
