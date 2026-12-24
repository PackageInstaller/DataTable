namespace cfg.MainInterface
{
	[Serializable]
	[Name("", 0)]
	public sealed class CMainActivityPerformance : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("ActID")]
		[LubanName("ActID")]
		private int __ActID;

		[fsSerializeAs("IPID")]
		[LubanName("IPID")]
		private cfg.ip_character.IPCharacterEnum __IPID;

		[fsSerializeAs("RepelIdlePerform")]
		[LubanName("RepelIdlePerform")]
		private bool __RepelIdlePerform;

		[fsSerializeAs("RepelPersonalPerform")]
		[LubanName("RepelPersonalPerform")]
		private bool __RepelPersonalPerform;

		[fsSerializeAs("BitSet")]
		[LubanName("BitSet")]
		private int __BitSet;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		[fsSerializeAs("PerformanceID")]
		[LubanName("PerformanceID")]
		private int __PerformanceID;

		[fsSerializeAs("AvatarPerformLogicID")]
		[LubanName("AvatarPerformLogicID")]
		private int __AvatarPerformLogicID;

		[fsSerializeAs("AvatarTransitionLogicID")]
		[LubanName("AvatarTransitionLogicID")]
		private int __AvatarTransitionLogicID;

		[fsSerializeAs("StoryLogicId")]
		[LubanName("StoryLogicId")]
		private int __StoryLogicId;

		[fsSerializeAs("AvatarGuideIcon")]
		[LubanName("AvatarGuideIcon")]
		private string __AvatarGuideIcon;

		[fsSerializeAs("JudgeList")]
		[LubanName("JudgeList")]
		private List<CMainPerformJudgeBaseItem> __JudgeList;

		public const int __ID__ = -989451725;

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

		public int ActID
		{
			get
			{
				return __ActID;
			}
			set
			{
				__ActID = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum IPID
		{
			get
			{
				return __IPID;
			}
			set
			{
				__IPID = value;
			}
		}

		public bool RepelIdlePerform
		{
			get
			{
				return __RepelIdlePerform;
			}
			set
			{
				__RepelIdlePerform = value;
			}
		}

		public bool RepelPersonalPerform
		{
			get
			{
				return __RepelPersonalPerform;
			}
			set
			{
				__RepelPersonalPerform = value;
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

		public int PerformanceID
		{
			get
			{
				return __PerformanceID;
			}
			set
			{
				__PerformanceID = value;
			}
		}

		public int AvatarPerformLogicID
		{
			get
			{
				return __AvatarPerformLogicID;
			}
			set
			{
				__AvatarPerformLogicID = value;
			}
		}

		public int AvatarTransitionLogicID
		{
			get
			{
				return __AvatarTransitionLogicID;
			}
			set
			{
				__AvatarTransitionLogicID = value;
			}
		}

		public int StoryLogicId
		{
			get
			{
				return __StoryLogicId;
			}
			set
			{
				__StoryLogicId = value;
			}
		}

		public string AvatarGuideIcon
		{
			get
			{
				return __AvatarGuideIcon;
			}
			set
			{
				__AvatarGuideIcon = value;
			}
		}

		public List<CMainPerformJudgeBaseItem> JudgeList
		{
			get
			{
				return __JudgeList;
			}
			set
			{
				__JudgeList = value;
			}
		}

		public CMainActivityPerformance(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1811_default;
			__obf_state_1811_0:
				if (num2 < num3)
				{
					goto __obf_state_1811_2;
				}
				return;
			__obf_state_1811_default:
				base..ctor();
				((cfg.MainInterface.CMainActivityPerformance)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).ActID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).RepelIdlePerform = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
				((cfg.MainInterface.CMainActivityPerformance)(this)).RepelPersonalPerform = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
				((cfg.MainInterface.CMainActivityPerformance)(this)).BitSet = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).PerformanceID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).AvatarPerformLogicID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).StoryLogicId = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).AvatarGuideIcon = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.MainInterface.CMainActivityPerformance)(this)).JudgeList = (List<cfg.MainInterface.CMainPerformJudgeBaseItem>)(new List<CMainPerformJudgeBaseItem>(num3));
				num2 = 0;
				goto IL_002a;
			__obf_state_1811_2:
				{
					CMainPerformJudgeBaseItem item = cfg.MainInterface.CMainPerformJudgeBaseItem.DeserializeCMainPerformJudgeBaseItem((ByteBuf)(_buf));
					((cfg.MainInterface.CMainActivityPerformance)(this)).JudgeList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1811_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1812_default;
			__obf_state_1812_default:
				((cfg.MainInterface.CMainActivityPerformance)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).ActID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).RepelIdlePerform = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
				((cfg.MainInterface.CMainActivityPerformance)(this)).RepelPersonalPerform = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
				((cfg.MainInterface.CMainActivityPerformance)(this)).BitSet = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).PerformanceID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).AvatarPerformLogicID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).StoryLogicId = (((ByteBuf)(_buf)).ReadInt());
				((cfg.MainInterface.CMainActivityPerformance)(this)).AvatarGuideIcon = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.MainInterface.CMainActivityPerformance)(this)).JudgeList = (List<cfg.MainInterface.CMainPerformJudgeBaseItem>)(new List<CMainPerformJudgeBaseItem>(num3));
				num2 = 0;
				goto IL_0173;
			__obf_state_1812_2:
				if (num2 < num3)
				{
					goto __obf_state_1812_0;
				}
				return;
			__obf_state_1812_0:
				{
					CMainPerformJudgeBaseItem item = cfg.MainInterface.CMainPerformJudgeBaseItem.DeserializeCMainPerformJudgeBaseItem((ByteBuf)(_buf));
					((cfg.MainInterface.CMainActivityPerformance)(this)).JudgeList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0173;
				}
			IL_0173:
				goto __obf_state_1812_2;


		}

		public static CMainActivityPerformance DeserializeCMainActivityPerformance(ByteBuf _buf)
		{
			return new CMainActivityPerformance(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-2083977907), (550907263));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CMainPerformJudgeBaseItem>.Enumerator enumerator = ((cfg.MainInterface.CMainActivityPerformance)(this)).JudgeList.GetEnumerator();
				try
				{
					CMainPerformJudgeBaseItem cMainPerformJudgeBaseItem = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							case 2:
								((cfg.MainInterface.CMainPerformJudgeBaseItem)(cMainPerformJudgeBaseItem)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								CMainPerformJudgeBaseItem current = enumerator.Current;
								if (current == null)
								{
									cMainPerformJudgeBaseItem = current;
									num = 3;
								}
								else
								{
									cMainPerformJudgeBaseItem = current;
									num = 2;
								}
								continue;
							}
							case 0:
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
				List<CMainPerformJudgeBaseItem>.Enumerator enumerator = ((cfg.MainInterface.CMainActivityPerformance)(this)).JudgeList.GetEnumerator();
				try
				{
					CMainPerformJudgeBaseItem cMainPerformJudgeBaseItem = default;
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
								num = 2;
								continue;
							case 3:
								break;
							default:
							{
								CMainPerformJudgeBaseItem current = enumerator.Current;
								if (current == null)
								{
									cMainPerformJudgeBaseItem = current;
									num = 3;
								}
								else
								{
									cMainPerformJudgeBaseItem = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((cfg.MainInterface.CMainPerformJudgeBaseItem)(cMainPerformJudgeBaseItem)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[ExprUtility.Xor((1715253908), (1715253903))];
			array[0] = "{ ID:";
			array[1] = ((cfg.MainInterface.CMainActivityPerformance)(this)).ID.ToString();
			array[2] = ",ActID:";
			array[3] = ((cfg.MainInterface.CMainActivityPerformance)(this)).ActID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",IPID:";
			array[5] = ((cfg.MainInterface.CMainActivityPerformance)(this)).IPID.ToString();
			array[6] = ",RepelIdlePerform:";
			array[7] = ((cfg.MainInterface.CMainActivityPerformance)(this)).RepelIdlePerform.ToString();
			array[8] = ",RepelPersonalPerform:";
			array[9] = ((cfg.MainInterface.CMainActivityPerformance)(this)).RepelPersonalPerform.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",BitSet:";
			array[11] = ((cfg.MainInterface.CMainActivityPerformance)(this)).BitSet.ToString();
			array[12] = ",Priority:";
			array[13] = ((cfg.MainInterface.CMainActivityPerformance)(this)).Priority.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",PerformanceID:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.MainInterface.CMainActivityPerformance)(this)).PerformanceID.ToString();
			array[16] = ",AvatarPerformLogicID:";
			array[17] = ((cfg.MainInterface.CMainActivityPerformance)(this)).AvatarPerformLogicID.ToString();
			array[18] = ",AvatarTransitionLogicID:";
			array[19] = ((cfg.MainInterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",StoryLogicId:";
			array[21] = ((cfg.MainInterface.CMainActivityPerformance)(this)).StoryLogicId.ToString();
			array[22] = ",AvatarGuideIcon:";
			array[23] = ((cfg.MainInterface.CMainActivityPerformance)(this)).AvatarGuideIcon;
			array[24] = ",JudgeList:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = StringUtil.CollectionToString((IEnumerable<cfg.MainInterface.CMainPerformJudgeBaseItem>)(((cfg.MainInterface.CMainActivityPerformance)(this)).JudgeList));
			array[26] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
