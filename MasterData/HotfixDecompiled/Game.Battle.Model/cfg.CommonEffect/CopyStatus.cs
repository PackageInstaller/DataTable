namespace cfg.CommonEffect
{
	[Serializable]
	[Name("复制状态", 0)]
	public sealed class CopyStatus : CultivationEffectBase
	{
		[fsSerializeAs("copyType")]
		[LubanName("copyType")]
		private cfg.Cultivation.CopyStatusType __copyType;

		[fsSerializeAs("copyParamTag")]
		[LubanName("copyParamTag")]
		private List<cfg.Cultivation.StatusTagType> __copyParamTag;

		[fsSerializeAs("copyParamIndex")]
		[LubanName("copyParamIndex")]
		private List<int> __copyParamIndex;

		public const int __ID__ = -1575801447;

		public cfg.Cultivation.CopyStatusType CopyType
		{
			get
			{
				return __copyType;
			}
			set
			{
				__copyType = value;
			}
		}

		public List<cfg.Cultivation.StatusTagType> CopyParamTag
		{
			get
			{
				return __copyParamTag;
			}
			set
			{
				__copyParamTag = value;
			}
		}

		public List<int> CopyParamIndex
		{
			get
			{
				return __copyParamIndex;
			}
			set
			{
				__copyParamIndex = value;
			}
		}

		public CopyStatus(ByteBuf _buf)
		{
			int num = 1;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num4 >= num5) ? 0 : 2);
					break;
				case 3:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.CopyStatus)(this)).CopyParamIndex.Add(item2);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d1;
				}
				case 2:
				{
					cfg.Cultivation.StatusTagType item = (cfg.Cultivation.StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.CopyStatus)(this)).CopyParamTag.Add(item);
					num4 += 1;
					goto IL_00b9;
				}
				default:
					base..ctor(_buf);
					((cfg.CommonEffect.CopyStatus)(this)).CopyType = (cfg.Cultivation.CopyStatusType)(((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.CopyStatus)(this)).CopyParamTag = (List<cfg.Cultivation.StatusTagType>)(new List<cfg.Cultivation.StatusTagType>(num5));
					num4 = 0;
					goto IL_00b9;
				case 0:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.CopyStatus)(this)).CopyParamIndex = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_00d1;
				case 5:
					{
						if (num2 < num3)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_00b9:
					num = 4;
					break;
					IL_00d1:
					num = 5;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.CommonEffect.CopyStatus)(this)).CopyType = (cfg.Cultivation.CopyStatusType)(((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.CopyStatus)(this)).CopyParamTag = (List<cfg.Cultivation.StatusTagType>)(new List<cfg.Cultivation.StatusTagType>(num5));
					num4 = 0;
					goto IL_0031;
				case 3:
					num = ((num4 >= num5) ? 2 : 0);
					break;
				case 4:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.CopyStatus)(this)).CopyParamIndex.Add(item2);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0028;
				}
				case 2:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.CopyStatus)(this)).CopyParamIndex = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_0028;
				case 0:
				{
					cfg.Cultivation.StatusTagType item = (cfg.Cultivation.StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.CopyStatus)(this)).CopyParamTag.Add(item);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0031;
				}
				case 5:
					{
						if (num2 < num3)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_0031:
					num = 3;
					break;
					IL_0028:
					num = 5;
					break;
				}
			}
		}

		public static CopyStatus DeserializeCopyStatus(ByteBuf _buf)
		{
			return new CopyStatus(_buf);
		}

		public override int GetTypeId()
		{
			return -1575801447;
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
			array[0] = "{ CopyType:";
			array[1] = ((cfg.CommonEffect.CopyStatus)(this)).CopyType.ToString();
			array[2] = ",CopyParamTag:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.StatusTagType>)(((cfg.CommonEffect.CopyStatus)(this)).CopyParamTag));
			array[4] = ",CopyParamIndex:";
			array[5] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.CopyStatus)(this)).CopyParamIndex));
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
