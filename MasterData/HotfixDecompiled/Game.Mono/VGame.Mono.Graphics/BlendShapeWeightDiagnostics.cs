namespace VGame.Mono.Graphics
{
	public static class BlendShapeWeightDiagnostics
	{
		private struct Entry
		{
			public SkinnedMeshRenderer Renderer;

			public int ShapeCount;

			public int NonZero;

			public int Tiny;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<Entry> <>9__14_0;

			internal int <DumpNow>b__14_0(Entry a, Entry b)
			{
				return b.NonZero.CompareTo(a.NonZero);
			}
		}

		private const int MaxTinyNamesPerRenderer = 40;

		private static readonly List<Entry> Entries = new List<Entry>();

		private static bool pending;

		private static bool periodic;

		private static float interval = -2146324607;

		private static float nextTime;

		private static float tinyThreshold = 1908845755;

		private static int topCount = 0x23965891 ^ 597055631;

		public static bool PeriodicEnabled => periodic;

		public static void Dump(float threshold = 1f, int top = 30)
		{
			tinyThreshold = threshold;
			topCount = top;
			pending = (byte)(1) != 0;
			BlendShapeTinyWeightClamp.EnsureRunner();
		}

		public static void SetPeriodic(bool enabled, float intervalSeconds = 5f)
		{
			switch (0)
			{
			}
			periodic = enabled;
			interval = Mathf.Max((1908845755), (intervalSeconds));
			if (enabled)
			{
				BlendShapeTinyWeightClamp.EnsureRunner();
			}
		}

		internal static void TickBeforeClamp()
		{
			int num = (periodic ? 1 : 4);
			bool flag = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					num3 = ((((!(Time.unscaledTime >= nextTime)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00de;
				case 0:
					pending = (byte)(0) != 0;
					if (flag)
					{
						num = 2;
						break;
					}
					goto IL_008b;
				case 2:
					nextTime = Time.unscaledTime + interval;
					goto IL_008b;
				case 4:
					num3 = 0;
					goto IL_00de;
				case 5:
					flag = (byte)num2 != 0;
					if (pending || flag)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					{
						BlendShapeWeightDiagnostics.DumpNow();
						return;
					}
					IL_008b:
					num = 3;
					break;
					IL_00de:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}

		private static void DumpNow()
		{
			int num = 5;
			int num8 = default;
			int num9 = default;
			Mesh mesh = default;
			StringBuilder stringBuilder6 = default;
			int num10 = default;
			int num2 = default;
			int num11 = default;
			int num3 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			List<Entry> list2 = default;
			int num4 = default;
			int num12 = default;
			int num13 = default;
			SkinnedMeshRenderer[] array = default;
			StringBuilder stringBuilder8 = default;
			object value2 = default;
			StringBuilder stringBuilder = default;
			StringBuilder stringBuilder4 = default;
			Comparison<Entry> comparison2 = default;
			int num6 = default;
			float num7 = default;
			int num5 = default;
			StringBuilder stringBuilder2 = default;
			object value = default;
			while (true)
			{
				StringBuilder stringBuilder5;
				string text2;
				List<Entry> list;
				Comparison<Entry> comparison;
				StringBuilder stringBuilder3;
				string text;
				switch (num)
				{
				case 12:
					num8 = ExprUtility.Add((num8), (1));
					goto IL_0281;
				case 3:
					num9 = ((Mesh)(mesh)).blendShapeCount;
					if (num9 != 0)
					{
						num = 17;
						break;
					}
					goto IL_029c;
				case 15:
					stringBuilder5 = stringBuilder6;
					text2 = "关";
					goto IL_0605;
				case 1:
					num10 = ExprUtility.Add((num10), (num2));
					num11 += num3;
					if (BlendShapeWeightDiagnostics.IsSkinned((SkinnedMeshRenderer)(skinnedMeshRenderer)))
					{
						num = 7;
						break;
					}
					goto IL_00e9;
				case 8:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00d1;
				case 16:
					Entries.Add(new Entry
					{
						Renderer = skinnedMeshRenderer,
						ShapeCount = num9,
						NonZero = num2,
						Tiny = num3
					});
					goto IL_029c;
				case 4:
					list = list2;
					comparison = (<>c.<>9__14_0 = (Entry a, Entry b) => b.NonZero.CompareTo(a.NonZero));
					goto IL_05d9;
				case 20:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01f6;
				default:
					Entries.Clear();
					num10 = 0;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					num12 = 0;
					num13 = 0;
					array = UnityEngine.Object.FindObjectsOfType<SkinnedMeshRenderer>((((byte)(1))) != 0);
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0281;
				case 14:
					num = ((num8 < array.Length) ? 2 : 19);
					break;
				case 7:
					num12 += num2;
					num13 += num3;
					goto IL_00e9;
				case 22:
				{
					stringBuilder8.Append((string)value2).Append("，阈值 ").Append(BlendShapeOptimization.TinyWeightThreshold)
						.Append("，上一帧归零 ")
						.Append(BlendShapeTinyWeightClamp.LastClearedCount)
						.Append(" 个\n");
					StringBuilder stringBuilder9 = stringBuilder.Append("屏幕占比分档：");
					if (!BlendShapeOptimization.ScreenSizeLodEnabled)
					{
						stringBuilder4 = stringBuilder9;
						num = 6;
					}
					else
					{
						stringBuilder4 = stringBuilder9;
						num = 25;
					}
					break;
				}
				case 19:
					list = Entries;
					comparison = <>c.<>9__14_0;
					if (comparison == null)
					{
						comparison2 = comparison;
						list2 = list;
						num = 4;
						break;
					}
					goto IL_05d9;
				case 6:
					stringBuilder3 = stringBuilder4;
					text = "关";
					goto IL_0631;
				case 9:
					num = ((num4 >= num9) ? 1 : 24);
					break;
				case 18:
					BlendShapeWeightDiagnostics.AppendEntry((StringBuilder)(stringBuilder), (num6), (Entries[num6]));
					num6 += 1;
					goto IL_0084;
				case 23:
				{
					list2.Sort(comparison2);
					stringBuilder = new StringBuilder(8192);
					stringBuilder.Append("[BlendShapeDiag] 带 BlendShape 的 SMR ").Append(Entries.Count).Append(" 个，非 0 权重合计 ")
						.Append(num10)
						.Append("，其中 |w|<")
						.Append(tinyThreshold)
						.Append(" 的 ")
						.Append(num11)
						.Append("；参与蒙皮（激活且可见或离屏更新）的非 0 ")
						.Append(num12)
						.Append("，其中接近 0 的 ")
						.Append(num13)
						.Append((char)(10));
					StringBuilder stringBuilder7 = stringBuilder.Append("归零：全局开关 ");
					if (!BlendShapeOptimization.Enabled)
					{
						stringBuilder6 = stringBuilder7;
						num = 15;
					}
					else
					{
						stringBuilder6 = stringBuilder7;
						num = 11;
					}
					break;
				}
				case 24:
					num7 = Mathf.Abs((((SkinnedMeshRenderer)(skinnedMeshRenderer)).GetBlendShapeWeight((num4))));
					if (!(num7 <= 1913848805))
					{
						num = 21;
						break;
					}
					goto IL_00d1;
				case 11:
					stringBuilder5 = stringBuilder6;
					text2 = "开";
					goto IL_0605;
				case 25:
					stringBuilder3 = stringBuilder4;
					text = "开";
					goto IL_0631;
				case 2:
					skinnedMeshRenderer = array[num8];
					mesh = ((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh;
					if (!(UnityEngine.Object)(mesh) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_029c;
				case 21:
					num2 += 1;
					if (num7 < tinyThreshold)
					{
						num = 8;
						break;
					}
					goto IL_00d1;
				case 10:
					num = ((num6 < num5) ? 18 : 13);
					break;
				case 0:
					stringBuilder2.Append((string)value).Append("，上一帧 近 ").Append(BlendShapeTinyWeightClamp.LastNearCount)
						.Append(" / 中(阈值 ")
						.Append(BlendShapeOptimization.MidWeightThreshold)
						.Append(") ")
						.Append(BlendShapeTinyWeightClamp.LastMidCount)
						.Append(" / 远(阈值 ")
						.Append(BlendShapeOptimization.FarWeightThreshold)
						.Append(") ")
						.Append(BlendShapeTinyWeightClamp.LastFarCount)
						.Append((char)(10));
					num5 = Mathf.Min((topCount), (Entries.Count));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0084;
				case 17:
					num2 = 0;
					num3 = 0;
					num4 = 0;
					goto IL_01f6;
				case 13:
					{
						UnityEngine.Debug.Log((stringBuilder.ToString()));
						Entries.Clear();
						return;
					}
					IL_01f6:
					num = 9;
					break;
					IL_05d9:
					comparison2 = comparison;
					list2 = list;
					num = 23;
					break;
					IL_00d1:
					num = 20;
					break;
					IL_0084:
					num = 10;
					break;
					IL_00e9:
					num = 16;
					break;
					IL_0631:
					value = text;
					stringBuilder2 = stringBuilder3;
					num = 0;
					break;
					IL_0605:
					value2 = text2;
					stringBuilder8 = stringBuilder5;
					num = 22;
					break;
					IL_0281:
					num = 14;
					break;
					IL_029c:
					num = 12;
					break;
				}
			}
		}

		private static bool IsSkinned(SkinnedMeshRenderer smr)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Renderer)(smr)).enabled)
					{
						num = 1;
						break;
					}
					goto IL_0036;
				case 1:
					if (((GameObject)(((UnityEngine.Component)(smr)).gameObject)).activeInHierarchy)
					{
						num = 2;
						break;
					}
					goto IL_0036;
				case 5:
					return ((SkinnedMeshRenderer)(smr)).updateWhenOffscreen;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((!((Renderer)(smr)).isVisible) ? 5 : 4);
					break;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0036:
					num = 3;
					break;
				}
			}
		}

		private static void AppendEntry(StringBuilder sb, int index, Entry e)
		{
			int num = 15;
			StringBuilder stringBuilder35 = default;
			object value10 = default;
			Animator animator = default;
			SkinnedMeshRenderer renderer = default;
			StringBuilder stringBuilder33 = default;
			StringBuilder stringBuilder10 = default;
			StringBuilder stringBuilder18 = default;
			StringBuilder stringBuilder7 = default;
			StringBuilder stringBuilder30 = default;
			object value9 = default;
			StringBuilder stringBuilder22 = default;
			object value5 = default;
			StringBuilder stringBuilder16 = default;
			object value3 = default;
			StringBuilder stringBuilder2 = default;
			StringBuilder stringBuilder14 = default;
			StringBuilder stringBuilder19 = default;
			object value4 = default;
			StringBuilder stringBuilder5 = default;
			AnimancerComponent animancerComponent = default;
			int num2 = default;
			StringBuilder stringBuilder12 = default;
			StringBuilder stringBuilder23 = default;
			object value6 = default;
			StringBuilder stringBuilder8 = default;
			object value2 = default;
			StringBuilder stringBuilder4 = default;
			object value = default;
			AnimancerState current = default;
			StringBuilder stringBuilder28 = default;
			float num3 = default;
			int num5 = default;
			float num6 = default;
			int num4 = default;
			Mesh mesh = default;
			string value8 = default;
			StringBuilder stringBuilder26 = default;
			object value7 = default;
			while (true)
			{
				StringBuilder stringBuilder32;
				string text9;
				StringBuilder stringBuilder9;
				string text2;
				StringBuilder stringBuilder17;
				string text4;
				StringBuilder stringBuilder6;
				string text;
				StringBuilder stringBuilder31;
				string text8;
				StringBuilder stringBuilder24;
				string text5;
				StringBuilder stringBuilder25;
				string text6;
				StringBuilder stringBuilder20;
				StringBuilder stringBuilder11;
				string text3;
				switch (num)
				{
				case 0:
					stringBuilder35.Append((string)value10);
					animator = ((UnityEngine.Component)(renderer)).GetComponentInParent<Animator>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((!(UnityEngine.Object)(animator) != (UnityEngine.Object)(null)) ? 6 : 8);
					continue;
				case 23:
					stringBuilder32 = stringBuilder33;
					text9 = ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController)).name;
					break;
				case 14:
					stringBuilder9 = stringBuilder10;
					text2 = "Y";
					goto IL_0580;
				case 25:
					stringBuilder17 = stringBuilder18;
					text4 = "N";
					goto IL_0528;
				case 2:
					stringBuilder6 = stringBuilder7;
					text = "Y";
					goto IL_05ac;
				case 10:
				{
					StringBuilder stringBuilder29 = stringBuilder30.Append((string)value9).Append(" 离屏更新=");
					if (!((SkinnedMeshRenderer)(renderer)).updateWhenOffscreen)
					{
						stringBuilder10 = stringBuilder29;
						num = 19;
					}
					else
					{
						stringBuilder10 = stringBuilder29;
						num = 14;
					}
					continue;
				}
				case 20:
				{
					StringBuilder stringBuilder21 = stringBuilder22.Append((string)value5).Append(" SMR启用=");
					if (!((Renderer)(renderer)).enabled)
					{
						stringBuilder18 = stringBuilder21;
						num = 25;
					}
					else
					{
						stringBuilder18 = stringBuilder21;
						num = 22;
					}
					continue;
				}
				case 30:
				{
					StringBuilder stringBuilder15 = stringBuilder16.Append((string)value3).Append(" 参与蒙皮=");
					if (!BlendShapeWeightDiagnostics.IsSkinned((SkinnedMeshRenderer)(renderer)))
					{
						stringBuilder7 = stringBuilder15;
						num = 27;
					}
					else
					{
						stringBuilder7 = stringBuilder15;
						num = 2;
					}
					continue;
				}
				default:
				{
					renderer = e.Renderer;
					sb.Append("#").Append(index + (1)).Append((char)32);
					BlendShapeWeightDiagnostics.AppendPath((StringBuilder)(sb), (Transform)(((UnityEngine.Component)(renderer)).transform));
					StringBuilder stringBuilder = sb.Append("\n    id=").Append(((UnityEngine.Object)(renderer)).GetInstanceID()).Append(" 非0=")
						.Append(e.NonZero)
						.Append(" 接近0=")
						.Append(e.Tiny)
						.Append(" 总数=")
						.Append(e.ShapeCount)
						.Append(" 激活=");
					if (!((GameObject)(((UnityEngine.Component)(renderer)).gameObject)).activeInHierarchy)
					{
						stringBuilder2 = stringBuilder;
						num = 28;
					}
					else
					{
						stringBuilder2 = stringBuilder;
						num = 11;
					}
					continue;
				}
				case 28:
					stringBuilder31 = stringBuilder2;
					text8 = "N";
					goto IL_04fc;
				case 21:
					stringBuilder24 = stringBuilder14;
					text5 = "Y";
					goto IL_05d8;
				case 16:
				{
					StringBuilder stringBuilder34 = stringBuilder19.Append((string)value4).Append(" cullingMode=").Append(((Animator)(animator)).cullingMode)
						.Append(" Controller=");
					if (!(UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController) != (UnityEngine.Object)(null))
					{
						stringBuilder33 = stringBuilder34;
						num = 12;
					}
					else
					{
						stringBuilder33 = stringBuilder34;
						num = 23;
					}
					continue;
				}
				case 27:
					stringBuilder6 = stringBuilder7;
					text = "N";
					goto IL_05ac;
				case 12:
					stringBuilder32 = stringBuilder33;
					text9 = "无";
					break;
				case 13:
					stringBuilder25 = stringBuilder5;
					text6 = "Y";
					goto IL_0554;
				case 11:
					stringBuilder31 = stringBuilder2;
					text8 = "Y";
					goto IL_04fc;
				case 22:
					stringBuilder17 = stringBuilder18;
					text4 = "Y";
					goto IL_0528;
				case 26:
					animancerComponent = ((UnityEngine.Component)(renderer)).GetComponentInParent<AnimancerComponent>((((byte)(1))) != 0);
					num2 = 0;
					if ((UnityEngine.Object)(animancerComponent) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0771;
				case 29:
					stringBuilder25 = stringBuilder5;
					text6 = "N";
					goto IL_0554;
				case 1:
					stringBuilder24 = stringBuilder14;
					text5 = "N";
					goto IL_05d8;
				case 3:
					stringBuilder20 = stringBuilder12;
					if (!((Behaviour)(animator)).isActiveAndEnabled)
					{
						goto IL_05f6;
					}
					stringBuilder12 = stringBuilder20;
					num = 7;
					continue;
				case 24:
					stringBuilder23.Append((string)value6);
					goto IL_02ce;
				case 5:
					if (((AnimancerComponent)(animancerComponent)).IsGraphInitialized)
					{
						num = 4;
						continue;
					}
					goto IL_0771;
				case 8:
					stringBuilder20 = sb.Append("\n    Animator ").Append(((UnityEngine.Object)(animator)).name).Append(" 启用=");
					if (((Behaviour)(animator)).enabled)
					{
						stringBuilder12 = stringBuilder20;
						num = 3;
						continue;
					}
					goto IL_05f6;
				case 17:
					stringBuilder11 = stringBuilder12;
					text3 = "N";
					goto IL_0612;
				case 9:
				{
					stringBuilder8.Append((string)value2);
					Transform transform = ((Transform)(((UnityEngine.Component)(renderer)).transform)).root;
					StringBuilder stringBuilder13 = sb.Append("\n    根节点 ").Append(((UnityEngine.Object)(transform)).name).Append(" id=")
						.Append(((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject)).GetInstanceID())
						.Append(" 激活=");
					if (!((GameObject)(((UnityEngine.Component)(transform)).gameObject)).activeSelf)
					{
						stringBuilder14 = stringBuilder13;
						num = 1;
					}
					else
					{
						stringBuilder14 = stringBuilder13;
						num = 21;
					}
					continue;
				}
				case 7:
					stringBuilder11 = stringBuilder12;
					text3 = "Y";
					goto IL_0612;
				case 19:
					stringBuilder9 = stringBuilder10;
					text2 = "N";
					goto IL_0580;
				case 18:
				{
					StringBuilder stringBuilder3 = stringBuilder4.Append((string)value).Append(" 可见=");
					if (!((Renderer)(renderer)).isVisible)
					{
						stringBuilder5 = stringBuilder3;
						num = 29;
					}
					else
					{
						stringBuilder5 = stringBuilder3;
						num = 13;
					}
					continue;
				}
				case 6:
					sb.Append("\n    Animator 无");
					goto IL_02ce;
				case 4:
					{
						Dictionary<object, AnimancerState>.ValueCollection.Enumerator enumerator = ((AnimancerComponent)(animancerComponent)).States.GetEnumerator();
						try
						{
							while (true)
							{
								IL_06aa:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0669;
									case 2:
										num2 += 1;
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										if (((AnimancerNode)(current)).EffectiveWeight > 1913848805)
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_06aa;
									continue;
									end_IL_0669:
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
						num = 1;
						goto IL_0720;
					}
					IL_05ac:
					value2 = text;
					stringBuilder8 = stringBuilder6;
					num = 9;
					continue;
					IL_0612:
					value4 = text3;
					stringBuilder19 = stringBuilder11;
					num = 16;
					continue;
					IL_0528:
					value = text4;
					stringBuilder4 = stringBuilder17;
					num = 18;
					continue;
					IL_02ce:
					num = 26;
					continue;
					IL_05f6:
					stringBuilder12 = stringBuilder20;
					num = 17;
					continue;
					IL_0580:
					value3 = text2;
					stringBuilder16 = stringBuilder9;
					num = 30;
					continue;
					IL_0771:
					num = 13;
					goto IL_0720;
					IL_0720:
					while (true)
					{
						StringBuilder stringBuilder27;
						string text7;
						switch (num)
						{
						case 3:
							stringBuilder27 = stringBuilder28;
							text7 = "\n      ";
							goto IL_0a00;
						case 10:
							num3 = ((SkinnedMeshRenderer)(renderer)).GetBlendShapeWeight((num5));
							num6 = Mathf.Abs((num3));
							if (!(num6 <= 1913848805))
							{
								num = 12;
								continue;
							}
							goto IL_0768;
						case 14:
							if (e.Tiny > num4)
							{
								num = 7;
								continue;
							}
							goto IL_085f;
						case 11:
							num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_097d;
						case 2:
							sb.Append("\n    接近 0 的形态目标（[A]=被正在播放的 clip 曲线驱动，仅编辑器）：");
							mesh = ((SkinnedMeshRenderer)(renderer)).sharedMesh;
							num4 = 0;
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_097d;
						case 7:
							sb.Append("\n      ……另有 ").Append(e.Tiny - num4).Append(" 个");
							goto IL_085f;
						case 12:
							if (!(num6 >= tinyThreshold))
							{
								num = 6;
								continue;
							}
							goto IL_0768;
						case 5:
							if (num5 < e.ShapeCount)
							{
								num = 9;
								continue;
							}
							goto IL_07c6;
						case 13:
							if (e.Tiny > 0)
							{
								num = 2;
								continue;
							}
							goto IL_085f;
						case 9:
							if (num4 < 40)
							{
								num = 10;
								continue;
							}
							goto IL_07c6;
						case 6:
							value8 = ((Mesh)(mesh)).GetBlendShapeName((num5));
							if (ExprUtility.Rem((num4), (6)) != 0)
							{
								stringBuilder28 = sb;
								num = 0;
							}
							else
							{
								stringBuilder28 = sb;
								num = 3;
							}
							continue;
						case 0:
							stringBuilder27 = stringBuilder28;
							text7 = "  ";
							goto IL_0a00;
						case 4:
							stringBuilder26.Append((string)value7);
							sb.Append(value8).Append((char)ExprUtility.Xor((331571430), (331571419))).Append(num3.ToString("0.###"));
							num4 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0768;
						case 8:
							{
								sb.Append((char)ExprUtility.Add((-201418147), (201418157)));
								return;
							}
							IL_085f:
							num = 8;
							continue;
							IL_0a00:
							value7 = text7;
							stringBuilder26 = stringBuilder27;
							num = 4;
							continue;
							IL_07c6:
							num = 14;
							continue;
							IL_0768:
							num = 11;
							continue;
							IL_097d:
							num = 5;
							continue;
						}
						break;
					}
					sb.Append("\n    Animancer ").Append(((UnityEngine.Object)(animancerComponent)).name).Append(" 有权重的状态 ")
						.Append(num2)
						.Append(" 个");
					goto IL_0771;
					IL_0554:
					value9 = text6;
					stringBuilder30 = stringBuilder25;
					num = 10;
					continue;
					IL_05d8:
					value10 = text5;
					stringBuilder35 = stringBuilder24;
					num = 0;
					continue;
					IL_04fc:
					value5 = text8;
					stringBuilder22 = stringBuilder31;
					num = 20;
					continue;
				}
				value6 = text9;
				stringBuilder23 = stringBuilder32;
				num = 24;
			}
		}

		private static void AppendPath(StringBuilder sb, Transform t)
		{
						goto __obf_state_236_default;
			__obf_state_236_1:
				BlendShapeWeightDiagnostics.AppendPath((StringBuilder)(sb), (Transform)(((Transform)(t)).parent));
				sb.Append((char)47);
				goto IL_003e;
			__obf_state_236_default:
				if ((UnityEngine.Object)(((Transform)(t)).parent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_236_1;
				}
				goto IL_003e;
			__obf_state_236_2:
				{
					sb.Append(((UnityEngine.Object)(t)).name);
					return;
				}
			IL_003e:
				goto __obf_state_236_2;


		}
	}
}
