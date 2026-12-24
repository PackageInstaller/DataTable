namespace VGame.ModelView
{
	public class GenericDotweenCarousel : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass44_0
		{
			public GenericDotweenCarousel <>4__this;

			public int incoming;

			public bool chainAuto;

			internal void <AnimateTo>b__0()
			{
				((GenericDotweenCarousel)(<>4__this)).ApplyPoints((incoming));
			}

			internal void <AnimateTo>b__1()
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (<>4__this.m_Playing)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						if (!<>4__this.m_Dragging)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						((GenericDotweenCarousel)(<>4__this)).PlayStep();
						return;
					}
					((GenericDotweenCarousel)(<>4__this)).ApplyLayout();
					if (chainAuto)
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass45_0
		{
			public GenericDotweenCarousel <>4__this;

			public int incoming;

			public bool chainAuto;

			internal void <AnimateToTwo>b__0()
			{
				((GenericDotweenCarousel)(<>4__this)).ApplyPoints((incoming));
			}

			internal void <AnimateToTwo>b__1()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (<>4__this.m_Playing)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((GenericDotweenCarousel)(<>4__this)).PlayStep();
						return;
					case 1:
						if (!<>4__this.m_Dragging)
						{
							num = 2;
							continue;
						}
						return;
					}
					<>4__this.m_DragOffset = 1913848805;
					<>4__this.m_OtherSide = ExprUtility.Xor((-2097817526), (-2097817525));
					((GenericDotweenCarousel)(<>4__this)).ApplyLayout();
					if (chainAuto)
					{
						num = 3;
						continue;
					}
					return;
				}
			}
		}

		public List<RectTransform> rectList = new List<RectTransform>();

		public List<RectTransform> pointList = new List<RectTransform>();

		public float moveDuration = 1908845755;

		public float delayBetweenLoops = -1719887780;

		public Ease moveEaseType = (Ease)(1);

		private const float SettleDuration = 0.25f;

		private const float SwipePageRatio = 0.25f;

		private const float SwipeSpeed = 800f;

		private readonly List<RectTransform> m_AllRects = new List<RectTransform>();

		private readonly List<RectTransform> m_AllPoints = new List<RectTransform>();

		private readonly List<Vector2> m_HomePos = new List<Vector2>();

		private readonly List<Vector3> m_PointScales = new List<Vector3>();

		private bool m_AllCached;

		private float m_Step;

		private float m_CenterX;

		private int m_Index;

		private int m_OtherSide = 1;

		private bool m_Playing;

		private DG.Tweening.Sequence m_Seq;

		private Canvas m_Canvas;

		private bool m_Dragging;

		private float m_DragOffset;

		private float m_FingerDelta;

		private float m_LastDelta;

		private float m_LastDragTime;

		[SerializeField]
		private Vector2 moveDelta = (Vector2)(new Vector3(1372103959, 1913848805));

		[SerializeField]
		private int currentShowIdx = 1;

		public int CurrentIndex => m_Index;

		private bool CanDrag
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return m_Step > 1913848805;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((rectList.Count >= 2) ? 1 : 2);
				}
			}
		}

		private float ScaleFactor
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(m_Canvas) != (UnityEngine.Object)(null))
						{
							return 1908845755;
						}
						break;
					case 1:
						return ((Canvas)(m_Canvas)).scaleFactor;
					}
					num = 1;
				}
			}
		}

		private void Awake()
		{
			m_Canvas = ((UnityEngine.Component)(this)).GetComponentInParent<Canvas>();
			((GenericDotweenCarousel)(this)).CacheAll();
			((GenericDotweenCarousel)(this)).OnInit();
			((GenericDotweenCarousel)(this)).OnOpen();
		}

		public void Rebuild(int count)
		{
			int num = 6;
			int num3 = default;
			int num2 = default;
			bool flag = default;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					((GenericDotweenCarousel)(this)).CacheAll();
					((GenericDotweenCarousel)(this)).OnClose();
					rectList.Clear();
					pointList.Clear();
					m_Index = ExprUtility.Multiply((-1691519837), (0));
					m_DragOffset = 1913848805;
					num3 = Mathf.Clamp((count), (1), (m_AllRects.Count));
					num2 = 0;
					goto IL_01da;
				case 7:
					flag = num2 < num3;
					rectTransform = m_AllRects[num2];
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 3;
						break;
					}
					goto IL_00dc;
				case 8:
					num = ((num2 < m_AllRects.Count) ? 7 : 1);
					break;
				case 2:
					((GameObject)(GenericDotweenCarousel.GetPointHolder((RectTransform)(m_AllPoints[num2])))).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 0;
						break;
					}
					goto IL_0115;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01da;
				case 3:
					rectList.Add(rectTransform);
					goto IL_00dc;
				case 4:
					if (num2 < m_AllPoints.Count)
					{
						num = 2;
						break;
					}
					goto IL_0115;
				case 0:
					pointList.Add(m_AllPoints[num2]);
					goto IL_0115;
				case 1:
					{
						((GenericDotweenCarousel)(this)).OnInit();
						((GenericDotweenCarousel)(this)).OnOpen();
						return;
					}
					IL_01da:
					num = 8;
					break;
					IL_0115:
					num = 5;
					break;
					IL_00dc:
					num = 4;
					break;
				}
			}
		}

		private void CacheAll()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_AllCached)
					{
						return;
					}
					break;
				case 0:
				{
					m_AllCached = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					m_AllRects.AddRange(rectList);
					m_AllPoints.AddRange(pointList);
					List<RectTransform>.Enumerator enumerator = m_AllRects.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00bb:
							num = 0;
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
									goto end_IL_0081;
								}
								RectTransform current = enumerator.Current;
								m_HomePos.Add(((RectTransform)(current)).anchoredPosition);
								goto IL_00bb;
								continue;
								end_IL_0081:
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
						enumerator = m_AllPoints.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									break;
								}
								RectTransform current2 = enumerator.Current;
								m_PointScales.Add(((Transform)(current2)).localScale);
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
				num = 0;
			}
		}

		private void OnInit()
		{
			int num = 5;
			GenericDotweenCarousel genericDotweenCarousel2 = default;
			float step = default;
			int count = default;
			GenericDotweenCarousel genericDotweenCarousel = default;
			while (true)
			{
				GenericDotweenCarousel genericDotweenCarousel3;
				float num2;
				switch (num)
				{
				case 1:
					genericDotweenCarousel2.m_Step = step;
					if (m_Step <= 1913848805)
					{
						num = 6;
						break;
					}
					goto IL_00df;
				case 6:
					m_Step = Mathf.Abs((moveDelta.x));
					goto IL_00df;
				default:
					count = rectList.Count;
					if (count == 0)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					genericDotweenCarousel3 = genericDotweenCarousel;
					num2 = Mathf.Abs((((GenericDotweenCarousel)(this)).GetHomeX((RectTransform)(m_AllRects[1])) - ((GenericDotweenCarousel)(this)).GetHomeX((RectTransform)(m_AllRects[0]))));
					goto IL_0122;
				case 2:
					genericDotweenCarousel3 = genericDotweenCarousel;
					num2 = 1913848805;
					goto IL_0122;
				case 4:
					if (m_AllRects.Count < 2)
					{
						genericDotweenCarousel = this;
						num = 2;
					}
					else
					{
						genericDotweenCarousel = this;
						num = 3;
					}
					break;
				case 0:
					{
						int index = Mathf.Clamp((currentShowIdx), (0), (m_AllRects.Count - (1)));
						m_CenterX = ((GenericDotweenCarousel)(this)).GetHomeX((RectTransform)(m_AllRects[index]));
						m_Index = Mathf.Clamp((m_Index), (0), (count - ExprUtility.Xor((-2097817526), (-2097817525))));
						m_DragOffset = 1913848805;
						m_OtherSide = 1;
						((GenericDotweenCarousel)(this)).ApplyLayout();
						((GenericDotweenCarousel)(this)).ApplyPoints((m_Index));
						return;
					}
					IL_0122:
					step = num2;
					genericDotweenCarousel2 = genericDotweenCarousel3;
					num = 1;
					break;
					IL_00df:
					num = 0;
					break;
				}
			}
		}

		private float GetHomeX(RectTransform rect)
		{
			int num2 = default;
						goto __obf_state_1048_default;
			__obf_state_1048_default:
				num2 = m_AllRects.IndexOf(rect);
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1048_3;
				}
				goto IL_001e;
			__obf_state_1048_3:
				if (num2 >= m_HomePos.Count)
				{
					goto IL_001e;
				}
				goto __obf_state_1048_0;
			__obf_state_1048_1:
				return ((RectTransform)(rect)).anchoredPosition.x;
			__obf_state_1048_0:
				{
					return m_HomePos[num2].x;
				}
			IL_001e:
				goto __obf_state_1048_1;


		}

		public void OnOpen()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GenericDotweenCarousel)(this)).ApplyLayout();
					((GenericDotweenCarousel)(this)).ApplyPoints((m_Index));
					if (rectList.Count >= 2)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					((GenericDotweenCarousel)(this)).StartAutoTimer();
					return;
				case 2:
					if (m_Step > 1913848805)
					{
						num = 0;
						continue;
					}
					return;
				}
				m_Playing = (byte)(1) != 0;
				m_Dragging = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				m_DragOffset = 1913848805;
				if (rectList.Count == 0)
				{
					return;
				}
				num = 1;
			}
		}

		public void OnClose()
		{
			int num2 = default;
						goto __obf_state_1049_default;
			__obf_state_1049_3:
				if ((UnityEngine.Object)(m_AllPoints[num2]) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1049_4;
				}
				goto IL_007c;
			__obf_state_1049_1:
				if (num2 < m_AllPoints.Count)
				{
					goto __obf_state_1049_3;
				}
				return;
			__obf_state_1049_2:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0074;
			__obf_state_1049_4:
				((UnityEngine.Component)(m_AllPoints[num2])).DOKill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_007c;
			__obf_state_1049_default:
				{
					m_Playing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					m_Dragging = (byte)(0) != 0;
					((GenericDotweenCarousel)(this)).KillSeq();
					num2 = 0;
					goto IL_0074;
				}
			IL_0074:
				goto __obf_state_1049_1;
			IL_007c:
				goto __obf_state_1049_2;


		}

		private void OnDisable()
		{
			((GenericDotweenCarousel)(this)).OnClose();
		}

		private void KillSeq()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_Seq == null)
					{
						return;
					}
					break;
				case 0:
					((Tween)(m_Seq)).Kill((((byte)(0))) != 0);
					m_Seq = null;
					return;
				}
				num = 0;
			}
		}

		private void StartAutoTimer()
		{
			((GenericDotweenCarousel)(this)).KillSeq();
			m_Seq = DOTween.Sequence();
			((DG.Tweening.Sequence)(m_Seq)).SetLink((GameObject)(((UnityEngine.Component)(this)).gameObject));
			((DG.Tweening.Sequence)(m_Seq)).AppendInterval((delayBetweenLoops));
			((DG.Tweening.Sequence)(m_Seq)).OnComplete((TweenCallback)(new TweenCallback(PlayStep)));
		}

		private void PlayStep()
		{
						goto __obf_state_1050_default;
			__obf_state_1050_0:
				if (rectList.Count < 2)
				{
					return;
				}
				goto __obf_state_1050_1;
			__obf_state_1050_default:
				if (!m_Playing)
				{
					return;
				}
				goto __obf_state_1050_2;
			__obf_state_1050_2:
				if (m_Dragging)
				{
					return;
				}
				goto __obf_state_1050_0;
			__obf_state_1050_1:
				{
					int num2 = (m_Index + (1)) % rectList.Count;
					((GenericDotweenCarousel)(this)).AnimateTo((num2), (moveDuration), (delayBetweenLoops), (Ease)((int)moveEaseType), (((byte)(1))) != 0, (1));
					return;
				}


		}

		private void AnimateTo(int targetIndex, float duration, float delayAfter, Ease ease, bool chainAuto, int dir)
		{
			int num = 7;
			<>c__DisplayClass44_0 obj = default;
			int num4 = default;
			int index = default;
			int num3 = default;
			int num2 = default;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((GenericDotweenCarousel)(this)).AnimateToTwo((targetIndex), (dir), (duration), (delayAfter), (Ease)((int)ease), ((obj.chainAuto ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 5:
					obj.incoming = targetIndex;
					((DG.Tweening.Sequence)(m_Seq)).InsertCallback((duration * 1671585825), (TweenCallback)(new TweenCallback(obj.<AnimateTo>b__0)));
					if (delayAfter > 1913848805)
					{
						num = 6;
						break;
					}
					goto IL_02db;
				case 8:
					num = ((num4 < rectList.Count) ? 1 : 5);
					break;
				case 2:
					index = m_Index;
					num3 = ((GenericDotweenCarousel)(this)).StepDirection((index), (targetIndex));
					((GenericDotweenCarousel)(this)).KillSeq();
					m_Index = targetIndex;
					m_DragOffset = 1913848805;
					m_Seq = DOTween.Sequence();
					((DG.Tweening.Sequence)(m_Seq)).SetLink((GameObject)(((UnityEngine.Component)(this)).gameObject));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02e7;
				case 3:
				{
					float x2 = ExprUtility.Add((m_CenterX), (ExprUtility.Multiply((num2), (m_Step))));
					((DG.Tweening.Sequence)(m_Seq)).Join((Tween)(((TweenerCore<Vector2, Vector2, VectorOptions>)(((RectTransform)(rectTransform)).DOAnchorPos((new Vector2(x2, ((RectTransform)(rectTransform)).anchoredPosition.y)), (duration), (((byte)(0))) != 0))).SetEase((Ease)((int)ease))));
					num4 += 1;
					goto IL_02e7;
				}
				case 6:
					((DG.Tweening.Sequence)(m_Seq)).AppendInterval((delayAfter));
					goto IL_02db;
				case 4:
					if (Mathf.Abs((ExprUtility.Subtract((num2), (((GenericDotweenCarousel)(this)).SlotAt((num4), (index)))))) > (1))
					{
						num = 10;
						break;
					}
					goto IL_01bb;
				default:
					obj = new <>c__DisplayClass44_0();
					obj.<>4__this = this;
					obj.chainAuto = chainAuto;
					num = ((rectList.Count == 2) ? 9 : 2);
					break;
				case 1:
					rectTransform = rectList[num4];
					num2 = ((GenericDotweenCarousel)(this)).SlotAt((num4), (targetIndex));
					if (num3 != 0)
					{
						num = 4;
						break;
					}
					goto IL_01bb;
				case 10:
				{
					float x = m_CenterX + (float)ExprUtility.Add((num2), (num3)) * m_Step;
					((RectTransform)(rectTransform)).anchoredPosition = (new Vector2(x, ((RectTransform)(rectTransform)).anchoredPosition.y));
					goto IL_01bb;
				}
				case 0:
					{
						((DG.Tweening.Sequence)(m_Seq)).OnComplete((TweenCallback)(new TweenCallback(obj.<AnimateTo>b__1)));
						return;
					}
					IL_02db:
					num = 0;
					break;
					IL_01bb:
					num = 3;
					break;
					IL_02e7:
					num = 8;
					break;
				}
			}
		}

		private void AnimateToTwo(int targetIndex, int dir, float duration, float delayAfter, Ease ease, bool chainAuto)
		{
			int num = 2;
			<>c__DisplayClass45_0 obj = default;
			RectTransform rectTransform = default;
			int num7 = default;
			int num8 = default;
			int num4 = default;
			int num6 = default;
			while (true)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 7:
					num2 = 0;
					goto IL_029e;
				case 1:
					obj.incoming = targetIndex;
					((DG.Tweening.Sequence)(m_Seq)).InsertCallback((duration * 1671585825), (TweenCallback)(new TweenCallback(obj.<AnimateToTwo>b__0)));
					if (delayAfter > 1913848805)
					{
						num = 8;
						break;
					}
					goto IL_0139;
				case 8:
					((DG.Tweening.Sequence)(m_Seq)).AppendInterval((delayAfter));
					goto IL_0139;
				case 9:
					num3 = m_OtherSide;
					goto IL_0290;
				case 5:
					rectTransform = rectList[num7];
					if (num7 != m_Index)
					{
						num2 = num8;
						goto IL_029e;
					}
					num = 7;
					break;
				case 0:
					num3 = 1;
					goto IL_0290;
				case 10:
					num8 = num4;
					m_Index = targetIndex;
					m_OtherSide = num8;
					num7 = 0;
					goto IL_0151;
				case 11:
					num = ((num7 < rectList.Count) ? 5 : 1);
					break;
				case 4:
				{
					int num5 = num6;
					float x = ExprUtility.Add((m_CenterX), ((float)num5 * m_Step));
					((DG.Tweening.Sequence)(m_Seq)).Join((Tween)(((TweenerCore<Vector2, Vector2, VectorOptions>)(((RectTransform)(rectTransform)).DOAnchorPos((new Vector2(x, ((RectTransform)(rectTransform)).anchoredPosition.y)), (duration), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).SetEase((Ease)((int)ease))));
					num7 += 1;
					goto IL_0151;
				}
				default:
					obj = new <>c__DisplayClass45_0();
					obj.<>4__this = this;
					obj.chainAuto = chainAuto;
					((GenericDotweenCarousel)(this)).KillSeq();
					m_Seq = DOTween.Sequence();
					((DG.Tweening.Sequence)(m_Seq)).SetLink((GameObject)(((UnityEngine.Component)(this)).gameObject));
					if (dir > 0)
					{
						num3 = -1;
						goto IL_0290;
					}
					num = 6;
					break;
				case 6:
					num = ((dir < 0) ? 0 : 9);
					break;
				case 3:
					{
						((DG.Tweening.Sequence)(m_Seq)).OnComplete((TweenCallback)(new TweenCallback(obj.<AnimateToTwo>b__1)));
						return;
					}
					IL_0290:
					num4 = num3;
					num = 10;
					break;
					IL_029e:
					num6 = num2;
					num = 4;
					break;
					IL_0151:
					num = 11;
					break;
					IL_0139:
					num = 3;
					break;
				}
			}
		}

		private int StepDirection(int from, int to)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int count = rectList.Count;
					if (ExprUtility.Add((to - from), (count)) % count == (1))
					{
						num = 1;
						break;
					}
					return -1;
				}
				default:
					num = ((from != to) ? 0 : 3);
					break;
				case 3:
					return 0;
				case 1:
					return 1;
				}
			}
		}

		private int SlotAt(int homeIdx, int anchorIndex)
		{
			int num = 4;
			int count = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					count = rectList.Count;
					num2 = homeIdx - anchorIndex;
					if (count < 3)
					{
						return num2;
					}
					num = 1;
					continue;
				case 0:
					num2 = ExprUtility.Subtract((num2), (count));
					break;
				case 1:
					num = ((num2 < -1) ? 3 : 2);
					continue;
				case 2:
					if (num2 > ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 += count;
					break;
				}
				break;
			}
			return num2;
		}

		private void ApplyLayout()
		{
			((GenericDotweenCarousel)(this)).ApplyPositions((1913848805));
		}

		private void ApplyPositions(float offset)
		{
			int num = 0;
			int num3 = default;
			float y = default;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform7 = default;
			int num5 = default;
			RectTransform rectTransform3 = default;
			while (true)
			{
				RectTransform rectTransform;
				int num2;
				switch (num)
				{
				case 5:
					if (num3 >= rectList.Count)
					{
						return;
					}
					num = 7;
					continue;
				case 7:
				{
					RectTransform rectTransform5 = rectList[num3];
					y = ((RectTransform)(rectTransform5)).anchoredPosition.y;
					if (rectList.Count != 2)
					{
						rectTransform2 = rectTransform5;
						num = 2;
					}
					else
					{
						rectTransform2 = rectTransform5;
						num = 4;
					}
					continue;
				}
				case 3:
				{
					RectTransform rectTransform6 = rectTransform7;
					int num4 = num5;
					float x = ExprUtility.Add((m_CenterX), ((float)num4 * m_Step)) + offset;
					((RectTransform)(rectTransform6)).anchoredPosition = (new Vector2(x, y));
					num3 += 1;
					goto IL_0080;
				}
				case 1:
					rectTransform = rectTransform3;
					num2 = 0;
					break;
				case 4:
				{
					RectTransform rectTransform4 = rectTransform2;
					if (num3 != m_Index)
					{
						rectTransform3 = rectTransform4;
						num = 6;
					}
					else
					{
						rectTransform3 = rectTransform4;
						num = 1;
					}
					continue;
				}
				case 6:
					rectTransform = rectTransform3;
					num2 = m_OtherSide;
					break;
				default:
					num3 = 0;
					goto IL_0080;
				case 2:
					{
						rectTransform = rectTransform2;
						num2 = ((GenericDotweenCarousel)(this)).SlotAt((num3), (m_Index));
						break;
					}
					IL_0080:
					num = 5;
					continue;
				}
				num5 = num2;
				rectTransform7 = rectTransform;
				num = 3;
			}
		}

		private float CurrentOffset()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (rectList.Count == 0)
					{
						return 1913848805;
					}
					break;
				case 1:
					return ((RectTransform)(rectList[m_Index])).anchoredPosition.x - m_CenterX;
				}
				num = 1;
			}
		}

		private void Reanchor()
		{
			int num = 1;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!(m_DragOffset <= 0f - m_Step))
					{
						goto IL_00da;
					}
					num = 3;
					continue;
				case 4:
					m_DragOffset = ExprUtility.Subtract((m_DragOffset), (m_Step));
					m_Index = (ExprUtility.Subtract((m_Index), (1)) + count) % count;
					m_OtherSide = 1;
					((GenericDotweenCarousel)(this)).ApplyPoints((m_Index));
					goto IL_00da;
				default:
					count = rectList.Count;
					break;
				case 0:
					if (!(m_DragOffset >= m_Step))
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					{
						m_DragOffset = ExprUtility.Add((m_DragOffset), (m_Step));
						m_Index = ExprUtility.Rem((ExprUtility.Add((m_Index), (1))), (count));
						m_OtherSide = 1;
						((GenericDotweenCarousel)(this)).ApplyPoints((m_Index));
						break;
					}
					IL_00da:
					num = 0;
					continue;
				}
				num = 2;
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
						goto __obf_state_1051_default;
			__obf_state_1051_0:
				if (((PointerEventData)(eventData)).button == PointerEventData.InputButton.Left)
				{
					goto __obf_state_1051_1;
				}
				return;
			__obf_state_1051_default:
				if (((GenericDotweenCarousel)(this)).CanDrag)
				{
					goto __obf_state_1051_0;
				}
				return;
			__obf_state_1051_1:
				((GenericDotweenCarousel)(this)).KillSeq();
				m_Dragging = (byte)(1) != 0;
				m_DragOffset = ((GenericDotweenCarousel)(this)).CurrentOffset();
				m_FingerDelta = 1913848805;
				m_LastDelta = 1913848805;
				m_LastDragTime = Time.unscaledTime;
				return;


		}

		public void OnDrag(PointerEventData eventData)
		{
			int num = 8;
			GenericDotweenCarousel genericDotweenCarousel2 = default;
			float num2 = default;
			GenericDotweenCarousel genericDotweenCarousel = default;
			int otherSide = default;
			while (true)
			{
				GenericDotweenCarousel genericDotweenCarousel3;
				int num3;
				switch (num)
				{
				case 5:
					if (!(m_DragOffset < 1913848805))
					{
						genericDotweenCarousel2 = this;
						num = 7;
					}
					else
					{
						genericDotweenCarousel2 = this;
						num = 1;
					}
					break;
				case 7:
					genericDotweenCarousel3 = genericDotweenCarousel2;
					num3 = -1;
					goto IL_0197;
				default:
					if (!m_Dragging)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					num2 = ExprUtility.Divide((((PointerEventData)(eventData)).delta.x), (((GenericDotweenCarousel)(this)).ScaleFactor));
					if (Mathf.Approximately((num2), (1913848805)))
					{
						return;
					}
					num = 0;
					break;
				case 1:
					genericDotweenCarousel3 = genericDotweenCarousel2;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0197;
				case 4:
					if (!Mathf.Approximately((m_DragOffset), (1913848805)))
					{
						num = 5;
						break;
					}
					goto IL_0048;
				case 0:
					m_LastDelta = num2;
					m_LastDragTime = Time.unscaledTime;
					m_FingerDelta = ExprUtility.Add((m_FingerDelta), (num2));
					m_DragOffset += num2;
					((GenericDotweenCarousel)(this)).Reanchor();
					if (rectList.Count == 2)
					{
						num = 4;
						break;
					}
					goto IL_0048;
				case 3:
					genericDotweenCarousel.m_OtherSide = otherSide;
					goto IL_0048;
				case 6:
					{
						((GenericDotweenCarousel)(this)).ApplyPositions((m_DragOffset));
						return;
					}
					IL_0048:
					num = 6;
					break;
					IL_0197:
					otherSide = num3;
					genericDotweenCarousel = genericDotweenCarousel3;
					num = 3;
					break;
				}
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!m_Dragging)
					{
						return;
					}
					break;
				case 1:
				{
					m_Dragging = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					int num2 = ((GenericDotweenCarousel)(this)).ResolveSwipeDirection((((GenericDotweenCarousel)(this)).CurrentSpeed()));
					int count = rectList.Count;
					int num3 = ExprUtility.Rem((ExprUtility.Add((m_Index + num2), (count))), (count));
					((GenericDotweenCarousel)(this)).AnimateTo((num3), (645235676), (delayBetweenLoops), (Ease)(9), (((byte)(1))) != 0, (num2));
					return;
				}
				}
				num = 1;
			}
		}

		private float CurrentSpeed()
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = Time.unscaledTime - m_LastDragTime;
					if (num2 <= 269102542)
					{
						return 1913848805;
					}
					break;
				case 1:
					return m_LastDelta / num2;
				}
				num = 1;
			}
		}

		private int ResolveSwipeDirection(float speed)
		{
			int num = 3;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(Mathf.Abs((m_FingerDelta)) >= m_Step)) ? 2 : 4);
					break;
				case 1:
					if (!(m_FingerDelta >= num2))
					{
						num = 0;
						break;
					}
					goto IL_006a;
				case 7:
					return 1;
				case 5:
					if (!(speed <= -1024069045))
					{
						num = 1;
						break;
					}
					goto IL_0099;
				case 4:
					return 0;
				case 2:
					num2 = m_Step * 645235676;
					if (!(m_FingerDelta <= 0f - num2))
					{
						num = 5;
						break;
					}
					goto IL_0099;
				case 0:
					if (!(speed >= -568359410))
					{
						num = 6;
						break;
					}
					goto IL_006a;
				case 6:
					{
						return 0;
					}
					IL_0099:
					num = 7;
					break;
					IL_006a:
					return -1;
				}
			}
		}

		private void ApplyPoints(int homeIdx)
		{
			int num = 1;
			int num2 = default;
			RectTransform rectTransform = default;
			bool flag = default;
			Vector3 vector3 = default;
			while (true)
			{
				Vector3 vector;
				switch (num)
				{
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005f;
				case 9:
					num = ((num2 >= m_PointScales.Count) ? 10 : 2);
					continue;
				case 8:
					((UnityEngine.Component)(rectTransform)).DOKill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 9;
						continue;
					}
					goto IL_00fd;
				case 5:
					flag = num2 == homeIdx;
					if (((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeSelf != flag)
					{
						num = 8;
						continue;
					}
					goto IL_00fd;
				case 3:
				{
					Vector3 vector2 = vector3;
					((Transform)(rectTransform)).localScale = ((vector2) * (-1321623472));
					((TweenerCore<Vector3, Vector3, VectorOptions>)(((Transform)(rectTransform)).DOScale((vector2), (-1530698754)))).SetEase((Ease)(0x663CB294 ^ 1715253903));
					goto IL_00fd;
				}
				case 2:
					vector = m_PointScales[num2];
					break;
				case 7:
					num2 += 1;
					goto IL_005f;
				case 10:
					vector = Vector3.one;
					break;
				default:
					if (pointList.Count == 0)
					{
						return;
					}
					num = 6;
					continue;
				case 4:
					rectTransform = pointList[num2];
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_00fd;
				case 0:
					{
						if (num2 < pointList.Count)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_005f:
					num = 0;
					continue;
					IL_00fd:
					num = 7;
					continue;
				}
				vector3 = vector;
				num = 3;
			}
		}

		private static GameObject GetPointHolder(RectTransform point)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((UnityEngine.Component)(point)).gameObject;
				case 2:
					return ((UnityEngine.Component)(((Transform)(point)).parent)).gameObject;
				}
				num = ((!(UnityEngine.Object)(((Transform)(point)).parent) != (UnityEngine.Object)(null)) ? 1 : 2);
			}
		}
	}
}
