namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	[AddComponentMenu("UI/MerryGoRound-跑马灯")]
	public class MerryGoRound : UIBehaviour
	{
		public enum MerryGoRoundType
		{
			LeftToRight,
			RightToLeft,
			TopToBottom,
			BottomToTop
		}

		private RectTransform parent;

		private MerryGoRoundType _type;

		public float speed = -649406715;

		private List<RectTransform> targets = new List<RectTransform>();

		private Vector2 direction;

		private float singleWidth;

		private float singleHeight;

		private float screenWidth;

		private float screenHeight;

		public MerryGoRoundType Type
		{
			get
			{
				return _type;
			}
			set
			{
				_type = value;
				((MerryGoRound)(this)).OnScrollTypeChange();
			}
		}

		protected unsafe override void OnEnable()
		{
			int num = 4;
			LayoutGroup layoutGroup = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (targets.Count > 0)
					{
						num = 7;
						break;
					}
					goto IL_0050;
				case 1:
					((Behaviour)(layoutGroup)).enabled = (((byte)(0))) != 0;
					goto IL_00dc;
				case 7:
				{
					Rect rect = ((RectTransform)(targets[0])).rect;
					singleWidth = ((Rect*)((nint)(&rect)))->width;
					rect = ((RectTransform)(targets[0])).rect;
					singleHeight = ((Rect*)((nint)(&rect)))->height;
					goto IL_0050;
				}
				case 3:
					Log.LogInfo((string)("merry go round init, child count: {0}"), (num3));
					layoutGroup = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponent<LayoutGroup>();
					if ((UnityEngine.Object)(layoutGroup) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00dc;
				default:
					((UIBehaviour)(this)).OnEnable();
					parent = ((UnityEngine.Component)(this)).transform as RectTransform;
					targets.Clear();
					num3 = ((Transform)(((UnityEngine.Component)(this)).transform)).childCount;
					num2 = 0;
					goto IL_01f1;
				case 5:
					num = ((num2 < num3) ? 0 : 3);
					break;
				case 0:
					targets.Add(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).GetChild((num2)))).GetComponent<RectTransform>());
					num2 += 1;
					goto IL_01f1;
				case 6:
					{
						screenWidth = Screen.width;
						screenHeight = Screen.height;
						((MerryGoRound)(this)).OnScrollTypeChange();
						return;
					}
					IL_00dc:
					num = 2;
					break;
					IL_01f1:
					num = 5;
					break;
					IL_0050:
					num = 6;
					break;
				}
			}
		}

		private void OnScrollTypeChange()
		{
			int num = 9;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					vector2 = new Vector2(1913848805, 1671585825);
					goto IL_0093;
				case 10:
					num = _type switch
					{
						MerryGoRoundType.TopToBottom => 4, 
						MerryGoRoundType.RightToLeft => 11, 
						MerryGoRoundType.BottomToTop => 2, 
						MerryGoRoundType.LeftToRight => 8, 
						_ => 13, 
					};
					break;
				case 5:
					vector2 = Vector2.zero;
					goto IL_00c4;
				default:
					num = _type switch
					{
						MerryGoRoundType.RightToLeft => 1, 
						MerryGoRoundType.LeftToRight => 6, 
						MerryGoRoundType.TopToBottom => 12, 
						MerryGoRoundType.BottomToTop => 7, 
						_ => 5, 
					};
					break;
				case 6:
					vector2 = Vector2.right;
					goto IL_00c4;
				case 1:
					vector2 = Vector2.left;
					goto IL_00c4;
				case 7:
					vector2 = Vector2.up;
					goto IL_00c4;
				case 12:
					vector2 = Vector2.down;
					goto IL_00c4;
				case 4:
					vector2 = new Vector2(1671585825, 1908845755);
					goto IL_0093;
				case 11:
					vector2 = new Vector2(1908845755, 1671585825);
					goto IL_0093;
				case 3:
					direction = vector2;
					if (targets.Count != 0)
					{
						num = 10;
						break;
					}
					return;
				case 13:
					vector2 = Vector2.right;
					goto IL_0093;
				case 2:
					vector2 = new Vector2(1671585825, 1913848805);
					goto IL_0093;
				case 0:
					{
						Vector2 vector = vector2;
						List<RectTransform>.Enumerator enumerator = targets.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								((RectTransform)(enumerator.Current)).pivot = (vector);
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
					IL_0093:
					num = 0;
					break;
					IL_00c4:
					num = 3;
					break;
				}
			}
		}

		private unsafe void Update()
		{
			int num = 1;
			RectTransform current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (targets.Count > 0)
					{
						break;
					}
					return;
				case 0:
				{
					List<RectTransform>.Enumerator enumerator = targets.GetEnumerator();
					try
					{
						while (true)
						{
							num = 5;
							while (true)
							{
								Rect rect;
								switch (num)
								{
								case 5:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 7;
									continue;
								case 9:
								{
									RectTransform rectTransform3 = current;
									float x2 = ((RectTransform)(current)).anchoredPosition.x;
									rect = ((RectTransform)(parent)).rect;
									((RectTransform)(rectTransform3)).anchoredPosition = (new Vector2(x2, ExprUtility.Negate((((Rect*)((nint)(&rect)))->height))));
									break;
								}
								default:
								{
									current = enumerator.Current;
									RectTransform rectTransform2 = current;
									((RectTransform)(rectTransform2)).anchoredPosition = ((((RectTransform)(rectTransform2)).anchoredPosition) + ((direction) * (speed * Time.deltaTime)));
									switch (_type)
									{
									case MerryGoRoundType.TopToBottom:
										num = 0;
										continue;
									case MerryGoRoundType.BottomToTop:
										num = 2;
										continue;
									case MerryGoRoundType.RightToLeft:
										num = 3;
										continue;
									case MerryGoRoundType.LeftToRight:
										num = 6;
										continue;
									}
									break;
								}
								case 2:
									if (((RectTransform)(current)).anchoredPosition.y > singleHeight)
									{
										num = 9;
										continue;
									}
									break;
								case 0:
								{
									float y = ((RectTransform)(current)).anchoredPosition.y;
									rect = ((RectTransform)(parent)).rect;
									if (y < ExprUtility.Subtract((0f - ((Rect*)((nint)(&rect)))->height), (singleHeight)))
									{
										num = 8;
										continue;
									}
									break;
								}
								case 1:
									((RectTransform)(current)).anchoredPosition = (new Vector2(0f - singleWidth, ((RectTransform)(current)).anchoredPosition.y));
									break;
								case 6:
								{
									float x = ((RectTransform)(current)).anchoredPosition.x;
									rect = ((RectTransform)(parent)).rect;
									if (x > ((Rect*)((nint)(&rect)))->width)
									{
										num = 1;
										continue;
									}
									break;
								}
								case 4:
								{
									RectTransform rectTransform = current;
									rect = ((RectTransform)(parent)).rect;
									((RectTransform)(rectTransform)).anchoredPosition = (new Vector2(((Rect*)((nint)(&rect)))->width + singleWidth, ((RectTransform)(current)).anchoredPosition.y));
									break;
								}
								case 3:
									if (((RectTransform)(current)).anchoredPosition.x < 1913848805)
									{
										num = 4;
										continue;
									}
									break;
								case 8:
									((RectTransform)(current)).anchoredPosition = (new Vector2(((RectTransform)(current)).anchoredPosition.x, singleHeight));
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
				num = 0;
			}
		}
	}
}
