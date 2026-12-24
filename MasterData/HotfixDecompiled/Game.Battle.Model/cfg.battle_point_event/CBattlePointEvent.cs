namespace cfg.battle_point_event
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBattlePointEvent : BeanBase
	{
		[fsSerializeAs("character_id")]
		[LubanName("character_id")]
		private int __character_id;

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

		public const int __ID__ = 521021147;

		public int CharacterId
		{
			get
			{
				return __character_id;
			}
			set
			{
				__character_id = value;
			}
		}

		public cfg.unit.CUnit CharacterId_Ref { get; private set; }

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

		public CBattlePointEvent(ByteBuf _buf)
		{
			int num = 1;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CBattlePointEvent)(this)).ConditionList.Add(item);
					num5 += 1;
					goto IL_00c6;
				}
				case 5:
					if (num3 >= num2)
					{
						return;
					}
					num = 4;
					break;
				case 4:
				{
					cfg.script.CActionTask item2 = cfg.script.CActionTask.DeserializeCActionTask((ByteBuf)(_buf));
					((CBattlePointEvent)(this)).ActionList.Add(item2);
					num3 += 1;
					goto IL_006e;
				}
				case 3:
					num = ((num5 < num4) ? 2 : 0);
					break;
				default:
					base..ctor();
					((CBattlePointEvent)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
					((CBattlePointEvent)(this)).EvtId = (((ByteBuf)(_buf)).ReadInt());
					((CBattlePointEvent)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBattlePointEvent)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num4));
					num5 = 0;
					goto IL_00c6;
				case 0:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((CBattlePointEvent)(this)).ActionList = (List<cfg.script.CActionTask>)(new List<cfg.script.CActionTask>(num2));
						num3 = 0;
						goto IL_006e;
					}
					IL_00c6:
					num = 3;
					break;
					IL_006e:
					num = 5;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 < num5) ? 0 : 5);
					break;
				case 1:
				{
					cfg.script.CActionTask item2 = cfg.script.CActionTask.DeserializeCActionTask((ByteBuf)(_buf));
					((CBattlePointEvent)(this)).ActionList.Add(item2);
					num4 += 1;
					goto IL_0028;
				}
				case 4:
					if (num4 < num3)
					{
						num = 1;
						break;
					}
					return;
				default:
					((CBattlePointEvent)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
					((CBattlePointEvent)(this)).EvtId = (((ByteBuf)(_buf)).ReadInt());
					((CBattlePointEvent)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBattlePointEvent)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num5));
					num2 = 0;
					goto IL_0040;
				case 5:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBattlePointEvent)(this)).ActionList = (List<cfg.script.CActionTask>)(new List<cfg.script.CActionTask>(num3));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0028;
				case 0:
					{
						cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
						((CBattlePointEvent)(this)).ConditionList.Add(item);
						num2 += 1;
						goto IL_0040;
					}
					IL_0040:
					num = 3;
					break;
					IL_0028:
					num = 4;
					break;
				}
			}
		}

		public static CBattlePointEvent DeserializeCBattlePointEvent(ByteBuf _buf)
		{
			return new CBattlePointEvent(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-688136620), (-906626929));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((CBattlePointEvent)(this)).CharacterId_Ref = (cfg.unit.CUnit)(((TbCharacter)(_tables["character.TbCharacter"] as TbCharacter)).GetOrDefault((((CBattlePointEvent)(this)).CharacterId)));
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CBattlePointEvent)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						IL_009c:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0063;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 3;
								}
								else
								{
									cConditionTask = current;
									num = 2;
								}
								continue;
							}
							case 3:
								break;
							case 2:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							}
							goto IL_009c;
							continue;
							end_IL_0063:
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
					List<cfg.script.CActionTask>.Enumerator enumerator2 = ((CBattlePointEvent)(this)).ActionList.GetEnumerator();
					try
					{
						cfg.script.CActionTask cActionTask = default;
						while (true)
						{
							int num = 3;
							while (true)
							{
								switch (num)
								{
								default:
								{
									cfg.script.CActionTask current2 = enumerator2.Current;
									if (current2 == null)
									{
										cActionTask = current2;
										num = 2;
									}
									else
									{
										cActionTask = current2;
										num = 0;
									}
									continue;
								}
								case 0:
									((cfg.script.CActionTask)(cActionTask)).Resolve((Dictionary<string, object>)(_tables));
									break;
								case 3:
									if (enumerator2.MoveNext())
									{
										num = 1;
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CBattlePointEvent)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						IL_006c:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 1;
								continue;
							case 2:
								((cfg.script.CConditionTask)(cConditionTask)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 3:
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 3;
								}
								else
								{
									cConditionTask = current;
									num = 2;
								}
								continue;
							}
							}
							goto IL_006c;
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
					List<cfg.script.CActionTask>.Enumerator enumerator2 = ((CBattlePointEvent)(this)).ActionList.GetEnumerator();
					try
					{
						cfg.script.CActionTask cActionTask = default;
						while (true)
						{
							int num = 3;
							while (true)
							{
								switch (num)
								{
								case 0:
									((cfg.script.CActionTask)(cActionTask)).TranslateText((Func<string, string, string>)(translator));
									break;
								default:
								{
									cfg.script.CActionTask current2 = enumerator2.Current;
									if (current2 == null)
									{
										cActionTask = current2;
										num = 2;
									}
									else
									{
										cActionTask = current2;
										num = 0;
									}
									continue;
								}
								case 2:
									break;
								case 3:
									if (!enumerator2.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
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
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[0] = "{ CharacterId:";
			array[1] = ((CBattlePointEvent)(this)).CharacterId.ToString();
			array[2] = ",EvtId:";
			array[3] = ((CBattlePointEvent)(this)).EvtId.ToString();
			array[4] = ",Name:";
			array[5] = ((CBattlePointEvent)(this)).Name;
			array[6] = ",ConditionList:";
			array[7] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((CBattlePointEvent)(this)).ConditionList));
			array[8] = ",ActionList:";
			array[9] = StringUtil.CollectionToString((IEnumerable<cfg.script.CActionTask>)(((CBattlePointEvent)(this)).ActionList));
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CBattlePointEvent)(this)).Name.ToString();
		}
	}
}
