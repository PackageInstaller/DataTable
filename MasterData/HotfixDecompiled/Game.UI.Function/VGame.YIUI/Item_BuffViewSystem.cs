namespace VGame.YIUI
{
	public static class Item_BuffViewSystem
	{
		public class Item_BuffViewAwakeSystem : AwakeSystem<Item_BuffView>
		{
			protected override void Awake(Item_BuffView self)
			{
				int num = 0;
				TraceRt.ViewEnter((143435212));
				((Entity)(self)).AddComponent<Item_BuffViewViewComponent>((((byte)num)) != 0);
				TraceRt.ViewExit();
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BuffViewChangeBase>)(new Action<Evt_BuffViewChangeBase>(self.OnBuffViewChangeBase)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_RemoveBuffItem>)(new Action<Evt_RemoveBuffItem>(self.OnRemoveBuffItem)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BuffViewChangeValue>)(new Action<Evt_BuffViewChangeValue>(self.OnBuffViewChangeValue)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BuffViewChangeState>)(new Action<Evt_BuffViewChangeState>(self.OnBuffViewChangeState)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BuffValueChangeState>)(new Action<Evt_BuffValueChangeState>(self.OnBuffValueChangeState)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TokenNumChange>)(new Action<Evt_TokenNumChange>(self.OnTokenNumChange)), (((byte)(0))) != 0);
			}
		}

		public class Item_BuffViewDestroySystem : DestroySystem<Item_BuffView>
		{
			protected override void Destroy(Item_BuffView self)
			{
								goto __obf_state_75_default;
				__obf_state_75_default:
					if (((Item_BuffView)(self)).GetView() != null)
					{
						goto __obf_state_75_2;
					}
					goto IL_005c;
				__obf_state_75_2:
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((Item_BuffView)(self)).GetView().OwnerGameObject), (((byte)(1))) != 0);
					((Item_BuffView)(self)).BindTrans((Transform)(null));
					goto IL_005c;
				__obf_state_75_1:
					{
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_BuffViewChangeBase>)(new Action<Evt_BuffViewChangeBase>(self.OnBuffViewChangeBase)));
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_RemoveBuffItem>)(new Action<Evt_RemoveBuffItem>(self.OnRemoveBuffItem)));
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_BuffViewChangeValue>)(new Action<Evt_BuffViewChangeValue>(self.OnBuffViewChangeValue)));
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_BuffViewChangeState>)(new Action<Evt_BuffViewChangeState>(self.OnBuffViewChangeState)));
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_BuffValueChangeState>)(new Action<Evt_BuffValueChangeState>(self.OnBuffValueChangeState)));
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_TokenNumChange>)(new Action<Evt_TokenNumChange>(self.OnTokenNumChange)));
						return;
					}
				IL_005c:
					goto __obf_state_75_1;


			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartEnterAnime>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Item_BuffView self;

			private void MoveNext()
			{
				try
				{
					int num = 4;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (((Item_BuffView)(self)).GetView() == null)
							{
								break;
							}
							num = 1;
							continue;
						case 1:
							((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							self.bInEnterAnim = (byte)(1) != 0;
							if (self.bInExitAnim)
							{
								num = 2;
								continue;
							}
							goto IL_003f;
						case 2:
							self.bInExitAnim = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((UnityEngine.Component)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageImage)).transform)).DOKill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageCanvasGroup)).DOKill((((byte)(0))) != 0);
							goto IL_003f;
						default:
							if (!self.bInEnterAnim)
							{
								num = 0;
								continue;
							}
							break;
						case 3:
							{
								((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((CanvasGroup)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageCanvasGroup)).alpha = (1913848805);
								((Transform)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageImage)).transform)).localScale = (new Vector3(-1889653745, 1908845755, 1908845755));
								TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ((TweenerCore<Vector3, Vector3, VectorOptions>)(((Transform)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageImage)).transform)).DOScale((new Vector3(1908845755, 1908845755, 1913848805)), (-1116974225)))).SetUpdate((((byte)(1))) != 0);
								((TweenerCore<Vector3, Vector3, VectorOptions>)(tweenerCore)).SetEase((Ease)(12));
								((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageCanvasGroup)).DoFade((1908845755), (-1116974225), (Ease)(12)))).SetUpdate((((byte)(1))) != 0);
								tweenerCore.onComplete = self.OnEnterAnimComponent;
								break;
							}
							IL_003f:
							num = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartExitAnime>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Item_BuffView self;

			private void MoveNext()
			{
				try
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							if (self.bInExitAnim)
							{
								break;
							}
							num = 2;
							continue;
						case 2:
							if (((Item_BuffView)(self)).GetView() == null)
							{
								break;
							}
							num = 1;
							continue;
						case 4:
							self.bInEnterAnim = (byte)(0) != 0;
							((UnityEngine.Component)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageImage)).transform)).DOKill((((byte)(0))) != 0);
							((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageCanvasGroup)).DOKill((((byte)(0))) != 0);
							goto IL_0051;
						case 1:
							self.bInExitAnim = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							if (self.bInEnterAnim)
							{
								num = 4;
								continue;
							}
							goto IL_0051;
						case 3:
							{
								((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
								TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ((TweenerCore<Vector3, Vector3, VectorOptions>)(((Transform)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageImage)).transform)).DOScale((new Vector3(-1889653745, 1908845755, 1913848805)), (-1116974225)))).SetUpdate((((byte)(1))) != 0);
								((TweenerCore<Vector3, Vector3, VectorOptions>)(tweenerCore)).SetEase((Ease)(ExprUtility.Multiply((-1698596379), (-1555418321))));
								((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageCanvasGroup)).DoFade((1913848805), (-1116974225), (Ease)(3)))).SetUpdate((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								tweenerCore.onComplete = self.OnExitAnimComponent;
								break;
							}
							IL_0051:
							num = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static BuffItemView GetView(this Item_BuffView self)
		{
			return UIViewContainer<Item_BuffView, BuffItemView>.GetView((Item_BuffView)(self));
		}

		public static void BindTrans(this Item_BuffView self, Transform trans)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(UnityEngine.Object)(trans) == (UnityEngine.Object)(null)) ? 1 : 2);
					break;
				case 2:
					UIViewContainer<Item_BuffView, BuffItemView>.Remove((Item_BuffView)(self));
					return;
				case 1:
				{
					BuffItemView buffItemView = YIUIFactory.GetOrCreateCommon<BuffItemView>((GameObject)(((UnityEngine.Component)(trans)).gameObject));
					UIViewContainer<Item_BuffView, BuffItemView>.SetView((Item_BuffView)(self), (BuffItemView)(buffItemView));
					return;
				}
				}
			}
		}

		public static void SetData(this Item_BuffView self, BuffViewSourceConf data, Item_HudTeamMember parent)
		{
			((Item_BuffView)(self)).parentUI = (Item_HudTeamMember)(parent);
			self.ownerLogicId = data.ownerLogicId;
			self.ownerTeamId = data.ownerTeamId;
			self.handler = data.handler;
			self.bToken = data.bToken;
			self.tokenType = data.tokenType;
			self.isCharacterSpecial = data.isCharacterSpecial;
		}

		public static void OnBuffViewChangeBase(this Item_BuffView self, Evt_BuffViewChangeBase argv)
		{
						goto __obf_state_76_default;
			__obf_state_76_1:
				if (Item_BuffViewSystem.HitOwner((Item_BuffView)(self), (argv.OwnerId), (argv.OwnerTeamId)))
				{
					goto __obf_state_76_2;
				}
				return;
			__obf_state_76_default:
				if (!self.bToken)
				{
					goto __obf_state_76_0;
				}
				return;
			__obf_state_76_0:
				if (argv.handler == self.handler)
				{
					goto __obf_state_76_1;
				}
				return;
			__obf_state_76_2:
				((Item_BuffView)(self)).FreshView((((byte)(1))) != 0);
				return;


		}

		public static void OnTokenNumChange(this Item_BuffView self, Evt_TokenNumChange argv)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((Item_BuffView)(self)).CanShow()) ? 3 : 4);
					break;
				default:
					if (self.bToken)
					{
						num = 2;
						break;
					}
					return;
				case 7:
					((Item_HudTeamMember)(((Item_BuffView)(self)).parentUI)).FreshBuffItemShowState((Item_BuffView)(self));
					return;
				case 2:
					if (argv.type == self.tokenType)
					{
						num = 8;
						break;
					}
					return;
				case 4:
					num = ((((Item_BuffView)(self)).GetView() == null) ? 7 : 6);
					break;
				case 8:
					if (Item_BuffViewSystem.HitTokenOwner((Item_BuffView)(self), (argv.OwnerId), (argv.OwnerTeamId)))
					{
						num = 5;
						break;
					}
					return;
				case 6:
					((Item_BuffView)(self)).FreshView((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 3:
					if (((Item_BuffView)(self)).GetView() != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					((Item_BuffView)(self)).StartExitAnime();
					return;
				}
			}
		}

		public unsafe static void OnBuffViewChangeValue(this Item_BuffView self, Evt_BuffViewChangeValue argv)
		{
			int num = 7;
			BattleWorldBuff battleWorldBuff = default;
			CBuffView cBuffView = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((battleWorldBuff.ValueState == (EBuffValueState)(0)) ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).SetText((string)(battleWorldBuff.ValueInt.ToString()), (((byte)(1))) != 0);
					return;
				case 2:
					Item_BuffViewSystem.SetIconImageSprite((Item_BuffView)(self), (string)(((CBuffView)(cBuffView)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					switch (((CBuffView)(cBuffView)).Type)
					{
					case EBuffViewType.Percent:
						num = 4;
						break;
					case EBuffViewType.Normal:
						num = 5;
						break;
					default:
						return;
					case EBuffViewType.Num:
						num = 8;
						break;
					}
					break;
				case 1:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((433014205));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 0;
					break;
				}
				case 4:
					((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 9:
					if (((Item_BuffView)(self)).GetView() != null)
					{
						num = 1;
						break;
					}
					return;
				case 11:
					cBuffView = ((TbBuffView)(((Tables)(CfgManager.tables)).TbBuffView)).Get((battleWorldBuff.BuffId), (battleWorldBuff.Level));
					if (cBuffView != null)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					if (!Item_BuffViewSystem.TryReadBuff((Item_BuffView)(self), (BattleWorldSnapshot)(battleWorldSnapshot), out battleWorldBuff))
					{
						return;
					}
					num = 10;
					break;
				case 3:
					if (argv.handler == self.handler)
					{
						num = 6;
						break;
					}
					return;
				default:
					if (!self.bToken)
					{
						num = 3;
						break;
					}
					return;
				case 6:
					if (Item_BuffViewSystem.HitOwner((Item_BuffView)(self), (argv.OwnerId), (argv.OwnerTeamId)))
					{
						num = 9;
						break;
					}
					return;
				case 5:
					((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 10:
					if (battleWorldBuff.ViewState == (EBuffViewState)2)
					{
						return;
					}
					num = 11;
					break;
				}
			}
		}

		public unsafe static void OnBuffViewChangeState(this Item_BuffView self, Evt_BuffViewChangeState argv)
		{
			int num = 5;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldBuff battleWorldBuff = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Item_BuffView)(self)).GetView() == null)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					if (((Item_BuffView)(self)).GetView() == null)
					{
						return;
					}
					num = 4;
					break;
				case 9:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((536865682));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 8;
					break;
				}
				case 4:
					((Item_BuffView)(self)).StartExitAnime();
					return;
				case 2:
					num = ((battleWorldBuff.ViewState == (EBuffViewState)2) ? 1 : 0);
					break;
				case 7:
					if (Item_BuffViewSystem.HitOwner((Item_BuffView)(self), (argv.OwnerId), (argv.OwnerTeamId)))
					{
						num = 9;
						break;
					}
					return;
				case 6:
					if (argv.handler == self.handler)
					{
						num = 7;
						break;
					}
					return;
				case 8:
					if (!Item_BuffViewSystem.TryReadBuff((Item_BuffView)(self), (BattleWorldSnapshot)(battleWorldSnapshot), out battleWorldBuff))
					{
						return;
					}
					num = 2;
					break;
				default:
					if (!self.bToken)
					{
						num = 6;
						break;
					}
					return;
				case 3:
					((Item_HudTeamMember)(((Item_BuffView)(self)).parentUI)).FreshBuffItemShowState((Item_BuffView)(self));
					return;
				}
			}
		}

		public unsafe static void OnBuffValueChangeState(this Item_BuffView self, Evt_BuffValueChangeState argv)
		{
			int num = 9;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldBuff battleWorldBuff = default;
			CBuffView cBuffView = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!Item_BuffViewSystem.TryReadBuff((Item_BuffView)(self), (BattleWorldSnapshot)(battleWorldSnapshot), out battleWorldBuff))
					{
						return;
					}
					num = 7;
					break;
				case 8:
					switch (((CBuffView)(cBuffView)).Type)
					{
					case EBuffViewType.Percent:
						num = 3;
						break;
					default:
						return;
					case EBuffViewType.Normal:
						num = 4;
						break;
					case EBuffViewType.Num:
						num = 1;
						break;
					}
					break;
				default:
					if (!self.bToken)
					{
						num = 5;
						break;
					}
					return;
				case 6:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((261859196));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 2;
					break;
				}
				case 3:
					((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 5:
					if (argv.handler == self.handler)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((battleWorldBuff.ValueState == (EBuffValueState)(0)) ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 7:
					cBuffView = ((TbBuffView)(((Tables)(CfgManager.tables)).TbBuffView)).Get((battleWorldBuff.BuffId), (battleWorldBuff.Level));
					if (cBuffView != null)
					{
						num = 8;
						break;
					}
					return;
				case 0:
					if (Item_BuffViewSystem.HitOwner((Item_BuffView)(self), (argv.OwnerId), (argv.OwnerTeamId)))
					{
						num = 6;
						break;
					}
					return;
				case 4:
					((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public static void OnRemoveBuffItem(this Item_BuffView self, Evt_RemoveBuffItem argv)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (argv.handler == self.handler)
					{
						num = 2;
						break;
					}
					return;
				case 3:
					num = ((((Item_BuffView)(self)).GetView() == null) ? 0 : 4);
					break;
				case 0:
					((Item_HudTeamMember)(((Item_BuffView)(self)).parentUI)).RemoveBuffItem((Item_BuffView)(self));
					return;
				case 4:
					((Item_BuffView)(self)).StartExitAnime();
					return;
				case 2:
					if (Item_BuffViewSystem.HitOwner((Item_BuffView)(self), (argv.OwnerId), (argv.OwnerTeamId)))
					{
						num = 3;
						break;
					}
					return;
				default:
					if (!self.bToken)
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<StartExitAnime>d__11))]
		public static System.Threading.Tasks.Task StartExitAnime(this Item_BuffView self)
		{
			<StartExitAnime>d__11 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.self = self;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<StartEnterAnime>d__12))]
		public static System.Threading.Tasks.Task StartEnterAnime(this Item_BuffView self)
		{
			<StartEnterAnime>d__12 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.self = self;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static void OnEnterAnimComponent(this Item_BuffView self)
		{
						goto __obf_state_77_default;
			__obf_state_77_default:
				if (self.bInEnterAnim)
				{
					goto __obf_state_77_0;
				}
				return;
			__obf_state_77_0:
				if (((Item_BuffView)(self)).GetView() == null)
				{
					return;
				}
				goto __obf_state_77_1;
			__obf_state_77_1:
				((Transform)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageImage)).transform)).localScale = (Vector3.one);
				((CanvasGroup)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageCanvasGroup)).alpha = (1908845755);
				self.bInEnterAnim = (byte)(0) != 0;
				((Item_BuffView)(self)).SetAllViewData();
				return;


		}

		public unsafe static void OnExitAnimComponent(this Item_BuffView self)
		{
			int num = 7;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldBuff battleWorldBuff = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((327944869));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 8;
						break;
					}
					goto IL_01bc;
				}
				default:
					if (!self.bInExitAnim)
					{
						return;
					}
					num = 6;
					break;
				case 4:
					((Item_HudTeamMember)(((Item_BuffView)(self)).parentUI)).FreshBuffItemShowState((Item_BuffView)(null));
					return;
				case 8:
					if (Item_BuffViewSystem.TryReadBuff((Item_BuffView)(self), (BattleWorldSnapshot)(battleWorldSnapshot), out battleWorldBuff))
					{
						num = 2;
						break;
					}
					goto IL_00d1;
				case 2:
					if (battleWorldBuff.BuffId == -1)
					{
						goto IL_00d1;
					}
					goto IL_01bc;
				case 0:
					self.bInExitAnim = (byte)(0) != 0;
					num = ((!self.bToken) ? 3 : 4);
					break;
				case 9:
					((Item_HudTeamMember)(((Item_BuffView)(self)).parentUI)).RemoveBuffItem((Item_BuffView)(self));
					return;
				case 6:
					if (((Item_BuffView)(self)).GetView() == null)
					{
						num = 1;
						break;
					}
					goto IL_019b;
				case 1:
					((Transform)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageImage)).transform)).localScale = (Vector3.one);
					((CanvasGroup)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageCanvasGroup)).alpha = (1908845755);
					goto IL_019b;
				case 5:
					{
						((Item_HudTeamMember)(((Item_BuffView)(self)).parentUI)).FreshBuffItemShowState((Item_BuffView)(null));
						return;
					}
					IL_019b:
					num = 0;
					break;
					IL_01bc:
					num = 5;
					break;
					IL_00d1:
					num = 9;
					break;
				}
			}
		}

		public static bool CanShow(this Item_BuffView self)
		{
			Scene scene = ((Entity)(self)).CurrentScene();
			TraceRt.ViewEnter((343456689));
			BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
			TraceRt.ViewExit();
			return ((Item_BuffView)(self)).CanShow((BattleWorldSnapshot)(battleWorldSnapshot));
		}

		public unsafe static bool CanShow(this Item_BuffView self, BattleWorldSnapshot snapshot)
		{
			int num = ((snapshot == null) ? 7 : 3);
			BattleWorldBuff battleWorldBuff = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					return ((battleWorldBuff.ViewState == (EBuffViewState)2) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 0:
					num = ((((Item_BuffView)(self)).GetView() != null) ? 6 : 9);
					break;
				case 1:
					return Item_BuffViewSystem.TokenCount((Item_BuffView)(self), (BattleWorldSnapshot)(snapshot)) > 0;
				case 6:
					num = ((battleWorldBuff.ViewState == (EBuffViewState)2) ? 4 : 2);
					break;
				case 5:
					if (!Item_BuffViewSystem.TryReadBuff((Item_BuffView)(self), (BattleWorldSnapshot)(snapshot), out battleWorldBuff))
					{
						num = 8;
						break;
					}
					goto IL_0103;
				case 8:
					battleWorldBuff.ViewState = (EBuffViewState)2;
					goto IL_0103;
				default:
					return ((Item_BuffView)(self)).GetView() != null;
				case 3:
					num = ((!self.bToken) ? 5 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					{
						return self.bInExitAnim;
					}
					IL_0103:
					num = 0;
					break;
				}
			}
		}

		public static void FreshView(this Item_BuffView self, bool bNew = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Item_BuffView)(self)).SetAllViewData();
					if (bNew)
					{
						break;
					}
					return;
				case 0:
					((Item_BuffView)(self)).StartEnterAnime();
					return;
				}
				num = 0;
			}
		}

		public unsafe static void SetAllViewData(this Item_BuffView self)
		{
			int num = 2;
			CBuffView cBuffView = default;
			BattleWorldBuff battleWorldBuff = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			CToken cToken = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((GameObject)(((Item_BuffView)(self)).GetView().OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					cBuffView = ((TbBuffView)(((Tables)(CfgManager.tables)).TbBuffView)).Get((battleWorldBuff.BuffId), (battleWorldBuff.Level));
					num = ((cBuffView != null) ? 8 : 13);
					break;
				default:
					if (((Item_BuffView)(self)).GetView() == null)
					{
						return;
					}
					num = 3;
					break;
				case 5:
					((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 13:
					Log.Error((string)(ZString.Format((string)("BuffView 缺少配置 ID: {0} +  Level: {1}"), (battleWorldBuff.BuffId), (battleWorldBuff.Level))));
					return;
				case 1:
					if (battleWorldBuff.ViewState != (EBuffViewState)2)
					{
						num = 7;
						break;
					}
					goto IL_040d;
				case 4:
					((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((battleWorldBuff.ValueState == (EBuffValueState)(0)) ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).SetText((string)(battleWorldBuff.ValueInt.ToString()), (((byte)(1))) != 0);
					return;
				case 8:
					Item_BuffViewSystem.SetIconImageSprite((Item_BuffView)(self), (string)(((CBuffView)(cBuffView)).Icon), (((byte)(0))) != 0);
					switch (((CBuffView)(cBuffView)).Type)
					{
					case EBuffViewType.Num:
						num = 4;
						break;
					default:
						return;
					case EBuffViewType.Normal:
						num = 0;
						break;
					case EBuffViewType.Percent:
						num = 5;
						break;
					}
					break;
				case 14:
					((GameObject)(((Item_BuffView)(self)).GetView().OwnerGameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 9:
					((Transform)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageImage)).transform)).localScale = (Vector3.one);
					((CanvasGroup)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageCanvasGroup)).alpha = (1908845755);
					num = (self.bToken ? 10 : 11);
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 10:
				{
					int num3 = Item_BuffViewSystem.OwnerTokenState((Item_BuffView)(self), (BattleWorldSnapshot)(battleWorldSnapshot));
					cToken = ((ETokenType)((int)self.tokenType)).GetTokenCfg((num3));
					num2 = Item_BuffViewSystem.TokenCount((Item_BuffView)(self), (BattleWorldSnapshot)(battleWorldSnapshot));
					num = ((cToken != null && num2 != 0) ? 6 : 12);
					break;
				}
				case 3:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((404604421));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 9;
					break;
				}
				case 11:
					if (Item_BuffViewSystem.TryReadBuff((Item_BuffView)(self), (BattleWorldSnapshot)(battleWorldSnapshot), out battleWorldBuff))
					{
						num = 1;
						break;
					}
					goto IL_040d;
				case 12:
					((GameObject)(((Item_BuffView)(self)).GetView().OwnerGameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 6:
					{
						((GameObject)(((Item_BuffView)(self)).GetView().OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						Item_BuffViewSystem.SetIconImageSprite((Item_BuffView)(self), (string)(((CToken)(cToken)).Icon), (((byte)(1))) != 0);
						((GameObject)(((UnityEngine.Component)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
						((TMP_Text)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_NumTextMeshProUGUI)).SetText((string)(num2.ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_040d:
					num = 14;
					break;
				}
			}
		}

		private static bool TryOwnerIds(Item_BuffView self, out int logicId, out int teamId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (uint)teamId > (uint)(0);
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				logicId = self.ownerLogicId;
				teamId = self.ownerTeamId;
				num = ((logicId != 0) ? 2 : 1);
			}
		}

		private static int OwnerTokenState(Item_BuffView self, BattleWorldSnapshot snapshot)
		{
			int num = ((snapshot != null) ? 0 : 4);
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((self.ownerLogicId));
					num = ((num2 >= 0) ? 1 : 6);
					break;
				case 6:
					return 0;
				case 0:
					num = ((self.ownerLogicId == 0) ? 3 : 2);
					break;
				default:
					return 0;
				case 9:
					num3 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((self.ownerTeamId));
					num = ((num3 < 0) ? 5 : 7);
					break;
				case 5:
					return ExprUtility.Multiply((-1691519837), (0));
				case 3:
					num = ((self.ownerTeamId == 0) ? 8 : 9);
					break;
				case 7:
				{
					BattleWorldTeam battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num3));
					return ((BattleWorldSnapshot)(snapshot)).TokenState((battleWorldTeam.TokenStateStart), (battleWorldTeam.TokenStateCount), (ETokenType)((int)self.tokenType));
				}
				case 1:
				{
					BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
					return ((BattleWorldSnapshot)(snapshot)).TokenState((battleWorldUnit.TokenStateStart), (battleWorldUnit.TokenStateCount), (ETokenType)((int)self.tokenType));
				}
				case 8:
					return 0;
				}
			}
		}

		private unsafe static bool HitOwner(Item_BuffView self, int ownerId, int ownerTeamId)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (Item_BuffViewSystem.TryOwnerIds((Item_BuffView)(self), out num3, out num2) ? 3 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((num3 == ownerId) ? 0 : 2);
					break;
				case 0:
					return num2 == ownerTeamId;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		private unsafe static bool HitTokenOwner(Item_BuffView self, int ownerId, int ownerTeamId)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((ownerId == num2) ? 4 : 3);
					break;
				case 6:
					num = ((ownerTeamId != num3) ? 1 : 5);
					break;
				case 3:
					return ownerId == 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num = (Item_BuffViewSystem.TryOwnerIds((Item_BuffView)(self), out num2, out num3) ? 6 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryBuffRange(BattleWorldSnapshot snapshot, int logicId, int teamId, out int start, out int count)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 1:
				{
					ref BattleWorldUnit reference2 = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num3));
					start = reference2.BuffStart;
					count = reference2.BuffCount;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				case 5:
					num3 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
					num = ((num3 >= 0) ? 1 : 7);
					continue;
				case 0:
				{
					ref BattleWorldTeam reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
					start = reference.BuffStart;
					count = reference.BuffCount;
					return (byte)(1) != 0;
				}
				case 7:
					return (byte)(0) != 0;
				case 3:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					num = ((num2 >= 0) ? 0 : 6);
					continue;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				start = 0;
				count = 0;
				if (logicId != 0)
				{
					num = 5;
				}
				else
				{
					num = ((teamId == 0) ? 4 : 3);
				}
			}
		}

		private unsafe static bool TryReadBuff(Item_BuffView self, BattleWorldSnapshot snapshot, out BattleWorldBuff buff)
		{
			int num = 9;
			int num2 = default;
			int num6 = default;
			ref BattleWorldBuff reference = default;
			int num5 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 >= num6) ? 8 : 10);
					break;
				case 10:
					reference = ref ((BattleWorldSnapshot)(snapshot)).BuffAt((num5 + num2));
					num = ((reference.Handler == self.handler) ? 2 : 6);
					break;
				case 5:
					num2 = 0;
					goto IL_00a1;
				case 4:
					return (byte)(0) != 0;
				case 0:
					if (Item_BuffViewSystem.TryOwnerIds((Item_BuffView)(self), out num3, out num4))
					{
						num = 7;
						break;
					}
					goto IL_0123;
				case 7:
					num = ((!Item_BuffViewSystem.TryBuffRange((BattleWorldSnapshot)(snapshot), (num3), (num4), out num5, out num6)) ? 4 : 5);
					break;
				case 6:
					num2 += 1;
					goto IL_00a1;
				case 2:
					buff = reference;
					return (byte)(1) != 0;
				default:
					buff = default;
					if (snapshot != null)
					{
						num = 0;
						break;
					}
					goto IL_0123;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00a1:
					num = 1;
					break;
					IL_0123:
					num = 3;
					break;
				}
			}
		}

		private unsafe static int TokenCount(Item_BuffView self, BattleWorldSnapshot snapshot)
		{
			int num;
			if (snapshot != null)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_00ef;
			IL_00ef:
			num = 1;
			goto IL_000c;
			IL_000c:
			int num9 = default;
			int num10 = default;
			int num5 = default;
			int num2 = default;
			CToken cToken = default;
			int numericStart = default;
			int num4 = default;
			int num6 = default;
			int num3 = default;
			while (true)
			{
				int num8;
				FP fP;
				switch (num)
				{
				case 6:
					num9 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num10));
					if (num9 < ExprUtility.Multiply((-1691519837), (0)))
					{
						num8 = -1;
						goto IL_0279;
					}
					num = 10;
					continue;
				case 10:
					num8 = ((BattleWorldSnapshot)(snapshot)).UnitAt((num9)).NumericStart;
					goto IL_0279;
				case 9:
				{
					int num7 = num5;
					fP = ((BattleWorldSnapshot)(snapshot)).Numeric((num2), (cfg.numeric.ENumericId)((int)((CToken)(cToken)).HoldNum));
					num5 = num7 + ((FP*)((nint)(&fP)))->AsInt();
					goto IL_01f8;
				}
				case 7:
					return ExprUtility.Multiply((-1691519837), (0));
				case 3:
				{
					int num11 = num5;
					fP = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart), (cfg.numeric.ENumericId)((int)((CToken)(cToken)).HoldNum));
					num5 = num11 + ((FP*)((nint)(&fP)))->AsInt();
					goto IL_0287;
				}
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					return 0;
				case 8:
					cToken = ((ETokenType)((int)self.tokenType)).GetTokenCfg((ExprUtility.Multiply((-1691519837), (0))));
					num = ((cToken == null) ? 4 : 6);
					continue;
				case 11:
					if (numericStart >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_0287;
				case 0:
					num4 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((num6));
					num = ((num4 >= 0) ? 8 : 7);
					continue;
				case 5:
					{
						num2 = num3;
						numericStart = ((BattleWorldSnapshot)(snapshot)).TeamAt((num4)).NumericStart;
						num5 = 0;
						if (num2 >= 0)
						{
							num = 9;
							continue;
						}
						goto IL_01f8;
					}
					IL_01f8:
					num = 11;
					continue;
					IL_0279:
					num3 = num8;
					num = 5;
					continue;
					IL_0287:
					return num5;
				}
				if (!Item_BuffViewSystem.TryOwnerIds((Item_BuffView)(self), out num10, out num6) || num10 == 0)
				{
					break;
				}
				num = 0;
			}
			goto IL_00ef;
		}

		private static void SetIconImageSprite(this Item_BuffView self, string icon, bool isToken = false)
		{
			((Image)(((BuffItemViewBase)(((Item_BuffView)(self)).GetView())).u_ComW_BuffImageImage)).SetImageSpriteByIconStr((string)(icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
		}
	}
}
