namespace VGame.YIUI.Common
{
	public sealed class Item_AssistCard_Big : Item_AssistCard_BigBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAllAnimByEvent>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_AssistCard_Big <>4__this;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			public int addParentFrame;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_AssistCard_Big item_AssistCard_Big = <>4__this;
				try
				{
					int num2 = 0;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<_taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
							break;
						default:
							if ((uint)num > (uint)(1))
							{
								goto IL_0043;
							}
							break;
						}
						break;
						IL_0043:
						num2 = 1;
					}
					try
					{
						num2 = ((num != 0) ? 5 : 4);
						ETTask eTTask = default;
						int num5 = default;
						UIAnimationAdapter uIAnimationAdapter = default;
						int num3 = default;
						int num4 = default;
						while (true)
						{
							int num6;
							switch (num2)
							{
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0419;
							case 12:
								num6 = ((UIAnimationAdapter)(item_AssistCard_Big.uIAnimationAdapter)).GetPlayDelayFrame((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame));
								goto IL_0425;
							case 11:
								((ETTask)(eTTask)).GetResult();
								break;
							case 17:
								num5 = 1;
								goto IL_00e2;
							case 8:
								num6 = addParentFrame;
								goto IL_0425;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								num2 = ((num == (1)) ? 9 : 3);
								continue;
							case 7:
								list.Add(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (num3)));
								goto IL_0200;
							case 15:
								uIAnimationAdapter = ((Item_AssistCard_Big)(item_AssistCard_Big)).GetStarAdapter((num5));
								if ((UnityEngine.Object)(uIAnimationAdapter))
								{
									num2 = 13;
									continue;
								}
								goto IL_0200;
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_029c;
							case 18:
								num5 = ExprUtility.Add((num5), (1));
								goto IL_00e2;
							case 0:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0419;
							case 10:
								if (((GameObject)(((UnityEngine.Component)(uIAnimationAdapter)).gameObject)).activeInHierarchy)
								{
									num2 = 7;
									continue;
								}
								goto IL_0200;
							case 1:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_029c;
							case 13:
								if (!(UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(item_AssistCard_Big.uIAnimationAdapter))
								{
									num2 = 10;
									continue;
								}
								goto IL_0200;
							case 6:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 16:
								num2 = ((num5 <= 5) ? 15 : 1);
								continue;
							case 3:
								list.Add(((UIBase)(item_AssistCard_Big)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame)));
								num2 = ((!(UnityEngine.Object)(item_AssistCard_Big.uIAnimationAdapter) != (UnityEngine.Object)(null)) ? 8 : 12);
								continue;
							case 19:
								num3 = num4;
								num2 = (((Item_AssistCard_Big)(item_AssistCard_Big)).PlayStarAnimOnShowHide ? 17 : 0);
								continue;
							case 14:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0200:
								num2 = 18;
								continue;
								IL_0419:
								num2 = 11;
								continue;
								IL_00e2:
								num2 = 16;
								continue;
								IL_029c:
								num2 = 14;
								continue;
								IL_0425:
								num4 = num6;
								num2 = 19;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<_taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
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
					<>1__state = -2;
					<_taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<_taskList>5__2 = default;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnimationWithDelay>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const float LevelBgPaddingLeft = 37f;

		private const float LevelBgPaddingRight = 37f;

		private const float LevelTitleWidth = 40.52f;

		private const string LevelRollAnimName = "UI_AssistCardStarRatingPanel_Level";

		private const string ZoomOutHitAreaPath = "Btn_ZoomOutArea";

		private RectTransform _zoomOutHitArea;

		private Vector2 _lvValuePos;

		private Vector2 _lvValue1Pos;

		private int _rollFromLevel;

		private int _rollToLevel;

		private CAssistConf _cfg;

		public bool PlayStarAnimOnShowHide { get; set; } = (byte)(1) != 0;

		protected override void Initialize()
		{
			_lvValuePos = ((RectTransform)(((TMP_Text)(((Item_AssistCard_BigBase)(this)).u_ComTxt_LvValueTextMeshProUGUI)).rectTransform)).anchoredPosition;
			_lvValue1Pos = ((RectTransform)(((TMP_Text)(((Item_AssistCard_BigBase)(this)).u_ComTxt_LvValue_1TextMeshProUGUI)).rectTransform)).anchoredPosition;
			_zoomOutHitArea = ((Transform)(OwnerRectTransform)).Find((string)("Btn_ZoomOutArea")) as RectTransform;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void UpdateData(Item_AssistCardData item_AssistCardData)
		{
			CAssistConf cAssistConf = default;
						goto __obf_state_1220_default;
			__obf_state_1220_2:
				_cfg = cAssistConf;
				VGame.YIUI.TextureLoader.SetTextureByName((Image)(((Item_AssistCard_BigBase)(this)).u_ComImg_IllustrationImage), (string)(((CAssistConf)(cAssistConf)).CardArtwork), (string)("Item_AssistCard_Big"), (((byte)(0))) != 0);
				((Item_AssistCard_BigBase)(this)).ApplyStateCardRarity((Item_AssistCard_BigBase.ECardRarity)((int)Item_AssistCard_Big.ToCardRarityState((CardRarityEnum)((int)((CAssistConf)(cAssistConf)).Rarity))));
				((Item_AssistCard_BigBase)(this)).ApplyStateStarsNum((Item_AssistCard_BigBase.EStarsNum)((int)Item_AssistCard_Big.ToStarsNumState((item_AssistCardData.star))));
				((GameObject)(((UnityEngine.Component)(((Item_AssistCard_BigBase)(this)).u_ComCardStarLevelRectTransform)).gameObject)).SetActive(((item_AssistCardData.isHave ? ((byte)1) : ((byte)0))) != 0);
				((TMP_Text)(((Item_AssistCard_BigBase)(this)).u_ComTxt_CardNameTextMeshProUGUI)).text = (string)(((CAssistConf)(cAssistConf)).Name);
				((GameObject)(((UnityEngine.Component)(((Item_AssistCard_BigBase)(this)).u_ComLevelRectTransform)).gameObject)).SetActive(((item_AssistCardData.isHave ? ((byte)1) : ((byte)0))) != 0);
				if (item_AssistCardData.isHave)
				{
					goto __obf_state_1220_1;
				}
				return;
			__obf_state_1220_default:
				cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((item_AssistCardData.id));
				if (cAssistConf == null)
				{
					return;
				}
				goto __obf_state_1220_2;
			__obf_state_1220_1:
				((Item_AssistCard_Big)(this)).SetLevel((item_AssistCardData.level));
				return;


		}

		public void OverrideStar(int star)
		{
			((Item_AssistCard_BigBase)(this)).ApplyStateStarsNum((Item_AssistCard_BigBase.EStarsNum)((int)Item_AssistCard_Big.ToStarsNumState((star))));
		}

		public void SetLevelRoll(int beforeLevel, int afterLevel)
		{
			_rollFromLevel = beforeLevel;
			_rollToLevel = afterLevel;
			((TMP_Text)(((Item_AssistCard_BigBase)(this)).u_ComTxt_LvTitleTextMeshProUGUI)).text = (string)("LV.");
			((TMP_Text)(((Item_AssistCard_BigBase)(this)).u_ComTxt_LvValueTextMeshProUGUI)).text = (string)(beforeLevel.ToString());
			((TMP_Text)(((Item_AssistCard_BigBase)(this)).u_ComTxt_LvValue_1TextMeshProUGUI)).text = (string)(afterLevel.ToString());
			((Item_AssistCard_Big)(this)).ResetLevelRoll();
			((Item_AssistCard_Big)(this)).RefreshLevelBgWidth();
		}

		public void PlayLevelRoll()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_rollFromLevel == _rollToLevel)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((UIAnimationAdapter)(((Item_AssistCard_BigBase)(this)).u_ComItem_AssistCard_BigUIAnimationAdapter)).PlayByCustomAnimEvent((string)("UI_AssistCardStarRatingPanel_Level")))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private void ResetLevelRoll()
		{
			((UIAnimationAdapter)(((Item_AssistCard_BigBase)(this)).u_ComItem_AssistCard_BigUIAnimationAdapter)).Stop((string)("UI_AssistCardStarRatingPanel_Level"));
			((RectTransform)(((TMP_Text)(((Item_AssistCard_BigBase)(this)).u_ComTxt_LvValueTextMeshProUGUI)).rectTransform)).anchoredPosition = (_lvValuePos);
			((RectTransform)(((TMP_Text)(((Item_AssistCard_BigBase)(this)).u_ComTxt_LvValue_1TextMeshProUGUI)).rectTransform)).anchoredPosition = (_lvValue1Pos);
		}

		public void PlayStarShow(int star, int delayFrame)
		{
			int num = 1;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				default:
					uIAnimationAdapter = ((Item_AssistCard_Big)(this)).GetStarAdapter((star));
					if ((UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((UIAnimationAdapter)(uIAnimationAdapter)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(0), (delayFrame));
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PlayAllAnimByEvent>d__26))]
		protected unsafe override ETTask PlayAllAnimByEvent(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			<PlayAllAnimByEvent>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animEvent = animEvent;
			obj.addParentFrame = addParentFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private UIAnimationAdapter GetStarAdapter(int star)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					return ((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_2UIAnimationAdapter;
				case 4:
					return ((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_3UIAnimationAdapter;
				case 0:
					return ((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStarUIAnimationAdapter;
				case 1:
					return ((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_4UIAnimationAdapter;
				case 2:
					return ((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_5UIAnimationAdapter;
				}
				switch (star - (1))
				{
				case 2:
					num = 4;
					break;
				case 4:
					num = 2;
					break;
				case 3:
					num = 1;
					break;
				case 0:
					num = 0;
					break;
				case 1:
					num = 5;
					break;
				default:
					return null;
				}
			}
		}

		private void SetLevel(int level)
		{
			((Item_AssistCard_Big)(this)).SetLevelRoll((level), (level));
		}

		private void RefreshLevelBgWidth()
		{
			RectTransform rectTransform = default;
			LayoutElement layoutElement = default;
						goto __obf_state_1221_default;
			__obf_state_1221_default:
				rectTransform = ((Transform)(((TMP_Text)(((Item_AssistCard_BigBase)(this)).u_ComTxt_LvTitleTextMeshProUGUI)).rectTransform)).parent as RectTransform;
				if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1221_2;
			__obf_state_1221_2:
				layoutElement = ((UnityEngine.Component)(rectTransform)).GetComponent<LayoutElement>();
				if ((UnityEngine.Object)(layoutElement) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1221_0;
			__obf_state_1221_0:
				((LayoutElement)(layoutElement)).preferredWidth = (-414922053 + Mathf.Max((((TMP_Text)(((Item_AssistCard_BigBase)(this)).u_ComTxt_LvValueTextMeshProUGUI)).preferredWidth), (((TMP_Text)(((Item_AssistCard_BigBase)(this)).u_ComTxt_LvValue_1TextMeshProUGUI)).preferredWidth)) + -279046189);
				return;


		}

		public void SetZoomOutVisible(bool visible)
		{
			((GameObject)(((UnityEngine.Component)(((Item_AssistCard_BigBase)(this)).u_ComBtn_ZoomOutButton)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetZoomOutHitAreaVisible(bool visible)
		{
						goto __obf_state_1222_default;
			__obf_state_1222_1:
				if (!(UnityEngine.Object)(_zoomOutHitArea) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1222_2;
				}
				return;
			__obf_state_1222_3:
				_zoomOutHitArea = ((Transform)(OwnerRectTransform)).Find((string)("Btn_ZoomOutArea")) as RectTransform;
				goto IL_0072;
			__obf_state_1222_default:
				if ((UnityEngine.Object)(_zoomOutHitArea) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1222_3;
				}
				goto IL_0072;
			__obf_state_1222_2:
				{
					((GameObject)(((UnityEngine.Component)(_zoomOutHitArea)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0072:
				goto __obf_state_1222_1;


		}

		private static ECardRarity ToCardRarityState(CardRarityEnum rarity)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (ECardRarity)(1);
				case 2:
					return (ECardRarity)(0);
				}
				switch (rarity - 2)
				{
				default:
					num = 2;
					break;
				case CardRarityEnum.RARITYR:
					return (ECardRarity)3;
				case CardRarityEnum.RARITYN:
					return (ECardRarity)2;
				case CardRarityEnum.None:
					num = 1;
					break;
				}
			}
		}

		private static EStarsNum ToStarsNumState(int star)
		{
			return (EStarsNum)Mathf.Clamp((star - (1)), (0), (ExprUtility.Add((2018297415), (-2018297411))));
		}

		[AsyncStateMachine(typeof(<PlayShowAnimationWithDelay>d__34))]
		public unsafe ETTask PlayShowAnimationWithDelay()
		{
			<PlayShowAnimationWithDelay>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventU_ComBtn_ZoomOutButtonAction()
		{
			int num = 0;
			CAssistConf cAssistConf = default;
			string text = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = ((CAssistConf)(cAssistConf)).CardArtworkBig;
					goto IL_010a;
				case 4:
					text = (string)obj2;
					num = ((!string.IsNullOrWhiteSpace(text)) ? 2 : 5);
					continue;
				case 1:
					obj = null;
					goto IL_010a;
				case 5:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_LargeImagePanel, Sprite>((Sprite)(((Image)(((Item_AssistCard_BigBase)(this)).u_ComImg_IllustrationImage)).sprite), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				case 2:
					{
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_LargeImagePanel, string>((string)(text), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
						return;
					}
					IL_010a:
					obj2 = obj;
					num = 4;
					continue;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30038), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				CAssistConf cfg = _cfg;
				if (cfg == null)
				{
					cAssistConf = cfg;
					num = 1;
				}
				else
				{
					cAssistConf = cfg;
					num = 3;
				}
			}
		}
	}
}
