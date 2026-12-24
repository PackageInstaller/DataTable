namespace cfg.battle_point_event
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCommonBattlePointEvent : BeanBase
	{
		[fsSerializeAs("evt_id")]
		[LubanName("evt_id")]
		private int __evt_id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("condition_list")]
		[LubanName("condition_list")]
		private List<cfg.script.CConditionTask> __condition_list;

		[fsSerializeAs("action_list")]
		[LubanName("action_list")]
		private List<cfg.script.CActionTask> __action_list;

		public const int __ID__ = 1734567974;

		public int EvtId
		{
			get
			{
				return __evt_id;
			}
			set
			{
				__evt_id = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public List<cfg.script.CConditionTask> ConditionList
		{
			get
			{
				return __condition_list;
			}
			set
			{
				__condition_list = value;
			}
		}

		public List<cfg.script.CActionTask> ActionList
		{
			get
			{
				return __action_list;
			}
			set
			{
				__action_list = value;
			}
		}

		public CCommonBattlePointEvent(ByteBuf _buf)
		{
			int num = 5;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num4 >= num5)
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					cfg.script.CActionTask item2 = cfg.script.CActionTask.DeserializeCActionTask((ByteBuf)(_buf));
					((CCommonBattlePointEvent)(this)).ActionList.Add(item2);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00cf;
				}
				case 4:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCommonBattlePointEvent)(this)).ActionList = (List<cfg.script.CActionTask>)(new List<cfg.script.CActionTask>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00cf;
				case 0:
					num = ((num2 < num3) ? 1 : 4);
					break;
				default:
					base..ctor();
					((CCommonBattlePointEvent)(this)).EvtId = (((ByteBuf)(_buf)).ReadInt());
					((CCommonBattlePointEvent)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCommonBattlePointEvent)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
					num2 = 0;
					goto IL_0047;
				case 1:
					{
						cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
						((CCommonBattlePointEvent)(this)).ConditionList.Add(item);
						num2 += 1;
						goto IL_0047;
					}
					IL_0047:
					num = 0;
					break;
					IL_00cf:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CCommonBattlePointEvent)(this)).EvtId = (((ByteBuf)(_buf)).ReadInt());
					((CCommonBattlePointEvent)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCommonBattlePointEvent)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
					num2 = 0;
					goto IL_0169;
				case 5:
				{
					cfg.script.CActionTask item2 = cfg.script.CActionTask.DeserializeCActionTask((ByteBuf)(_buf));
					((CCommonBattlePointEvent)(this)).ActionList.Add(item2);
					num4 += 1;
					goto IL_009b;
				}
				case 1:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CCommonBattlePointEvent)(this)).ConditionList.Add(item);
					num2 += 1;
					goto IL_0169;
				}
				case 4:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCommonBattlePointEvent)(this)).ActionList = (List<cfg.script.CActionTask>)(new List<cfg.script.CActionTask>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009b;
				case 3:
					if (num4 >= num5)
					{
						return;
					}
					num = 5;
					break;
				case 0:
					{
						num = ((num2 >= num3) ? 4 : 1);
						break;
					}
					IL_009b:
					num = 3;
					break;
					IL_0169:
					num = 0;
					break;
				}
			}
		}

		public static CCommonBattlePointEvent DeserializeCCommonBattlePointEvent(ByteBuf _buf)
		{
			return new CCommonBattlePointEvent(_buf);
		}

		public override int GetTypeId()
		{
			return 1734567974;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CCommonBattlePointEvent)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						IL_007c:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 1;
								}
								else
								{
									cConditionTask = current;
									num = 0;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0033;
							case 1:
								break;
							}
							goto IL_007c;
							continue;
							end_IL_0033:
							break;
						}
						break;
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
				switch (0)
				{
				default:
				{
					List<cfg.script.CActionTask>.Enumerator enumerator2 = ((CCommonBattlePointEvent)(this)).ActionList.GetEnumerator();
					try
					{
						cfg.script.CActionTask cActionTask = default;
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									return;
								case 1:
									break;
								default:
								{
									cfg.script.CActionTask current2 = enumerator2.Current;
									if (current2 == null)
									{
										cActionTask = current2;
										num = 1;
									}
									else
									{
										cActionTask = current2;
										num = 2;
									}
									continue;
								}
								case 2:
									((cfg.script.CActionTask)(cActionTask)).Resolve((Dictionary<string, object>)(_tables));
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CCommonBattlePointEvent)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						IL_007e:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((cfg.script.CConditionTask)(cConditionTask)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 2;
								}
								else
								{
									cConditionTask = current;
									num = 1;
								}
								continue;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0033;
							case 2:
								break;
							}
							goto IL_007e;
							continue;
							end_IL_0033:
							break;
						}
						break;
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
				switch (0)
				{
				default:
				{
					List<cfg.script.CActionTask>.Enumerator enumerator2 = ((CCommonBattlePointEvent)(this)).ActionList.GetEnumerator();
					try
					{
						cfg.script.CActionTask cActionTask = default;
						while (true)
						{
							int num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									break;
								default:
								{
									cfg.script.CActionTask current2 = enumerator2.Current;
									if (current2 == null)
									{
										cActionTask = current2;
										num = 1;
									}
									else
									{
										cActionTask = current2;
										num = 0;
									}
									continue;
								}
								case 0:
									((cfg.script.CActionTask)(cActionTask)).TranslateText((Func<string, string, string>)(translator));
									break;
								case 2:
									if (enumerator2.MoveNext())
									{
										num = 3;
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ EvtId:";
			array[1] = ((CCommonBattlePointEvent)(this)).EvtId.ToString();
			array[2] = ",Name:";
			array[3] = ((CCommonBattlePointEvent)(this)).Name;
			array[4] = ",ConditionList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((CCommonBattlePointEvent)(this)).ConditionList));
			array[6] = ",ActionList:";
			array[7] = StringUtil.CollectionToString((IEnumerable<cfg.script.CActionTask>)(((CCommonBattlePointEvent)(this)).ActionList));
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CCommonBattlePointEvent)(this)).Name.ToString();
		}
	}
}
