namespace VGame.YIUI.Lobby
{
	public sealed class Item_BtnDormitory : Item_BtnDormitoryBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public cfg.ip_character.IPCharacterEnum characterIp;

			internal bool <UpdateCharacterInfo>b__0(IPCharacterData x)
			{
				return x.IP == characterIp;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimation>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_BtnDormitory <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_BtnDormitory item_BtnDormitory = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0078;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_BtnDormitoryBase)(item_BtnDormitory)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)(UIAnimNameDefine.Hide)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0078;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0078:
							num2 = 2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnimation>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_BtnDormitory <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_BtnDormitory item_BtnDormitory = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_BtnDormitoryBase)(item_BtnDormitory)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)(UIAnimNameDefine.Show)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_004d;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
							num2 = 0;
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

		private YIUI_Item_BtnDormitoryElementData _data;

		private bool _isSelect;

		private Action<cfg.ip_character.IPCharacterEnum> _action;

		protected override void Initialize()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_DormitoryCharacterDataChanged>)(new Action<Evt_UI_DormitoryCharacterDataChanged>(OnCharacterDataChanged)), (((byte)(0))) != 0);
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
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UI_DormitoryCharacterDataChanged>)(new Action<Evt_UI_DormitoryCharacterDataChanged>(OnCharacterDataChanged)));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		public void UpdateData(YIUI_Item_BtnDormitoryElementData data, bool select)
		{
			int num = 10;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			cfg.ip_character.CCharacterRoom cCharacterRoom = default;
			UIStateBinder uIStateBinder3 = default;
			int num2 = default;
			DormitoryComponent dormitoryComponent = default;
			object obj2 = default;
			UIStateBinder uIStateBinder2 = default;
			while (true)
			{
				object obj;
				UIStateBinder uIStateBinder4;
				int num3;
				switch (num)
				{
				case 9:
				{
					cfg.ip_character.CCharacterRoom cCharacterRoom2 = ((cfg.ip_character.TbCharacterRoom)(((Tables)(CfgManager.tables)).TbCharacterRoom)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					if (cCharacterRoom2 == null)
					{
						cCharacterRoom = cCharacterRoom2;
						num = 0;
					}
					else
					{
						cCharacterRoom = cCharacterRoom2;
						num = 4;
					}
					break;
				}
				case 0:
					obj = null;
					goto IL_028e;
				case 2:
				{
					((UIStateBinder)(uIStateBinder3)).ApplyState((num2));
					dormitoryComponent = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
					DormUIState dormUIState = ((DormitoryComponent)(dormitoryComponent)).GetCharacterBehaviorUIState((cfg.ip_character.IPCharacterEnum)((int)data.CharacterEnum));
					((UIStateBinder)(((Item_BtnDormitoryBase)(this)).u_ComDifferentstates)).ApplyState(((int)dormUIState));
					if (dormUIState == (DormUIState)3)
					{
						num = 3;
						break;
					}
					return;
				}
				case 1:
				{
					string text = (string)obj2;
					((ETTask)(((Image)(((Item_BtnDormitoryBase)(this)).u_ComIcon_VisterImage)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)(0))) != 0))).Coroutine();
					return;
				}
				default:
					_data = data;
					_action = data.CharacterAction;
					num = ((!data.IsAddItem) ? 6 : 5);
					break;
				case 8:
					uIStateBinder4 = uIStateBinder2;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0262;
				case 3:
					iPCharacterEnum = ((DormitoryComponent)(dormitoryComponent)).GetDormVisitorIP((cfg.ip_character.IPCharacterEnum)((int)data.CharacterEnum));
					if (iPCharacterEnum != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 9;
						break;
					}
					return;
				case 5:
					((UIStateBinder)(((Item_BtnDormitoryBase)(this)).u_ComNormalandaddplayer)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
					((GameObject)(((UnityEngine.Component)(((Item_BtnDormitoryBase)(this)).u_ComNodeAward)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 7:
					uIStateBinder4 = uIStateBinder2;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0262;
				case 6:
				{
					((UIStateBinder)(((Item_BtnDormitoryBase)(this)).u_ComNormalandaddplayer)).ApplyState((0));
					((Item_BtnDormitory)(this)).UpdateCharacterInfo();
					UIStateBinder uIStateBinder = ((Item_BtnDormitoryBase)(this)).u_ComNormalandselect;
					if (!select)
					{
						uIStateBinder2 = uIStateBinder;
						num = 8;
					}
					else
					{
						uIStateBinder2 = uIStateBinder;
						num = 7;
					}
					break;
				}
				case 4:
					{
						obj = ((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).RoomIconName;
						goto IL_028e;
					}
					IL_0262:
					num2 = num3;
					uIStateBinder3 = uIStateBinder4;
					num = 2;
					break;
					IL_028e:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private void OnCharacterDataChanged(Evt_UI_DormitoryCharacterDataChanged evt)
		{
						goto __obf_state_820_default;
			__obf_state_820_default:
				if (_data == null)
				{
					return;
				}
				goto __obf_state_820_1;
			__obf_state_820_2:
				if (evt.CharacterIP == _data.CharacterEnum)
				{
					goto __obf_state_820_3;
				}
				return;
			__obf_state_820_1:
				if (_data.IsAddItem)
				{
					return;
				}
				goto __obf_state_820_2;
			__obf_state_820_3:
				((Item_BtnDormitory)(this)).UpdateCharacterInfo();
				return;


		}

		private void UpdateCharacterInfo()
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			<>c__DisplayClass10_0 obj3 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				object obj2;
				switch (num)
				{
				case 0:
				{
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					string text = ((cfg.ip_character.CCharacterRoom)(((cfg.ip_character.TbCharacterRoom)(((Tables)(CfgManager.tables)).TbCharacterRoom)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)obj3.characterIp)))).RoomIconName;
					((ETTask)(((Image)(((Item_BtnDormitoryBase)(this)).u_ComCharacterImg)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)(0))) != 0))).Coroutine();
					string text2 = ((cfg.ip_character.CCharacterRoom)(((cfg.ip_character.TbCharacterRoom)(((Tables)(CfgManager.tables)).TbCharacterRoom)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)obj3.characterIp)))).RoomIconOutlineName;
					((ETTask)(((Image)(((Item_BtnDormitoryBase)(this)).u_ComOutline)).SetImageSpriteByIconStr((string)(text2), (((byte)(0))) != 0, (((byte)(0))) != 0))).Coroutine();
					return;
				}
				case 5:
					if (!_data.IsAddItem)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					obj2 = null;
					goto IL_0241;
				case 4:
				{
					obj3 = new <>c__DisplayClass10_0();
					obj3.characterIp = _data.CharacterEnum;
					IPCharacterData iPCharacterData = ((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).GetIPCharacter((Func<IPCharacterData, bool>)(new Func<IPCharacterData, bool>(obj3.<UpdateCharacterInfo>b__0)));
					((GameObject)(((UnityEngine.Component)(((Item_BtnDormitoryBase)(this)).u_ComNodeAward)).gameObject)).SetActive(((Item_BtnDormitory.HasClaimableFavorReward((IPCharacterData)(iPCharacterData)) ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((Item_BtnDormitoryBase)(this)).u_ComLikeNum)).text = (string)(iPCharacterData.FavorLevel.ToString());
					TextMeshProUGUI textMeshProUGUI4 = ((Item_BtnDormitoryBase)(this)).u_ComCharacterName;
					cfg.ip_character.CIPCharacter cIPCharacter2 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)obj3.characterIp));
					if (cIPCharacter2 == null)
					{
						cIPCharacter = cIPCharacter2;
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 2;
					}
					else
					{
						cIPCharacter = cIPCharacter2;
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 1;
					}
					break;
				}
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					obj2 = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name;
					goto IL_0241;
				default:
					{
						if (_data != null)
						{
							num = 5;
							break;
						}
						return;
					}
					IL_0241:
					obj = obj2;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					break;
				}
			}
		}

		private static bool HasClaimableFavorReward(IPCharacterData data)
		{
			object obj = data?.FavorRewardStatuses;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((obj != null) ? 2 : 0);
					break;
				case 2:
				{
					Dictionary<int, EnumComRewardStatus>.ValueCollection.Enumerator enumerator = data.FavorRewardStatuses.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00cd:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_006f;
								case 0:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								}
								if (enumerator.Current == (EnumComRewardStatus)(1))
								{
									num = 0;
									continue;
								}
								goto IL_00cd;
								continue;
								end_IL_006f:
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
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		protected override void OnEventOnEventSelectActionAction()
		{
			int num = 0;
			Action<cfg.ip_character.IPCharacterEnum> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(_data.CharacterEnum);
					return;
				}
				Action<cfg.ip_character.IPCharacterEnum> characterAction = _data.CharacterAction;
				if (characterAction == null)
				{
					action = characterAction;
					num = 2;
				}
				else
				{
					action = characterAction;
					num = 1;
				}
			}
		}

		protected override void OnEventOnEventAddActionAction()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action();
					return;
				}
				System.Action addAction = _data.AddAction;
				if (addAction == null)
				{
					action = addAction;
					num = 0;
				}
				else
				{
					action = addAction;
					num = 2;
				}
			}
		}

		public void HoldShowPose()
		{
			int num = 1;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (1908845755));
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = ((Item_BtnDormitoryBase)(this)).u_ComUIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 2;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__15))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__16))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
