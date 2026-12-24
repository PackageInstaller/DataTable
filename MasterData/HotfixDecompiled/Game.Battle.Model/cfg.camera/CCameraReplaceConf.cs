namespace cfg.camera
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCameraReplaceConf : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("OldCamType")]
		[LubanName("OldCamType")]
		private ECameraTemplateType __OldCamType;

		[fsSerializeAs("OldTargetType")]
		[LubanName("OldTargetType")]
		private ECameraTargetType __OldTargetType;

		[fsSerializeAs("NewCamType")]
		[LubanName("NewCamType")]
		private ECameraTemplateType __NewCamType;

		[fsSerializeAs("NewTargetType")]
		[LubanName("NewTargetType")]
		private ECameraTargetType __NewTargetType;

		[fsSerializeAs("condition_list")]
		[LubanName("condition_list")]
		private List<cfg.script.CConditionTask> __condition_list;

		public const int __ID__ = -1648976135;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public ECameraTemplateType OldCamType
		{
			get
			{
				return __OldCamType;
			}
			set
			{
				__OldCamType = value;
			}
		}

		public ECameraTargetType OldTargetType
		{
			get
			{
				return __OldTargetType;
			}
			set
			{
				__OldTargetType = value;
			}
		}

		public ECameraTemplateType NewCamType
		{
			get
			{
				return __NewCamType;
			}
			set
			{
				__NewCamType = value;
			}
		}

		public ECameraTargetType NewTargetType
		{
			get
			{
				return __NewTargetType;
			}
			set
			{
				__NewTargetType = value;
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

		public CCameraReplaceConf(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1684_default;
			__obf_state_1684_0:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CCameraReplaceConf)(this)).ConditionList.Add(item);
					num3 += 1;
					goto IL_002a;
				}
			__obf_state_1684_1:
				if (num3 < num2)
				{
					goto __obf_state_1684_0;
				}
				return;
			__obf_state_1684_default:
				{
					base..ctor();
					((CCameraReplaceConf)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CCameraReplaceConf)(this)).OldCamType = (ECameraTemplateType)(((ByteBuf)(_buf)).ReadInt());
					((CCameraReplaceConf)(this)).OldTargetType = (ECameraTargetType)(((ByteBuf)(_buf)).ReadInt());
					((CCameraReplaceConf)(this)).NewCamType = (ECameraTemplateType)(((ByteBuf)(_buf)).ReadInt());
					((CCameraReplaceConf)(this)).NewTargetType = (ECameraTargetType)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCameraReplaceConf)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num2));
					num3 = 0;
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1684_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1685_default;
			__obf_state_1685_default:
				((CCameraReplaceConf)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
				((CCameraReplaceConf)(this)).OldCamType = (ECameraTemplateType)(((ByteBuf)(_buf)).ReadInt());
				((CCameraReplaceConf)(this)).OldTargetType = (ECameraTargetType)(((ByteBuf)(_buf)).ReadInt());
				((CCameraReplaceConf)(this)).NewCamType = (ECameraTemplateType)(((ByteBuf)(_buf)).ReadInt());
				((CCameraReplaceConf)(this)).NewTargetType = (ECameraTargetType)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCameraReplaceConf)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_011b;
			__obf_state_1685_2:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CCameraReplaceConf)(this)).ConditionList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_011b;
				}
			__obf_state_1685_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1685_2;
					}
					return;
				}
			IL_011b:
				goto __obf_state_1685_0;


		}

		public static CCameraReplaceConf DeserializeCCameraReplaceConf(ByteBuf _buf)
		{
			return new CCameraReplaceConf(_buf);
		}

		public override int GetTypeId()
		{
			return -1648976135;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CCameraReplaceConf)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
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
									num = 0;
								}
								continue;
							}
							case 0:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CCameraReplaceConf)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 0:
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
									num = 0;
								}
								continue;
							}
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
			array[0] = "{ ID:";
			array[1] = ((CCameraReplaceConf)(this)).ID.ToString();
			array[2] = ",OldCamType:";
			array[3] = ((CCameraReplaceConf)(this)).OldCamType.ToString();
			array[4] = ",OldTargetType:";
			array[5] = ((CCameraReplaceConf)(this)).OldTargetType.ToString();
			array[6] = ",NewCamType:";
			array[7] = ((CCameraReplaceConf)(this)).NewCamType.ToString();
			array[8] = ",NewTargetType:";
			array[9] = ((CCameraReplaceConf)(this)).NewTargetType.ToString();
			array[10] = ",ConditionList:";
			array[11] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((CCameraReplaceConf)(this)).ConditionList));
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
