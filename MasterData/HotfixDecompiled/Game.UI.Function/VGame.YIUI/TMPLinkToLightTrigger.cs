namespace VGame.YIUI
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class TMPLinkToLightTrigger : MonoBehaviour
	{
		private class TriggerCache
		{
			public GameObject obj;

			public RectTransform rect;

			public InvisibleLinkTrigger trigger;

			public Image img;
		}

		public class NeedCache
		{
			public Rect bounds;

			public string id;

			public NeedCache(Rect bounds, string id)
			{
				this.bounds = bounds;
				this.id = id;
			}
		}

		[CompilerGenerated]
		private sealed class <RefreshTriggers>d__14 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public float waitTime;

			public TMPLinkToLightTrigger <>4__this;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <RefreshTriggers>d__14(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private unsafe bool MoveNext()
			{
				int num = 3;
				int num7 = default;
				TMPLinkToLightTrigger tMPLinkToLightTrigger = default;
				List<NeedCache> list = default;
				TriggerCache triggerCache = default;
				int num3 = default;
				Rect bounds = default;
				string id = default;
				int num4 = default;
				TMP_LinkInfo tMP_LinkInfo = default;
				int num2 = default;
				TMP_CharacterInfo tMP_CharacterInfo = default;
				int num5 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num7 = <>1__state;
						tMPLinkToLightTrigger = <>4__this;
						num = ((num7 == 0) ? 4 : 1);
						break;
					case 2:
						return (byte)(0) != 0;
					case 1:
						num = ((num7 == (1)) ? 0 : 2);
						break;
					case 4:
						<>1__state = -1;
						<>2__current = Timing.WaitForSeconds((waitTime));
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 0:
					{
						<>1__state = -1;
						VGame.Core.Pool.PooledObject<List<NeedCache>> pooledObject = VGame.Core.Pool.ListPool<TMPLinkToLightTrigger.NeedCache>.Get(out list);
						try
						{
							num = 6;
							while (true)
							{
								switch (num)
								{
								case 26:
									triggerCache = tMPLinkToLightTrigger._allTriggers[num3];
									goto IL_01f6;
								case 2:
									list.Add(new NeedCache(bounds, id));
									goto IL_04cb;
								case 10:
									num = ((num4 < tMP_LinkInfo.linkTextLength) ? 20 : 16);
									break;
								case 9:
									if (num2 >= ((TMP_Text)(tMPLinkToLightTrigger.tmpText)).textInfo.linkInfo.Length)
									{
										goto IL_077c;
									}
									num = 18;
									break;
								case 1:
									tMPLinkToLightTrigger._allTriggers[num3].trigger.onClick = null;
									tMPLinkToLightTrigger._allTriggers[num3].trigger.linkId = string.Empty;
									((GameObject)(tMPLinkToLightTrigger._allTriggers[num3].obj)).SetActive((((byte)(0))) != 0);
									goto IL_069f;
								case 11:
								{
									Vector3 vector = ((Transform)(tMPLinkToLightTrigger._tmpRect)).TransformPoint((tMP_CharacterInfo.bottomLeft));
									Vector3 vector2 = ((Transform)(tMPLinkToLightTrigger._tmpRect)).TransformPoint((tMP_CharacterInfo.topRight));
									Vector3 vector3 = ((Transform)(tMPLinkToLightTrigger.triggerParent)).InverseTransformPoint((vector));
									Vector3 vector4 = ((Transform)(tMPLinkToLightTrigger.triggerParent)).InverseTransformPoint((vector2));
									bounds = new Rect(vector3.x, vector3.y, ExprUtility.Subtract((vector4.x), (vector3.x)), vector4.y - vector3.y);
									if (list.Count > 0)
									{
										num = 23;
										break;
									}
									goto IL_0764;
								}
								case 16:
									num2 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_03bf;
								case 19:
									if (!(tMP_CharacterInfo.topRight) == (tMP_CharacterInfo.bottomLeft))
									{
										num = 11;
										break;
									}
									goto IL_04cb;
								case 5:
									num2 = 0;
									goto IL_03bf;
								default:
									if (((TMP_Text)(tMPLinkToLightTrigger.tmpText)).textInfo.linkInfo.Length != 0)
									{
										num = 5;
										break;
									}
									goto IL_077c;
								case 14:
									num = ((num3 >= tMPLinkToLightTrigger._allTriggers.Count) ? 13 : 26);
									break;
								case 17:
									num = ((num3 >= list.Count) ? 12 : 14);
									break;
								case 0:
									((TMPLinkToLightTrigger)(tMPLinkToLightTrigger)).Apply((TMPLinkToLightTrigger.TriggerCache)(triggerCache), (list[num3].bounds), (string)(list[num3].id));
									goto IL_069f;
								case 20:
								{
									int num6 = tMP_LinkInfo.linkTextfirstCharacterIndex + num4;
									tMP_CharacterInfo = ((TMP_Text)(tMPLinkToLightTrigger.tmpText)).textInfo.characterInfo[num6];
									if (tMP_CharacterInfo.isVisible)
									{
										num = 19;
										break;
									}
									goto IL_04cb;
								}
								case 24:
									if (((GameObject)(tMPLinkToLightTrigger._allTriggers[num3].obj)).activeSelf)
									{
										num = 1;
										break;
									}
									goto IL_069f;
								case 18:
									tMP_LinkInfo = ((TMP_Text)(tMPLinkToLightTrigger.tmpText)).textInfo.linkInfo[num2];
									id = ((TMP_LinkInfo*)((nint)(&tMP_LinkInfo)))->GetLinkID();
									num4 = 0;
									goto IL_061c;
								case 8:
									if (!((GameObject)(triggerCache.obj)).activeSelf)
									{
										num = 22;
										break;
									}
									goto IL_04bf;
								case 4:
									num = ((num3 < num5) ? 17 : 7);
									break;
								case 22:
									((GameObject)(triggerCache.obj)).SetActive((((byte)(1))) != 0);
									goto IL_04bf;
								case 15:
								{
									Rect bounds2 = list[list.Count - (1)].bounds;
									Rect bounds3 = Rect.MinMaxRect((Mathf.Min((((Rect*)((nint)(&bounds2)))->xMin), (((Rect*)((nint)(&bounds)))->xMin))), (Mathf.Min((((Rect*)((nint)(&bounds2)))->yMin), (((Rect*)((nint)(&bounds)))->yMin))), (Mathf.Max((((Rect*)((nint)(&bounds2)))->xMax), (((Rect*)((nint)(&bounds)))->xMax))), (Mathf.Max((((Rect*)((nint)(&bounds2)))->yMax), (((Rect*)((nint)(&bounds)))->yMax))));
									list[list.Count - (1)] = new NeedCache(bounds3, id);
									goto IL_04cb;
								}
								case 21:
									num5 = Mathf.Max((list.Count), (tMPLinkToLightTrigger._allTriggers.Count));
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_06b7;
								case 25:
									num4 += 1;
									goto IL_061c;
								case 3:
									num3 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_06b7;
								case 12:
									if (num3 < tMPLinkToLightTrigger._allTriggers.Count)
									{
										num = 24;
										break;
									}
									goto IL_069f;
								case 23:
									if (Mathf.Abs((((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref list[ExprUtility.Subtract((list.Count), (ExprUtility.Xor((-2097817526), (-2097817525))))].bounds)))->y - ((Rect*)((nint)(&bounds)))->y)) < -1492999995)
									{
										num = 15;
										break;
									}
									goto IL_0764;
								case 13:
									triggerCache = ((TMPLinkToLightTrigger)(tMPLinkToLightTrigger)).CreateNew();
									tMPLinkToLightTrigger._allTriggers.Add(triggerCache);
									goto IL_01f6;
								case 7:
									{
										return (byte)(0) != 0;
									}
									IL_03bf:
									num = 9;
									break;
									IL_06b7:
									num = 4;
									break;
									IL_0764:
									num = 2;
									break;
									IL_04bf:
									num = 0;
									break;
									IL_061c:
									num = 10;
									break;
									IL_069f:
									num = 3;
									break;
									IL_077c:
									num = 21;
									break;
									IL_04cb:
									num = 25;
									break;
									IL_01f6:
									num = 8;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[Header("配置")]
		public TextMeshProUGUI tmpText;

		public Transform triggerParent;

		[Header("点击区域缩放")]
		public Vector2 linkAreaScale = Vector2.one;

		[Header("调试")]
		public bool showDebug;

		private List<TriggerCache> _allTriggers = new List<TriggerCache>();

		private Action<string> _clickCallback;

		private RectTransform _tmpRect;

		private CoroutineHandle coroutineHandle;

		private void Awake()
		{
						goto __obf_state_28_default;
			__obf_state_28_default:
				if ((UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
				{
					goto __obf_state_28_1;
				}
				goto IL_0047;
			__obf_state_28_4:
				triggerParent = _tmpRect;
				goto IL_0037;
			__obf_state_28_2:
				_tmpRect = ((UnityEngine.Component)(tmpText)).GetComponent<RectTransform>();
				if ((UnityEngine.Object)(triggerParent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_28_4;
				}
				goto IL_0037;
			__obf_state_28_1:
				tmpText = ((UnityEngine.Component)(this)).GetComponent<TextMeshProUGUI>();
				goto IL_0047;
			__obf_state_28_0:
				{
					((Graphic)(tmpText)).raycastTarget = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				}
			IL_0047:
				goto __obf_state_28_2;
			IL_0037:
				goto __obf_state_28_0;


		}

		public void AddListenClickLink(Action<string> callback)
		{
			_clickCallback = callback;
		}

		public void SetlinkAreaScale(Vector2 scale)
		{
			linkAreaScale = scale;
		}

		public void StartRefreshTriggers(float waitTime = 0.5f)
		{
						goto __obf_state_29_default;
			__obf_state_29_2:
				Timing.KillCoroutines((coroutineHandle));
				coroutineHandle = default;
				goto IL_0022;
			__obf_state_29_default:
				if ((coroutineHandle) != (default))
				{
					goto __obf_state_29_2;
				}
				goto IL_0022;
			__obf_state_29_0:
				{
					coroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((TMPLinkToLightTrigger)(this)).RefreshTriggers((waitTime))));
					return;
				}
			IL_0022:
				goto __obf_state_29_0;


		}

		[IteratorStateMachine(typeof(<RefreshTriggers>d__14))]
		public IEnumerator<float> RefreshTriggers(float waitTime)
		{
			return new <RefreshTriggers>d__14(0)
			{
				<>4__this = this,
				waitTime = waitTime
			};
		}

		private TriggerCache CreateNew()
		{
			GameObject gameObject = new GameObject("LinkTrigger");
			((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(triggerParent), (((byte)(0))) != 0);
			RectTransform rectTransform = ((GameObject)(gameObject)).AddComponent<RectTransform>();
			Vector2 vector = new Vector2(1671585825, 1671585825);
			((RectTransform)(rectTransform)).anchorMax = (vector);
			((RectTransform)(rectTransform)).anchorMin = (vector);
			((RectTransform)(rectTransform)).pivot = (new Vector2(1671585825, 1671585825));
			((Transform)(rectTransform)).localScale = (Vector3.one);
			Image image = ((GameObject)(gameObject)).AddComponent<Image>();
			((Graphic)(image)).raycastTarget = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
			InvisibleLinkTrigger trigger = ((GameObject)(gameObject)).AddComponent<InvisibleLinkTrigger>();
			return new TriggerCache
			{
				obj = gameObject,
				rect = rectTransform,
				trigger = trigger,
				img = image
			};
		}

		private unsafe void Apply(TriggerCache c, Rect bounds, string id)
		{
			int num = 3;
			Image image3 = default;
			Image image = default;
			Color color = default;
			while (true)
			{
				Image image2;
				Color color2;
				switch (num)
				{
				case 2:
					image2 = image3;
					color2 = new Color(1908845755, 1913848805, 1913848805, -1530698754);
					goto IL_0134;
				case 1:
					image2 = image3;
					color2 = Color.clear;
					goto IL_0134;
				case 0:
					{
						((Graphic)(image)).color = (color);
						c.trigger.linkId = id;
						c.trigger.onClick = _clickCallback;
						return;
					}
					IL_0134:
					color = color2;
					image = image2;
					num = 0;
					continue;
				}
				Vector2 vector = new Vector2(ExprUtility.Add((((Rect*)((nint)(&bounds)))->x), (((Rect*)((nint)(&bounds)))->width / -1492999995)), ((Rect*)((nint)(&bounds)))->y + ExprUtility.Divide((((Rect*)((nint)(&bounds)))->height), (-1492999995)));
				Vector2 vector2 = new Vector2(((Rect*)((nint)(&bounds)))->width * linkAreaScale.x, ((Rect*)((nint)(&bounds)))->height * linkAreaScale.y);
				((Transform)(c.rect)).localPosition = ((Vector3)(vector));
				((RectTransform)(c.rect)).sizeDelta = (vector2);
				Image img = c.img;
				if (!showDebug)
				{
					image3 = img;
					num = 1;
				}
				else
				{
					image3 = img;
					num = 2;
				}
			}
		}

		private void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((coroutineHandle) != (default))
					{
						break;
					}
					return;
				case 1:
					Timing.KillCoroutines((coroutineHandle));
					coroutineHandle = default;
					return;
				}
				num = 1;
			}
		}
	}
}
