namespace VGame.YIUI.NormalChallenge
{
	public sealed class Item_NormalChallenge_Profile : Item_NormalChallenge_ProfileBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlaySelectAnim>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_NormalChallenge_Profile <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_NormalChallenge_Profile item_NormalChallenge_Profile = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0187;
						default:
							((Item_NormalChallenge_ProfileBase)(item_NormalChallenge_Profile)).ApplyStateSelect((Item_NormalChallenge_ProfileBase.ESelect)(0));
							((Item_NormalChallenge_Profile)(item_NormalChallenge_Profile)).SetSelectFrameActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							eTTask = ((ETTask)(((UIBase)(item_NormalChallenge_Profile)).PlayAnimation((string)("UI_Item_NormalChallenge_Profile_Select"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (1913848805)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0187;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0187:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayUnSelectAnim>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_NormalChallenge_Profile <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_NormalChallenge_Profile item_NormalChallenge_Profile = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (version != item_NormalChallenge_Profile.selectAnimVersion)
							{
								break;
							}
							num2 = 2;
							continue;
						default:
							eTTask = ((ETTask)(((UIBase)(item_NormalChallenge_Profile)).PlayAnimation((string)("UI_Item_NormalChallenge_Profile_UnSelect"), (((byte)(1))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (1913848805)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0151;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0151;
						case 2:
							{
								((Item_NormalChallenge_ProfileBase)(item_NormalChallenge_Profile)).ApplyStateSelect((Item_NormalChallenge_ProfileBase.ESelect)(ExprUtility.Xor((-2097817526), (-2097817525))));
								((Item_NormalChallenge_Profile)(item_NormalChallenge_Profile)).SetSelectFrameActive((((byte)(0))) != 0);
								break;
							}
							IL_0151:
							num2 = 4;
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

		private const string SelectAnim = "UI_Item_NormalChallenge_Profile_Select";

		private const string UnSelectAnim = "UI_Item_NormalChallenge_Profile_UnSelect";

		private int itemId;

		private bool isSelected;

		private int selectAnimVersion;

		protected override void Initialize()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NormalChallengeProfileSelected>)(new Action<Evt_NormalChallengeProfileSelected>(OnProfileSelected)), (((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NormalChallengeProfileSelected>)(new Action<Evt_NormalChallengeProfileSelected>(OnProfileSelected)));
		}

		private void OnProfileSelected(Evt_NormalChallengeProfileSelected evt)
		{
			((Item_NormalChallenge_Profile)(this)).ApplySelectedState((((evt.Index == itemId) ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
		}

		protected override void OnEventClickItemAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30021), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NormalChallengeProfileClicked
					{
						Index = itemId
					}));
					if (isSelected)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NormalChallengeProfileSelected
					{
						Index = itemId
					}));
					return;
				}
				num = 0;
			}
		}

		public void SetData(int ipId, EnumAct2VtuberStatus status, int itemID)
		{
			itemId = itemID;
			ESuccess eSuccess = Item_NormalChallenge_Profile.ToSuccessState((EnumAct2VtuberStatus)((int)status));
			((Item_NormalChallenge_ProfileBase)(this)).ApplyStateSuccess((Item_NormalChallenge_ProfileBase.ESuccess)((int)eSuccess));
			((Item_NormalChallenge_Profile)(this)).SetStatusText((Item_NormalChallenge_ProfileBase.ESuccess)((int)eSuccess));
			((Item_NormalChallenge_Profile)(this)).SetProfileIcon((ipId), (EnumAct2VtuberStatus)((int)status));
		}

		private void SetProfileIcon(int ipId, EnumAct2VtuberStatus status)
		{
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
						goto __obf_state_472_default;
			__obf_state_472_2:
				((ETTask)(((Image)(((Item_NormalChallenge_ProfileBase)(this)).u_ComImg_ProfileImage)).SetCharacterIconByID((((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList[ExprUtility.Multiply((-1691519837), (0))]), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				return;
			__obf_state_472_0:
				if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList.Count > 0)
				{
					goto __obf_state_472_2;
				}
				goto IL_010f;
			__obf_state_472_default:
				iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)ipId;
				cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
				if (cIPCharacter == null)
				{
					return;
				}
				if (status != EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit)
				{
					goto __obf_state_472_4;
				}
				goto IL_010f;
			__obf_state_472_4:
				if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList != null)
				{
					goto __obf_state_472_0;
				}
				goto IL_010f;
			__obf_state_472_1:
				{
					((ETTask)(((Image)(((Item_NormalChallenge_ProfileBase)(this)).u_ComImg_ProfileImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
					return;
				}
			IL_010f:
				goto __obf_state_472_1;


		}

		public void SetSelected(bool selected)
		{
			((Item_NormalChallenge_Profile)(this)).ApplySelectedState(((selected ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
		}

		public void InitUnSelected()
		{
			isSelected = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			selectAnimVersion += 1;
			((Item_NormalChallenge_ProfileBase)(this)).ApplyStateSelect((Item_NormalChallenge_ProfileBase.ESelect)(ExprUtility.Xor((-2097817526), (-2097817525))));
			((Item_NormalChallenge_Profile)(this)).SetSelectFrameActive((((byte)(0))) != 0);
		}

		public void SetRedDot(bool on)
		{
			int num = 0;
			VGameRedDotBindSingle vGameRedDotBindSingle3 = default;
			VGameRedDotBindSingle vGameRedDotBindSingle = default;
			int num2 = default;
			while (true)
			{
				VGameRedDotBindSingle vGameRedDotBindSingle2;
				int num3;
				switch (num)
				{
				case 1:
					vGameRedDotBindSingle2 = vGameRedDotBindSingle3;
					num3 = 0;
					goto IL_006d;
				case 3:
					vGameRedDotBindSingle2 = vGameRedDotBindSingle3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006d;
				case 2:
					{
						((VGameRedDotBindSingle)(vGameRedDotBindSingle)).ApplyCount((num2));
						return;
					}
					IL_006d:
					num2 = num3;
					vGameRedDotBindSingle = vGameRedDotBindSingle2;
					num = 2;
					continue;
				}
				VGameRedDotBindSingle vGameRedDotBindSingle4 = ((Item_NormalChallenge_ProfileBase)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle;
				if (!on)
				{
					vGameRedDotBindSingle3 = vGameRedDotBindSingle4;
					num = 1;
				}
				else
				{
					vGameRedDotBindSingle3 = vGameRedDotBindSingle4;
					num = 3;
				}
			}
		}

		private void ApplySelectedState(bool selected, bool animated)
		{
			int num = 1;
			Item_NormalChallenge_Profile item_NormalChallenge_Profile2 = default;
			Item_NormalChallenge_Profile item_NormalChallenge_Profile3 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				Item_NormalChallenge_Profile item_NormalChallenge_Profile;
				int num3;
				switch (num)
				{
				case 0:
					if (!selected)
					{
						item_NormalChallenge_Profile2 = this;
						num = 4;
					}
					else
					{
						item_NormalChallenge_Profile2 = this;
						num = 7;
					}
					break;
				case 4:
					item_NormalChallenge_Profile = item_NormalChallenge_Profile2;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0136;
				case 2:
					((Item_NormalChallenge_ProfileBase)(item_NormalChallenge_Profile3)).ApplyStateSelect((Item_NormalChallenge_ProfileBase.ESelect)(num4));
					((Item_NormalChallenge_Profile)(this)).SetSelectFrameActive(((selected ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 5:
					((ETTask)(((Item_NormalChallenge_Profile)(this)).PlaySelectAnim())).Coroutine();
					return;
				case 3:
					isSelected = selected;
					num2 = (selectAnimVersion = ExprUtility.Add((selectAnimVersion), (ExprUtility.Xor((-2097817526), (-2097817525)))));
					if (animated)
					{
						num = (selected ? 5 : 6);
					}
					else
					{
						num = 0;
					}
					break;
				default:
					if (isSelected == selected)
					{
						return;
					}
					num = 3;
					break;
				case 7:
					item_NormalChallenge_Profile = item_NormalChallenge_Profile2;
					num3 = 0;
					goto IL_0136;
				case 6:
					{
						((ETTask)(((Item_NormalChallenge_Profile)(this)).PlayUnSelectAnim((num2)))).Coroutine();
						return;
					}
					IL_0136:
					num4 = num3;
					item_NormalChallenge_Profile3 = item_NormalChallenge_Profile;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlaySelectAnim>d__15))]
		private unsafe ETTask PlaySelectAnim()
		{
			<PlaySelectAnim>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayUnSelectAnim>d__16))]
		private unsafe ETTask PlayUnSelectAnim(int version)
		{
			<PlayUnSelectAnim>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetSelectFrameActive(bool active)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_NormalChallenge_ProfileBase)(this)).u_ComGroup_SelectRectTransform) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_NormalChallenge_ProfileBase)(this)).u_ComGroup_SelectRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void SetStatusText(ESuccess successState)
		{
			string text = default;
						goto __obf_state_473_default;
			__obf_state_473_1:
				text = Lang.GetText((0xDA3182F ^ 230030211), (((byte)(0))) != 0);
				goto IL_0099;
			__obf_state_473_default:
				text = string.Empty;
				if (successState != (ESuccess)2)
				{
					if (successState == ESuccess.Success)
					{
						goto __obf_state_473_1;
					}
					goto IL_0099;
				}
				goto __obf_state_473_2;
			__obf_state_473_2:
				text = Lang.GetText((ExprUtility.Multiply((1725478021), (34047599))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0099;
			__obf_state_473_3:
				{
					((TMP_Text)(((Item_NormalChallenge_ProfileBase)(this)).u_ComTxtTextMeshProUGUI)).text = (string)(text);
					return;
				}
			IL_0099:
				goto __obf_state_473_3;


		}

		private static ESuccess ToSuccessState(EnumAct2VtuberStatus status)
		{
			int num;
			switch (status)
			{
			case EnumAct2VtuberStatus.EAct2VtuberStatusSubmitted:
				num = 0;
				goto IL_0008;
			case EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit:
				return (ESuccess)2;
			case EnumAct2VtuberStatus.EAct2VtuberStatusPassed:
				num = 1;
				goto IL_0008;
			default:
				{
					return (ESuccess)2;
				}
				IL_0008:
				return num switch
				{
					1 => (ESuccess)(0), 
					_ => (ESuccess)(1), 
				};
			}
		}
	}
}
