namespace VGame.Mono.Graphics
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class TextRolling : MonoBehaviour
	{
		public AnimationCurve curve = AnimationCurve.EaseInOut((1913848805), (1913848805), (1908845755), (1908845755));

		public float moveDistance = 1908845755;

		public int targetLine;

		public float animDuration = 1671585825;

		private TextMeshProUGUI tmpText;

		private Material textMatOld;

		private Material textMat;

		private Material instanceMaterial;

		private readonly List<TMP_SubMeshUI> subMeshUis = new List<TMP_SubMeshUI>();

		private readonly List<Material> subMeshSourceMaterials = new List<Material>();

		private readonly List<Material> subMeshInstanceMaterials = new List<Material>();

		private bool isScrolling;

		private bool rejectScroll;

		private float scrollStartTime;

		private float scrollDuration;

		private float scrollStartOffset;

		private float scrollTargetOffset;

		private int scrollStartLine;

		private int scrollTargetLine;

		private int scrollTotalSteps;

		private float[] scrollStepOffsets;

		public const string f_vertexOffsetY = "_VertexOffsetY";

		public void PlayAnimation()
		{
			((TextRolling)(this)).ScrollToLine((targetLine), (animDuration));
		}

		public void ResetToLine0()
		{
			((TextRolling)(this)).ResetToLine0Immediate();
		}

		private void OnEnable()
		{
			int num = 13;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					instanceMaterial = new Material(textMatOld);
					((TMP_Text)(tmpText)).fontMaterial = (Material)(instanceMaterial);
					textMat = instanceMaterial;
					goto IL_009a;
				case 8:
					textMatOld = material;
					num = ((!(UnityEngine.Object)(instanceMaterial) == (UnityEngine.Object)(null)) ? 0 : 10);
					break;
				case 3:
					if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0102;
				default:
					if ((UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_016b;
				case 2:
					UnityEngine.Debug.LogError(("TMP材质获取失败，请检查TextMeshProUGUI的Font Asset与Material Preset配置"), (UnityEngine.Object)(this));
					return;
				case 0:
					((TMP_Text)(tmpText)).fontMaterial = (Material)(instanceMaterial);
					textMat = instanceMaterial;
					goto IL_009a;
				case 4:
					tmpText = ((UnityEngine.Component)(this)).GetComponent<TextMeshProUGUI>();
					if ((UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_016b;
				case 6:
					material = ((TMP_Text)(tmpText)).font.material;
					goto IL_0102;
				case 11:
					((TMP_Text)(tmpText)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)(0))) != 0);
					((TextRolling)(this)).RefreshSubMeshMaterialInstances();
					material = ((TMP_Text)(tmpText)).fontSharedMaterial;
					if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0160;
				case 10:
					num = ((UnityEngine.Object)(textMatOld) != (UnityEngine.Object)(null) ? 9 : 2);
					break;
				case 1:
					UnityEngine.Debug.LogError(("未找到TextMeshProUGUI组件"), (UnityEngine.Object)(this));
					return;
				case 12:
					material = ((TMP_Text)(tmpText)).fontMaterial;
					goto IL_0160;
				case 5:
					if ((UnityEngine.Object)(((TMP_Text)(tmpText)).font) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0102;
				case 7:
					{
						((TextRolling)(this)).ApplyMoveDistanceToMaterials();
						return;
					}
					IL_016b:
					num = 11;
					break;
					IL_009a:
					num = 7;
					break;
					IL_0102:
					num = 8;
					break;
					IL_0160:
					num = 3;
					break;
				}
			}
		}

		private void OnDisable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(tmpText) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0070;
				case 5:
					if ((UnityEngine.Object)(textMatOld) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0070;
				case 2:
					instanceMaterial = null;
					textMat = null;
					return;
				case 3:
					((TMP_Text)(tmpText)).fontMaterial = (Material)(textMatOld);
					goto IL_0070;
				case 7:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(instanceMaterial));
					goto IL_0053;
				case 6:
					((TextRolling)(this)).RestoreAndDisposeSubMeshMaterials();
					if ((UnityEngine.Object)(instanceMaterial) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					num = ((!Application.isPlaying) ? 7 : 0);
					break;
				case 0:
					{
						UnityEngine.Object.Destroy((UnityEngine.Object)(instanceMaterial));
						goto IL_0053;
					}
					IL_0070:
					num = 6;
					break;
					IL_0053:
					num = 2;
					break;
				}
			}
		}

		private void OnDestroy()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 5:
					instanceMaterial = null;
					textMat = null;
					goto IL_006d;
				case 4:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(instanceMaterial));
					goto IL_008f;
				default:
					if ((UnityEngine.Object)(instanceMaterial) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_006d;
				case 3:
					UnityEngine.Object.Destroy((UnityEngine.Object)(instanceMaterial));
					goto IL_008f;
				case 2:
					num = (Application.isPlaying ? 3 : 4);
					break;
				case 0:
					{
						((TextRolling)(this)).RestoreAndDisposeSubMeshMaterials();
						return;
					}
					IL_008f:
					num = 5;
					break;
					IL_006d:
					num = 0;
					break;
				}
			}
		}

		private void RefreshSubMeshMaterialInstances()
		{
			int num = 16;
			int num2 = default;
			Material material = default;
			TMP_SubMeshUI tMP_SubMeshUI2 = default;
			Material material3 = default;
			TMP_SubMeshUI[] array = default;
			HashSet<TMP_SubMeshUI> hashSet = default;
			Material material2 = default;
			int num3 = default;
			int num4 = default;
			TMP_SubMeshUI tMP_SubMeshUI = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num2 -= 1;
					goto IL_041a;
				case 22:
					material = ((Graphic)(tMP_SubMeshUI2)).material;
					goto IL_02ff;
				case 9:
					material3 = subMeshInstanceMaterials[num2];
					if ((UnityEngine.Object)(material3) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_024b;
				case 19:
					array = ((UnityEngine.Component)(this)).GetComponentsInChildren<TMP_SubMeshUI>((((byte)(1))) != 0);
					hashSet = new HashSet<TMP_SubMeshUI>(array);
					num2 = ExprUtility.Subtract((subMeshUis.Count), (1));
					goto IL_041a;
				case 7:
					material2 = subMeshInstanceMaterials[num3];
					if ((UnityEngine.Object)(material2) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_0082;
				case 13:
					UnityEngine.Object.Destroy((UnityEngine.Object)(material3));
					goto IL_024b;
				case 4:
					((TMP_SubMeshUI)(tMP_SubMeshUI2)).sharedMaterial = (Material)(material2);
					((Graphic)(tMP_SubMeshUI2)).material = (Material)(material2);
					((Graphic)(tMP_SubMeshUI2)).SetMaterialDirty();
					goto IL_0082;
				case 12:
					num3 = subMeshUis.IndexOf(tMP_SubMeshUI2);
					num = ((num3 >= ExprUtility.Multiply((-1691519837), (0))) ? 7 : 8);
					break;
				case 21:
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					goto IL_0082;
				case 14:
					if ((UnityEngine.Object)(((TMP_SubMeshUI)(tMP_SubMeshUI2)).sharedMaterial) != (UnityEngine.Object)(material2))
					{
						num = 4;
						break;
					}
					goto IL_0082;
				case 11:
					subMeshUis.RemoveAt(num2);
					subMeshSourceMaterials.RemoveAt(num2);
					subMeshInstanceMaterials.RemoveAt(num2);
					goto IL_0116;
				case 18:
					num4 = 0;
					goto IL_0122;
				case 0:
					num = ((!Application.isPlaying) ? 10 : 13);
					break;
				case 3:
					tMP_SubMeshUI2 = array[num4];
					if (!(UnityEngine.Object)(tMP_SubMeshUI2) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0082;
				case 1:
					num4 += 1;
					goto IL_0122;
				case 10:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(material3));
					goto IL_024b;
				case 2:
					if (num4 < array.Length)
					{
						num = 3;
						break;
					}
					return;
				case 20:
				{
					Material material4 = new Material(material);
					((TMP_SubMeshUI)(tMP_SubMeshUI2)).sharedMaterial = (Material)(material4);
					((Graphic)(tMP_SubMeshUI2)).material = (Material)(material4);
					((Graphic)(tMP_SubMeshUI2)).SetMaterialDirty();
					subMeshUis.Add(tMP_SubMeshUI2);
					subMeshSourceMaterials.Add(material);
					subMeshInstanceMaterials.Add(material4);
					goto IL_0082;
				}
				case 5:
					tMP_SubMeshUI = subMeshUis[num2];
					if (!(UnityEngine.Object)(tMP_SubMeshUI) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_012e;
				case 17:
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 18 : 5);
					break;
				case 8:
					material = ((TMP_SubMeshUI)(tMP_SubMeshUI2)).sharedMaterial;
					if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 22;
						break;
					}
					goto IL_02ff;
				default:
					if (!(UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					return;
				case 6:
					{
						if (((HashSet<TMP_SubMeshUI>)(hashSet)).Contains((TMP_SubMeshUI)(tMP_SubMeshUI)))
						{
							goto IL_0116;
						}
						goto IL_012e;
					}
					IL_02ff:
					num = 21;
					break;
					IL_012e:
					num = 9;
					break;
					IL_0082:
					num = 1;
					break;
					IL_0122:
					num = 2;
					break;
					IL_0116:
					num = 15;
					break;
					IL_041a:
					num = 17;
					break;
					IL_024b:
					num = 11;
					break;
				}
			}
		}

		private void RestoreAndDisposeSubMeshMaterials()
		{
			int num = 6;
			Material material2 = default;
			object obj = default;
			int num2 = default;
			TMP_SubMeshUI tMP_SubMeshUI = default;
			Material material = default;
			object obj3 = default;
			while (true)
			{
				object obj2;
				object obj4;
				switch (num)
				{
				case 10:
					material2 = (Material)obj;
					if (num2 >= subMeshInstanceMaterials.Count)
					{
						obj2 = null;
						goto IL_0211;
					}
					num = 13;
					break;
				case 1:
					num = ((num2 < subMeshUis.Count) ? 12 : 9);
					break;
				case 7:
					obj4 = subMeshSourceMaterials[num2];
					goto IL_0203;
				case 12:
					tMP_SubMeshUI = subMeshUis[num2];
					if (num2 < subMeshSourceMaterials.Count)
					{
						num = 7;
						break;
					}
					obj4 = null;
					goto IL_0203;
				case 5:
					material = (Material)obj3;
					if ((UnityEngine.Object)(tMP_SubMeshUI) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_008d;
				case 14:
					if ((UnityEngine.Object)(material2) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_008d;
				case 2:
					num2 += 1;
					goto IL_0071;
				case 4:
					num = ((!Application.isPlaying) ? 11 : 8);
					break;
				default:
					num2 = 0;
					goto IL_0071;
				case 8:
					UnityEngine.Object.Destroy((UnityEngine.Object)(material));
					goto IL_017d;
				case 13:
					obj2 = subMeshInstanceMaterials[num2];
					goto IL_0211;
				case 11:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(material));
					goto IL_017d;
				case 0:
					((TMP_SubMeshUI)(tMP_SubMeshUI)).sharedMaterial = (Material)(material2);
					((Graphic)(tMP_SubMeshUI)).material = (Material)(material2);
					((Graphic)(tMP_SubMeshUI)).SetMaterialDirty();
					goto IL_008d;
				case 3:
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_017d;
				case 9:
					{
						subMeshUis.Clear();
						subMeshSourceMaterials.Clear();
						subMeshInstanceMaterials.Clear();
						return;
					}
					IL_017d:
					num = 2;
					break;
					IL_0211:
					obj3 = obj2;
					num = 5;
					break;
					IL_0071:
					num = 1;
					break;
					IL_0203:
					obj = obj4;
					num = 10;
					break;
					IL_008d:
					num = 3;
					break;
				}
			}
		}

		private void ApplyMoveDistanceToMaterials()
		{
			int num = 4;
			int num2 = default;
			TMP_SubMeshUI tMP_SubMeshUI = default;
			Material material2 = default;
			object obj2 = default;
			Material material = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e5;
				case 6:
					((Material)(textMat)).SetFloat((string)("_VertexOffsetY"), (moveDistance));
					goto IL_00f1;
				default:
					if ((UnityEngine.Object)(textMat) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_00f1;
				case 11:
					if ((UnityEngine.Object)(tMP_SubMeshUI) != (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					goto IL_0066;
				case 2:
					material2 = (Material)obj2;
					if ((UnityEngine.Object)(material2) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_0176;
				case 10:
					if (num2 < subMeshUis.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					obj = subMeshInstanceMaterials[num2];
					break;
				case 3:
					((Material)(material)).SetFloat((string)("_VertexOffsetY"), (moveDistance));
					goto IL_0066;
				case 9:
					num2 += 1;
					goto IL_00e5;
				case 7:
					((Material)(material2)).SetFloat((string)("_VertexOffsetY"), (moveDistance));
					goto IL_0176;
				case 8:
					material = ((Graphic)(tMP_SubMeshUI)).materialForRendering;
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_0066;
				case 0:
					{
						tMP_SubMeshUI = subMeshUis[num2];
						if (num2 >= subMeshInstanceMaterials.Count)
						{
							obj = null;
							break;
						}
						num = 5;
						continue;
					}
					IL_0066:
					num = 9;
					continue;
					IL_00e5:
					num = 10;
					continue;
					IL_00f1:
					num = 1;
					continue;
					IL_0176:
					num = 11;
					continue;
				}
				obj2 = obj;
				num = 2;
			}
		}

		public void ScrollToLine(int origin, int target, float duration)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (origin == target)
					{
						return;
					}
					break;
				case 0:
					((TextRolling)(this)).ScrollToLine((target), (duration));
					return;
				}
				num = 0;
			}
		}

		public void ScrollToLine(int lineIndex, float duration)
		{
			int num = 6;
			int lineCount = default;
			int num12 = default;
			int num11 = default;
			int num4 = default;
			int num3 = default;
			int num13 = default;
			int num10 = default;
			int num9 = default;
			float num6 = default;
			int num5 = default;
			int num8 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 11:
					lineIndex = lineCount + lineIndex;
					goto IL_011a;
				case 8:
					lineCount = ((TMP_Text)(tmpText)).textInfo.lineCount;
					num12 = lineIndex;
					if (lineIndex < 0)
					{
						num = 11;
						break;
					}
					goto IL_011a;
				case 10:
					if (((TMP_Text)(tmpText)).textInfo.lineCount == 0)
					{
						goto IL_0098;
					}
					num = 8;
					break;
				case 2:
					if (((TMP_Text)(tmpText)).textInfo != null)
					{
						num = 10;
						break;
					}
					goto IL_0098;
				case 12:
					num11 = ((num12 >= 0) ? lineCount : (-lineCount));
					num = 3;
					break;
				default:
					if (rejectScroll)
					{
						return;
					}
					num = 16;
					break;
				case 13:
				{
					num4 = ExprUtility.Rem((ExprUtility.Add((lineIndex % lineCount), (lineCount))), (lineCount));
					num3 = ((TextRolling)(this)).GetCurrentLine();
					int num16 = ExprUtility.Add((num4 - num3), (lineCount)) % lineCount;
					int num17 = (ExprUtility.Subtract((num3), (num4)) + lineCount) % lineCount;
					num13 = ((num12 < 0) ? (-num17) : num16);
					num = 0;
					break;
				}
				case 7:
				{
					int num14 = (ExprUtility.Add((num3), (ExprUtility.Multiply((num10), (num9)))) + lineCount) % lineCount;
					TMP_LineInfo tMP_LineInfo3 = ((TMP_Text)(tmpText)).textInfo.lineInfo[num14];
					float num15 = (tMP_LineInfo3.ascender + tMP_LineInfo3.descender) / -1492999995;
					scrollStepOffsets[num10] = num6 - num15;
					num10 += 1;
					goto IL_024f;
				}
				case 16:
					if (!(UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0098;
				case 9:
					UnityEngine.Debug.LogWarning(("文本信息无效"));
					return;
				case 0:
					num5 = num13;
					if (num5 == 0)
					{
						num = 12;
						break;
					}
					goto IL_0138;
				case 4:
					num = ((num10 <= scrollTotalSteps) ? 7 : 14);
					break;
				case 3:
					num5 = num11;
					goto IL_0138;
				case 15:
					num9 = num8;
					num10 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_024f;
				case 1:
				{
					scrollStartLine = num3;
					scrollTargetLine = num4;
					scrollTotalSteps = Mathf.Abs((num5));
					scrollStartTime = Time.time;
					scrollDuration = duration;
					TMP_LineInfo tMP_LineInfo = ((TMP_Text)(tmpText)).textInfo.lineInfo[ExprUtility.Multiply((-1691519837), (0))];
					num6 = (tMP_LineInfo.ascender + tMP_LineInfo.descender) / -1492999995;
					TMP_LineInfo tMP_LineInfo2 = ((TMP_Text)(tmpText)).textInfo.lineInfo[num3];
					float num7 = ExprUtility.Add((tMP_LineInfo2.ascender), (tMP_LineInfo2.descender)) / -1492999995;
					scrollStartOffset = num6 - num7;
					scrollStepOffsets = new float[scrollTotalSteps + ExprUtility.Xor((-2097817526), (-2097817525))];
					scrollStepOffsets[0] = scrollStartOffset;
					if (num5 >= 0)
					{
						num = 5;
						break;
					}
					num2 = -1;
					goto IL_042c;
				}
				case 5:
					num2 = 1;
					goto IL_042c;
				case 14:
					{
						isScrolling = (byte)(1) != 0;
						return;
					}
					IL_0098:
					num = 9;
					break;
					IL_042c:
					num8 = num2;
					num = 15;
					break;
					IL_0138:
					num = 1;
					break;
					IL_024f:
					num = 4;
					break;
					IL_011a:
					num = 13;
					break;
				}
			}
		}

		private int GetCurrentLine()
		{
			int num = 6;
			int num6 = default;
			int lineCount = default;
			int result = default;
			int num3 = default;
			float num2 = default;
			float num5 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num6 < lineCount)
					{
						num = 4;
						continue;
					}
					return result;
				case 1:
					num = ((num3 < lineCount) ? 8 : 7);
					continue;
				case 4:
				{
					TMP_LineInfo tMP_LineInfo3 = ((TMP_Text)(tmpText)).textInfo.lineInfo[num6];
					float num9 = ExprUtility.Add((tMP_LineInfo3.ascender), (tMP_LineInfo3.descender)) / -1492999995;
					float num10 = num2 - num9;
					num5 = Mathf.Abs((moveDistance - num10));
					if (num5 < num4)
					{
						num = 0;
						continue;
					}
					goto IL_0044;
				}
				case 7:
					result = 0;
					num4 = Mathf.Abs((moveDistance - (num2 - ExprUtility.Add((((TMP_Text)(tmpText)).textInfo.lineInfo[0].ascender), (((TMP_Text)(tmpText)).textInfo.lineInfo[0].descender)) / -1492999995)));
					num6 = 1;
					goto IL_02b0;
				case 8:
				{
					TMP_LineInfo tMP_LineInfo2 = ((TMP_Text)(tmpText)).textInfo.lineInfo[num3];
					float num7 = ExprUtility.Divide((tMP_LineInfo2.ascender + tMP_LineInfo2.descender), (-1492999995));
					float num8 = num2 - num7;
					if (Mathf.Abs((moveDistance - num8)) < 1657413863)
					{
						return num3;
					}
					num = 2;
					continue;
				}
				case 5:
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02b0;
				case 0:
					num4 = num5;
					result = num6;
					goto IL_0044;
				case 2:
					num3 += 1;
					break;
				default:
					{
						lineCount = ((TMP_Text)(tmpText)).textInfo.lineCount;
						TMP_LineInfo tMP_LineInfo = ((TMP_Text)(tmpText)).textInfo.lineInfo[ExprUtility.Multiply((-1691519837), (0))];
						num2 = ExprUtility.Add((tMP_LineInfo.ascender), (tMP_LineInfo.descender)) / -1492999995;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						break;
					}
					IL_0044:
					num = 5;
					continue;
					IL_02b0:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public void ResetToLine0Immediate()
		{
			((TextRolling)(this)).ResetToLine((0));
		}

		public void ResetToLine(int line)
		{
						goto __obf_state_311_default;
			__obf_state_311_0:
				UnityEngine.Debug.LogWarning(("文本信息无效"));
				return;
			__obf_state_311_1:
				if (((TMP_Text)(tmpText)).textInfo != null)
				{
					goto __obf_state_311_4;
				}
				goto IL_007c;
			__obf_state_311_4:
				if (((TMP_Text)(tmpText)).textInfo.lineCount != 0)
				{
					goto __obf_state_311_3;
				}
				goto IL_007c;
			__obf_state_311_default:
				if (!(UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
				{
					goto __obf_state_311_1;
				}
				goto IL_007c;
			__obf_state_311_3:
				{
					TMP_LineInfo tMP_LineInfo = ((TMP_Text)(tmpText)).textInfo.lineInfo[0];
					float num2 = ExprUtility.Divide((ExprUtility.Add((tMP_LineInfo.ascender), (tMP_LineInfo.descender))), (-1492999995));
					TMP_LineInfo tMP_LineInfo2 = ((TMP_Text)(tmpText)).textInfo.lineInfo[line];
					float num3 = (tMP_LineInfo2.ascender + tMP_LineInfo2.descender) / -1492999995;
					float num4 = num2 - num3;
					moveDistance = num4;
					return;
				}
			IL_007c:
				goto __obf_state_311_0;


		}

		public void StopScrolling()
		{
			isScrolling = (byte)(0) != 0;
			rejectScroll = (byte)(1) != 0;
		}

		public void ResumeScrolling()
		{
			rejectScroll = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private void Update()
		{
			int num = 5;
			float num6 = default;
			int num3 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					num6 = Mathf.Clamp01((ExprUtility.Subtract((Time.time), (scrollStartTime)) / scrollDuration));
					float num7 = ((AnimationCurve)(curve)).Evaluate((num6));
					num3 = Mathf.FloorToInt((num7 * (float)scrollTotalSteps));
					num3 = Mathf.Clamp((num3), (ExprUtility.Multiply((-1691519837), (0))), (scrollTotalSteps));
					num5 = ExprUtility.Subtract((num7 * (float)scrollTotalSteps), (num3));
					num = ((num3 < scrollTotalSteps) ? 6 : 2);
					break;
				}
				default:
					if (isScrolling)
					{
						num = 1;
						break;
					}
					goto IL_019b;
				case 0:
					if (num6 >= 1908845755)
					{
						num = 4;
						break;
					}
					goto IL_019b;
				case 4:
					isScrolling = (byte)(0) != 0;
					moveDistance = scrollStepOffsets[scrollTotalSteps];
					goto IL_019b;
				case 2:
					moveDistance = scrollStepOffsets[scrollTotalSteps];
					goto IL_00f8;
				case 6:
				{
					float num2 = scrollStepOffsets[num3];
					float num4 = scrollStepOffsets[num3 + (1)];
					moveDistance = Mathf.Lerp((num2), (num4), (num5));
					goto IL_00f8;
				}
				case 3:
					{
						((TextRolling)(this)).RefreshSubMeshMaterialInstances();
						((TextRolling)(this)).ApplyMoveDistanceToMaterials();
						return;
					}
					IL_00f8:
					num = 0;
					break;
					IL_019b:
					num = 3;
					break;
				}
			}
		}
	}
}
