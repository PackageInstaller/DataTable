namespace VGame.ModelView
{
	public class DataTools
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<StoryMetaData, int> <>9__4_0;

			internal int <LoadData>b__4_0(StoryMetaData d)
			{
				return d.storyID;
			}
		}

		private const string CONFIG_PATH = "PreviewAnimEditor/StoryData.csv";

		private List<StoryMetaData> _AllStoryData;

		public List<StoryMetaData> allStoryData
		{
			get
			{
								goto __obf_state_1019_default;
				__obf_state_1019_default:
					if (_AllStoryData == null)
					{
						goto __obf_state_1019_1;
					}
					goto IL_0041;
				__obf_state_1019_1:
					_AllStoryData = new List<StoryMetaData>();
					goto IL_0041;
				__obf_state_1019_0:
					{
						return _AllStoryData;
					}
				IL_0041:
					goto __obf_state_1019_0;


			}
		}

		public void LoadData(string path = null)
		{
			int num = 1;
			object obj = default;
			string text = default;
			string[] array2 = default;
			int result4 = default;
			StoryMetaData storyMetaData19 = default;
			StoryMetaData storyMetaData17 = default;
			StoryMetaData storyMetaData2 = default;
			StoryMetaData storyMetaData4 = default;
			int result = default;
			StoryMetaData storyMetaData34 = default;
			StoryMetaData storyMetaData33 = default;
			int storyID = default;
			int result6 = default;
			StoryMetaData storyMetaData36 = default;
			StoryMetaData storyMetaData37 = default;
			StoryMetaData storyMetaData62 = default;
			StoryMetaData storyMetaData61 = default;
			int attach = default;
			float result9 = default;
			StoryMetaData storyMetaData51 = default;
			StoryMetaData storyMetaData49 = default;
			StoryMetaData storyMetaData41 = default;
			StoryMetaData storyMetaData43 = default;
			string text2 = default;
			StoryMetaData storyMetaData28 = default;
			StoryMetaData storyMetaData29 = default;
			int startFrame = default;
			int result2 = default;
			StoryMetaData storyMetaData8 = default;
			StoryMetaData storyMetaData6 = default;
			List<StoryMetaData> list2 = default;
			Func<StoryMetaData, int> func = default;
			List<StoryMetaData> list = default;
			StoryMetaData storyMetaData56 = default;
			StoryMetaData storyMetaData55 = default;
			int attachTargetID = default;
			AttachType result7 = default;
			StoryMetaData storyMetaData53 = default;
			StoryMetaData storyMetaData52 = default;
			int dialogueID = default;
			int result5 = default;
			StoryMetaData storyMetaData23 = default;
			StoryMetaData storyMetaData21 = default;
			StoryMetaData storyMetaData13 = default;
			StoryMetaData storyMetaData15 = default;
			StoryMetaData storyMetaData58 = default;
			StoryMetaData storyMetaData59 = default;
			int rangeID = default;
			int result3 = default;
			StoryMetaData storyMetaData10 = default;
			StoryMetaData storyMetaData9 = default;
			int endFrame = default;
			ActorType result8 = default;
			StoryMetaData storyMetaData47 = default;
			StoryMetaData storyMetaData45 = default;
			StoryMetaData storyMetaData11 = default;
			StoryMetaData storyMetaData31 = default;
			StoryMetaData storyMetaData32 = default;
			int actorType = default;
			StoryMetaData storyMetaData25 = default;
			StoryMetaData storyMetaData26 = default;
			float fov = default;
			int num3 = default;
			string[] array = default;
			while (true)
			{
				string text3;
				switch (num)
				{
				case 0:
					text3 = "PreviewAnimEditor/StoryData.csv";
					goto IL_0080;
				default:
					text3 = path;
					if (text3 == null)
					{
						obj = text3;
						num = 0;
						break;
					}
					goto IL_0080;
				case 2:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("配置文件不存在: {0}"), (string)(text))));
					_AllStoryData = new List<StoryMetaData>();
					return;
				case 3:
					{
						text = (string)obj;
						if (!File.Exists(text))
						{
							num = 2;
							break;
						}
						try
						{
							num = 31;
							while (true)
							{
								StoryMetaData storyMetaData;
								StoryMetaData storyMetaData3;
								int num4;
								StoryMetaData storyMetaData16;
								StoryMetaData storyMetaData18;
								int num7;
								StoryMetaData storyMetaData40;
								StoryMetaData storyMetaData42;
								int num10;
								List<StoryMetaData> list3;
								Func<StoryMetaData, int> func2;
								StoryMetaData storyMetaData5;
								StoryMetaData storyMetaData7;
								int num5;
								StoryMetaData storyMetaData20;
								StoryMetaData storyMetaData22;
								int num8;
								StoryMetaData storyMetaData12;
								StoryMetaData storyMetaData14;
								int num6;
								StoryMetaData storyMetaData48;
								StoryMetaData storyMetaData50;
								float num12;
								StoryMetaData storyMetaData38;
								StoryMetaData storyMetaData39;
								int num9;
								StoryMetaData storyMetaData44;
								StoryMetaData storyMetaData46;
								int num11;
								switch (num)
								{
								case 18:
								{
									StoryMetaData storyMetaData65 = new StoryMetaData();
									if (!int.TryParse(array2[0], out result4))
									{
										storyMetaData19 = storyMetaData65;
										storyMetaData17 = storyMetaData65;
										num = 29;
									}
									else
									{
										storyMetaData19 = storyMetaData65;
										storyMetaData17 = storyMetaData65;
										num = 34;
									}
									break;
								}
								case 33:
									storyMetaData = storyMetaData2;
									storyMetaData3 = storyMetaData4;
									num4 = result;
									goto IL_084a;
								case 39:
								{
									StoryMetaData storyMetaData35 = storyMetaData34;
									storyMetaData33.storyID = storyID;
									if (!int.TryParse(array2[1], out result6))
									{
										storyMetaData36 = storyMetaData35;
										storyMetaData37 = storyMetaData35;
										num = 19;
									}
									else
									{
										storyMetaData36 = storyMetaData35;
										storyMetaData37 = storyMetaData35;
										num = 4;
									}
									break;
								}
								case 34:
									storyMetaData16 = storyMetaData17;
									storyMetaData18 = storyMetaData19;
									num7 = result4;
									goto IL_071e;
								case 2:
								{
									StoryMetaData storyMetaData63 = storyMetaData62;
									storyMetaData61.attach = (AttachType)attach;
									if (!float.TryParse(array2[14], out result9))
									{
										storyMetaData51 = storyMetaData63;
										storyMetaData49 = storyMetaData63;
										num = 35;
									}
									else
									{
										storyMetaData51 = storyMetaData63;
										storyMetaData49 = storyMetaData63;
										num = 26;
									}
									break;
								}
								case 16:
									storyMetaData40 = storyMetaData41;
									storyMetaData42 = storyMetaData43;
									num10 = 0;
									goto IL_087c;
								case 10:
									array2 = text2.Split((char)ExprUtility.Xor((-1719841873), (-1719841917)), (StringSplitOptions)(0));
									if (array2.Length >= 16)
									{
										num = 18;
										break;
									}
									goto IL_04b8;
								case 40:
								{
									StoryMetaData storyMetaData27 = storyMetaData28;
									storyMetaData29.startFrame = startFrame;
									if (!int.TryParse(array2[4], out result2))
									{
										storyMetaData8 = storyMetaData27;
										storyMetaData6 = storyMetaData27;
										num = 9;
									}
									else
									{
										storyMetaData8 = storyMetaData27;
										storyMetaData6 = storyMetaData27;
										num = 41;
									}
									break;
								}
								case 14:
									_AllStoryData = list2;
									list3 = list2;
									func2 = <>c.<>9__4_0;
									if (func2 == null)
									{
										func = func2;
										list = list3;
										num = 6;
										break;
									}
									goto IL_08d0;
								case 41:
									storyMetaData5 = storyMetaData6;
									storyMetaData7 = storyMetaData8;
									num5 = result2;
									goto IL_07e6;
								case 0:
								{
									StoryMetaData storyMetaData64 = storyMetaData56;
									storyMetaData55.attachTargetID = attachTargetID;
									if (!Enum.TryParse<AttachType>(array2[13], out result7))
									{
										storyMetaData43 = storyMetaData64;
										storyMetaData41 = storyMetaData64;
										num = 16;
									}
									else
									{
										storyMetaData43 = storyMetaData64;
										storyMetaData41 = storyMetaData64;
										num = 25;
									}
									break;
								}
								case 12:
								{
									StoryMetaData storyMetaData60 = storyMetaData53;
									storyMetaData52.dialogueID = dialogueID;
									if (!int.TryParse(array2[2], out result5))
									{
										storyMetaData23 = storyMetaData60;
										storyMetaData21 = storyMetaData60;
										num = 13;
									}
									else
									{
										storyMetaData23 = storyMetaData60;
										storyMetaData21 = storyMetaData60;
										num = 7;
									}
									break;
								}
								case 13:
									storyMetaData20 = storyMetaData21;
									storyMetaData22 = storyMetaData23;
									num8 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0782;
								case 5:
									storyMetaData12 = storyMetaData13;
									storyMetaData14 = storyMetaData15;
									num6 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_07b4;
								case 35:
									storyMetaData48 = storyMetaData49;
									storyMetaData50 = storyMetaData51;
									num12 = -954085569;
									goto IL_08ae;
								case 11:
								{
									StoryMetaData storyMetaData57 = storyMetaData58;
									storyMetaData59.rangeID = rangeID;
									if (!int.TryParse(array2[3], out result3))
									{
										storyMetaData15 = storyMetaData57;
										storyMetaData13 = storyMetaData57;
										num = 5;
									}
									else
									{
										storyMetaData15 = storyMetaData57;
										storyMetaData13 = storyMetaData57;
										num = 8;
									}
									break;
								}
								case 20:
								{
									StoryMetaData storyMetaData54 = storyMetaData10;
									storyMetaData9.endFrame = endFrame;
									if (!Enum.TryParse<ActorType>(array2[5], out result8))
									{
										storyMetaData47 = storyMetaData54;
										storyMetaData45 = storyMetaData54;
										num = 21;
									}
									else
									{
										storyMetaData47 = storyMetaData54;
										storyMetaData45 = storyMetaData54;
										num = 3;
									}
									break;
								}
								case 4:
									storyMetaData38 = storyMetaData37;
									storyMetaData39 = storyMetaData36;
									num9 = result6;
									goto IL_0750;
								case 15:
									if (storyMetaData11.dialogueID <= 0)
									{
										goto IL_016f;
									}
									goto IL_03be;
								case 36:
									DataTools.ParseAnimationNameToFields((StoryMetaData)(storyMetaData11), (string)(array2[9]));
									goto IL_03be;
								case 23:
									_AllStoryData = new List<StoryMetaData>();
									UnityEngine.Debug.LogError((ZString.Format((string)("配置文件为空: {0}, 暂时用序列化Json数据: {1}"), (string)(text), (string)(GameCfgPath.Key((string)(GameCfgPath.BAnimation((string)("xxx.json"))))))));
									return;
								case 26:
									storyMetaData48 = storyMetaData49;
									storyMetaData50 = storyMetaData51;
									num12 = result9;
									goto IL_08ae;
								case 21:
									storyMetaData44 = storyMetaData45;
									storyMetaData46 = storyMetaData47;
									num11 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0818;
								case 29:
									storyMetaData16 = storyMetaData17;
									storyMetaData18 = storyMetaData19;
									num7 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_071e;
								case 3:
									storyMetaData44 = storyMetaData45;
									storyMetaData46 = storyMetaData47;
									num11 = (int)result8;
									goto IL_0818;
								case 25:
									storyMetaData40 = storyMetaData41;
									storyMetaData42 = storyMetaData43;
									num10 = (int)result7;
									goto IL_087c;
								case 6:
									list3 = list;
									func2 = (<>c.<>9__4_0 = (StoryMetaData d) => d.storyID);
									goto IL_08d0;
								case 19:
									storyMetaData38 = storyMetaData37;
									storyMetaData39 = storyMetaData36;
									num9 = 0;
									goto IL_0750;
								case 27:
								{
									StoryMetaData storyMetaData30 = storyMetaData31;
									storyMetaData32.actorType = (ActorType)actorType;
									storyMetaData30.isLoop = array2[6] == "1";
									storyMetaData30.isRootMotion = array2[7] == "1";
									storyMetaData30.isEnableMeta = array2[8] == "1";
									storyMetaData30.metaModuleName = array2[9];
									storyMetaData30.avatarID = array2[10];
									storyMetaData30.animation = array2[11];
									if (!int.TryParse(array2[12], out result))
									{
										storyMetaData4 = storyMetaData30;
										storyMetaData2 = storyMetaData30;
										num = 32;
									}
									else
									{
										storyMetaData4 = storyMetaData30;
										storyMetaData2 = storyMetaData30;
										num = 33;
									}
									break;
								}
								case 30:
								{
									StoryMetaData storyMetaData24 = storyMetaData25;
									storyMetaData26.fov = fov;
									storyMetaData24.sceneName = array2[ExprUtility.Xor((2145438344), (2145438343))];
									storyMetaData24.textContent = array2[16];
									storyMetaData24.position = DataTools.ParseVector3((string)(array2[17]));
									storyMetaData24.rotation = DataTools.ParseQuaternion((string)(array2[17]));
									storyMetaData11 = storyMetaData24;
									if (storyMetaData11.storyID > 0)
									{
										num = 15;
										break;
									}
									goto IL_016f;
								}
								case 22:
									list2.Add(storyMetaData11);
									goto IL_04b8;
								case 38:
									list2 = new List<StoryMetaData>();
									num3 = 1;
									goto IL_0353;
								case 7:
									storyMetaData20 = storyMetaData21;
									storyMetaData22 = storyMetaData23;
									num8 = result5;
									goto IL_0782;
								default:
									array = File.ReadAllLines(text);
									num = ((array.Length > (1)) ? 38 : 23);
									break;
								case 8:
									storyMetaData12 = storyMetaData13;
									storyMetaData14 = storyMetaData15;
									num6 = result3;
									goto IL_07b4;
								case 17:
									if (!string.IsNullOrEmpty(storyMetaData11.animation))
									{
										num = 36;
										break;
									}
									goto IL_03be;
								case 32:
									storyMetaData = storyMetaData2;
									storyMetaData3 = storyMetaData4;
									num4 = 0;
									goto IL_084a;
								case 24:
									num = ((num3 < array.Length) ? 1 : 14);
									break;
								case 37:
									num3 += 1;
									goto IL_0353;
								case 9:
									storyMetaData5 = storyMetaData6;
									storyMetaData7 = storyMetaData8;
									num5 = 0;
									goto IL_07e6;
								case 1:
									text2 = array[num3].Trim();
									if (!string.IsNullOrEmpty(text2))
									{
										num = 10;
										break;
									}
									goto IL_04b8;
								case 28:
									{
										int num2 = ((IEnumerable<int>)(((IEnumerable<int>)(((IEnumerable<StoryMetaData>)(list)).Select((Func<StoryMetaData, int>)(func)))).Distinct())).Count();
										UnityEngine.Debug.Log((ZString.Format((string)("成功加载 {0} 条剧情数据，包含 {1} 个剧情ID"), (list2.Count), (num2))));
										return;
									}
									IL_07e6:
									endFrame = num5;
									storyMetaData9 = storyMetaData7;
									storyMetaData10 = storyMetaData5;
									num = 20;
									break;
									IL_08d0:
									func = func2;
									list = list3;
									num = 28;
									break;
									IL_0353:
									num = 24;
									break;
									IL_071e:
									storyID = num7;
									storyMetaData33 = storyMetaData18;
									storyMetaData34 = storyMetaData16;
									num = 39;
									break;
									IL_0818:
									actorType = num11;
									storyMetaData32 = storyMetaData46;
									storyMetaData31 = storyMetaData44;
									num = 27;
									break;
									IL_016f:
									num = 17;
									break;
									IL_03be:
									num = 22;
									break;
									IL_0750:
									dialogueID = num9;
									storyMetaData52 = storyMetaData39;
									storyMetaData53 = storyMetaData38;
									num = 12;
									break;
									IL_084a:
									attachTargetID = num4;
									storyMetaData55 = storyMetaData3;
									storyMetaData56 = storyMetaData;
									num = 0;
									break;
									IL_04b8:
									num = 37;
									break;
									IL_08ae:
									fov = num12;
									storyMetaData26 = storyMetaData50;
									storyMetaData25 = storyMetaData48;
									num = 30;
									break;
									IL_07b4:
									startFrame = num6;
									storyMetaData29 = storyMetaData14;
									storyMetaData28 = storyMetaData12;
									num = 40;
									break;
									IL_0782:
									rangeID = num8;
									storyMetaData59 = storyMetaData22;
									storyMetaData58 = storyMetaData20;
									num = 11;
									break;
									IL_087c:
									attach = num10;
									storyMetaData61 = storyMetaData42;
									storyMetaData62 = storyMetaData40;
									num = 2;
									break;
								}
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							}
							Exception ex2 = ex;
							UnityEngine.Debug.LogError((ZString.Format((string)("加载配置文件失败: {0}"), (string)(ex2.Message))));
							_AllStoryData = new List<StoryMetaData>();
							return;
						}
					}
					IL_0080:
					obj = text3;
					num = 3;
					break;
				}
			}
		}

		public void SaveData(string path = null)
		{
			int num = 1;
			object obj = default;
			string directoryName = default;
			StringBuilder stringBuilder8 = default;
			object obj7 = default;
			StringBuilder stringBuilder10 = default;
			object obj9 = default;
			StringBuilder stringBuilder4 = default;
			object obj5 = default;
			StoryMetaData current = default;
			StringBuilder stringBuilder7 = default;
			StringBuilder stringBuilder = default;
			object obj2 = default;
			int num2 = default;
			StringBuilder stringBuilder5 = default;
			object obj6 = default;
			int num5 = default;
			int num7 = default;
			object obj10 = default;
			StringBuilder stringBuilder13 = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					text2 = path;
					if (text2 == null)
					{
						obj = text2;
						num = 0;
						break;
					}
					goto IL_0040;
				case 0:
					text2 = "PreviewAnimEditor/StoryData.csv";
					goto IL_0040;
				case 2:
					{
						string text = (string)obj;
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									Directory.CreateDirectory(directoryName);
									goto IL_0096;
								default:
									directoryName = System.IO.Path.GetDirectoryName(text);
									if (!Directory.Exists(directoryName))
									{
										num = 1;
										break;
									}
									goto IL_0096;
								case 2:
									{
										List<string> list = new List<string> { "storyID,dialogueID,sectionID,startFrame,endFrame,actorType,isLoop,isRootMotion,isEnableMeta,metaModuleName,avatarID,animationName,attachTargetID,attach,cameraFOV,sceneName,dialogue,position,rotation" };
										List<StoryMetaData>.Enumerator enumerator = _AllStoryData.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0453:
												num = 0;
												while (true)
												{
													StringBuilder stringBuilder2;
													object obj3;
													int num3;
													StringBuilder stringBuilder9;
													object obj8;
													int num6;
													StringBuilder stringBuilder3;
													object obj4;
													int num4;
													switch (num)
													{
													case 2:
														stringBuilder2 = stringBuilder8;
														obj3 = obj7;
														num3 = 0;
														goto IL_04dc;
													case 10:
														stringBuilder9 = stringBuilder10;
														obj8 = obj9;
														num6 = 0;
														break;
													case 9:
														stringBuilder3 = stringBuilder4;
														obj4 = obj5;
														num4 = ExprUtility.Xor((-2097817526), (-2097817525));
														goto IL_04aa;
													case 5:
														stringBuilder9 = stringBuilder10;
														obj8 = obj9;
														num6 = ExprUtility.Xor((-2097817526), (-2097817525));
														break;
													default:
													{
														current = enumerator.Current;
														stringBuilder7 = new StringBuilder();
														stringBuilder7.Append(ZString.Format((string)("{0},"), (current.storyID)));
														stringBuilder7.Append(ZString.Format((string)("{0},"), (current.dialogueID)));
														stringBuilder7.Append(ZString.Format((string)("{0},"), (current.rangeID)));
														stringBuilder7.Append(ZString.Format((string)("{0},"), (current.startFrame)));
														stringBuilder7.Append(ZString.Format((string)("{0},"), (current.endFrame)));
														stringBuilder7.Append(ZString.Format((string)("{0},"), (string)(current.actorType.ToString())));
														StringBuilder stringBuilder12 = stringBuilder7;
														if (!current.isLoop)
														{
															obj5 = "{0},";
															stringBuilder4 = stringBuilder12;
															num = 3;
														}
														else
														{
															obj5 = "{0},";
															stringBuilder4 = stringBuilder12;
															num = 9;
														}
														continue;
													}
													case 6:
														goto IL_0248;
													case 7:
													{
														stringBuilder.Append(ZString.Format((string)(obj2), (num2)));
														StringBuilder stringBuilder11 = stringBuilder7;
														if (!current.isEnableMeta)
														{
															obj9 = "{0},";
															stringBuilder10 = stringBuilder11;
															num = 10;
														}
														else
														{
															obj9 = "{0},";
															stringBuilder10 = stringBuilder11;
															num = 5;
														}
														continue;
													}
													case 8:
														stringBuilder2 = stringBuilder8;
														obj3 = obj7;
														num3 = ExprUtility.Xor((-2097817526), (-2097817525));
														goto IL_04dc;
													case 4:
													{
														stringBuilder5.Append(ZString.Format((string)(obj6), (num5)));
														StringBuilder stringBuilder6 = stringBuilder7;
														if (!current.isRootMotion)
														{
															obj7 = "{0},";
															stringBuilder8 = stringBuilder6;
															num = 2;
														}
														else
														{
															obj7 = "{0},";
															stringBuilder8 = stringBuilder6;
															num = 8;
														}
														continue;
													}
													case 3:
														stringBuilder3 = stringBuilder4;
														obj4 = obj5;
														num4 = 0;
														goto IL_04aa;
													case 0:
														{
															if (!enumerator.MoveNext())
															{
																goto end_IL_00c5;
															}
															num = 1;
															continue;
														}
														IL_04dc:
														num2 = num3;
														obj2 = obj3;
														stringBuilder = stringBuilder2;
														num = 7;
														continue;
														IL_04aa:
														num5 = num4;
														obj6 = obj4;
														stringBuilder5 = stringBuilder3;
														num = 4;
														continue;
													}
													num7 = num6;
													obj10 = obj8;
													stringBuilder13 = stringBuilder9;
													num = 6;
													continue;
													IL_0248:
													stringBuilder13.Append(ZString.Format((string)(obj10), (num7)));
													stringBuilder7.Append(ZString.Format((string)("{0},"), (string)(current.metaModuleName)));
													stringBuilder7.Append(ZString.Format((string)("{0},"), (string)(DataTools.EscapeCsvField((string)(current.avatarID)))));
													stringBuilder7.Append(ZString.Format((string)("{0},"), (string)(DataTools.EscapeCsvField((string)(current.animation)))));
													stringBuilder7.Append(ZString.Format((string)("{0},"), (current.attachTargetID)));
													stringBuilder7.Append(ZString.Format((string)("{0},"), (string)(current.attach.ToString())));
													stringBuilder7.Append(ZString.Format((string)("{0},"), (current.fov)));
													stringBuilder7.Append(ZString.Format((string)("{0},"), (string)(DataTools.EscapeCsvField((string)(current.sceneName)))));
													stringBuilder7.Append(ZString.Format((string)("{0},"), (string)(DataTools.EscapeCsvField((string)(current.textContent)))));
													stringBuilder7.Append(ZString.Format((string)("{0},"), (string)(DataTools.Vector3ToString((current.position)))));
													stringBuilder7.Append(ZString.Format((string)("{0}"), (string)(DataTools.QuaternionToString((current.rotation)))));
													list.Add(stringBuilder7.ToString());
													goto IL_0453;
													continue;
													end_IL_00c5:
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
										}
										File.WriteAllLines(text, list, Encoding.UTF8);
										UnityEngine.Debug.Log((ZString.Format((string)("成功保存 {0} 条剧情数据到: {1}"), (_AllStoryData.Count), (string)(text))));
										DataTools.OpenFolder((string)(text));
										return;
									}
									IL_0096:
									num = 2;
									break;
								}
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							}
							Exception ex2 = ex;
							UnityEngine.Debug.LogError((ZString.Format((string)("保存配置文件失败: {0}"), (string)(ex2.Message))));
							return;
						}
					}
					IL_0040:
					obj = text2;
					num = 2;
					break;
				}
			}
		}

		private static Vector3 ParseVector3(string vectorStr)
		{
			int num = 0;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Vector3.zero;
				default:
					if (!string.IsNullOrEmpty(vectorStr))
					{
						num = 2;
						break;
					}
					goto IL_004e;
				case 2:
					{
						if (vectorStr == "(0.00|0.00|0.00)")
						{
							goto IL_004e;
						}
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
								default:
									array = vectorStr.Replace("(", "").Replace(")", "").Replace(" ", "")
										.Split((char)ExprUtility.Multiply((1524651679), (868063748)), (StringSplitOptions)(0));
									if (array.Length == 3)
									{
										num = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						catch
						{
							switch (0)
							{
							case 0:
								break;
							}
						}
						return 0 switch
						{
							_ => Vector3.zero, 
						};
					}
					IL_004e:
					num = 1;
					break;
				}
			}
		}

		private static Quaternion ParseQuaternion(string quaternionStr)
		{
			int num = 0;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return Quaternion.identity;
				case 1:
					if (quaternionStr == "(0.00|0.00|0.00|1.00)")
					{
						goto IL_003e;
					}
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								array = quaternionStr.Replace("(", "").Replace(")", "").Replace(" ", "")
									.Split((char)(124), (StringSplitOptions)(0));
								if (array.Length == 4)
								{
									goto IL_006d;
								}
								break;
							case 1:
								return new Quaternion(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
							}
							break;
							IL_006d:
							num = 1;
						}
					}
					catch
					{
						switch (0)
						{
						case 0:
							break;
						}
					}
					return 0 switch
					{
						_ => Quaternion.identity, 
					};
				default:
					{
						if (!string.IsNullOrEmpty(quaternionStr))
						{
							num = 1;
							break;
						}
						goto IL_003e;
					}
					IL_003e:
					num = 2;
					break;
				}
			}
		}

		private static string Vector3ToString(Vector3 vector)
		{
			return ZString.Format((string)("({0:F3}|{1:F3}|{2:F3})"), (vector.x), (vector.y), (vector.z));
		}

		private static string QuaternionToString(Quaternion quaternion)
		{
			return ZString.Format((string)("({0:F3}|{1:F3}|{2:F3}|{3:F3})"), (quaternion.x), (quaternion.y), (quaternion.z), (quaternion.w));
		}

		public static void OpenFolder(string path)
		{
			string text = path;
			text = text.Replace("/", "\\");
			text = text.Replace("\\", "\\");
			Process.Start((string)("Explorer.exe"), (string)(text));
		}

		private static string EscapeCsvField(string field)
		{
						goto __obf_state_1020_default;
			__obf_state_1020_4:
				field = field.Replace("\"", "\"\"");
				return ZString.Format((string)("\"{0}\""), (string)(field));
			__obf_state_1020_0:
				if (!field.Contains(","))
				{
					goto __obf_state_1020_5;
				}
				goto IL_0026;
			__obf_state_1020_1:
				if (!field.Contains("\n"))
				{
					goto __obf_state_1020_3;
				}
				goto IL_0026;
			__obf_state_1020_5:
				if (!field.Contains("\""))
				{
					goto __obf_state_1020_1;
				}
				goto IL_0026;
			__obf_state_1020_default:
				if (string.IsNullOrEmpty(field))
				{
					return "";
				}
				goto __obf_state_1020_0;
			__obf_state_1020_3:
				{
					if (field.Contains("\r"))
					{
						goto IL_0026;
					}
					return field;
				}
			IL_0026:
				goto __obf_state_1020_4;


		}

		private static void ParseAnimationNameToFields(StoryMetaData data, string animationName)
		{
			int num = 0;
			int result4 = default;
			string[] array = default;
			string text = default;
			int result2 = default;
			int result = default;
			int result6 = default;
			AttachType result5 = default;
			int result3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(animationName))
					{
						break;
					}
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 13:
								data.actorType = (ActorType)2;
								data.avatarID = result4.ToString();
								UnityEngine.Debug.Log((ZString.Format((string)("[DataTools] ParseAnimationNameToFields: 角色动画(简化) animationName={0}, storyID={1}, dialogueID={2}, avatarID={3}"), (string)(animationName), (data.storyID), (data.dialogueID), (string)(data.avatarID))));
								return;
							case 25:
								if (array.Length >= 7)
								{
									num = 10;
									break;
								}
								goto IL_041b;
							case 6:
								UnityEngine.Debug.Log((ZString.Format((string)("[DataTools] ParseAnimationNameToFields: 角色动画 animationName={0}, storyID={1}, dialogueID={2}, avatarID={3}"), (string)(animationName), (data.storyID), (data.dialogueID), (string)(data.avatarID))));
								return;
							case 16:
								if (int.TryParse(array[5], out result4))
								{
									num = 13;
									break;
								}
								goto IL_01a8;
							case 14:
								UnityEngine.Debug.LogWarning((ZString.Format((string)("[DataTools] ParseAnimationNameToFields: 数据长度不足，可能是镜头动画 animationName={0}, storyID={1}, dialogueID={2}"), (string)(animationName), (data.storyID), (data.dialogueID))));
								return;
							case 24:
								if (array.Length >= 4)
								{
									num = 17;
									break;
								}
								goto IL_04cf;
							case 1:
								array = text.Split((char)(95), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
								if (array.Length >= 3)
								{
									num = 0;
									break;
								}
								goto IL_01b4;
							case 7:
								if (int.TryParse(array[5], out result2))
								{
									num = 11;
									break;
								}
								goto IL_0455;
							case 8:
								data.avatarID = result.ToString();
								data.actorType = (ActorType)3;
								if (array.Length >= 8)
								{
									num = 2;
									break;
								}
								goto IL_022e;
							case 12:
								data.actorType = (ActorType)(1);
								UnityEngine.Debug.Log((ZString.Format((string)("[DataTools] ParseAnimationNameToFields: 镜头动画 animationName={0}, storyID={1}, dialogueID={2}"), (string)(animationName), (data.storyID), (data.dialogueID))));
								return;
							case 20:
								num = ((array.Length < 5) ? 3 : 23);
								break;
							case 15:
								data.storyID = result6;
								goto IL_01b4;
							case 0:
								if (int.TryParse(array[2], out result6))
								{
									num = 15;
									break;
								}
								goto IL_01b4;
							case 9:
								UnityEngine.Debug.LogWarning((ZString.Format((string)("[DataTools] ParseAnimationNameToFields: animationName格式不匹配，实际: {0}"), (string)(animationName))));
								return;
							case 19:
								UnityEngine.Debug.Log((ZString.Format((string)("[DataTools] ParseAnimationNameToFields: 道具动画 animationName={0}, storyID={1}, dialogueID={2}, avatarID={3}, attachTargetID={4}, attach={5}"), (string)(animationName), (data.storyID), (data.dialogueID), (string)(data.avatarID), (data.attachTargetID), (AttachType)((int)data.attach))));
								return;
							case 2:
								if (Enum.TryParse<AttachType>(array[7], out result5))
								{
									num = 5;
									break;
								}
								goto IL_022e;
							case 5:
								data.attach = result5;
								goto IL_022e;
							case 26:
								_ = array[4];
								if (array.Length >= 6)
								{
									num = 7;
									break;
								}
								goto IL_0455;
							default:
								text = animationName;
								if (text.StartsWith("Ani@"))
								{
									num = 18;
									break;
								}
								goto IL_01e1;
							case 22:
								if (array.Length == 6)
								{
									num = 16;
									break;
								}
								goto IL_01a8;
							case 3:
								num = ((array.Length != ExprUtility.Add((2018297415), (-2018297411))) ? 9 : 14);
								break;
							case 21:
								data.dialogueID = result3;
								goto IL_04cf;
							case 11:
								data.attachTargetID = result2;
								goto IL_0455;
							case 17:
								if (int.TryParse(array[3], out result3))
								{
									num = 21;
									break;
								}
								goto IL_04cf;
							case 18:
								text = text.Substring(ExprUtility.Add((2018297415), (-2018297411)));
								goto IL_01e1;
							case 23:
								num = ((!array[4].ToLower().Contains("cam")) ? 22 : 12);
								break;
							case 10:
								{
									if (int.TryParse(array[6], out result))
									{
										num = 8;
										break;
									}
									goto IL_041b;
								}
								IL_022e:
								num = 19;
								break;
								IL_0455:
								num = 25;
								break;
								IL_01b4:
								num = 24;
								break;
								IL_01e1:
								num = 1;
								break;
								IL_04cf:
								num = 20;
								break;
								IL_041b:
								num = 6;
								break;
								IL_01a8:
								num = 26;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						UnityEngine.Debug.LogError((ZString.Format((string)("[DataTools] ParseAnimationNameToFields: 解析异常 animationName={0}, error={1}"), (string)(animationName), (string)(ex2.Message))));
						return;
					}
				case 1:
					UnityEngine.Debug.LogWarning(("[DataTools] ParseAnimationNameToFields: animationName为空，跳过解析"));
					return;
				}
				num = 1;
			}
		}

		public void SetAllStoryData(List<StoryMetaData> storyDataList)
		{
			int num = 0;
			DataTools dataTools = default;
			List<StoryMetaData> list = default;
			while (true)
			{
				DataTools dataTools2;
				List<StoryMetaData> list2;
				switch (num)
				{
				case 1:
					dataTools2 = dataTools;
					list2 = new List<StoryMetaData>();
					goto IL_003d;
				default:
					dataTools2 = this;
					list2 = storyDataList;
					if (list2 == null)
					{
						list = list2;
						dataTools = dataTools2;
						num = 1;
						break;
					}
					goto IL_003d;
				case 2:
					{
						dataTools._AllStoryData = list;
						return;
					}
					IL_003d:
					list = list2;
					dataTools = dataTools2;
					num = 2;
					break;
				}
			}
		}
	}
}
