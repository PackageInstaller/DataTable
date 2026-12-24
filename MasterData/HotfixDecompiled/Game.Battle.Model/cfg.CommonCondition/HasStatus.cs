namespace cfg.CommonCondition
{
	[Serializable]
	[Name("新增指定状态", 0)]
	public sealed class HasStatus : CultivationStatusConditionBase
	{
		[fsSerializeAs("StatusIdList")]
		[LubanName("StatusIdList")]
		private List<int> __StatusIdList;

		public const int __ID__ = 838276590;

		public List<int> StatusIdList
		{
			get
			{
				return __StatusIdList;
			}
			set
			{
				__StatusIdList = value;
			}
		}

		public List<cfg.Cultivation.CCultivationStatus> StatusIdList_Ref { get; private set; }

		public HasStatus(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.HasStatus)(this)).StatusIdList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor(_buf);
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.HasStatus)(this)).StatusIdList = (List<int>)(new List<int>(num3));
					num2 = 0;
					break;
				case 1:
					if (num2 < num3)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.HasStatus)(this)).StatusIdList.Add(item);
					num2 += 1;
					break;
				}
				default:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.HasStatus)(this)).StatusIdList = (List<int>)(new List<int>(num3));
					num2 = 0;
					break;
				case 2:
					if (num2 < num3)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		public static HasStatus DeserializeHasStatus(ByteBuf _buf)
		{
			return new HasStatus(_buf);
		}

		public override int GetTypeId()
		{
			return 838276590;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
				cfg.Cultivation.TbCultivationStatus tbCultivationStatus = (cfg.Cultivation.TbCultivationStatus)_tables["Cultivation.TbCultivationStatus"];
				((cfg.CommonCondition.HasStatus)(this)).StatusIdList_Ref = (List<cfg.Cultivation.CCultivationStatus>)(new List<cfg.Cultivation.CCultivationStatus>());
				List<int>.Enumerator enumerator = ((cfg.CommonCondition.HasStatus)(this)).StatusIdList.GetEnumerator();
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
						((cfg.CommonCondition.HasStatus)(this)).StatusIdList_Ref.Add(((cfg.Cultivation.TbCultivationStatus)(tbCultivationStatus)).GetOrDefault((current)));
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
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ StatusIdList:" + StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonCondition.HasStatus)(this)).StatusIdList)) + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
