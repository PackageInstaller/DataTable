namespace VGame.ModelView
{
	public class NewDataTools
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public int dialogueID;

			internal bool <GetDialogueData>b__0(BEditorStoryConfigTable x)
			{
				return ((BEditorStoryConfigTable)(x)).DialogueNodeID == dialogueID;
			}
		}

		public List<BEditorStoryConfigTable> BEditorConfig;

		public void ReadStoryTable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (BEditorConfig != null)
					{
						return;
					}
					break;
				case 0:
				{
					List<BEditorStoryConfigTable> collection = ((TbBEditorStoryConfigTable)(((Tables)(CfgManager.tables)).TbBEditorStoryConfigTable)).DataList;
					BEditorConfig = BEditorTableTools.RebuildConfigTables((List<BEditorStoryConfigTable>)(new List<BEditorStoryConfigTable>(collection)));
					return;
				}
				}
				num = 0;
			}
		}

		public List<BEditorStoryConfigTable> GetAllStoryData()
		{
						goto __obf_state_1012_default;
			__obf_state_1012_0:
				((NewDataTools)(this)).ReadStoryTable();
				goto IL_001a;
			__obf_state_1012_default:
				if (BEditorConfig == null)
				{
					goto __obf_state_1012_0;
				}
				goto IL_001a;
			__obf_state_1012_2:
				{
					return BEditorConfig;
				}
			IL_001a:
				goto __obf_state_1012_2;


		}

		public List<BEditorStoryConfigTable> GetStoryData(int storyID)
		{
			int num = 2;
			BEditorStoryConfigTable current = default;
			List<BEditorStoryConfigTable> list2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (BEditorConfig == null)
					{
						num = 0;
						break;
					}
					goto IL_0020;
				case 0:
					((NewDataTools)(this)).ReadStoryTable();
					goto IL_0020;
				case 3:
					if (storyID > 0)
					{
						num = 1;
						break;
					}
					return null;
				case 1:
					{
						List<int> list = new List<int>();
						List<BEditorStoryConfigTable>.Enumerator enumerator = BEditorConfig.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00f7:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 1:
										list.Add(((BEditorStoryConfigTable)(current)).StoryID);
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0088;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (!list.Contains(((BEditorStoryConfigTable)(current)).StoryID))
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										if (((BEditorStoryConfigTable)(current)).StoryID == storyID)
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_00f7;
									continue;
									end_IL_0088:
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
							List<int>.Enumerator enumerator2 = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_019d:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_0172;
											}
											num = 2;
											continue;
										case 0:
											return list2;
										}
										int sID = enumerator2.Current;
										list2 = BEditorConfig.FindAll((BEditorStoryConfigTable x) => ((BEditorStoryConfigTable)(x)).StoryID == sID);
										if (((IEnumerable<BEditorStoryConfigTable>)(list2)).Any())
										{
											num = 0;
											continue;
										}
										goto IL_019d;
										continue;
										end_IL_0172:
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							return null;
						}
						}
					}
					IL_0020:
					num = 3;
					break;
				}
			}
		}

		public List<BEditorStoryConfigTable> GetDialogueData(int storyID, int dialogueID)
		{
			List<BEditorStoryConfigTable> list = default;
			<>c__DisplayClass4_0 obj = default;
						goto __obf_state_1013_default;
			__obf_state_1013_2:
				list = ((NewDataTools)(this)).GetStoryData((storyID));
				if (list == null)
				{
					return null;
				}
				goto __obf_state_1013_1;
			__obf_state_1013_4:
				if (obj.dialogueID <= 0)
				{
					goto IL_007e;
				}
				goto __obf_state_1013_2;
			__obf_state_1013_5:
				((NewDataTools)(this)).ReadStoryTable();
				goto IL_009d;
			__obf_state_1013_1:
				if (BEditorConfig == null)
				{
					goto __obf_state_1013_5;
				}
				goto IL_009d;
			__obf_state_1013_default:
				obj = new <>c__DisplayClass4_0();
				obj.dialogueID = dialogueID;
				if (storyID > 0)
				{
					goto __obf_state_1013_4;
				}
				goto IL_007e;
			__obf_state_1013_0:
				{
					return list.FindAll(obj.<GetDialogueData>b__0);
				}
			IL_007e:
				return null;
			IL_009d:
				goto __obf_state_1013_0;


		}
	}
}
