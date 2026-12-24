namespace cfg.CommonCondition
{
	[Serializable]
	[Name("限定剧本", 0)]
	public sealed class TargetScript : CultivationStatusConditionBase
	{
		[fsSerializeAs("ScriptIDList")]
		[LubanName("ScriptIDList")]
		private List<int> __ScriptIDList;

		public const int __ID__ = 463227834;

		public List<int> ScriptIDList
		{
			get
			{
				return __ScriptIDList;
			}
			set
			{
				__ScriptIDList = value;
			}
		}

		public List<cfg.Cultivation.CCultivationScript> ScriptIDList_Ref { get; private set; }

		public TargetScript(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1668_default;
			__obf_state_1668_1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.TargetScript)(this)).ScriptIDList.Add(item);
					num3 += 1;
					goto IL_0047;
				}
			__obf_state_1668_0:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1668_1;
			__obf_state_1668_default:
				{
					base..ctor(_buf);
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.TargetScript)(this)).ScriptIDList = (List<int>)(new List<int>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0047;
				}
			IL_0047:
				goto __obf_state_1668_0;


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
					if (num2 >= num3)
					{
						return;
					}
					num = 2;
					continue;
				default:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.TargetScript)(this)).ScriptIDList = (List<int>)(new List<int>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.TargetScript)(this)).ScriptIDList.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 1;
			}
		}

		public static TargetScript DeserializeTargetScript(ByteBuf _buf)
		{
			return new TargetScript(_buf);
		}

		public override int GetTypeId()
		{
			return 463227834;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
				cfg.Cultivation.TbCultivationScript tbCultivationScript = (cfg.Cultivation.TbCultivationScript)_tables["Cultivation.TbCultivationScript"];
				((cfg.CommonCondition.TargetScript)(this)).ScriptIDList_Ref = (List<cfg.Cultivation.CCultivationScript>)(new List<cfg.Cultivation.CCultivationScript>());
				List<int>.Enumerator enumerator = ((cfg.CommonCondition.TargetScript)(this)).ScriptIDList.GetEnumerator();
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
						((cfg.CommonCondition.TargetScript)(this)).ScriptIDList_Ref.Add(((cfg.Cultivation.TbCultivationScript)(tbCultivationScript)).GetOrDefault((current)));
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
			return "{ ScriptIDList:" + StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonCondition.TargetScript)(this)).ScriptIDList)) + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
