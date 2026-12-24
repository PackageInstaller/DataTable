namespace cfg.passiveSkill
{
	[Serializable]
	[Name("心得卡逻辑值收益曲线", 0)]
	public sealed class CInsightCardLogicCurve : BeanBase
	{
		[fsSerializeAs("passiveId")]
		[LubanName("passiveId")]
		private int __passiveId;

		[fsSerializeAs("argsName")]
		[LubanName("argsName")]
		private string __argsName;

		[fsSerializeAs("step")]
		[LubanName("step")]
		private int __step;

		[fsSerializeAs("values")]
		[LubanName("values")]
		private List<cfg.common.BParam> __values;

		public const int __ID__ = 1976523674;

		public int PassiveId
		{
			get
			{
				return __passiveId;
			}
			set
			{
				__passiveId = value;
			}
		}

		public string ArgsName
		{
			get
			{
				return __argsName;
			}
			set
			{
				__argsName = value;
			}
		}

		public int Step
		{
			get
			{
				return __step;
			}
			set
			{
				__step = value;
			}
		}

		public List<cfg.common.BParam> Values
		{
			get
			{
				return __values;
			}
			set
			{
				__values = value;
			}
		}

		public CInsightCardLogicCurve(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((cfg.passiveSkill.CInsightCardLogicCurve)(this)).PassiveId = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CInsightCardLogicCurve)(this)).ArgsName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CInsightCardLogicCurve)(this)).Step = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CInsightCardLogicCurve)(this)).Values = (List<cfg.common.BParam>)(new List<cfg.common.BParam>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
				{
					cfg.common.BParam item = cfg.common.BParam.DeserializeBParam((ByteBuf)(_buf));
					((cfg.passiveSkill.CInsightCardLogicCurve)(this)).Values.Add(item);
					num2 += 1;
					break;
				}
				case 1:
					if (num2 >= num3)
					{
						return;
					}
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1970_default;
			__obf_state_1970_default:
				((cfg.passiveSkill.CInsightCardLogicCurve)(this)).PassiveId = (((ByteBuf)(_buf)).ReadInt());
				((cfg.passiveSkill.CInsightCardLogicCurve)(this)).ArgsName = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.passiveSkill.CInsightCardLogicCurve)(this)).Step = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.passiveSkill.CInsightCardLogicCurve)(this)).Values = (List<cfg.common.BParam>)(new List<cfg.common.BParam>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0022;
			__obf_state_1970_2:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1970_1;
			__obf_state_1970_1:
				{
					cfg.common.BParam item = cfg.common.BParam.DeserializeBParam((ByteBuf)(_buf));
					((cfg.passiveSkill.CInsightCardLogicCurve)(this)).Values.Add(item);
					num2 += 1;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1970_2;


		}

		public static CInsightCardLogicCurve DeserializeCInsightCardLogicCurve(ByteBuf _buf)
		{
			return new CInsightCardLogicCurve(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-1380735923), (-662896681));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.common.BParam>.Enumerator enumerator = ((cfg.passiveSkill.CInsightCardLogicCurve)(this)).Values.GetEnumerator();
				try
				{
					cfg.common.BParam bParam = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								cfg.common.BParam current = enumerator.Current;
								if (current == null)
								{
									bParam = current;
									num = 2;
								}
								else
								{
									bParam = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((cfg.common.BParam)(bParam)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 2:
								break;
							}
							break;
						}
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<cfg.common.BParam>.Enumerator enumerator = ((cfg.passiveSkill.CInsightCardLogicCurve)(this)).Values.GetEnumerator();
				try
				{
					cfg.common.BParam bParam = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								((cfg.common.BParam)(bParam)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							default:
							{
								cfg.common.BParam current = enumerator.Current;
								if (current == null)
								{
									bParam = current;
									num = 1;
								}
								else
								{
									bParam = current;
									num = 3;
								}
								continue;
							}
							case 1:
								break;
							}
							break;
						}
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

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ PassiveId:";
			array[1] = ((cfg.passiveSkill.CInsightCardLogicCurve)(this)).PassiveId.ToString();
			array[2] = ",ArgsName:";
			array[3] = ((cfg.passiveSkill.CInsightCardLogicCurve)(this)).ArgsName;
			array[4] = ",Step:";
			array[5] = ((cfg.passiveSkill.CInsightCardLogicCurve)(this)).Step.ToString();
			array[6] = ",Values:";
			array[7] = StringUtil.CollectionToString((IEnumerable<cfg.common.BParam>)(((cfg.passiveSkill.CInsightCardLogicCurve)(this)).Values));
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.passiveSkill.CInsightCardLogicCurve)(this)).ArgsName.ToString();
		}
	}
}
