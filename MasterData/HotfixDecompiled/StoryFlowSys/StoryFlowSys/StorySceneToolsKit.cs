namespace StoryFlowSys
{
	public static class StorySceneToolsKit
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<List<int>> <>9__8_0;

			internal int <GetAllSubset>b__8_0(List<int> a, List<int> b)
			{
				return a.Count.CompareTo(b.Count);
			}
		}

		public static string GetHierarchyPath(this Transform self)
		{
			int num = 3;
			Transform transform = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return text;
				case 1:
					text = ((UnityEngine.Object)(self)).name;
					transform = ((Transform)(self)).parent;
					break;
				default:
					if ((UnityEngine.Object)(self) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 1;
					continue;
				case 2:
					text = StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(transform)).name), (string)("/"), (string)(text));
					transform = ((Transform)(transform)).parent;
					break;
				}
				num = 0;
			}
		}

		public static StationTemplateType GetStationTemplateTypeFromName(string typeName)
		{
			int num = 2;
			StationTemplateType result;
			while (true)
			{
				switch (num)
				{
				default:
					if (typeName == "OnePerson")
					{
						typeName = "Single";
					}
					num = 0;
					continue;
				case 1:
					result = (StationTemplateType)(21);
					if (!string.IsNullOrEmpty(typeName))
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					result = (StationTemplateType)Enum.Parse(typeof(StationTemplateType), typeName);
					break;
				case 0:
					if (typeName == "OnePersonSit")
					{
						typeName = "SingleSit";
					}
					num = 1;
					continue;
				}
				break;
			}
			return result;
		}

		public static int GetSlotCountByStationTemplateType(StationTemplateType type)
		{
			int num;
			switch (type)
			{
			case StationTemplateType.NinePersonSit:
				return 9;
			case StationTemplateType.EightPersonSit:
				return 8;
			case StationTemplateType.FivePersonSit:
				return 5;
			case StationTemplateType.TenPersonSit:
				num = 5;
				goto IL_000b;
			default:
				num = 6;
				goto IL_000b;
			case StationTemplateType.Nobody:
				num = 3;
				goto IL_000b;
			case StationTemplateType.FourPerson:
				num = 0;
				goto IL_000b;
			case StationTemplateType.Null:
				num = 4;
				goto IL_000b;
			case StationTemplateType.FivePerson:
				return 5;
			case StationTemplateType.SingleSit:
				num = 2;
				goto IL_000b;
			case StationTemplateType.SixPersonSit:
				return 6;
			case StationTemplateType.EightPerson:
				return 8;
			case StationTemplateType.TwoPersonSit:
				return 2;
			case StationTemplateType.FourPersonSit:
				num = 1;
				goto IL_000b;
			case StationTemplateType.SixPerson:
				return 6;
			case StationTemplateType.TenPerson:
				num = 7;
				goto IL_000b;
			case StationTemplateType.NinePerson:
				return 9;
			case StationTemplateType.SevenPerson:
				return 7;
			case StationTemplateType.TwoPerson:
				return 2;
			case StationTemplateType.ThreePerson:
				return 3;
			case StationTemplateType.Single:
				num = 8;
				goto IL_000b;
			case StationTemplateType.ThreePersonSit:
				return 3;
			case StationTemplateType.SevenPersonSit:
				{
					return 7;
				}
				IL_000b:
				return num switch
				{
					0 => ExprUtility.Add((2018297415), (-2018297411)), 
					7 => ExprUtility.Add((-201418147), (201418157)), 
					2 => ExprUtility.Xor((-2097817526), (-2097817525)), 
					3 => 0, 
					1 => ExprUtility.Add((2018297415), (-2018297411)), 
					8 => ExprUtility.Xor((-2097817526), (-2097817525)), 
					5 => 10, 
					6 => ExprUtility.Multiply((-1691519837), (0)), 
					_ => 0, 
				};
			}
		}

		public static StationTemplatePostureType GetActorPostureByStationTemplateType(StationTemplateType type)
		{
			int num;
			switch (type)
			{
			case StationTemplateType.FourPerson:
				num = 1;
				goto IL_000b;
			case StationTemplateType.SevenPersonSit:
				num = 15;
				goto IL_000b;
			case StationTemplateType.TenPerson:
				num = 18;
				goto IL_000b;
			case StationTemplateType.Nobody:
				return (StationTemplatePostureType)3;
			case StationTemplateType.TwoPerson:
				num = 2;
				goto IL_000b;
			case StationTemplateType.SixPersonSit:
				num = 14;
				goto IL_000b;
			case StationTemplateType.Null:
				return (StationTemplatePostureType)3;
			case StationTemplateType.FivePersonSit:
				num = 12;
				goto IL_000b;
			case StationTemplateType.SevenPerson:
				num = 16;
				goto IL_000b;
			case StationTemplateType.TenPersonSit:
				num = 10;
				goto IL_000b;
			case StationTemplateType.TwoPersonSit:
				num = 11;
				goto IL_000b;
			case StationTemplateType.ThreePersonSit:
				num = 19;
				goto IL_000b;
			case StationTemplateType.Single:
				num = 17;
				goto IL_000b;
			case StationTemplateType.SingleSit:
				num = 3;
				goto IL_000b;
			case StationTemplateType.SixPerson:
				num = 0;
				goto IL_000b;
			case StationTemplateType.FourPersonSit:
				num = 7;
				goto IL_000b;
			case StationTemplateType.FivePerson:
				num = 13;
				goto IL_000b;
			case StationTemplateType.ThreePerson:
				num = 9;
				goto IL_000b;
			case StationTemplateType.NinePerson:
				num = 8;
				goto IL_000b;
			case StationTemplateType.EightPersonSit:
				num = 6;
				goto IL_000b;
			case StationTemplateType.EightPerson:
				num = 5;
				goto IL_000b;
			case StationTemplateType.NinePersonSit:
				num = 4;
				goto IL_000b;
			default:
				{
					return (StationTemplatePostureType)3;
				}
				IL_000b:
				return num switch
				{
					7 => (StationTemplatePostureType)(1), 
					4 => (StationTemplatePostureType)(1), 
					13 => (StationTemplatePostureType)(0), 
					12 => (StationTemplatePostureType)(1), 
					8 => (StationTemplatePostureType)ExprUtility.Multiply((-1691519837), (0)), 
					5 => (StationTemplatePostureType)(0), 
					2 => (StationTemplatePostureType)(0), 
					1 => (StationTemplatePostureType)ExprUtility.Multiply((-1691519837), (0)), 
					10 => (StationTemplatePostureType)ExprUtility.Xor((-2097817526), (-2097817525)), 
					3 => (StationTemplatePostureType)ExprUtility.Xor((-2097817526), (-2097817525)), 
					18 => (StationTemplatePostureType)(0), 
					15 => (StationTemplatePostureType)(1), 
					9 => (StationTemplatePostureType)(0), 
					0 => (StationTemplatePostureType)(0), 
					16 => (StationTemplatePostureType)ExprUtility.Multiply((-1691519837), (0)), 
					14 => (StationTemplatePostureType)(1), 
					6 => (StationTemplatePostureType)ExprUtility.Xor((-2097817526), (-2097817525)), 
					11 => (StationTemplatePostureType)ExprUtility.Xor((-2097817526), (-2097817525)), 
					19 => (StationTemplatePostureType)ExprUtility.Xor((-2097817526), (-2097817525)), 
					_ => (StationTemplatePostureType)(0), 
				};
			}
		}

		public static int GetSlotCountByStationTemplateName(string name)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 0:
					return StorySceneToolsKit.GetSlotCountByStationTemplateType((StationTemplateType)((int)StorySceneToolsKit.GetStationTemplateTypeFromName((string)(name))));
				}
				num = (string.IsNullOrEmpty(name) ? 2 : 0);
			}
		}

		public static int GetSlotIndexByStringName(string slotName)
		{
			if (slotName != null)
			{
				switch (0)
				{
				default:
					slotName = slotName.ToUpper();
					return ExprUtility.Subtract((Encoding.ASCII.GetBytes(slotName)[0]), (65));
				}
			}
			return -1;
		}

		public static string GetSlotStringNameByIndex(int slotIndex)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (slotIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (slotIndex <= (25))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
				{
					slotIndex = ExprUtility.Add((slotIndex), (65));
					byte[] array = new byte[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[0] = (byte)Convert.ToInt32(slotIndex);
					return Convert.ToString(Encoding.ASCII.GetString(array));
				}
				}
				break;
			}
			return "Null";
		}

		public static string GetTargetTag(List<int> targetIndexList)
		{
			if (targetIndexList == null)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				targetIndexList.Sort();
				string text = "";
				List<int>.Enumerator enumerator = targetIndexList.GetEnumerator();
				try
				{
					while (true)
					{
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
								return text;
							}
							break;
						}
						int current = enumerator.Current;
						text += StorySceneToolsKit.GetSlotStringNameByIndex((current));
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

		public static List<List<int>> GetAllSubset(int fullIndexCount)
		{
			int num = 3;
			List<int> list2 = default;
			int num3 = default;
			List<int> current = default;
			int num2 = default;
			List<List<int>> list4 = default;
			Comparison<List<int>> comparison = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					list2.Add(num3);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0040;
				default:
					list2 = new List<int>();
					num3 = 0;
					goto IL_0040;
				case 2:
					num = ((num3 >= fullIndexCount) ? 0 : 1);
					break;
				case 0:
					{
						List<List<int>> list = StorySceneToolsKit.GetSubsets((List<int>)(list2));
						List<List<int>> list3 = new List<List<int>>();
						List<List<int>>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d4:
								num = 8;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (current.Count > ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 3;
											continue;
										}
										break;
									case 8:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a4;
										}
										num = 7;
										continue;
									case 1:
										list3.Add(current);
										break;
									case 2:
										num2 += 1;
										goto IL_00e6;
									case 3:
										num2 = 0;
										goto IL_00e6;
									default:
										current = enumerator.Current;
										num = ((current.Count == 0) ? 1 : 0);
										continue;
									case 6:
										list3.Add(current);
										goto IL_00dd;
									case 4:
										if (current[num2 + (1)] - current[num2] > (1))
										{
											num = 6;
											continue;
										}
										goto IL_00dd;
									case 5:
										{
											if (num2 < current.Count - ExprUtility.Xor((-2097817526), (-2097817525)))
											{
												num = 4;
												continue;
											}
											break;
										}
										IL_00e6:
										num = 5;
										continue;
										IL_00dd:
										num = 2;
										continue;
									}
									goto IL_00d4;
									continue;
									end_IL_00a4:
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
							enumerator = list3.GetEnumerator();
							try
							{
								while (true)
								{
									IL_02a2:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0269;
											}
											num = 0;
											continue;
										}
										List<int> current2 = enumerator.Current;
										list.Remove(current2);
										goto IL_02a2;
										continue;
										end_IL_0269:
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
							num = 2;
							while (true)
							{
								List<List<int>> list5;
								Comparison<List<int>> comparison2;
								switch (num)
								{
								case 0:
									list5 = list4;
									comparison2 = (<>c.<>9__8_0 = (List<int> a, List<int> b) => a.Count.CompareTo(b.Count));
									goto IL_0334;
								default:
									list5 = list;
									comparison2 = <>c.<>9__8_0;
									if (comparison2 == null)
									{
										comparison = comparison2;
										list4 = list5;
										num = 0;
										break;
									}
									goto IL_0334;
								case 1:
									{
										list4.Sort(comparison);
										return list;
									}
									IL_0334:
									comparison = comparison2;
									list4 = list5;
									num = 1;
									break;
								}
							}
						}
					}
					IL_0040:
					num = 2;
					break;
				}
			}
		}

		private static List<List<int>> GetSubsets(List<int> set)
		{
			int num = 1;
			List<int> list = default;
			int num2 = default;
			int num3 = default;
			List<List<int>> list2 = default;
			int count = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					list.Add(set[num2]);
					goto IL_0087;
				case 2:
					list = new List<int>();
					num2 = 0;
					goto IL_0100;
				case 6:
					if ((num3 & ((1) << (num2 & (31)))) != 0)
					{
						num = 4;
						break;
					}
					goto IL_0087;
				default:
					list2 = new List<List<int>>();
					count = set.Count;
					num4 = (1) << (count & (31));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0033;
				case 0:
					num2 += 1;
					goto IL_0100;
				case 3:
					if (num3 < num4)
					{
						num = 2;
						break;
					}
					return list2;
				case 7:
					list2.Add(list);
					num3 += 1;
					goto IL_0033;
				case 5:
					{
						num = ((num2 < count) ? 6 : 7);
						break;
					}
					IL_0087:
					num = 0;
					break;
					IL_0100:
					num = 5;
					break;
					IL_0033:
					num = 3;
					break;
				}
			}
		}

		public static List<SlotRotateOffsetInfo> AnalysisSlotsRotateOffsets(string name)
		{
			int num2 = default;
			List<SlotRotateOffsetInfo> list = default;
			string text = default;
			string[] array = default;
					goto __obf_state_134_default;
			__obf_state_134_4:
				num2 += 1;
				goto IL_01cf;
			__obf_state_134_6:
				list.Add(new SlotRotateOffsetInfo
				{
					slotIndex = StorySceneToolsKit.GetSlotIndexByStringName((string)(text.Split("(", (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)))[ExprUtility.Multiply((-1691519837), (0))])),
					rotateYoffset = Convert.ToSingle(text.Split("(", (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)))[ExprUtility.Xor((-2097817526), (-2097817525))])
				});
				goto IL_00f4;
			__obf_state_134_5:
				if (name.Substring(0, 1) == "#")
				{
					goto __obf_state_134_7;
				}
				goto IL_00e8;
			__obf_state_134_2:
				if (num2 < array.Length)
				{
					goto __obf_state_134_1;
				}
				return list;
			__obf_state_134_0:
				{
					string[] array2 = name.Split(")", (StringSplitOptions)(0));
					list = new List<SlotRotateOffsetInfo>();
					array = array2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01cf;
				}
			__obf_state_134_1:
				text = array[num2];
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_134_6;
				}
				goto IL_00f4;
			__obf_state_134_7:
				name = name.Substring(ExprUtility.Xor((-2097817526), (-2097817525)));
				goto IL_00e8;
			__obf_state_134_default:
				{
					if (!string.IsNullOrEmpty(name))
					{
						goto __obf_state_134_5;
					}
					return null;
				}
			IL_01cf:
				goto __obf_state_134_2;
			IL_00e8:
				goto __obf_state_134_0;
			IL_00f4:
				goto __obf_state_134_4;


		}

		public static bool NeedToRotateSlot(string name)
		{
			int num = ((name != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!(name == "Null")) ? 1 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((name.Split(")", (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0))).Length < 2) ? 0 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static bool CameraIsUnderStationTemplate(int templateID, int cameraID)
		{
					goto __obf_state_135_default;
			__obf_state_135_3:
				return (byte)(1) != 0;
			__obf_state_135_1:
				if (cameraID - templateID < 10000)
				{
					goto __obf_state_135_3;
				}
				goto IL_003a;
			__obf_state_135_default:
				if (ExprUtility.Subtract((cameraID), (templateID)) > 0)
				{
					goto __obf_state_135_1;
				}
				goto IL_003a;
			__obf_state_135_2:
				{
					return (byte)(0) != 0;
				}
			IL_003a:
				goto __obf_state_135_2;


		}

		public unsafe static float CalculateAlign1To2RotateYOffset(Vector3 line1A, Vector3 line1B, Vector3 line2A, Vector3 line2B)
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Vector3 vector = new Vector3((*(Vector3*)((nint)(&line1A)))[(0)], 1913848805, (*(Vector3*)((nint)(&line1A)))[(2)]);
					Vector3 vector2 = new Vector3((*(Vector3*)((nint)(&line1B)))[(0)], 1913848805, (*(Vector3*)((nint)(&line1B)))[(2)]);
					Vector3 vector3 = new Vector3((*(Vector3*)((nint)(&line2A)))[(0)], 1913848805, (*(Vector3*)((nint)(&line2A)))[(2)]);
					Vector3 vector4 = new Vector3((*(Vector3*)((nint)(&line2B)))[(0)], 1913848805, (*(Vector3*)((nint)(&line2B)))[(2)]);
					Vector3 vector5 = (vector2) - (vector);
					Vector3 vector6 = ((Vector3*)((nint)(&vector5)))->normalized;
					vector5 = (vector4) - (vector3);
					num2 = ExprUtility.Multiply((Mathf.Acos((Vector3.Dot((vector6), (((Vector3*)((nint)(&vector5)))->normalized))))), (1645713056));
					vector5 = (vector2) - (vector);
					Vector3 vector7 = ((Vector3*)((nint)(&vector5)))->normalized;
					vector5 = (vector4) - (vector3);
					if (Vector3.Cross((vector7), (((Vector3*)((nint)(&vector5)))->normalized)).y >= 1913848805)
					{
						return num2;
					}
					break;
				}
				case 0:
					return num2 * 943836882;
				}
				num = 0;
			}
		}

		public static Vector3 CalculateAlign1To2PositionOffset(Vector3 A, Vector3 B)
		{
			return (B) - (A);
		}

		public static bool HasForefathers(Transform progeny, Transform forefather)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(forefather) == (UnityEngine.Object)(null) ? 2 : 0);
					break;
				case 6:
					return (byte)(1) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
					num = ((UnityEngine.Object)(((Transform)(progeny)).parent) == (UnityEngine.Object)(forefather) ? 6 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((UnityEngine.Object)(progeny) == (UnityEngine.Object)(null) ? 5 : 4);
					break;
				case 3:
					return StorySceneToolsKit.HasForefathers((Transform)(((Transform)(progeny)).parent), (Transform)(forefather));
				}
			}
		}

		public static void GetDefaultDerCamGroupIDs(string derCamTag, List<DerivativeCameraGroupInfo> result)
		{
			if (result == null)
			{
				return;
			}
			int num = 8;
			int num2 = default;
			int result2 = default;
			string[] array = default;
			string text = default;
			object obj = default;
			int num3 = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 2:
					num2 += 1;
					goto IL_019f;
				case 10:
					if (derCamTag.Equals("null", (StringComparison)5))
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					result.Add(new DerivativeCameraGroupInfo
					{
						templateID = result2,
						slotNum = -1
					});
					goto IL_00fe;
				case 4:
					if (int.TryParse(array[num2], out result2))
					{
						num = 1;
						continue;
					}
					goto IL_00fe;
				default:
					if (string.IsNullOrEmpty(derCamTag))
					{
						return;
					}
					num = 10;
					continue;
				case 9:
					text = (string)obj;
					if (string.IsNullOrEmpty(text))
					{
						return;
					}
					num = 7;
					continue;
				case 0:
					text2 = derCamTag.Substring(0, num3);
					break;
				case 7:
					if (text.Equals("null", (StringComparison)5))
					{
						return;
					}
					num = 6;
					continue;
				case 3:
					num3 = derCamTag.IndexOf("##");
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					text2 = derCamTag;
					break;
				case 6:
					array = text.Split((char)ExprUtility.Multiply((-1468429859), (1466438143)), (StringSplitOptions)(0));
					num2 = 0;
					goto IL_019f;
				case 5:
					{
						if (num2 < array.Length)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_00fe:
					num = 2;
					continue;
					IL_019f:
					num = 5;
					continue;
				}
				obj = text2;
				num = 9;
			}
		}

		public static void GetOverwriteDerCamGroupInfo(string derCamTag, List<LogicCameraGroupInfo> result)
		{
			if (result == null)
			{
				return;
			}
			int num = 12;
			string[] array = default;
			string text = default;
			string[] array2 = default;
			int num2 = default;
			int num3 = default;
			int result2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					result.Add(new LogicCameraGroupInfo
					{
						targetSlotsTag = array[0],
						templateID = -1,
						targetSlotIndex = null
					});
					break;
				case 8:
					text = array2[num2];
					if (!string.IsNullOrEmpty(text))
					{
						num = 2;
						continue;
					}
					break;
				default:
					if (string.IsNullOrEmpty(derCamTag))
					{
						return;
					}
					num = 3;
					continue;
				case 7:
					num2 += 1;
					goto IL_01ab;
				case 9:
					if (!string.IsNullOrEmpty(array[0]))
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					num3 = derCamTag.IndexOf("##");
					if (num3 < 0)
					{
						return;
					}
					num = 11;
					continue;
				case 0:
					result.Add(new LogicCameraGroupInfo
					{
						targetSlotsTag = array[0],
						templateID = result2,
						targetSlotIndex = null
					});
					break;
				case 11:
					array2 = derCamTag.Substring(num3 + 2).Split((char)(41), (StringSplitOptions)(0));
					num2 = 0;
					goto IL_01ab;
				case 4:
					if (int.TryParse(array[ExprUtility.Xor((-2097817526), (-2097817525))], out result2))
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					if (!string.IsNullOrEmpty(array[1]))
					{
						num = 10;
						continue;
					}
					break;
				case 10:
					num = ((!array[1].Equals("null", (StringComparison)5)) ? 4 : 1);
					continue;
				case 6:
					if (num2 < array2.Length)
					{
						num = 8;
						continue;
					}
					return;
				case 2:
					{
						array = text.Split((char)ExprUtility.Add((878968331), (-878968291)), (StringSplitOptions)(0));
						if (array.Length >= 2)
						{
							num = 9;
							continue;
						}
						break;
					}
					IL_01ab:
					num = 6;
					continue;
				}
				num = 7;
			}
		}
	}
}
