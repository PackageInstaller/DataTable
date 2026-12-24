namespace cfg.CommonEffect
{
	[Serializable]
	[Name("列表随机增加状态", 0)]
	public sealed class AddRandomStatusFromList : CultivationEffectBase
	{
		[fsSerializeAs("StatusIDList")]
		[LubanName("StatusIDList")]
		private List<int> __StatusIDList;

		[fsSerializeAs("WeightList")]
		[LubanName("WeightList")]
		private List<int> __WeightList;

		public const int __ID__ = -460274996;

		public List<int> StatusIDList
		{
			get
			{
				return __StatusIDList;
			}
			set
			{
				__StatusIDList = value;
			}
		}

		public List<cfg.Cultivation.CCultivationStatus> StatusIDList_Ref { get; private set; }

		public List<int> WeightList
		{
			get
			{
				return __WeightList;
			}
			set
			{
				__WeightList = value;
			}
		}

		public AddRandomStatusFromList(ByteBuf _buf)
		{
			int num = 5;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor(_buf);
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.AddRandomStatusFromList)(this)).StatusIDList = (List<int>)(new List<int>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0028;
				case 2:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AddRandomStatusFromList)(this)).WeightList.Add(item2);
					num2 += 1;
					goto IL_00b6;
				}
				case 1:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.AddRandomStatusFromList)(this)).WeightList = (List<int>)(new List<int>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b6;
				case 0:
					num = ((num4 >= num5) ? 1 : 3);
					break;
				case 3:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AddRandomStatusFromList)(this)).StatusIDList.Add(item);
					num4 += 1;
					goto IL_0028;
				}
				case 4:
					{
						if (num2 < num3)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_00b6:
					num = 4;
					break;
					IL_0028:
					num = 0;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AddRandomStatusFromList)(this)).WeightList.Add(item2);
					num3 += 1;
					break;
				}
				case 5:
					num = ((num4 >= num5) ? 1 : 3);
					continue;
				case 2:
					if (num3 >= num2)
					{
						return;
					}
					num = 4;
					continue;
				default:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.AddRandomStatusFromList)(this)).StatusIDList = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_013d;
				case 3:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AddRandomStatusFromList)(this)).StatusIDList.Add(item);
					num4 += 1;
					goto IL_013d;
				}
				case 1:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.CommonEffect.AddRandomStatusFromList)(this)).WeightList = (List<int>)(new List<int>(num2));
						num3 = ExprUtility.Multiply((-1691519837), (0));
						break;
					}
					IL_013d:
					num = 5;
					continue;
				}
				num = 2;
			}
		}

		public static AddRandomStatusFromList DeserializeAddRandomStatusFromList(ByteBuf _buf)
		{
			return new AddRandomStatusFromList(_buf);
		}

		public override int GetTypeId()
		{
			return -460274996;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
				cfg.Cultivation.TbCultivationStatus tbCultivationStatus = (cfg.Cultivation.TbCultivationStatus)_tables["Cultivation.TbCultivationStatus"];
				((cfg.CommonEffect.AddRandomStatusFromList)(this)).StatusIDList_Ref = (List<cfg.Cultivation.CCultivationStatus>)(new List<cfg.Cultivation.CCultivationStatus>());
				List<int>.Enumerator enumerator = ((cfg.CommonEffect.AddRandomStatusFromList)(this)).StatusIDList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						int current = enumerator.Current;
						((cfg.CommonEffect.AddRandomStatusFromList)(this)).StatusIDList_Ref.Add(((cfg.Cultivation.TbCultivationStatus)(tbCultivationStatus)).GetOrDefault((current)));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ StatusIDList:";
			array[1] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.AddRandomStatusFromList)(this)).StatusIDList));
			array[2] = ",WeightList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.AddRandomStatusFromList)(this)).WeightList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
