namespace VGame.YIUI.BattleJumpText
{
	public class BattleJumpTextItem : MonoBehaviour, IComponentPoolable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<HorizontalOrVerticalLayoutGroup, RectTransform> <>9__30_0;

			internal RectTransform <Awake>b__30_0(HorizontalOrVerticalLayoutGroup layoutGroup)
			{
				return ((UnityEngine.Component)(layoutGroup)).GetComponent<RectTransform>();
			}
		}

		[CompilerGenerated]
		private sealed class <OnFollowTarget>d__45 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public float duration;

			public BattleJumpTextItem <>4__this;

			public Vector2 offset;

			public Transform followTarget;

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
			public <OnFollowTarget>d__45(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				BattleJumpTextItem battleJumpTextItem = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						duration -= Time.deltaTime;
						<>2__current = 338362722;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 4:
						<>1__state = -1;
						((RectTransform)(battleJumpTextItem.rectTransform)).anchoredPosition = ((offset) + (((UICameraMgr)(UICameraMgr.Instance)).WorldToScreenPos((((Transform)(followTarget)).position))));
						if (duration <= 1913848805)
						{
							num = 2;
							break;
						}
						goto IL_013b;
					case 6:
						num = ((num2 != (1)) ? 0 : 4);
						break;
					case 0:
						return (byte)(0) != 0;
					default:
						num2 = <>1__state;
						battleJumpTextItem = <>4__this;
						num = ((num2 != 0) ? 6 : 5);
						break;
					case 5:
						<>1__state = -1;
						goto IL_013b;
					case 2:
						{
							return (byte)(0) != 0;
						}
						IL_013b:
						num = 3;
						break;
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

		public static int[] uiParabolaAnimationHashArr;

		[SerializeField]
		protected bool PlayUIParabolaAnimation;

		[SerializeField]
		protected TextMeshProUGUI textValue;

		protected JumpTextData currentJumpTextData;

		[SerializeField]
		protected Transform Sign;

		[SerializeField]
		protected CanvasGroup CG_SignUp;

		[SerializeField]
		protected CanvasGroup CG_SignDown;

		[SerializeField]
		protected Animator animator;

		protected Animator[] animators;

		[SerializeField]
		protected Image iconImage;

		[SerializeField]
		protected RectTransform rectTransform;

		[SerializeField]
		protected Transform textX;

		[SerializeField]
		private CombatJumpText combatJumpText;

		[SerializeField]
		protected string symbol = "-";

		[SerializeField]
		protected Image imgCamp;

		protected RectTransform[] horizontalOrVerticalRects;

		protected static Color myTeamColor;

		protected static Color enemyTeamColor;

		public static Dictionary<JumpTextType, Dictionary<string, float>> animStateDurationClip;

		protected int _countDownGuid;

		private Transform poolParent;

		protected CoroutineHandle followCor;

		public bool InStateEnd;

		private CanvasGroup canvasGroup;

		protected YIUI_BattleJumpTextComponent jumpTextComponent;

		public virtual bool IsGroupJumpText => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		private static float AccumulateScaleStep => ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).JumpTextAccumulateScaleStep;

		private static float AccumulateScaleMax => Mathf.Max((1908845755), (((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).JumpTextAccumulateScaleMax));

		public virtual bool TryAccumulate(JumpTextData data)
		{
			return (byte)(0) != 0;
		}

		public virtual float GetAccumulateDuration()
		{
			return 1913848805;
		}

		public virtual ETTask PlayGroupExitAsync()
		{
			((BattleJumpTextItem)(this)).PlayEnd();
			return ETTask.CompletedTask;
		}

		protected void Awake()
		{
			int num = 0;
			Func<HorizontalOrVerticalLayoutGroup, RectTransform> func = default;
			HorizontalOrVerticalLayoutGroup[] array = default;
			BattleJumpTextItem battleJumpTextItem = default;
			while (true)
			{
				BattleJumpTextItem battleJumpTextItem2;
				HorizontalOrVerticalLayoutGroup[] array2;
				Func<HorizontalOrVerticalLayoutGroup, RectTransform> func2;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(animator))
					{
						num = 3;
						break;
					}
					goto IL_00c2;
				case 3:
					animator = ((UnityEngine.Component)(this)).GetComponent<Animator>();
					goto IL_00c2;
				case 1:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					TraceRt.ViewEnter((268443566));
					YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent = ((Entity)(instance)).GetOrAddComponent<YIUI_BattleJumpTextComponent>();
					TraceRt.ViewExit();
					jumpTextComponent = yIUI_BattleJumpTextComponent;
					battleJumpTextItem2 = this;
					array2 = ((UnityEngine.Component)(rectTransform)).GetComponentsInChildren<HorizontalOrVerticalLayoutGroup>();
					func2 = <>c.<>9__30_0;
					if (func2 == null)
					{
						func = func2;
						array = array2;
						battleJumpTextItem = battleJumpTextItem2;
						num = 4;
						break;
					}
					goto IL_00e6;
				}
				case 4:
					battleJumpTextItem2 = battleJumpTextItem;
					array2 = array;
					func2 = (<>c.<>9__30_0 = (HorizontalOrVerticalLayoutGroup layoutGroup) => ((UnityEngine.Component)(layoutGroup)).GetComponent<RectTransform>());
					goto IL_00e6;
				case 2:
					{
						battleJumpTextItem.horizontalOrVerticalRects = ((IEnumerable<RectTransform>)(((IEnumerable<HorizontalOrVerticalLayoutGroup>)(array)).Select((Func<HorizontalOrVerticalLayoutGroup, RectTransform>)(func)))).ToArray();
						animators = ((UnityEngine.Component)(rectTransform)).GetComponentsInChildren<Animator>((((byte)(1))) != 0);
						canvasGroup = GameObjectExt.GetOrAddComponent<CanvasGroup>((GameObject)(((UnityEngine.Component)(this)).gameObject));
						((CanvasGroup)(canvasGroup)).interactable = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						((CanvasGroup)(canvasGroup)).blocksRaycasts = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						return;
					}
					IL_00c2:
					num = 1;
					break;
					IL_00e6:
					func = func2;
					array = array2;
					battleJumpTextItem = battleJumpTextItem2;
					num = 2;
					break;
				}
			}
		}

		protected void SetAnimatorsEnabled(bool isEnabled)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = 0;
					break;
				case 3:
					((Behaviour)(animators[num2])).enabled = ((isEnabled ? ((byte)1) : ((byte)0))) != 0;
					num2 += 1;
					break;
				case 1:
					if (num2 < animators.Length)
					{
						num = 3;
						continue;
					}
					return;
				default:
					if (animators == null)
					{
						num = 4;
						continue;
					}
					goto IL_005e;
				case 4:
					{
						animators = ((UnityEngine.Component)(rectTransform)).GetComponentsInChildren<Animator>((((byte)(1))) != 0);
						goto IL_005e;
					}
					IL_005e:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public virtual float GetStateDuration(JumpTextType jumpTextType, string state)
		{
			int num = 6;
			int num2 = default;
			AnimationClip[] array = default;
			AnimationClip animationClip = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 < array.Length)
					{
						num = 10;
						break;
					}
					return 1913848805;
				case 5:
					if (animStateDurationClip[jumpTextType].ContainsKey(state))
					{
						num = 7;
						break;
					}
					goto IL_0073;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0185;
				case 7:
					return animStateDurationClip[jumpTextType][state];
				case 8:
					animStateDurationClip[jumpTextType][state] = ((AnimationClip)(animationClip)).length;
					return ((AnimationClip)(animationClip)).length + Time.deltaTime;
				case 9:
					animStateDurationClip[jumpTextType] = new Dictionary<string, float>();
					goto IL_0073;
				case 10:
					animationClip = array[num2];
					num = (((UnityEngine.Object)(animationClip)).name.EndsWith(state) ? 8 : 2);
					break;
				case 3:
					num = ((!animStateDurationClip.ContainsKey(jumpTextType)) ? 9 : 5);
					break;
				default:
					if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						return 1913848805;
					}
					num = 4;
					break;
				case 0:
					array = ((RuntimeAnimatorController)(((Animator)(animator)).runtimeAnimatorController)).animationClips;
					num2 = 0;
					goto IL_0185;
				case 4:
					{
						if ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController) == (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						num = 3;
						break;
					}
					IL_0185:
					num = 1;
					break;
					IL_0073:
					num = 0;
					break;
				}
			}
		}

		public unsafe virtual void ShowJumpText(JumpTextData data, float startDuration, float loopDuration)
		{
			int num = 11;
			RectTransform rectTransform4 = default;
			Vector2 vector4 = default;
			Image image2 = default;
			RectTransform rectTransform2 = default;
			float num2 = default;
			Transform transform2 = default;
			Image image4 = default;
			Color color2 = default;
			Transform transform3 = default;
			Vector3 vector3 = default;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				Image image3;
				Color color;
				RectTransform rectTransform3;
				Vector2 vector;
				Transform transform;
				Vector3 vector2;
				switch (num)
				{
				case 3:
					((RectTransform)(rectTransform4)).anchoredPosition = (vector4);
					if ((UnityEngine.Object)(imgCamp))
					{
						num = 15;
						break;
					}
					goto IL_0152;
				case 6:
					image3 = image2;
					color = enemyTeamColor;
					goto IL_03a8;
				case 1:
					rectTransform3 = rectTransform2;
					vector = data.SpawnReferencePosition;
					goto IL_037f;
				case 16:
					((Animator)(animator)).Play((BattleJumpTextDefine.StartHash), (0), (1913848805));
					goto IL_019a;
				case 8:
					rectTransform3 = rectTransform2;
					vector = Vector2.zero;
					goto IL_037f;
				default:
					currentJumpTextData = data;
					((BattleJumpTextItem)(this)).ApplySpawnParent((JumpTextData)(data));
					InStateEnd = (byte)(0) != 0;
					((BattleJumpTextItem)(this)).SetAnimatorsEnabled((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((UnityEngine.Object)(animator))
					{
						num = 7;
						break;
					}
					goto IL_019a;
				case 7:
					if ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController))
					{
						num = 16;
						break;
					}
					goto IL_019a;
				case 14:
				{
					num2 = ((BattleJumpTextItem)(this)).CalcScale((JumpTextData)(data));
					Transform transform4 = ((UnityEngine.Component)(this)).transform;
					if (!(UnityEngine.Object)(data.SpawnParent))
					{
						transform2 = transform4;
						num = 12;
					}
					else
					{
						transform2 = transform4;
						num = 0;
					}
					break;
				}
				case 4:
					((Graphic)(image4)).color = (color2);
					goto IL_0152;
				case 19:
				{
					((Transform)(transform3)).localScale = (vector3);
					CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr2 == null)
					{
						countDownMgr = countDownMgr2;
						num = 9;
					}
					else
					{
						countDownMgr = countDownMgr2;
						num = 17;
					}
					break;
				}
				case 12:
					transform = transform2;
					vector2 = (Vector3.one) * (num2);
					goto IL_033d;
				case 13:
					((BattleJumpTextItem)(this)).SetModificationIndicator((JumpTextData)(data));
					((BattleJumpTextItem)(this)).SetIconImage((JumpTextData)(data));
					((BattleJumpTextItem)(this)).OnShowJumpText((JumpTextData)(data));
					((BattleJumpTextItem)(this)).HandleFollow((JumpTextData)(data));
					((BattleJumpTextItem)(this)).ForceRebuildLayoutImmediate();
					if ((UnityEngine.Object)(combatJumpText))
					{
						num = 5;
						break;
					}
					goto IL_02f8;
				case 17:
					((CountDownMgr)(countDownMgr)).Add(ref _countDownGuid, (startDuration + loopDuration), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(PlayEnd)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 9;
				case 9:
					num = 2;
					break;
				case 0:
					transform = transform2;
					vector2 = Vector3.one;
					goto IL_033d;
				case 18:
					image3 = image2;
					color = myTeamColor;
					goto IL_03a8;
				case 5:
					((CombatJumpText)(combatJumpText)).Play();
					goto IL_02f8;
				case 15:
				{
					Image image = imgCamp;
					if (!data.IsMyTeam)
					{
						image2 = image;
						num = 6;
					}
					else
					{
						image2 = image;
						num = 18;
					}
					break;
				}
				case 2:
				{
					RectTransform rectTransform = this.rectTransform;
					if (!(UnityEngine.Object)(data.SpawnParent))
					{
						rectTransform2 = rectTransform;
						num = 1;
					}
					else
					{
						rectTransform2 = rectTransform;
						num = 8;
					}
					break;
				}
				case 10:
					{
						((BattleJumpTextItem)(this)).PlayJumpSound((JumpTextData)(data));
						return;
					}
					IL_0152:
					num = 13;
					break;
					IL_019a:
					num = 14;
					break;
					IL_02f8:
					num = 10;
					break;
					IL_033d:
					vector3 = vector2;
					transform3 = transform;
					num = 19;
					break;
					IL_037f:
					vector4 = vector;
					rectTransform4 = rectTransform3;
					num = 3;
					break;
					IL_03a8:
					color2 = color;
					image4 = image3;
					num = 4;
					break;
				}
			}
		}

		public void PostShow()
		{
			int num = 1;
			JumpTextArea jumpTextArea = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((JumpTextArea)(jumpTextArea)).Init();
					return;
				}
				jumpTextArea = ((UnityEngine.Component)(rectTransform)).GetComponent<JumpTextArea>();
				if ((UnityEngine.Object)(jumpTextArea))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void ForceRebuildLayoutImmediate()
		{
			int num2 = default;
						goto __obf_state_1007_default;
			__obf_state_1007_3:
				if (num2 >= horizontalOrVerticalRects.Length)
				{
					return;
				}
				goto __obf_state_1007_0;
			__obf_state_1007_1:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0033;
			__obf_state_1007_default:
				if (horizontalOrVerticalRects != null)
				{
					goto __obf_state_1007_1;
				}
				return;
			__obf_state_1007_0:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(horizontalOrVerticalRects[num2]));
					num2 += 1;
					goto IL_0033;
				}
			IL_0033:
				goto __obf_state_1007_3;


		}

		public float CalcScale(JumpTextData data)
		{
			return ExprUtility.Multiply((((BattleJumpTextItem)(this)).CalcScale((JumpTextType)((int)((JumpTextData)(data)).Type), (data.ScaleModifier), (data.CalcDistanceScale), ((data.IsOnStage ? ((byte)1) : ((byte)0))) != 0)), (BattleJumpTextItem.CalcAccumulateScale((data.AccumulateCount))));
		}

		private static float CalcAccumulateScale(int accumulateCount)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (accumulateCount <= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return 1908845755;
					}
					break;
				case 1:
					return Mathf.Min((1908845755 + BattleJumpTextItem.AccumulateScaleStep * (float)(accumulateCount - (1))), (BattleJumpTextItem.AccumulateScaleMax));
				}
				num = 1;
			}
		}

		public float CalcScale(JumpTextType type, float scaleModifier, float calcDistanceScale, bool isMainMember)
		{
			return ((!isMainMember) ? 1 : 0) switch
			{
				0 => Mathf.Clamp((ExprUtility.Multiply((((JumpTextType)((int)type)).GetBaseScale() * scaleModifier), (calcDistanceScale))), (JumpTextSetting.FinalMinScale), (JumpTextSetting.FinalMaxScale)), 
				_ => ExprUtility.Multiply((((JumpTextType)((int)type)).GetBaseScale()), (scaleModifier)) * calcDistanceScale, 
			};
		}

		protected void HandleFollow(JumpTextData data)
		{
			Vector2 vector = default;
			(Transform, Vector2) tuple = default;
						goto __obf_state_1008_default;
			__obf_state_1008_0:
				vector = (data.SpawnReferencePosition) - (tuple.Item2);
				if ((followCor) != (default))
				{
					goto __obf_state_1008_3;
				}
				goto IL_0063;
			__obf_state_1008_3:
				Timing.KillCoroutines((followCor));
				goto IL_0063;
			__obf_state_1008_1:
				if (data.FollowLogicId == 0)
				{
					return;
				}
				goto __obf_state_1008_2;
			__obf_state_1008_default:
				if (!(data.FollowTargetDuration <= 1913848805))
				{
					goto __obf_state_1008_1;
				}
				return;
			__obf_state_1008_2:
				tuple = ((BattleJumpTextItem)(this)).FindClosestPoint((data.FollowLogicId), (data.SpawnReferencePosition));
				if (!(UnityEngine.Object)(tuple.Item1) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1008_0;
				}
				return;
			__obf_state_1008_4:
				{
					followCor = Timing.RunCoroutine((IEnumerator<float>)(((BattleJumpTextItem)(this)).OnFollowTarget((data.FollowTargetDuration), (Transform)(tuple.Item1), (vector))));
					return;
				}
			IL_0063:
				goto __obf_state_1008_4;


		}

		protected unsafe (Transform followTarget, Vector2 screenPos) FindClosestPoint(int logicId, Vector2 currentPos)
		{
			int num = 4;
			UnitView unitView2 = default;
			float num3 = default;
			Transform item = default;
			Vector2 vector = default;
			int num2 = default;
			Transform transform = default;
			float num4 = default;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					UnitView unitView = UnitViewRegistry.ViewOf((logicId));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 10;
					}
					else
					{
						unitView2 = unitView;
						num = 8;
					}
					break;
				}
				case 2:
					num3 = 198212703;
					item = null;
					vector = Vector2.zero;
					num2 = 1;
					goto IL_017f;
				case 11:
				{
					vector = ((UICameraMgr)(UICameraMgr.Instance)).WorldToScreenPos((((Transform)(transform)).position));
					Vector2 vector2 = (currentPos) - (vector);
					num4 = ((Vector2*)((nint)(&vector2)))->sqrMagnitude;
					if (num4 < num3)
					{
						num = 0;
						break;
					}
					goto IL_01a6;
				}
				case 3:
					virtualSkeletonPointComponent = (VirtualSkeletonPointComponent)obj2;
					num = ((virtualSkeletonPointComponent == null) ? 5 : 2);
					break;
				case 7:
					transform = ((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent)).GetAtkVirtualPoint((num2));
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_01a6;
				case 8:
					obj = ((Entity)(unitView2)).GetComponent<VirtualSkeletonPointComponent>();
					goto IL_01da;
				case 1:
					num = ((num2 >= 4) ? 6 : 7);
					break;
				case 0:
					num3 = num4;
					item = transform;
					goto IL_01a6;
				case 10:
					obj = null;
					goto IL_01da;
				case 5:
					return (followTarget: null, screenPos: Vector2.zero);
				case 9:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_017f;
				case 6:
					{
						return (followTarget: item, screenPos: vector);
					}
					IL_01da:
					obj2 = obj;
					num = 3;
					break;
					IL_01a6:
					num = 9;
					break;
					IL_017f:
					num = 1;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<OnFollowTarget>d__45))]
		protected IEnumerator<float> OnFollowTarget(float duration, Transform followTarget, Vector2 offset)
		{
			return new <OnFollowTarget>d__45(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this,
				duration = duration,
				followTarget = followTarget,
				offset = offset
			};
		}

		public void RestartCountDown()
		{
			int num = 0;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((CountDownMgr)(countDownMgr)).Restart((_countDownGuid));
					return;
				}
				CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
				if (countDownMgr2 == null)
				{
					countDownMgr = countDownMgr2;
					num = 2;
				}
				else
				{
					countDownMgr = countDownMgr2;
					num = 1;
				}
			}
		}

		public void PlayEnd()
		{
			int num = 4;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((CombatJumpText)(combatJumpText)).Stop();
					return;
				case 1:
				{
					CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr2 == null)
					{
						countDownMgr = countDownMgr2;
						num = 0;
					}
					else
					{
						countDownMgr = countDownMgr2;
						num = 3;
					}
					continue;
				}
				default:
					if (InStateEnd)
					{
						return;
					}
					num = 2;
					continue;
				case 6:
					((BattleJumpTextItem)(this)).PlayEndAnimationIfPresent();
					if ((UnityEngine.Object)(combatJumpText))
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					break;
				case 7:
					_countDownGuid = 0;
					goto IL_002e;
				case 2:
					if (_countDownGuid != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 3:
					{
						((CountDownMgr)(countDownMgr)).Remove((_countDownGuid));
						break;
					}
					IL_002e:
					num = 6;
					continue;
				}
				num = 7;
			}
		}

		protected void PlayEnd(double residuetime, double elapsetime, double totaltime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CombatJumpText)(combatJumpText)).Stop();
					return;
				}
				InStateEnd = (byte)(1) != 0;
				((BattleJumpTextItem)(this)).PlayEndAnimationIfPresent();
				if ((UnityEngine.Object)(combatJumpText))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void PlayEndAnimationIfPresent()
		{
						goto __obf_state_1009_default;
			__obf_state_1009_3:
				if (((Behaviour)(animator)).isActiveAndEnabled)
				{
					goto __obf_state_1009_2;
				}
				return;
			__obf_state_1009_4:
				((Animator)(animator)).Play((BattleJumpTextDefine.EndHash), (ExprUtility.Multiply((-1691519837), (0))), (1913848805));
				return;
			__obf_state_1009_default:
				if ((UnityEngine.Object)(animator))
				{
					goto __obf_state_1009_3;
				}
				return;
			__obf_state_1009_2:
				if ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController))
				{
					goto __obf_state_1009_1;
				}
				return;
			__obf_state_1009_1:
				if (((Animator)(animator)).HasState((0), (BattleJumpTextDefine.EndHash)))
				{
					goto __obf_state_1009_4;
				}
				return;


		}

		protected virtual void SetIconImage(JumpTextData data)
		{
			int num = 4;
			Image image2 = default;
			Image image3 = default;
			Color color = default;
			while (true)
			{
				Image image4;
				Color color2;
				switch (num)
				{
				case 2:
					image4 = image2;
					color2 = myTeamColor;
					goto IL_0148;
				case 6:
					if (!(UnityEngine.Object)(iconImage))
					{
						return;
					}
					num = 5;
					break;
				case 1:
					((ETTask)(((Image)(iconImage)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				case 5:
					((GameObject)(((UnityEngine.Component)(iconImage)).gameObject)).SetActive((((data.Icon != null) ? ((byte)1) : ((byte)0))) != 0);
					if (data.Icon != null)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					image4 = image2;
					color2 = enemyTeamColor;
					goto IL_0148;
				default:
					if ((UnityEngine.Object)(imgCamp))
					{
						num = 7;
						break;
					}
					goto IL_00d2;
				case 3:
					((Graphic)(image3)).color = (color);
					goto IL_00d2;
				case 7:
					{
						Image image = imgCamp;
						if (!data.IsMyTeam)
						{
							image2 = image;
							num = 0;
						}
						else
						{
							image2 = image;
							num = 2;
						}
						break;
					}
					IL_0148:
					color = color2;
					image3 = image4;
					num = 3;
					break;
					IL_00d2:
					num = 6;
					break;
				}
			}
		}

		protected virtual void SetModificationIndicator(JumpTextData data)
		{
			int num = 4;
			CanvasGroup canvasGroup5 = default;
			int num4 = default;
			CanvasGroup canvasGroup2 = default;
			CanvasGroup canvasGroup4 = default;
			CanvasGroup canvasGroup3 = default;
			int num3 = default;
			while (true)
			{
				CanvasGroup canvasGroup;
				int num2;
				CanvasGroup canvasGroup6;
				int num5;
				switch (num)
				{
				case 8:
					((CanvasGroup)(canvasGroup5)).alpha = (num4);
					return;
				case 3:
					canvasGroup = canvasGroup2;
					num2 = 1;
					goto IL_01db;
				case 5:
				{
					CanvasGroup cG_SignDown = CG_SignDown;
					if (!(data.ModificationIndicator) < ((FP)(0)))
					{
						canvasGroup4 = cG_SignDown;
						num = 2;
					}
					else
					{
						canvasGroup4 = cG_SignDown;
						num = 1;
					}
					break;
				}
				case 0:
					num = ((data.ModSourceCount <= ExprUtility.Multiply((-1691519837), (0))) ? 9 : 5);
					break;
				case 2:
					canvasGroup6 = canvasGroup4;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b4;
				case 1:
					canvasGroup6 = canvasGroup4;
					num5 = 1;
					goto IL_01b4;
				case 7:
				{
					((CanvasGroup)(canvasGroup3)).alpha = (num3);
					CanvasGroup cG_SignUp = CG_SignUp;
					if (!(data.ModificationIndicator) > ((FP)(0)))
					{
						canvasGroup2 = cG_SignUp;
						num = 6;
					}
					else
					{
						canvasGroup2 = cG_SignUp;
						num = 3;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(Sign))
					{
						num = 0;
						break;
					}
					return;
				case 6:
					canvasGroup = canvasGroup2;
					num2 = 0;
					goto IL_01db;
				case 9:
					{
						((CanvasGroup)(CG_SignDown)).alpha = (1913848805);
						((CanvasGroup)(CG_SignUp)).alpha = (1913848805);
						return;
					}
					IL_01db:
					num4 = num2;
					canvasGroup5 = canvasGroup;
					num = 8;
					break;
					IL_01b4:
					num3 = num5;
					canvasGroup3 = canvasGroup6;
					num = 7;
					break;
				}
			}
		}

		public virtual void OnShowJumpText(JumpTextData data)
		{
						goto __obf_state_1010_default;
			__obf_state_1010_10:
				((GameObject)(((UnityEngine.Component)(textX)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_021c;
			__obf_state_1010_0:
				if ((UnityEngine.Object)(textValue))
				{
					goto __obf_state_1010_11;
				}
				return;
			__obf_state_1010_5:
				if ((UnityEngine.Object)(textValue))
				{
					goto __obf_state_1010_1;
				}
				goto IL_01fa;
			__obf_state_1010_3:
				((GameObject)(((UnityEngine.Component)(textX)).gameObject)).SetActive((((byte)(1))) != 0);
				goto IL_0082;
			__obf_state_1010_6:
				if (((JumpTextData)(data)).Type == (JumpTextType)(10))
				{
					goto __obf_state_1010_9;
				}
				goto IL_01fa;
			__obf_state_1010_11:
				((TMP_Text)(textValue)).text = (string)(ZString.Format((string)("{0}{1}"), (string)(symbol), (data.Value)));
				return;
			__obf_state_1010_2:
				if ((UnityEngine.Object)(textX))
				{
					goto __obf_state_1010_10;
				}
				goto IL_021c;
			__obf_state_1010_4:
				((GameObject)(((UnityEngine.Component)(textValue)).gameObject)).SetActive((((byte)(1))) != 0);
				goto IL_01e4;
			__obf_state_1010_7:
				if ((UnityEngine.Object)(textValue))
				{
					goto __obf_state_1010_4;
				}
				goto IL_01e4;
			__obf_state_1010_1:
				((GameObject)(((UnityEngine.Component)(textValue)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_01fa;
			__obf_state_1010_default:
				if ((UnityEngine.Object)(textX))
				{
					goto __obf_state_1010_3;
				}
				goto IL_0082;
			__obf_state_1010_9:
				{
					if (data.Value <= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto __obf_state_1010_2;
					}
					goto IL_01fa;
				}
			IL_01fa:
				goto __obf_state_1010_0;
			IL_01e4:
				goto __obf_state_1010_6;
			IL_021c:
				goto __obf_state_1010_5;
			IL_0082:
				goto __obf_state_1010_7;


		}

		protected void ApplySpawnParent(JumpTextData data)
		{
						goto __obf_state_1011_default;
			__obf_state_1011_3:
				if (!(UnityEngine.Object)(data.SpawnParent))
				{
					return;
				}
				goto __obf_state_1011_1;
			__obf_state_1011_0:
				poolParent = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
				goto IL_001e;
			__obf_state_1011_default:
				if (!(UnityEngine.Object)(poolParent))
				{
					goto __obf_state_1011_0;
				}
				goto IL_001e;
			__obf_state_1011_1:
				{
					((Transform)(((UnityEngine.Component)(this)).transform)).SetParent((Transform)(data.SpawnParent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Transform)(((UnityEngine.Component)(this)).transform)).SetAsLastSibling();
					((Transform)(((UnityEngine.Component)(this)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((UnityEngine.Component)(this)).transform)).localScale = (Vector3.one);
					return;
				}
			IL_001e:
				goto __obf_state_1011_3;


		}

		protected void RestorePoolParent()
		{
						goto __obf_state_1012_default;
			__obf_state_1012_0:
				((Transform)(((UnityEngine.Component)(this)).transform)).SetParent((Transform)(poolParent), (((byte)(0))) != 0);
				return;
			__obf_state_1012_default:
				if ((UnityEngine.Object)(poolParent))
				{
					goto __obf_state_1012_2;
				}
				return;
			__obf_state_1012_2:
				if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) != (UnityEngine.Object)(poolParent))
				{
					goto __obf_state_1012_0;
				}
				return;


		}

		public virtual void OnRelease()
		{
						goto __obf_state_1013_default;
			__obf_state_1013_6:
				Timing.KillCoroutines((followCor));
				followCor = default;
				goto IL_0099;
			__obf_state_1013_8:
				((Animator)(animator)).StopPlayback();
				((Animator)(animator)).Rebind();
				goto IL_00d5;
			__obf_state_1013_5:
				if ((UnityEngine.Object)(this))
				{
					goto __obf_state_1013_3;
				}
				goto IL_00d5;
			__obf_state_1013_3:
				if ((UnityEngine.Object)(animator))
				{
					goto __obf_state_1013_0;
				}
				goto IL_00d5;
			__obf_state_1013_0:
				if ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController))
				{
					goto __obf_state_1013_8;
				}
				goto IL_00d5;
			__obf_state_1013_1:
				((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_countDownGuid));
				_countDownGuid = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0140;
			__obf_state_1013_2:
				if ((followCor) != (default))
				{
					goto __obf_state_1013_6;
				}
				goto IL_0099;
			__obf_state_1013_default:
				((BattleJumpTextItem)(this)).RestorePoolParent();
				((RectTransform)(rectTransform)).anchoredPosition = ((Vector2.one) * (-606114301));
				((Transform)(((UnityEngine.Component)(this)).transform)).localScale = (Vector3.one);
				((CanvasGroup)(canvasGroup)).alpha = (1913848805);
				currentJumpTextData = null;
				if (_countDownGuid != 0)
				{
					goto __obf_state_1013_1;
				}
				goto IL_0140;
			__obf_state_1013_7:
				{
					((BattleJumpTextItem)(this)).SetAnimatorsEnabled((((byte)(0))) != 0);
					return;
				}
			IL_0099:
				goto __obf_state_1013_5;
			IL_0140:
				goto __obf_state_1013_2;
			IL_00d5:
				goto __obf_state_1013_7;


		}

		public void OnGet()
		{
			((CanvasGroup)(canvasGroup)).alpha = (1908845755);
		}

		internal void PlayJumpSound(JumpTextData data)
		{
			if (data == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((data.Value <= 0) ? 9 : 12);
					continue;
				case 10:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30113), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 13:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((0x35B99FE7 ^ 901376579), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 3:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((-571703731), (1830542594))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 5:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30105), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30110), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30108), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				case 7:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30107), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 4:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30109), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 6:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30109), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 9:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((1352536643), (-1352506531))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 12:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((1730761909), (-62867878))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 8:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30107), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				}
				switch (((JumpTextData)(data)).Type)
				{
				case JumpTextType.DirectDamage:
					num = 4;
					break;
				case JumpTextType.StrikeDamage:
					num = 5;
					break;
				case JumpTextType.BuffGain:
					num = 13;
					break;
				case JumpTextType.Dodged:
					num = 0;
					break;
				case JumpTextType.UnAvoid:
					num = 6;
					break;
				case JumpTextType.PerfectBlocked:
					num = 8;
					break;
				case JumpTextType.CrushDamage:
					num = 3;
					break;
				case JumpTextType.NumericalGainAP:
					num = 2;
					break;
				case JumpTextType.BlockDamage:
					num = 7;
					break;
				default:
					return;
				case JumpTextType.NumericalGainCRP:
					num = 10;
					break;
				case JumpTextType.NumericalGainHP:
					num = 11;
					break;
				case JumpTextType.None:
					return;
				}
			}
		}

		static BattleJumpTextItem()
		{
			int[] array = new int[5];
			array[0] = Animator.StringToHash((string)("parabola1"));
			array[1] = Animator.StringToHash((string)("parabola2"));
			array[2] = Animator.StringToHash((string)("parabola3"));
			array[3] = Animator.StringToHash((string)("parabola4"));
			array[4] = Animator.StringToHash((string)("parabola5"));
			uiParabolaAnimationHashArr = array;
			myTeamColor = new Color(279876685, 1737047654, -1321623472, 1908845755);
			enemyTeamColor = new Color(1274975877, 824595117, 216953973, 1908845755);
			animStateDurationClip = new Dictionary<JumpTextType, Dictionary<string, float>>();
		}
	}
}
