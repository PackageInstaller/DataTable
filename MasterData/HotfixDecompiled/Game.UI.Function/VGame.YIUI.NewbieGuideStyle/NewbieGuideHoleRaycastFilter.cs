namespace VGame.YIUI.NewbieGuideStyle
{
	[DisallowMultipleComponent]
	public class NewbieGuideHoleRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
	{
		public delegate Rect? HoleTargetResolver(GuideHole hole);

		private struct Hole
		{
			public Vector2 Center;

			public Vector2 Half;

			public bool Circle;
		}

		public const int MaxHoles = 8;

		private const int CornerRadiusReferenceShortSide = 1080;

		private readonly List<Hole> _holes = new List<Hole>();

		private readonly List<GuideHole> _configs = new List<GuideHole>();

		public System.Action OnHoleFollowUpdated;

		private Transform _sourceSpace;

		private HoleTargetResolver _resolver;

		private MultiMaskUI _multiMask;

		private readonly List<MultiMaskUI.MaskData> _maskBuffer = new List<MultiMaskUI.MaskData>();

		private RectTransform _rectTransform;

		public void Setup(Image image, MultiMaskUI multiMask)
		{
			int num = 3;
			NewbieGuideHoleRaycastFilter newbieGuideHoleRaycastFilter3 = default;
			NewbieGuideHoleRaycastFilter newbieGuideHoleRaycastFilter = default;
			RectTransform rectTransform = default;
			while (true)
			{
				NewbieGuideHoleRaycastFilter newbieGuideHoleRaycastFilter2;
				object obj;
				switch (num)
				{
				case 1:
					newbieGuideHoleRaycastFilter2 = newbieGuideHoleRaycastFilter3;
					obj = ((Graphic)(image)).rectTransform;
					goto IL_006a;
				case 2:
					newbieGuideHoleRaycastFilter2 = newbieGuideHoleRaycastFilter3;
					obj = ((UnityEngine.Component)(this)).transform as RectTransform;
					goto IL_006a;
				case 0:
					{
						newbieGuideHoleRaycastFilter._rectTransform = rectTransform;
						_multiMask = multiMask;
						return;
					}
					IL_006a:
					rectTransform = (RectTransform)obj;
					newbieGuideHoleRaycastFilter = newbieGuideHoleRaycastFilter2;
					num = 0;
					continue;
				}
				if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
				{
					newbieGuideHoleRaycastFilter3 = this;
					num = 2;
				}
				else
				{
					newbieGuideHoleRaycastFilter3 = this;
					num = 1;
				}
			}
		}

		public unsafe void SetHoles(List<GuideHole> holeConfigs, Transform sourceSpace, HoleTargetResolver targetResolver, float maskSoftness = 0f)
		{
			bool flag = default;
			Hole item = default;
			GuideHole current = default;
			while (true)
			{
				switch (num)
				{
				default:
					_sourceSpace = sourceSpace;
					_resolver = targetResolver;
					_holes.Clear();
					_configs.Clear();
					flag = (byte)(0) != 0;
					if (holeConfigs != null)
					{
						goto IL_0018;
					}
					break;
				case 0:
				{
					List<GuideHole>.Enumerator enumerator = holeConfigs.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00da:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 1:
									_holes.Add(item);
									_configs.Add(current);
									if (current.FollowTarget)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									if (((NewbieGuideHoleRaycastFilter)(this)).TryBuildHole((GuideHole)(current), out item))
									{
										num = 1;
										continue;
									}
									break;
								case 0:
									num = ((_holes.Count >= 8) ? 6 : 3);
									continue;
								case 6:
									UnityEngine.Debug.LogWarning(($"[新手引导] 挖孔数量超过上限 {8}，多余的孔被忽略"));
									goto end_IL_0075;
								case 2:
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 0;
										continue;
									}
									break;
								case 4:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									goto end_IL_0075;
								}
								goto IL_00da;
								continue;
								end_IL_0075:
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
					break;
				}
				}
				break;
				IL_0018:
				num = 0;
			}
			num = 0;
						goto __obf_state_483_1;
			__obf_state_483_default:
				((Behaviour)(this)).enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
				if ((UnityEngine.Object)(_multiMask) != (UnityEngine.Object)(null))
				{
					goto __obf_state_483_2;
				}
				goto IL_021b;
			__obf_state_483_2:
				((MultiMaskUI)(_multiMask)).SetMaskSoftness((Mathf.Clamp01((maskSoftness))));
				goto IL_021b;
			__obf_state_483_1:
				{
					((NewbieGuideHoleRaycastFilter)(this)).PushMasksToMultiMask();
					return;
				}
			IL_021b:
				goto __obf_state_483_1;


		}

		private unsafe void PushMasksToMultiMask()
		{
			int num = 12;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			int num5 = default;
			float num12 = default;
			float num9 = default;
			List<MultiMaskUI.MaskData> list = default;
			Vector2 vector4 = default;
			Vector2 vector3 = default;
			float num13 = default;
			List<MultiMaskUI.MaskData> list3 = default;
			Vector2 center2 = default;
			Vector2 size = default;
			float cornerRadius = default;
			int enableOutline = default;
			GuideHole guideHole = default;
			float num7 = default;
			float num8 = default;
			int num16 = default;
			Hole hole = default;
			object obj2 = default;
			while (true)
			{
				List<MultiMaskUI.MaskData> list2;
				Vector2 vector5;
				Vector2 vector6;
				float num14;
				int num15;
				float num6;
				int num10;
				object obj;
				switch (num)
				{
				case 6:
				{
					Rect rect = ((RectTransform)(_rectTransform)).rect;
					Vector3 vector = ((Transform)(_rectTransform)).lossyScale;
					num2 = Mathf.Max((Mathf.Abs((((Rect*)((nint)(&rect)))->width * vector.x))), (270990087));
					num3 = Mathf.Max((Mathf.Abs((ExprUtility.Multiply((((Rect*)((nint)(&rect)))->height), (vector.y))))), (270990087));
					num4 = Mathf.Min((num2), (num3));
					_maskBuffer.Clear();
					num5 = 0;
					goto IL_036c;
				}
				case 1:
					num12 = num9;
					goto IL_02ae;
				case 5:
					num12 = 1908845755;
					goto IL_02ae;
				case 9:
					list2 = list;
					vector5 = vector4;
					vector6 = vector3;
					num14 = num13;
					num15 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03f1;
				case 16:
					list3.Add(new MultiMaskUI.MaskData(center2, size, cornerRadius, (byte)enableOutline != 0));
					num5 += 1;
					goto IL_036c;
				case 10:
					list2 = list;
					vector5 = vector4;
					vector6 = vector3;
					num14 = num13;
					num15 = (guideHole.ShowEffect ? 1 : 0);
					goto IL_03f1;
				case 13:
					if ((UnityEngine.Object)(_rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 2:
					num6 = Mathf.Clamp01((ExprUtility.Divide((num7), (num8))));
					goto IL_03bb;
				case 14:
				{
					num7 = (float)num16 / 424964446 * num4;
					float num17 = hole.Half.x * num2;
					float num18 = ExprUtility.Multiply((hole.Half.y), (num3));
					num8 = Mathf.Min((num17), (num18));
					if (num8 > 270990087)
					{
						num = 2;
						break;
					}
					num6 = 1913848805;
					goto IL_03bb;
				}
				case 0:
					guideHole = (GuideHole)obj2;
					if (hole.Circle)
					{
						num = 5;
						break;
					}
					if (guideHole != null)
					{
						num10 = guideHole.CornerRadius;
						goto IL_03ad;
					}
					num = 15;
					break;
				case 11:
					hole = _holes[num5];
					if (num5 < _configs.Count)
					{
						num = 7;
						break;
					}
					obj = null;
					goto IL_039f;
				case 4:
				{
					List<MultiMaskUI.MaskData> maskBuffer = _maskBuffer;
					Vector2 center = hole.Center;
					Vector2 vector2 = new Vector2(ExprUtility.Multiply((ExprUtility.Multiply((-1492999995), (hole.Half.x))), (num2)) / num4, ExprUtility.Multiply((-1492999995), (hole.Half.y)) * num3 / num4);
					float num11 = num12;
					if (guideHole != null)
					{
						num13 = num11;
						vector3 = vector2;
						vector4 = center;
						list = maskBuffer;
						num = 10;
					}
					else
					{
						num13 = num11;
						vector3 = vector2;
						vector4 = center;
						list = maskBuffer;
						num = 9;
					}
					break;
				}
				case 15:
					num10 = 0;
					goto IL_03ad;
				case 3:
					num = ((num5 < _holes.Count) ? 11 : 8);
					break;
				case 7:
					obj = _configs[num5];
					goto IL_039f;
				default:
					if ((UnityEngine.Object)(_multiMask) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 13;
					break;
				case 8:
					{
						((MultiMaskUI)(_multiMask)).SetMasks((IReadOnlyList<MultiMaskUI.MaskData>)(_maskBuffer));
						return;
					}
					IL_03bb:
					num9 = num6;
					num = 1;
					break;
					IL_036c:
					num = 3;
					break;
					IL_039f:
					obj2 = obj;
					num = 0;
					break;
					IL_03f1:
					enableOutline = num15;
					cornerRadius = num14;
					size = vector6;
					center2 = vector5;
					list3 = list2;
					num = 16;
					break;
					IL_03ad:
					num16 = num10;
					num = 14;
					break;
					IL_02ae:
					num = 4;
					break;
				}
			}
		}

		private unsafe void LateUpdate()
		{
			int num = 7;
			GuideHole guideHole = default;
			System.Action action = default;
			Hole value = default;
			int num2 = default;
			bool flag = default;
			Hole hole = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (guideHole.FollowTarget)
					{
						num = 5;
						break;
					}
					goto IL_0120;
				case 1:
					action();
					return;
				case 12:
					return;
				case 5:
					if (((NewbieGuideHoleRaycastFilter)(this)).TryBuildHole((GuideHole)(guideHole), out value))
					{
						num = 0;
						break;
					}
					goto IL_0120;
				case 4:
					guideHole = _configs[num2];
					if (guideHole != null)
					{
						num = 10;
						break;
					}
					goto IL_0120;
				case 3:
					num2 += 1;
					goto IL_0088;
				default:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0088;
				case 11:
					if (num2 >= _holes.Count)
					{
						goto IL_010c;
					}
					num = 4;
					break;
				case 8:
					if (num2 < _configs.Count)
					{
						num = 11;
						break;
					}
					goto IL_010c;
				case 2:
					if (!(hole.Half) == (value.Half))
					{
						goto IL_0057;
					}
					goto IL_0120;
				case 6:
				{
					((NewbieGuideHoleRaycastFilter)(this)).PushMasksToMultiMask();
					System.Action onHoleFollowUpdated = OnHoleFollowUpdated;
					if (onHoleFollowUpdated == null)
					{
						action = onHoleFollowUpdated;
						num = 12;
					}
					else
					{
						action = onHoleFollowUpdated;
						num = 1;
					}
					break;
				}
				case 9:
					_holes[num2] = value;
					flag = (byte)(1) != 0;
					goto IL_0120;
				case 0:
					{
						hole = _holes[num2];
						if ((hole.Center) == (value.Center))
						{
							num = 2;
							break;
						}
						goto IL_0057;
					}
					IL_0088:
					num = 8;
					break;
					IL_0057:
					num = 9;
					break;
					IL_010c:
					if (flag)
					{
						num = 6;
						break;
					}
					return;
					IL_0120:
					num = 3;
					break;
				}
			}
		}

		private unsafe bool TryBuildHole(GuideHole cfg, out Hole hole)
		{
			int num = 1;
			Rect? rect = default;
			Rect? rect2 = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				Rect? rect3;
				switch (num)
				{
				case 2:
					rect = rect2;
					num = (rect.HasValue ? 6 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
					rect3 = null;
					goto IL_0176;
				default:
					hole = default;
					num = ((_resolver == null) ? 3 : 5);
					break;
				case 5:
					rect3 = _resolver(cfg);
					goto IL_0176;
				case 6:
				{
					Rect value = rect.Value;
					((Rect*)((nint)(&value)))->xMin = (((Rect*)((nint)(&value)))->xMin - (float)cfg.ExpandLeft);
					((Rect*)((nint)(&value)))->xMax = (((Rect*)((nint)(&value)))->xMax + (float)cfg.ExpandRight);
					((Rect*)((nint)(&value)))->yMax = (ExprUtility.Add((((Rect*)((nint)(&value)))->yMax), (cfg.ExpandTop)));
					((Rect*)((nint)(&value)))->yMin = (((Rect*)((nint)(&value)))->yMin - (float)cfg.ExpandBottom);
					num = ((!((NewbieGuideHoleRaycastFilter)(this)).TryConvertToMaskUV((value), out vector, out vector2)) ? 4 : 0);
					break;
				}
				case 0:
					{
						Vector2 center = ((vector) + (vector2)) * (1671585825);
						center.x = Mathf.Clamp01((center.x));
						center.y = Mathf.Clamp01((center.y));
						hole = new Hole
						{
							Center = center,
							Half = new Vector2(Mathf.Abs((vector2.x - vector.x)) * 1671585825, Mathf.Abs((ExprUtility.Subtract((vector2.y), (vector.y)))) * 1671585825),
							Circle = (cfg.Shape > ExprUtility.Multiply((-1691519837), (0)))
						};
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0176:
					rect2 = rect3;
					num = 2;
					break;
				}
			}
		}

		private unsafe bool TryConvertToMaskUV(Rect localRect, out Vector2 uvMin, out Vector2 uvMax)
		{
			Rect rect = default;
						goto __obf_state_484_default;
			__obf_state_484_0:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_484_5:
				return (byte)(0) != 0;
			__obf_state_484_6:
				rect = ((RectTransform)(_rectTransform)).rect;
				if (!(((Rect*)((nint)(&rect)))->width <= 1913848805))
				{
					goto __obf_state_484_1;
				}
				goto IL_0044;
			__obf_state_484_1:
				if (((Rect*)((nint)(&rect)))->height <= 1913848805)
				{
					goto IL_0044;
				}
				goto __obf_state_484_2;
			__obf_state_484_4:
				if (!(UnityEngine.Object)(_rectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_484_6;
				}
				goto IL_006b;
			__obf_state_484_default:
				uvMin = (uvMax = default);
				if (!(UnityEngine.Object)(_sourceSpace) == (UnityEngine.Object)(null))
				{
					goto __obf_state_484_4;
				}
				goto IL_006b;
			__obf_state_484_2:
				{
					Vector3 vector = ((Transform)(_rectTransform)).InverseTransformPoint((((Transform)(_sourceSpace)).TransformPoint((new Vector3(((Rect*)((nint)(&localRect)))->xMin, ((Rect*)((nint)(&localRect)))->yMin, 1913848805)))));
					Vector3 vector2 = ((Transform)(_rectTransform)).InverseTransformPoint((((Transform)(_sourceSpace)).TransformPoint((new Vector3(((Rect*)((nint)(&localRect)))->xMax, ((Rect*)((nint)(&localRect)))->yMax, 1913848805)))));
					uvMin = new Vector2((vector.x - ((Rect*)((nint)(&rect)))->x) / ((Rect*)((nint)(&rect)))->width, (vector.y - ((Rect*)((nint)(&rect)))->y) / ((Rect*)((nint)(&rect)))->height);
					uvMax = new Vector2((vector2.x - ((Rect*)((nint)(&rect)))->x) / ((Rect*)((nint)(&rect)))->width, ExprUtility.Subtract((vector2.y), (((Rect*)((nint)(&rect)))->y)) / ((Rect*)((nint)(&rect)))->height);
					return (byte)(1) != 0;
				}
			IL_006b:
				goto __obf_state_484_5;
			IL_0044:
				goto __obf_state_484_0;


		}

		public unsafe bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			int num = 2;
			int num6 = default;
			Hole hole = default;
			int num4 = default;
			float num5 = default;
			Vector2 vector = default;
			float num3 = default;
			Rect rect = default;
			Vector2 vector2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 16:
					num = ((num6 != 0) ? 15 : 4);
					break;
				case 12:
					hole = _holes[num4];
					num5 = Mathf.Abs((ExprUtility.Subtract((vector.x), (hole.Center.x))));
					num3 = Mathf.Abs((vector.y - hole.Center.y));
					num = ((!hole.Circle) ? 0 : 3);
					break;
				case 4:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_029b;
				case 5:
					rect = ((RectTransform)(_rectTransform)).rect;
					if (!(((Rect*)((nint)(&rect)))->width <= 1913848805))
					{
						num = 11;
						break;
					}
					goto IL_0357;
				case 13:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					if (((Rect*)((nint)(&rect)))->height <= 1913848805)
					{
						goto IL_0357;
					}
					num = 14;
					break;
				case 0:
					num = ((num5 <= hole.Half.x) ? 1 : 10);
					break;
				case 3:
					num2 = ((((!(ExprUtility.Add((ExprUtility.Divide((num5 * num5), (hole.Half.x * hole.Half.x))), (ExprUtility.Divide((num3 * num3), (hole.Half.y * hole.Half.y)))) <= 1908845755)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_03c7;
				case 14:
					vector = new Vector2((vector2.x - ((Rect*)((nint)(&rect)))->x) / ((Rect*)((nint)(&rect)))->width, ExprUtility.Subtract((vector2.y), (((Rect*)((nint)(&rect)))->y)) / ((Rect*)((nint)(&rect)))->height);
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_029b;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num2 = 0;
					goto IL_03c7;
				case 18:
					num = ((!RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(_rectTransform), (screenPoint), (Camera)(eventCamera), out vector2)) ? 7 : 5);
					break;
				case 8:
					num = ((num4 >= _holes.Count) ? 6 : 12);
					break;
				default:
					if (_holes.Count != 0)
					{
						num = 17;
						break;
					}
					goto IL_02b7;
				case 7:
					return (byte)(1) != 0;
				case 17:
					if (!(UnityEngine.Object)(_rectTransform) == (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_02b7;
				case 1:
					num2 = ((((!(num3 <= hole.Half.y)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_03c7;
				case 9:
					return (byte)(1) != 0;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_02b7:
					num = 13;
					break;
					IL_0357:
					num = 9;
					break;
					IL_03c7:
					num6 = num2;
					num = 16;
					break;
					IL_029b:
					num = 8;
					break;
				}
			}
		}
	}
}
