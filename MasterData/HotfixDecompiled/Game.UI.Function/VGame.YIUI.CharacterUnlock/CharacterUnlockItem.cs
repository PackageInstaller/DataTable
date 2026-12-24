namespace VGame.YIUI.CharacterUnlock
{
	public sealed class CharacterUnlockItem : CharacterUnlockItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnimation>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockItem characterUnlockItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((GameObject)(characterUnlockItem.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((CharacterUnlockItem)(characterUnlockItem)).PlayLeftLoop();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ac;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ac;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ac:
							num2 = 1;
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
		private struct <PlayUnlockAnim>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterUnlockItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterUnlockItem characterUnlockItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0089;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							characterUnlockItem._unlock = (byte)(1) != 0;
							((CharacterUnlockItem)(characterUnlockItem)).PrepareBeforeUnlockAnim();
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CharacterUnlockItemBase)(characterUnlockItem)).u_ComCharacterUnlockItemUIAnimationAdapter)).PlayByCustomAnimEvent((string)("Unlock")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0089;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((CharacterUnlockItem)(characterUnlockItem)).RefreshUI();
								break;
							}
							IL_0089:
							num2 = 3;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private Func<cfg.ip_character.IPCharacterEnum, bool> QueryUnlockable;

		private cfg.ip_character.IPCharacterEnum _iPCharacter;

		private bool _unlock;

		private List<(int, int)> _commonCostData = new List<(int, int)>();

		private List<(int, int)> _specialCostData = new List<(int, int)>();

		private bool canOperation = (byte)(1) != 0;

		private const int Play_ui_system_common_char_circle = 30022;

		protected unsafe override void Initialize()
		{
			int num = 0;
			GameObject ownerGameObject = default;
			List<GameObject> list = default;
			Image image2 = default;
			Image[] array = default;
			int num2 = default;
			UIAnimationAssistant uIAnimationAssistant = default;
			Image image = default;
			GameObject current = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CharacterUnlockItemBase)(this)).u_ComClickableUIButton.btnAudioId = 30022;
					((CharacterUnlockItemBase)(this)).u_ComClickableUIButton_1.btnAudioId = 30022;
					((CharacterUnlockItemBase)(this)).u_ComDetailUIButton.btnAudioId = 30015;
					((CharacterUnlockItemBase)(this)).u_ComDetailUIButton_1.btnAudioId = ExprUtility.Multiply((485846617), (-509936297));
					ownerGameObject = OwnerGameObject;
					list = new List<GameObject>();
					if ((UnityEngine.Object)(ownerGameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 5:
					image2 = array[num2];
					if (((UnityEngine.Component)(image2)).TryGetComponent(out uIAnimationAssistant))
					{
						num = 1;
						break;
					}
					goto IL_0184;
				case 1:
					list.Add(((UnityEngine.Component)(image2)).gameObject);
					goto IL_0184;
				case 4:
					array = ((GameObject)(ownerGameObject)).GetComponentsInChildren<Image>((((byte)(1))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013e;
				case 6:
					num = ((num2 < array.Length) ? 5 : 3);
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_013e;
				case 3:
					{
						List<GameObject>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01c1:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_01a1;
									case 1:
									{
										Material material = new Material(((Graphic)(image)).material);
										((GameObject)(current)).GetComponent<UIAnimationAssistant>().material = material;
										((Graphic)(image)).material = (Material)(material);
										break;
									}
									default:
										current = enumerator.Current;
										image = ((GameObject)(current)).GetComponent<Image>();
										if ((UnityEngine.Object)(((Graphic)(image)).material) != (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_01c1;
									continue;
									end_IL_01a1:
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
						}
						((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_0184:
					num = 2;
					break;
					IL_013e:
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__8))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayLeftLoop()
		{
			((ETTask)(((UIAnimationAdapter)(((CharacterUnlockItemBase)(this)).u_ComLeftUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(2), (0)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayUnlockAnim>d__10))]
		public unsafe ETTask PlayUnlockAnim()
		{
			<PlayUnlockAnim>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PrepareBeforeUnlockAnim()
		{
			((GameObject)(((UnityEngine.Component)(((CharacterUnlockItemBase)(this)).u_ComClickable_1RectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((CharacterUnlockItem)(this)).SetInviteCostVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((CharacterUnlockItemBase)(this)).u_ComUnLockRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((CharacterUnlockItemBase)(this)).u_ComUnLockRectTransform_1)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((GameObject)(((UnityEngine.Component)(((CharacterUnlockItemBase)(this)).u_ComBg_WhiteRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public cfg.ip_character.IPCharacterEnum GetIPCharacter()
		{
			return _iPCharacter;
		}

		public void InitBaseInfo(cfg.ip_character.IPCharacterEnum iPCharacterEnum, Func<cfg.ip_character.IPCharacterEnum, bool> queryUnlockable, int index)
		{
			int num = 1;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Error((string)(ZString.Format((string)("{0}不正确"), (cfg.ip_character.IPCharacterEnum)((int)_iPCharacter))));
					return;
				default:
					_iPCharacter = iPCharacterEnum;
					QueryUnlockable = queryUnlockable;
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)_iPCharacter));
					num = ((cIPCharacter != null) ? 2 : 0);
					break;
				case 2:
					((TMP_Text)(((CharacterUnlockItemBase)(this)).u_ComTxtNameTextMeshProUGUI)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
					((TMP_Text)(((CharacterUnlockItemBase)(this)).u_ComTxtNameTextMeshProUGUI_1)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
					((TMP_Text)(((CharacterUnlockItemBase)(this)).u_ComTxtNameTextMeshProUGUI_2)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
					((TMP_Text)(((CharacterUnlockItemBase)(this)).u_ComTxtNameTextMeshProUGUI_3)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
					((ETTask)(((Image)(((CharacterUnlockItemBase)(this)).u_ComIconImage)).SetImageSpriteByIconStr((string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((ETTask)(((Image)(((CharacterUnlockItemBase)(this)).u_ComIconImage_1)).SetImageSpriteByIconStr((string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((ETTask)(((Image)(((CharacterUnlockItemBase)(this)).u_ComIconImage_2)).SetImageSpriteByIconStr((string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((ETTask)(((Image)(((CharacterUnlockItemBase)(this)).u_ComIconImage_3)).SetImageSpriteByIconStr((string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				}
			}
		}

		public void UpdateServerInfo(List<(int, int)> common, List<(int, int)> special)
		{
			CharacterComponent characterComponent = default;
			CItemConf cItemConf = default;
						goto __obf_state_840_default;
			__obf_state_840_2:
				_unlock = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)_iPCharacter)) != null;
				if (!_unlock)
				{
					goto __obf_state_840_3;
				}
				goto IL_00d4;
			__obf_state_840_8:
				if (_commonCostData != null)
				{
					goto __obf_state_840_0;
				}
				goto IL_00d4;
			__obf_state_840_default:
				characterComponent = ((Entity)(YIUIComponent.Instance)).CharacterComp();
				if (characterComponent == null)
				{
					return;
				}
				goto __obf_state_840_2;
			__obf_state_840_0:
				if (_commonCostData.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_840_4;
				}
				goto IL_00d4;
			__obf_state_840_4:
				cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((_commonCostData[ExprUtility.Multiply((-1691519837), (0))].Item1));
				if (cItemConf != null)
				{
					goto __obf_state_840_5;
				}
				goto IL_00c9;
			__obf_state_840_5:
				((ETTask)(((Image)(((CharacterUnlockItemBase)(this)).u_ComCostIconImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
				((ETTask)(((Image)(((CharacterUnlockItemBase)(this)).u_ComCostIconImage_1)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
				goto IL_00c9;
			__obf_state_840_1:
				((TMP_Text)(((CharacterUnlockItemBase)(this)).u_ComTxtNumTextMeshProUGUI)).text = (string)(_commonCostData[0].Item2.ToString());
				((TMP_Text)(((CharacterUnlockItemBase)(this)).u_ComTxtNumTextMeshProUGUI_1)).text = (string)(_commonCostData[0].Item2.ToString());
				goto IL_00d4;
			__obf_state_840_3:
				_commonCostData = common;
				_specialCostData = special;
				if (CharacterUnlockHelper.CanUseInvitation((cfg.ip_character.IPCharacterEnum)((int)_iPCharacter)))
				{
					goto __obf_state_840_8;
				}
				goto IL_00d4;
			__obf_state_840_6:
				{
					((CharacterUnlockItem)(this)).RefreshUI();
					((CanvasGroup)(((CharacterUnlockItemBase)(this)).u_ComLockCanvasGroup)).alpha = (1908845755);
					((CanvasGroup)(((CharacterUnlockItemBase)(this)).u_ComSlected_GreenCanvasGroup)).alpha = (1908845755);
					((CharacterUnlockItemBase)(this)).u_ComImage_MaskUIAnimationAssistant.dissolveValue = 1913848805;
					((CharacterUnlockItem)(this)).PlayLeftLoop();
					return;
				}
			IL_00c9:
				goto __obf_state_840_1;
			IL_00d4:
				goto __obf_state_840_6;


		}

		private void RefreshUI()
		{
			int num = 7;
			bool flag2 = default;
			CharacterUnlockItem characterUnlockItem6 = default;
			int num5 = default;
			CharacterUnlockItem characterUnlockItem2 = default;
			bool flag = default;
			CharacterUnlockItem characterUnlockItem5 = default;
			CharacterUnlockItem characterUnlockItem = default;
			int num2 = default;
			while (true)
			{
				CharacterUnlockItem characterUnlockItem3;
				int num3;
				CharacterUnlockItem characterUnlockItem4;
				int num4;
				switch (num)
				{
				case 4:
					flag2 = QueryUnlockable(_iPCharacter);
					goto IL_01f2;
				case 3:
					((CharacterUnlockItemBase)(characterUnlockItem6)).ApplyStateIsLock((CharacterUnlockItemBase.EIsLock)(num5));
					num = ((!_unlock) ? 10 : 6);
					continue;
				case 2:
					characterUnlockItem3 = characterUnlockItem2;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_023e;
				case 10:
					flag = CharacterUnlockHelper.CanUseInvitation((cfg.ip_character.IPCharacterEnum)((int)_iPCharacter));
					flag2 = (byte)(0) != 0;
					if (QueryUnlockable != null)
					{
						num = 4;
						continue;
					}
					goto IL_01f2;
				case 8:
					characterUnlockItem4 = characterUnlockItem5;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0215;
				case 9:
					characterUnlockItem4 = characterUnlockItem5;
					num4 = 1;
					goto IL_0215;
				case 5:
					characterUnlockItem3 = characterUnlockItem2;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_023e;
				case 1:
					((CharacterUnlockItem)(this)).SetInviteCostVisible(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (!flag2)
					{
						characterUnlockItem2 = this;
						num = 2;
					}
					else
					{
						characterUnlockItem2 = this;
						num = 5;
					}
					continue;
				case 6:
					((CharacterUnlockItem)(this)).SetInviteCostVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((CharacterUnlockItemBase)(this)).ApplyStateLight((CharacterUnlockItemBase.ELight)(0));
					return;
				case 0:
					{
						((CharacterUnlockItemBase)(characterUnlockItem)).ApplyStateLight((CharacterUnlockItemBase.ELight)(num2));
						return;
					}
					IL_023e:
					num2 = num3;
					characterUnlockItem = characterUnlockItem3;
					num = 0;
					continue;
					IL_0215:
					num5 = num4;
					characterUnlockItem6 = characterUnlockItem4;
					num = 3;
					continue;
					IL_01f2:
					num = 1;
					continue;
				}
				((GameObject)(((UnityEngine.Component)(((CharacterUnlockItemBase)(this)).u_ComUnLockRectTransform)).gameObject)).SetActive(((_unlock ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((CharacterUnlockItemBase)(this)).u_ComUnLockRectTransform_1)).gameObject)).SetActive(((_unlock ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((CharacterUnlockItemBase)(this)).u_ComClickable_1RectTransform)).gameObject)).SetActive(((((_unlock ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				if (!_unlock)
				{
					characterUnlockItem5 = this;
					num = 9;
				}
				else
				{
					characterUnlockItem5 = this;
					num = 8;
				}
			}
		}

		private void SetInviteCostVisible(bool visible)
		{
			((GameObject)(((UnityEngine.Component)(((CharacterUnlockItemBase)(this)).u_ComLayoutCostRectTransform)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CharacterUnlockItemBase)(this)).u_ComCostRectTransform)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CharacterUnlockItemBase)(this)).u_ComCostRectTransform_1)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetCanOperation(bool canOperation)
		{
			this.canOperation = canOperation;
		}

		protected override void OnEventUnlockAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (canOperation)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					num = (_unlock ? 1 : 2);
					break;
				case 2:
				{
					bool unlockable = QueryUnlockable(_iPCharacter);
					List<(int, int)> commonCostData = _commonCostData;
					((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OpenUnlockCostPop
					{
						IP = (int)_iPCharacter,
						Unlockable = unlockable,
						CommonItemList = commonCostData,
						SpecialItemList = _specialCostData,
						CommonEnough = ((CharacterUnlockItem)(this)).HasEnoughGoods((List<(int, int)>)(commonCostData)),
						SpecialEnough = ((CharacterUnlockItem)(this)).HasEnoughGoods((List<(int, int)>)(_specialCostData))
					}));
					return;
				}
				case 1:
					((CharacterUnlockItemBase)(this)).OnEventDetailAction();
					return;
				}
			}
		}

		private bool HasEnoughGoods(List<(int, int)> cost)
		{
			int num = 2;
			bool result = default;
			BackpackComponent backpackComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					backpackComponent = ((Entity)(YIUIComponent.Instance)).BackpackComp();
					num = ((cost == null) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
				{
					List<(int, int)>.Enumerator enumerator = cost.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
								{
									(int, int) current = enumerator.Current;
									if (((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((current.Item1)) < current.Item2)
									{
										num = 1;
										continue;
									}
									break;
								}
								case 1:
									result = (byte)(0) != 0;
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return result;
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
			}
		}

		protected override void OnEventDetailAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!canOperation)
					{
						return;
					}
					break;
				case 1:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OpenDetails
					{
						IP = (int)_iPCharacter,
						Unlock = _unlock
					}));
					return;
				}
				num = 1;
			}
		}
	}
}
