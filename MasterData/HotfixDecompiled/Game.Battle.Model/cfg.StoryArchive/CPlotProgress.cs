namespace cfg.StoryArchive
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPlotProgress : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("ModuleSystem")]
		[LubanName("ModuleSystem")]
		private ModuleSystem __ModuleSystem;

		[fsSerializeAs("TagList")]
		[LubanName("TagList")]
		private List<TagType> __TagList;

		[fsSerializeAs("ProgressTask")]
		[LubanName("ProgressTask")]
		private List<ProgressTask> __ProgressTask;

		public const int __ID__ = -1073252336;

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

		public ModuleSystem ModuleSystem
		{
			get
			{
				return __ModuleSystem;
			}
			set
			{
				__ModuleSystem = value;
			}
		}

		public List<TagType> TagList
		{
			get
			{
				return __TagList;
			}
			set
			{
				__TagList = value;
			}
		}

		public List<ProgressTask> ProgressTask
		{
			get
			{
				return __ProgressTask;
			}
			set
			{
				__ProgressTask = value;
			}
		}

		public CPlotProgress(ByteBuf _buf)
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
				{
					ProgressTask item2 = cfg.StoryArchive.ProgressTask.DeserializeProgressTask((ByteBuf)(_buf));
					((cfg.StoryArchive.CPlotProgress)(this)).ProgressTask.Add(item2);
					num2 += 1;
					goto IL_002b;
				}
				case 5:
					num = ((num5 >= num4) ? 1 : 4);
					break;
				case 4:
				{
					TagType item = (TagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.CPlotProgress)(this)).TagList.Add(item);
					num5 += 1;
					goto IL_00ad;
				}
				case 1:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.CPlotProgress)(this)).ProgressTask = (List<cfg.StoryArchive.ProgressTask>)(new List<ProgressTask>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002b;
				default:
					base..ctor();
					((cfg.StoryArchive.CPlotProgress)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.StoryArchive.CPlotProgress)(this)).ModuleSystem = (cfg.StoryArchive.ModuleSystem)(cfg.StoryArchive.ModuleSystem.DeserializeModuleSystem((ByteBuf)(_buf)));
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.CPlotProgress)(this)).TagList = (List<cfg.StoryArchive.TagType>)(new List<TagType>(num4));
					num5 = 0;
					goto IL_00ad;
				case 0:
					{
						if (num2 < num3)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_002b:
					num = 0;
					break;
					IL_00ad:
					num = 5;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 5;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.StoryArchive.CPlotProgress)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.StoryArchive.CPlotProgress)(this)).ModuleSystem = (cfg.StoryArchive.ModuleSystem)(cfg.StoryArchive.ModuleSystem.DeserializeModuleSystem((ByteBuf)(_buf)));
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.CPlotProgress)(this)).TagList = (List<cfg.StoryArchive.TagType>)(new List<TagType>(num5));
					num4 = 0;
					goto IL_0160;
				case 0:
					if (num3 < num2)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					num = ((num4 >= num5) ? 4 : 3);
					continue;
				case 3:
				{
					TagType item2 = (TagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.CPlotProgress)(this)).TagList.Add(item2);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0160;
				}
				case 1:
				{
					ProgressTask item = cfg.StoryArchive.ProgressTask.DeserializeProgressTask((ByteBuf)(_buf));
					((cfg.StoryArchive.CPlotProgress)(this)).ProgressTask.Add(item);
					num3 += 1;
					break;
				}
				case 4:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.StoryArchive.CPlotProgress)(this)).ProgressTask = (List<cfg.StoryArchive.ProgressTask>)(new List<ProgressTask>(num2));
						num3 = 0;
						break;
					}
					IL_0160:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		public static CPlotProgress DeserializeCPlotProgress(ByteBuf _buf)
		{
			return new CPlotProgress(_buf);
		}

		public override int GetTypeId()
		{
			return -1073252336;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 1;
			ModuleSystem moduleSystem = default;
			ProgressTask progressTask = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					break;
				default:
				{
					ModuleSystem moduleSystem2 = ((cfg.StoryArchive.CPlotProgress)(this)).ModuleSystem;
					if (moduleSystem2 == null)
					{
						moduleSystem = moduleSystem2;
						num = 0;
					}
					else
					{
						moduleSystem = moduleSystem2;
						num = 3;
					}
					break;
				}
				case 3:
					((cfg.StoryArchive.ModuleSystem)(moduleSystem)).Resolve((Dictionary<string, object>)(_tables));
					goto case 0;
				case 2:
				{
					List<ProgressTask>.Enumerator enumerator = ((cfg.StoryArchive.CPlotProgress)(this)).ProgressTask.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									((cfg.StoryArchive.ProgressTask)(progressTask)).Resolve((Dictionary<string, object>)(_tables));
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								case 0:
									break;
								default:
								{
									ProgressTask current = enumerator.Current;
									if (current == null)
									{
										progressTask = current;
										num = 0;
									}
									else
									{
										progressTask = current;
										num = 3;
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
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 1;
			ModuleSystem moduleSystem2 = default;
			ProgressTask progressTask = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					break;
				case 3:
					((cfg.StoryArchive.ModuleSystem)(moduleSystem2)).TranslateText((Func<string, string, string>)(translator));
					goto case 0;
				default:
				{
					ModuleSystem moduleSystem = ((cfg.StoryArchive.CPlotProgress)(this)).ModuleSystem;
					if (moduleSystem == null)
					{
						moduleSystem2 = moduleSystem;
						num = 0;
					}
					else
					{
						moduleSystem2 = moduleSystem;
						num = 3;
					}
					break;
				}
				case 2:
				{
					List<ProgressTask>.Enumerator enumerator = ((cfg.StoryArchive.CPlotProgress)(this)).ProgressTask.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								case 3:
									((cfg.StoryArchive.ProgressTask)(progressTask)).TranslateText((Func<string, string, string>)(translator));
									break;
								default:
								{
									ProgressTask current = enumerator.Current;
									if (current == null)
									{
										progressTask = current;
										num = 2;
									}
									else
									{
										progressTask = current;
										num = 3;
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
		}

		public override string ToString()
		{
			int num = 2;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			ModuleSystem moduleSystem = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_00c3;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = moduleSystem.ToString();
					goto IL_00c3;
				case 3:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[4] = ",TagList:";
						array[5] = StringUtil.CollectionToString((IEnumerable<cfg.StoryArchive.TagType>)(((cfg.StoryArchive.CPlotProgress)(this)).TagList));
						array[6] = ",ProgressTask:";
						array[7] = StringUtil.CollectionToString((IEnumerable<cfg.StoryArchive.ProgressTask>)(((cfg.StoryArchive.CPlotProgress)(this)).ProgressTask));
						array[8] = ",}";
						return string.Concat(array);
					}
					IL_00c3:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 3;
					continue;
				}
				string[] array8 = new string[9];
				array8[0] = "{ ID:";
				array8[1] = ((cfg.StoryArchive.CPlotProgress)(this)).ID.ToString();
				array8[2] = ",ModuleSystem:";
				int num5 = 3;
				ModuleSystem moduleSystem2 = ((cfg.StoryArchive.CPlotProgress)(this)).ModuleSystem;
				if (moduleSystem2 == null)
				{
					moduleSystem = moduleSystem2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
				else
				{
					moduleSystem = moduleSystem2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
