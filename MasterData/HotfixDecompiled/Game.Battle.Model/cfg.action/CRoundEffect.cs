namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CRoundEffect : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("RoundNum")]
		[LubanName("RoundNum")]
		private int __RoundNum;

		[fsSerializeAs("condition_list")]
		[LubanName("condition_list")]
		private List<cfg.script.CConditionTask> __condition_list;

		[fsSerializeAs("pos_x")]
		[LubanName("pos_x")]
		private FP __pos_x;

		[fsSerializeAs("pos_y")]
		[LubanName("pos_y")]
		private FP __pos_y;

		[fsSerializeAs("pos_z")]
		[LubanName("pos_z")]
		private FP __pos_z;

		[fsSerializeAs("rot_x")]
		[LubanName("rot_x")]
		private FP __rot_x;

		[fsSerializeAs("rot_y")]
		[LubanName("rot_y")]
		private FP __rot_y;

		[fsSerializeAs("rot_z")]
		[LubanName("rot_z")]
		private FP __rot_z;

		[fsSerializeAs("ResPath")]
		[LubanName("ResPath")]
		private string __ResPath;

		public const int __ID__ = 249256244;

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

		public int RoundNum
		{
			get
			{
				return __RoundNum;
			}
			set
			{
				__RoundNum = value;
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

		public FP PosX
		{
			get
			{
				return __pos_x;
			}
			set
			{
				__pos_x = value;
			}
		}

		public FP PosY
		{
			get
			{
				return __pos_y;
			}
			set
			{
				__pos_y = value;
			}
		}

		public FP PosZ
		{
			get
			{
				return __pos_z;
			}
			set
			{
				__pos_z = value;
			}
		}

		public FP RotX
		{
			get
			{
				return __rot_x;
			}
			set
			{
				__rot_x = value;
			}
		}

		public FP RotY
		{
			get
			{
				return __rot_y;
			}
			set
			{
				__rot_y = value;
			}
		}

		public FP RotZ
		{
			get
			{
				return __rot_z;
			}
			set
			{
				__rot_z = value;
			}
		}

		public string ResPath
		{
			get
			{
				return __ResPath;
			}
			set
			{
				__ResPath = value;
			}
		}

		public CRoundEffect(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((CRoundEffect)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CRoundEffect)(this)).RoundNum = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CRoundEffect)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
					num2 = 0;
					goto IL_001e;
				case 3:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CRoundEffect)(this)).ConditionList.Add(item);
					num2 += 1;
					goto IL_001e;
				}
				case 1:
					num = ((num2 >= num3) ? 0 : 3);
					break;
				case 0:
					{
						((CRoundEffect)(this)).PosX = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).PosY = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).PosZ = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).RotX = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).RotY = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).RotZ = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).ResPath = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_001e:
					num = 1;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CRoundEffect)(this)).ConditionList.Add(item);
					num3 += 1;
					goto IL_004b;
				}
				case 2:
					num = ((num3 < num2) ? 3 : 0);
					break;
				default:
					((CRoundEffect)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CRoundEffect)(this)).RoundNum = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CRoundEffect)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004b;
				case 0:
					{
						((CRoundEffect)(this)).PosX = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).PosY = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).PosZ = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).RotX = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).RotY = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).RotZ = (((ByteBuf)(_buf)).ReadFP64());
						((CRoundEffect)(this)).ResPath = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_004b:
					num = 2;
					break;
				}
			}
		}

		public static CRoundEffect DeserializeCRoundEffect(ByteBuf _buf)
		{
			return new CRoundEffect(_buf);
		}

		public override int GetTypeId()
		{
			return 249256244;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CRoundEffect)(this)).ConditionList.GetEnumerator();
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
							case 1:
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CRoundEffect)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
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
									num = 2;
								}
								continue;
							}
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 2:
								((cfg.script.CConditionTask)(cConditionTask)).TranslateText((Func<string, string, string>)(translator));
								break;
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
			string[] array = new string[21];
			array[0] = "{ ID:";
			array[1] = ((CRoundEffect)(this)).ID.ToString();
			array[2] = ",RoundNum:";
			array[3] = ((CRoundEffect)(this)).RoundNum.ToString();
			array[4] = ",ConditionList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((CRoundEffect)(this)).ConditionList));
			array[6] = ",PosX:";
			array[7] = ((CRoundEffect)(this)).PosX.ToString();
			array[8] = ",PosY:";
			array[9] = ((CRoundEffect)(this)).PosY.ToString();
			array[10] = ",PosZ:";
			array[11] = ((CRoundEffect)(this)).PosZ.ToString();
			array[12] = ",RotX:";
			array[13] = ((CRoundEffect)(this)).RotX.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",RotY:";
			array[0x7FE0CA88 ^ 2145438343] = ((CRoundEffect)(this)).RotY.ToString();
			array[16] = ",RotZ:";
			array[17] = ((CRoundEffect)(this)).RotZ.ToString();
			array[18] = ",ResPath:";
			array[19] = ((CRoundEffect)(this)).ResPath;
			array[20] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
