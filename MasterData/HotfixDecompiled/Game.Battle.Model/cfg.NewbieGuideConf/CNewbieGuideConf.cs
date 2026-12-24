namespace cfg.NewbieGuideConf
{
	[Serializable]
	[Name("", 0)]
	public sealed class CNewbieGuideConf : BeanBase
	{
		[fsSerializeAs("GuideId")]
		[LubanName("GuideId")]
		private int __GuideId;

		[fsSerializeAs("BitSet")]
		[LubanName("BitSet")]
		private int __BitSet;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		[fsSerializeAs("MutexGroup")]
		[LubanName("MutexGroup")]
		private int __MutexGroup;

		[fsSerializeAs("TriggerList")]
		[LubanName("TriggerList")]
		private List<GuideTriggerBase> __TriggerList;

		public const int __ID__ = 1261028811;

		public int GuideId
		{
			get
			{
				return __GuideId;
			}
			set
			{
				__GuideId = value;
			}
		}

		public int BitSet
		{
			get
			{
				return __BitSet;
			}
			set
			{
				__BitSet = value;
			}
		}

		public string Desc
		{
			get
			{
				return __Desc;
			}
			set
			{
				__Desc = value;
			}
		}

		public int Priority
		{
			get
			{
				return __Priority;
			}
			set
			{
				__Priority = value;
			}
		}

		public int MutexGroup
		{
			get
			{
				return __MutexGroup;
			}
			set
			{
				__MutexGroup = value;
			}
		}

		public List<GuideTriggerBase> TriggerList
		{
			get
			{
				return __TriggerList;
			}
			set
			{
				__TriggerList = value;
			}
		}

		public CNewbieGuideConf(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1600_default;
			__obf_state_1600_default:
				base..ctor();
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).GuideId = (((ByteBuf)(_buf)).ReadInt());
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).BitSet = (((ByteBuf)(_buf)).ReadInt());
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).MutexGroup = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).TriggerList = (List<cfg.NewbieGuideConf.GuideTriggerBase>)(new List<GuideTriggerBase>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001a;
			__obf_state_1600_2:
				if (num2 < num3)
				{
					goto __obf_state_1600_0;
				}
				return;
			__obf_state_1600_0:
				{
					GuideTriggerBase item = cfg.NewbieGuideConf.GuideTriggerBase.DeserializeGuideTriggerBase((ByteBuf)(_buf));
					((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).TriggerList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1600_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1601_default;
			__obf_state_1601_default:
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).GuideId = (((ByteBuf)(_buf)).ReadInt());
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).BitSet = (((ByteBuf)(_buf)).ReadInt());
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).MutexGroup = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).TriggerList = (List<cfg.NewbieGuideConf.GuideTriggerBase>)(new List<GuideTriggerBase>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1601_2:
				if (num2 < num3)
				{
					goto __obf_state_1601_0;
				}
				return;
			__obf_state_1601_0:
				{
					GuideTriggerBase item = cfg.NewbieGuideConf.GuideTriggerBase.DeserializeGuideTriggerBase((ByteBuf)(_buf));
					((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).TriggerList.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1601_2;


		}

		public static CNewbieGuideConf DeserializeCNewbieGuideConf(ByteBuf _buf)
		{
			return new CNewbieGuideConf(_buf);
		}

		public override int GetTypeId()
		{
			return 1261028811;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<GuideTriggerBase>.Enumerator enumerator = ((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).TriggerList.GetEnumerator();
				try
				{
					GuideTriggerBase guideTriggerBase = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								GuideTriggerBase current = enumerator.Current;
								if (current == null)
								{
									guideTriggerBase = current;
									num = 0;
								}
								else
								{
									guideTriggerBase = current;
									num = 2;
								}
								continue;
							}
							case 2:
								((cfg.NewbieGuideConf.GuideTriggerBase)(guideTriggerBase)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 0:
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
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
				List<GuideTriggerBase>.Enumerator enumerator = ((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).TriggerList.GetEnumerator();
				try
				{
					GuideTriggerBase guideTriggerBase = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 1:
								((cfg.NewbieGuideConf.GuideTriggerBase)(guideTriggerBase)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 0:
								break;
							default:
							{
								GuideTriggerBase current = enumerator.Current;
								if (current == null)
								{
									guideTriggerBase = current;
									num = 0;
								}
								else
								{
									guideTriggerBase = current;
									num = 1;
								}
								continue;
							}
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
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
			string[] array = new string[13];
			array[0] = "{ GuideId:";
			array[1] = ((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).GuideId.ToString();
			array[2] = ",BitSet:";
			array[3] = ((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).BitSet.ToString();
			array[4] = ",Desc:";
			array[5] = ((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).Desc;
			array[6] = ",Priority:";
			array[7] = ((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).Priority.ToString();
			array[8] = ",MutexGroup:";
			array[9] = ((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).MutexGroup.ToString();
			array[10] = ",TriggerList:";
			array[11] = StringUtil.CollectionToString((IEnumerable<cfg.NewbieGuideConf.GuideTriggerBase>)(((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).TriggerList));
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.NewbieGuideConf.CNewbieGuideConf)(this)).Desc.ToString();
		}
	}
}
