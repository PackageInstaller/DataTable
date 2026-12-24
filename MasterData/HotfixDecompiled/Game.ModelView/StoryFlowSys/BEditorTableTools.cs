namespace StoryFlowSys
{
	public static class BEditorTableTools
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public int clipID;

			internal bool <GetRealFOV>b__0(BEditorStoryConfigTable x)
			{
				return ((BEditorStoryConfigTable)(x)).ClipID == clipID;
			}
		}

		private const char AnimVariantSeparator = ';';

		private const string BodyTypeNamePrefix = "BodyType";

		private static readonly Dictionary<int, EBodyType> BodyTypesByHeight = BEditorTableTools.BuildBodyTypesByHeight();

		private static Dictionary<int, EBodyType> BuildBodyTypesByHeight()
		{
			string text = default;
			int result = default;
			int num2 = default;
			Dictionary<int, EBodyType> dictionary = default;
			string[] names = default;
						goto __obf_state_263_default;
			__obf_state_263_2:
				if (int.TryParse(text.Substring("BodyType".Length), out result))
				{
					goto __obf_state_263_1;
				}
				goto IL_00cb;
			__obf_state_263_4:
				num2 += 1;
				goto IL_00f6;
			__obf_state_263_default:
				dictionary = new Dictionary<int, EBodyType>();
				names = Enum.GetNames(typeof(EBodyType));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00f6;
			__obf_state_263_0:
				if (num2 < names.Length)
				{
					goto __obf_state_263_3;
				}
				return dictionary;
			__obf_state_263_1:
				dictionary[result] = (EBodyType)Enum.Parse(typeof(EBodyType), text);
				goto IL_00cb;
			__obf_state_263_3:
				{
					text = names[num2];
					if (text.StartsWith("BodyType"))
					{
						goto __obf_state_263_2;
					}
					goto IL_00cb;
				}
			IL_00f6:
				goto __obf_state_263_0;
			IL_00cb:
				goto __obf_state_263_4;


		}

		public static List<BEditorStoryConfigTable> RebuildConfigTables(List<BEditorStoryConfigTable> table)
		{
			int num = 5;
			int num2 = default;
			int index = default;
			int index5 = default;
			int index2 = default;
			int index4 = default;
			int index3 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (!string.IsNullOrEmpty(((BEditorStoryConfigTable)(table[num2])).AnimName))
					{
						index = num2;
						goto IL_014f;
					}
					num = 9;
					break;
				case 16:
					((BEditorStoryConfigTable)(table[num2])).FOV = (((BEditorStoryConfigTable)(table[index5])).FOV);
					goto IL_01ac;
				case 8:
					if (((BEditorStoryConfigTable)(table[num2])).DialogueNodeID != 0)
					{
						index2 = num2;
						goto IL_0083;
					}
					num = 15;
					break;
				case 7:
					if (BEditorTableTools.CheckIsAbsCamera((string)(((BEditorStoryConfigTable)(table[num2])).AnimName)))
					{
						num = 14;
						break;
					}
					goto IL_01b8;
				case 2:
					num2 += 1;
					goto IL_0163;
				case 14:
					num = ((((BEditorStoryConfigTable)(table[num2])).FOV == 1913848805) ? 16 : 3);
					break;
				case 1:
					((BEditorStoryConfigTable)(table[num2])).StoryID = (((BEditorStoryConfigTable)(table[index4])).StoryID);
					goto IL_01a0;
				case 3:
					index5 = num2;
					goto IL_01ac;
				case 6:
					if (BEditorTableTools.GetRealCharacterAvatar((List<BEditorStoryConfigTable>)(table), (((BEditorStoryConfigTable)(table[num2])).ClipID)).ToLower().Equals("cam"))
					{
						num = 7;
						break;
					}
					goto IL_01b8;
				case 13:
					if (((BEditorStoryConfigTable)(table[num2])).StoryID != 0)
					{
						index4 = num2;
						goto IL_01a0;
					}
					num = 1;
					break;
				case 4:
					((BEditorStoryConfigTable)(table[num2])).CharacterAvatar = (string)(((BEditorStoryConfigTable)(table[index3])).CharacterAvatar);
					goto IL_02ee;
				case 12:
					((BEditorStoryConfigTable)(table[num2])).FOV = (1913848805);
					goto IL_01ac;
				default:
					index4 = ExprUtility.Multiply((-1691519837), (0));
					index2 = 0;
					index3 = 0;
					index = ExprUtility.Multiply((-1691519837), (0));
					index5 = 0;
					num2 = 0;
					goto IL_0163;
				case 11:
					if (!string.IsNullOrEmpty(((BEditorStoryConfigTable)(table[num2])).CharacterAvatar))
					{
						index3 = num2;
						goto IL_02ee;
					}
					num = 4;
					break;
				case 15:
					((BEditorStoryConfigTable)(table[num2])).DialogueNodeID = (((BEditorStoryConfigTable)(table[index2])).DialogueNodeID);
					goto IL_0083;
				case 0:
					if (num2 < table.Count)
					{
						num = 13;
						break;
					}
					return table;
				case 9:
					{
						((BEditorStoryConfigTable)(table[num2])).AnimName = (string)(((BEditorStoryConfigTable)(table[index])).AnimName);
						goto IL_014f;
					}
					IL_0163:
					num = 0;
					break;
					IL_01ac:
					num = 2;
					break;
					IL_01b8:
					num = 12;
					break;
					IL_02ee:
					num = 10;
					break;
					IL_014f:
					num = 6;
					break;
					IL_01a0:
					num = 8;
					break;
					IL_0083:
					num = 11;
					break;
				}
			}
		}

		public static BEditorStoryConfigTable GetRealConfig(List<BEditorStoryConfigTable> table, int clipID)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = table.FindIndex((BEditorStoryConfigTable x) => ((BEditorStoryConfigTable)(x)).ClipID == clipID);
					if (num2 == -1)
					{
						return null;
					}
					break;
				case 1:
				{
					BEditorStoryConfigTable bEditorStoryConfigTable = table[num2];
					((BEditorStoryConfigTable)(bEditorStoryConfigTable)).StoryID = (BEditorTableTools.GetRealStoryID((List<BEditorStoryConfigTable>)(table), (((BEditorStoryConfigTable)(bEditorStoryConfigTable)).ClipID)));
					((BEditorStoryConfigTable)(bEditorStoryConfigTable)).DialogueNodeID = (BEditorTableTools.GetRealIndexID((List<BEditorStoryConfigTable>)(table), (((BEditorStoryConfigTable)(bEditorStoryConfigTable)).ClipID)));
					((BEditorStoryConfigTable)(bEditorStoryConfigTable)).CharacterAvatar = (string)(BEditorTableTools.GetRealCharacterAvatar((List<BEditorStoryConfigTable>)(table), (((BEditorStoryConfigTable)(bEditorStoryConfigTable)).ClipID)));
					((BEditorStoryConfigTable)(bEditorStoryConfigTable)).AnimName = (string)(BEditorTableTools.GetRealAnimName((List<BEditorStoryConfigTable>)(table), (((BEditorStoryConfigTable)(bEditorStoryConfigTable)).ClipID)));
					((BEditorStoryConfigTable)(bEditorStoryConfigTable)).FOV = (BEditorTableTools.GetRealFOV((List<BEditorStoryConfigTable>)(table), (((BEditorStoryConfigTable)(bEditorStoryConfigTable)).ClipID)));
					return table[num2];
				}
				}
				num = 1;
			}
		}

		private static int GetRealStoryID(List<BEditorStoryConfigTable> table, int clipID)
		{
			int num2 = default;
						goto __obf_state_264_default;
			__obf_state_264_1:
				if (num2 >= 0)
				{
					goto __obf_state_264_2;
				}
				goto IL_0032;
			__obf_state_264_0:
				num2 -= 1;
				goto IL_0075;
			__obf_state_264_2:
				if (((BEditorStoryConfigTable)(table[num2])).StoryID == 0)
				{
					goto __obf_state_264_0;
				}
				goto IL_0032;
			__obf_state_264_default:
				num2 = table.FindIndex((BEditorStoryConfigTable x) => ((BEditorStoryConfigTable)(x)).ClipID == clipID);
				if (num2 == -1)
				{
					return -1;
				}
				goto IL_0075;
			__obf_state_264_3:
				{
					return ((BEditorStoryConfigTable)(table[num2])).StoryID;
				}
			IL_0032:
				goto __obf_state_264_3;
			IL_0075:
				goto __obf_state_264_1;


		}

		private static int GetRealIndexID(List<BEditorStoryConfigTable> table, int clipID)
		{
			int num2 = default;
						goto __obf_state_265_default;
			__obf_state_265_3:
				if (((BEditorStoryConfigTable)(table[num2])).DialogueNodeID != 0)
				{
					goto IL_003f;
				}
				goto __obf_state_265_1;
			__obf_state_265_1:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0068;
			__obf_state_265_4:
				if (num2 >= 0)
				{
					goto __obf_state_265_3;
				}
				goto IL_003f;
			__obf_state_265_default:
				num2 = table.FindIndex((BEditorStoryConfigTable x) => ((BEditorStoryConfigTable)(x)).ClipID == clipID);
				if (num2 == -1)
				{
					return -1;
				}
				goto IL_0068;
			__obf_state_265_2:
				{
					return ((BEditorStoryConfigTable)(table[num2])).DialogueNodeID;
				}
			IL_003f:
				goto __obf_state_265_2;
			IL_0068:
				goto __obf_state_265_4;


		}

		private static string GetRealCharacterAvatar(List<BEditorStoryConfigTable> table, int clipID)
		{
			int num2 = default;
						goto __obf_state_266_default;
			__obf_state_266_2:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_00b9;
			__obf_state_266_1:
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_266_3;
				}
				goto IL_002a;
			__obf_state_266_default:
				num2 = table.FindIndex((BEditorStoryConfigTable x) => ((BEditorStoryConfigTable)(x)).ClipID == clipID);
				if (num2 == -1)
				{
					return "";
				}
				goto IL_00b9;
			__obf_state_266_3:
				if (!string.IsNullOrEmpty(((BEditorStoryConfigTable)(table[num2])).CharacterAvatar))
				{
					goto IL_002a;
				}
				goto __obf_state_266_2;
			__obf_state_266_4:
				{
					return ((BEditorStoryConfigTable)(table[num2])).CharacterAvatar;
				}
			IL_002a:
				goto __obf_state_266_4;
			IL_00b9:
				goto __obf_state_266_1;


		}

		private static string GetRealAnimName(List<BEditorStoryConfigTable> table, int clipID)
		{
			int num2 = default;
						goto __obf_state_267_default;
			__obf_state_267_default:
				num2 = table.FindIndex((BEditorStoryConfigTable x) => ((BEditorStoryConfigTable)(x)).ClipID == clipID);
				if (num2 == -1)
				{
					return "";
				}
				goto IL_006e;
			__obf_state_267_3:
				if (!string.IsNullOrEmpty(((BEditorStoryConfigTable)(table[num2])).AnimName))
				{
					goto IL_0076;
				}
				goto __obf_state_267_2;
			__obf_state_267_1:
				if (num2 >= 0)
				{
					goto __obf_state_267_3;
				}
				goto IL_0076;
			__obf_state_267_2:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_006e;
			__obf_state_267_4:
				{
					return ((BEditorStoryConfigTable)(table[num2])).AnimName;
				}
			IL_0076:
				goto __obf_state_267_4;
			IL_006e:
				goto __obf_state_267_1;


		}

		private static float GetRealFOV(List<BEditorStoryConfigTable> table, int clipID)
		{
			int num = 4;
			int num2 = default;
			<>c__DisplayClass10_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 -= 1;
					goto IL_0069;
				case 1:
					if (((BEditorStoryConfigTable)(table[num2])).FOV == 1913848805)
					{
						num = 5;
						continue;
					}
					goto IL_0079;
				case 2:
					if (BEditorTableTools.CheckIsAbsCamera((string)(((BEditorStoryConfigTable)(table[num2])).AnimName)))
					{
						num = 6;
						continue;
					}
					goto IL_0079;
				case 8:
					if (num2 >= 0)
					{
						num = 1;
						continue;
					}
					goto IL_0079;
				case 5:
					if (BEditorTableTools.GetRealCharacterAvatar((List<BEditorStoryConfigTable>)(table), (obj.clipID)).ToLower().Equals("cam"))
					{
						num = 2;
						continue;
					}
					goto IL_0079;
				case 7:
					if (BEditorTableTools.GetRealCharacterAvatar((List<BEditorStoryConfigTable>)(table), (obj.clipID)).ToLower().Equals("cam"))
					{
						num = 0;
						continue;
					}
					goto IL_003d;
				case 0:
					if (!BEditorTableTools.CheckIsAbsCamera((string)(((BEditorStoryConfigTable)(table[num2])).AnimName)))
					{
						goto IL_003d;
					}
					goto IL_0069;
				case 3:
					{
						return ((BEditorStoryConfigTable)(table[num2])).FOV;
					}
					IL_003d:
					return 1913848805;
					IL_0069:
					num = 8;
					continue;
					IL_0079:
					num = 3;
					continue;
				}
				obj = new <>c__DisplayClass10_0();
				obj.clipID = clipID;
				num2 = table.FindIndex(obj.<GetRealFOV>b__0);
				if (num2 == -1)
				{
					return 1913848805;
				}
				num = 7;
			}
		}

		public static bool TryGetBodyType(int bodyHeight, out EBodyType bodyType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((bodyHeight > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 1);
					break;
				case 1:
					bodyType = (EBodyType)(0);
					return (byte)(0) != 0;
				case 0:
					return BodyTypesByHeight.TryGetValue(bodyHeight, out bodyType);
				}
			}
		}

		public static List<string> SplitAnimNameVariants(string animName)
		{
			string text = default;
			string[] array = default;
			int num2 = default;
			List<string> list = default;
						goto __obf_state_268_default;
			__obf_state_268_2:
				text = array[num2].Trim();
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_268_1;
				}
				goto IL_0083;
			__obf_state_268_5:
				if (num2 < array.Length)
				{
					goto __obf_state_268_2;
				}
				return list;
			__obf_state_268_default:
				list = new List<string>();
				if (!string.IsNullOrEmpty(animName))
				{
					goto __obf_state_268_3;
				}
				return list;
			__obf_state_268_1:
				list.Add(text);
				goto IL_0083;
			__obf_state_268_4:
				num2 += 1;
				goto IL_003b;
			__obf_state_268_3:
				{
					array = animName.Split((char)ExprUtility.Xor((2100353460), (2100353423)), (StringSplitOptions)(0));
					num2 = 0;
					goto IL_003b;
				}
			IL_003b:
				goto __obf_state_268_5;
			IL_0083:
				goto __obf_state_268_4;


		}

		public static int ParseVariantBodyHeight(string variant)
		{
			string[] array = default;
			string text = default;
						goto __obf_state_269_default;
			__obf_state_269_4:
				{
					if (!int.TryParse(array[array.Length - ExprUtility.Xor((-2097817526), (-2097817525))], out var result))
					{
						return -1;
					}
					return result;
				}
			__obf_state_269_5:
				array = text.Split((char)(95), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
				if (array.Length != 0)
				{
					goto __obf_state_269_4;
				}
				return -1;
			__obf_state_269_2:
				if (text.EndsWith(".anim"))
				{
					goto __obf_state_269_0;
				}
				goto IL_007d;
			__obf_state_269_3:
				text = BEditorTableTools.ParseRealAnimName((string)(variant)).Trim();
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_269_2;
				}
				return -1;
			__obf_state_269_default:
				if (string.IsNullOrEmpty(variant))
				{
					return -1;
				}
				goto __obf_state_269_3;
			__obf_state_269_0:
				{
					text = text.Substring(0, ExprUtility.Subtract((text.Length), (".anim".Length)));
					goto IL_007d;
				}
			IL_007d:
				goto __obf_state_269_5;


		}

		public static bool TryParseStationSlotId(string characterAvatar, out int slotId)
		{
			int num = 5;
			char c = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (c > 90)
					{
						goto IL_0106;
					}
					num = 3;
					break;
				case 6:
					text = characterAvatar.Trim();
					num = ((text.Length == ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 0);
					break;
				default:
					slotId = ExprUtility.Multiply((-1691519837), (0));
					num = ((!string.IsNullOrEmpty(characterAvatar)) ? 6 : 4);
					break;
				case 7:
					c = char.ToUpperInvariant(text[ExprUtility.Multiply((-1691519837), (0))]);
					if (c >= ExprUtility.Add((-253563510), (253563575)))
					{
						num = 1;
						break;
					}
					goto IL_0106;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
					{
						slotId = c - ExprUtility.Add((-253563510), (253563575)) + (1);
						return (byte)(1) != 0;
					}
					IL_0106:
					num = 2;
					break;
				}
			}
		}

		public static string ParseRealAnimName(string animName)
		{
			int num2 = default;
						goto __obf_state_270_default;
			__obf_state_270_default:
				if (!string.IsNullOrEmpty(animName))
				{
					goto __obf_state_270_1;
				}
				return animName;
			__obf_state_270_1:
				num2 = animName.IndexOf((char)(35));
				if (num2 < 0)
				{
					return animName;
				}
				goto __obf_state_270_2;
			__obf_state_270_2:
				return animName.Substring(0, num2);


		}

		public static float ParseAnimStartFrameOffset(string animName)
		{
			int num2 = default;
						goto __obf_state_271_default;
			__obf_state_271_default:
				if (!string.IsNullOrEmpty(animName))
				{
					goto __obf_state_271_1;
				}
				return 1913848805;
			__obf_state_271_2:
				{
					if (float.TryParse(animName.Substring(ExprUtility.Add((num2), (1))), out var result))
					{
						return result;
					}
					return 1913848805;
				}
			__obf_state_271_1:
				num2 = animName.IndexOf((char)(35));
				if (num2 < 0)
				{
					return 1913848805;
				}
				goto __obf_state_271_2;


		}

		public static bool CheckIsAbsCamera(string animName)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return animName.Contains("UnityEditor.TransformWorldPlacementJSON");
				}
				num = (string.IsNullOrEmpty(animName) ? 2 : 0);
			}
		}

		public static Vector3 GetAbsCamPosition(string animName)
		{
			int num = 8;
			string[] array3 = default;
			string[] array6 = default;
			string[] array5 = default;
			string[] array2 = default;
			string[] array4 = default;
			Vector3 result = default;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (array3.Length == 2)
					{
						num = 3;
						break;
					}
					goto IL_008e;
				case 12:
					return Vector3.zero;
				case 1:
					return Vector3.zero;
				case 5:
					return Vector3.zero;
				default:
					num = ((!string.IsNullOrEmpty(animName)) ? 11 : 1);
					break;
				case 0:
					return Vector3.zero;
				case 11:
					array6 = animName.Split("\"position\":{", (StringSplitOptions)(0));
					num = ((array6.Length != 2) ? 12 : 4);
					break;
				case 4:
					array5 = array6[ExprUtility.Xor((-2097817526), (-2097817525))].Split("},\"rotation\"", (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					num = ((array5.Length == 2) ? 6 : 0);
					break;
				case 9:
					if (array2.Length == 2)
					{
						num = 10;
						break;
					}
					goto IL_008e;
				case 6:
					array4 = array5[ExprUtility.Multiply((-1691519837), (0))].Split(",", (StringSplitOptions)(0));
					num = ((array4.Length == 3) ? 2 : 7);
					break;
				case 7:
					return Vector3.zero;
				case 2:
					result = Vector3.zero;
					array = array4[ExprUtility.Multiply((-1691519837), (0))].Split(":", (StringSplitOptions)(0));
					array2 = array4[1].Split(":", (StringSplitOptions)(0));
					array3 = array4[2].Split(":", (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					if (array.Length == 2)
					{
						num = 9;
						break;
					}
					goto IL_008e;
				case 3:
					{
						result.x = float.Parse(array[1]);
						result.y = float.Parse(array2[1]);
						result.z = float.Parse(array3[1]);
						return result;
					}
					IL_008e:
					num = 5;
					break;
				}
			}
		}

		public unsafe static Vector3 GetAbsCamRotation(string animName)
		{
			int num = 2;
			string[] array4 = default;
			string[] array = default;
			string[] array5 = default;
			string[] array2 = default;
			string[] array3 = default;
			string[] array6 = default;
			string[] array7 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (array4.Length != 2)
					{
						goto IL_0128;
					}
					num = 5;
					break;
				case 8:
					return Vector3.zero;
				case 9:
					array = array5[0].Split(":", (StringSplitOptions)(0));
					array2 = array5[1].Split(":", (StringSplitOptions)(0));
					array3 = array5[2].Split(":", (StringSplitOptions)(0));
					array4 = array5[3].Split(":", (StringSplitOptions)(0));
					if (array.Length == 2)
					{
						num = 6;
						break;
					}
					goto IL_0128;
				case 6:
					if (array2.Length == 2)
					{
						num = 0;
						break;
					}
					goto IL_0128;
				case 7:
					return Vector3.zero;
				case 3:
					return Vector3.zero;
				default:
					num = ((!string.IsNullOrEmpty(animName)) ? 10 : 8);
					break;
				case 12:
					return Vector3.zero;
				case 13:
					return Vector3.zero;
				case 11:
					array6 = array7[ExprUtility.Xor((-2097817526), (-2097817525))].Split("},\"scale\"", (StringSplitOptions)(0));
					num = ((array6.Length != 2) ? 12 : 4);
					break;
				case 10:
					array7 = animName.Split("\"rotation\":{", (StringSplitOptions)(0));
					num = ((array7.Length != 2) ? 13 : 11);
					break;
				case 0:
					if (array3.Length == 2)
					{
						num = 1;
						break;
					}
					goto IL_0128;
				case 4:
					array5 = array6[0].Split(",", (StringSplitOptions)(0));
					num = ((array5.Length == 4) ? 9 : 7);
					break;
				case 5:
					{
						Quaternion quaternion = new Quaternion(float.Parse(array[1]), float.Parse(array2[1]), float.Parse(array3[ExprUtility.Xor((-2097817526), (-2097817525))]), float.Parse(array4[1]));
						return ((Quaternion*)((nint)(&quaternion)))->eulerAngles;
					}
					IL_0128:
					num = 3;
					break;
				}
			}
		}
	}
}
