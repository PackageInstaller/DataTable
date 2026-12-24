namespace VGame.YIUI.PVPSelectCharacter
{
	public sealed class Item_Character : Item_CharacterBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayLinkedSelectAsync>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool switched;

			public Item_Character <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Character item_Character = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 2);
					ETTask eTTask = default;
					UnityEngine.AnimationState animationState = default;
					UnityEngine.Animation animation = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ae;
						case 15:
							eTTask = ((ETTask)(((UIBase)(item_Character)).PlayByCustomAnimEvent((string)("UI_Item_Character_Pressed")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_02a1;
						default:
							num2 = ((num != (1)) ? 13 : 5);
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (version != item_Character._linkAnimVersion)
							{
								break;
							}
							goto IL_0383;
						case 9:
							((UnityEngine.AnimationState)(animationState)).wrapMode = (WrapMode)(2);
							goto IL_0157;
						case 11:
							((ETTask)(eTTask)).GetResult();
							if (version != item_Character._linkAnimVersion)
							{
								break;
							}
							num2 = 14;
							continue;
						case 12:
							obj2 = ((UnityEngine.Animation)(animation))[(string)("UI_Item_Character_Loop")];
							goto IL_038f;
						case 13:
							if (switched)
							{
								num2 = 8;
								continue;
							}
							goto IL_0383;
						case 14:
							if (item_Character._status == EStatus.Select)
							{
								num2 = 4;
								continue;
							}
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a1;
						case 17:
							if (!((GameObject)(item_Character.OwnerGameObject)).activeInHierarchy)
							{
								break;
							}
							num2 = 0;
							continue;
						case 4:
							if ((UnityEngine.Object)(item_Character.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 17;
							continue;
						case 8:
							eTTask = ((ETTask)(((UIBase)(item_Character)).PlayByCustomAnimEvent((string)("UI_Item_Character_Selected")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01ae;
						case 0:
							animation = ((GameObject)(item_Character.OwnerGameObject)).GetComponent<UnityEngine.Animation>();
							if (!(UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
							{
								obj2 = null;
								goto IL_038f;
							}
							num2 = 12;
							continue;
						case 10:
							animationState = (UnityEngine.AnimationState)obj;
							if ((TrackedReference)(animationState) != (TrackedReference)(null))
							{
								num2 = 9;
								continue;
							}
							goto IL_0157;
						case 16:
							{
								((ETTask)(((UIBase)(item_Character)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(2), (0)))).Coroutine();
								break;
							}
							IL_0383:
							num2 = 15;
							continue;
							IL_01ae:
							num2 = 7;
							continue;
							IL_038f:
							obj = obj2;
							num2 = 10;
							continue;
							IL_02a1:
							num2 = 11;
							continue;
							IL_0157:
							num2 = 16;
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

		private const string AnimPressed = "UI_Item_Character_Pressed";

		private const string AnimSelected = "UI_Item_Character_Selected";

		private const string AnimLoop = "UI_Item_Character_Loop";

		private Item_CharacterData _data;

		private EStatus _status = (EStatus)2;

		private Action<int> _onSelect;

		private int _linkAnimVersion;

		public int VtypeId => _data.VtypeId;

		public EStatus Status => _status;

		protected override void Initialize()
		{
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
			_onSelect = null;
		}

		public void SetSelectAction(Action<int> onSelect)
		{
			_onSelect = onSelect;
		}

		public void HoldShowStart()
		{
			int num = 1;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleInitHide();
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = base.uIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 2;
				}
			}
		}

		public void SetData(Item_CharacterData data, EStatus status)
		{
			int num = 2;
			int num3 = default;
			CCharacter cCharacter = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					((Item_Character)(this)).ClearHead();
					return;
				case 5:
					num = ((data.VtypeId <= 0) ? 7 : 8);
					break;
				case 10:
				{
					int num4 = num3;
					((Item_Character)(this)).ApplyStatus((Item_CharacterBase.EStatus)((int)status));
					((TMP_Text)(((Item_CharacterBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(data.Index.ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (num4 != 0 && status != EStatus.Select)
					{
						num = 9;
						break;
					}
					goto IL_01c2;
				}
				case 8:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((data.VtypeId));
					num = ((cCharacter != null) ? 11 : 3);
					break;
				case 0:
					((Item_Character)(this)).ApplyStatus((Item_CharacterBase.EStatus)((int)status));
					goto IL_01c2;
				case 7:
					((Item_Character)(this)).ClearHead();
					return;
				case 12:
					num2 = num3;
					if (data.VtypeId <= 0)
					{
						num3 = num2;
						num = 1;
						break;
					}
					goto IL_01fa;
				case 4:
					((UIAnimationAdapter)(uIAnimationAdapter2)).StopAll();
					goto case 6;
				case 9:
				{
					_linkAnimVersion += 1;
					UIAnimationAdapter uIAnimationAdapter = ((Item_CharacterBase)(this)).u_ComItem_CharacterUIAnimationAdapter;
					if ((object)uIAnimationAdapter == null)
					{
						uIAnimationAdapter2 = uIAnimationAdapter;
						num = 6;
					}
					else
					{
						uIAnimationAdapter2 = uIAnimationAdapter;
						num = 4;
					}
					break;
				}
				default:
					num2 = ((_status == (EStatus)(0)) ? 1 : 0);
					_data = data;
					if (status != (EStatus)2)
					{
						num3 = num2;
						num = 12;
						break;
					}
					goto IL_01fa;
				case 6:
					num = 0;
					break;
				case 1:
					num2 = num3;
					status = (EStatus)2;
					goto IL_01fa;
				case 11:
					{
						((TMP_Text)(((Item_CharacterBase)(this)).u_ComTxt_RoleNameTextMeshProUGUI)).SetText((string)(((CUnit)(cCharacter)).Name), (((byte)(1))) != 0);
						((ETTask)(((Image)(((Item_CharacterBase)(this)).u_ComImg_HeadIconImage)).SetImageSpriteByIconStr((string)(((CCharacter)(cCharacter)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
						return;
					}
					IL_01c2:
					num = 5;
					break;
					IL_01fa:
					num3 = num2;
					num = 10;
					break;
				}
			}
		}

		private void ClearHead()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((TMP_Text)(((Item_CharacterBase)(this)).u_ComTxt_RoleNameTextMeshProUGUI)).SetText((string)(string.Empty), (((byte)(1))) != 0);
					if ((UnityEngine.Object)(((Item_CharacterBase)(this)).u_ComImg_HeadIconImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Image)(((Item_CharacterBase)(this)).u_ComImg_HeadIconImage)).sprite = (Sprite)(null);
					return;
				}
				num = 1;
			}
		}

		public void SetStatus(EStatus status)
		{
						goto __obf_state_321_default;
			__obf_state_321_2:
				if (_data.VtypeId <= 0)
				{
					status = (EStatus)2;
				}
				goto IL_003e;
			__obf_state_321_default:
				if (status != (EStatus)2)
				{
					goto __obf_state_321_2;
				}
				goto IL_003e;
			__obf_state_321_1:
				{
					((Item_Character)(this)).ApplyStatus((Item_CharacterBase.EStatus)((int)status));
					return;
				}
			IL_003e:
				goto __obf_state_321_1;


		}

		public void PlayLinkedSelect(bool switched)
		{
			((ETTask)(((Item_Character)(this)).PlayLinkedSelectAsync(((switched ? ((byte)1) : ((byte)0))) != 0, (_linkAnimVersion += ExprUtility.Xor((-2097817526), (-2097817525)))))).Coroutine();
		}

		private void ApplyStatus(EStatus status)
		{
			_status = status;
			((Item_CharacterBase)(this)).ApplyStateStatus((Item_CharacterBase.EStatus)((int)status));
		}

		[AsyncStateMachine(typeof(<PlayLinkedSelectAsync>d__23))]
		private unsafe ETTask PlayLinkedSelectAsync(bool switched, int version)
		{
			<PlayLinkedSelectAsync>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.switched = switched;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
