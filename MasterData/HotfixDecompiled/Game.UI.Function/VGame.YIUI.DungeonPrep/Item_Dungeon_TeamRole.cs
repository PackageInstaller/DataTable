namespace VGame.YIUI.DungeonPrep
{
	public sealed class Item_Dungeon_TeamRole : Item_Dungeon_TeamRoleBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<object> <>9__26_1;

			internal void <OnLeaderStatusClick>b__26_1(object ui)
			{
				int num = 5;
				CommonStatusTips commonStatusTips3 = default;
				CommonStatusTips commonStatusTips4 = default;
				int num4 = default;
				RectTransform ownerRectTransform = default;
				CommonStatusTips commonStatusTips2 = default;
				int num2 = default;
				while (true)
				{
					CommonStatusTips commonStatusTips5;
					int num5;
					int num3;
					switch (num)
					{
					case 0:
						commonStatusTips5 = commonStatusTips3;
						num5 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0151;
					case 4:
						((CommonStatusTips)(commonStatusTips4)).SetArrowDir((num4));
						return;
					case 3:
						ownerRectTransform = commonStatusTips2.OwnerRectTransform;
						if (((RectTransform)(ownerRectTransform)).pivot.x != 1913848805)
						{
							num3 = -1;
							goto IL_012a;
						}
						num = 6;
						break;
					default:
						commonStatusTips2 = ui as CommonStatusTips;
						if (commonStatusTips2 != null)
						{
							num = 3;
							break;
						}
						return;
					case 2:
						commonStatusTips5 = commonStatusTips3;
						num5 = 1;
						goto IL_0151;
					case 6:
						num3 = 1;
						goto IL_012a;
					case 1:
						{
							float x = (float)num2 * 479382049;
							RectTransform rectTransform = ownerRectTransform;
							((Transform)(rectTransform)).localPosition = ((((Transform)(rectTransform)).localPosition) + (new Vector3(x, 942803408)));
							CommonStatusTips commonStatusTips = commonStatusTips2;
							if (!(Mathf.Abs((((RectTransform)(ownerRectTransform)).pivot.x)) < -787880427))
							{
								commonStatusTips3 = commonStatusTips;
								num = 2;
							}
							else
							{
								commonStatusTips3 = commonStatusTips;
								num = 0;
							}
							break;
						}
						IL_012a:
						num2 = num3;
						num = 1;
						break;
						IL_0151:
						num4 = num5;
						commonStatusTips4 = commonStatusTips5;
						num = 4;
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UpdateAttributesAsync>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Dungeon_TeamRole <>4__this;

			public bool playShow;

			private RectTransform <slot>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Dungeon_TeamRole item_Dungeon_TeamRole = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
						{
							YIUIAsyncMatchResult yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (playShow && yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0034;
						}
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							Dictionary<int, int> attributes = item_Dungeon_TeamRole._characterData.Attributes;
							<slot>5__2 = ((Item_Dungeon_TeamRoleBase)(item_Dungeon_TeamRole)).u_ComSlot_AttriValueYIUIMatchUIElementSlot.rectTransform;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<cfg.Cultivation.EAttributeType>)(item_Dungeon_TeamRole._attributeData), (PooledUIElementCollection<Item_SkillRating>)(item_Dungeon_TeamRole._attriValueItems), (Action<cfg.Cultivation.EAttributeType, Item_SkillRating, int>)((Action<cfg.Cultivation.EAttributeType, Item_SkillRating, int>)((cfg.Cultivation.EAttributeType eAttributeType, Item_SkillRating item, int idx) =>
							{
								int num3 = 0;
								int num5 = default;
								while (true)
								{
									int num6;
									switch (num3)
									{
									case 1:
									{
										if (!attributes.TryGetValue((int)eAttributeType, out var value))
										{
											goto IL_001e;
										}
										num6 = value;
										goto IL_0062;
									}
									case 3:
										num6 = 0;
										goto IL_0062;
									default:
										if (attributes != null)
										{
											num3 = 1;
											break;
										}
										goto IL_001e;
									case 2:
										{
											int num4 = num5;
											((Item_SkillRating)(item)).Update((cfg.Cultivation.EAttributeType)((int)eAttributeType), (num4));
											return;
										}
										IL_0062:
										num5 = num6;
										num3 = 2;
										break;
										IL_001e:
										num3 = 3;
										break;
									}
								}
							})), (RectTransform)(<slot>5__2), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							break;
						}
						case 2:
							YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_SkillRating>)(item_Dungeon_TeamRole._attriValueItems), (RectTransform)(<slot>5__2), (UIAnimationAdapter.UIAnimEvent)(0));
							goto end_IL_0034;
						case 1:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						}
						num2 = 4;
						continue;
						end_IL_0034:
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
					<slot>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<slot>5__2 = null;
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
		private struct <UpdateSpecialitiesAsync>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Dungeon_TeamRole <>4__this;

			public bool playShow;

			private RectTransform <slot>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Dungeon_TeamRole item_Dungeon_TeamRole = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							Dictionary<int, int> specialities = item_Dungeon_TeamRole._characterData.Specialities;
							<slot>5__2 = ((Item_Dungeon_TeamRoleBase)(item_Dungeon_TeamRole)).u_ComSlot_SpecialityYIUIMatchUIElementSlot.rectTransform;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<cfg.Cultivation.ESpecialityType>)(item_Dungeon_TeamRole._specialityData), (PooledUIElementCollection<Item_OptionCard>)(item_Dungeon_TeamRole._specialityItems), (Action<cfg.Cultivation.ESpecialityType, Item_OptionCard, int>)((Action<cfg.Cultivation.ESpecialityType, Item_OptionCard, int>)((cfg.Cultivation.ESpecialityType eSpecialityType, Item_OptionCard item, int idx) =>
							{
								int num3 = 2;
								int num5 = default;
								while (true)
								{
									int num6;
									switch (num3)
									{
									default:
										if (specialities != null)
										{
											num3 = 1;
											break;
										}
										goto IL_005a;
									case 3:
										num6 = 0;
										goto IL_0062;
									case 1:
									{
										if (!specialities.TryGetValue((int)eSpecialityType, out var value))
										{
											goto IL_005a;
										}
										num6 = value;
										goto IL_0062;
									}
									case 0:
										{
											int num4 = num5;
											((Item_OptionCard)(item)).Update((cfg.Cultivation.ESpecialityType)((int)eSpecialityType), (num4));
											return;
										}
										IL_005a:
										num3 = 3;
										break;
										IL_0062:
										num5 = num6;
										num3 = 0;
										break;
									}
								}
							})), (RectTransform)(<slot>5__2), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_016d;
						}
						case 1:
						{
							YIUIAsyncMatchResult yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (playShow && yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed)
							{
								num2 = 4;
								continue;
							}
							break;
						}
						case 4:
							YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_OptionCard>)(item_Dungeon_TeamRole._specialityItems), (RectTransform)(<slot>5__2), (UIAnimationAdapter.UIAnimEvent)(0));
							break;
						case 3:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016d;
						case 0:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_016d:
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
					<slot>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<slot>5__2 = null;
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

		private IPCharacterData _characterData;

		private cfg.Cultivation.CCultivationStatus _leaderStatusCfg;

		private System.Action _openTeamAction;

		private bool _editable = (byte)(1) != 0;

		private readonly List<cfg.Cultivation.ESpecialityType> _specialityData = new List<cfg.Cultivation.ESpecialityType>(CultivationViewUtil.SpecialityOrder);

		private PooledUIElementCollection<Item_OptionCard> _specialityItems;

		private readonly List<cfg.Cultivation.EAttributeType> _attributeData = new List<cfg.Cultivation.EAttributeType>(CultivationViewUtil.AttributeOrder);

		private PooledUIElementCollection<Item_SkillRating> _attriValueItems;

		private bool _dragEmptyOriginActive;

		protected override void Initialize()
		{
			_specialityItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_OptionCard>((UIBase)(this));
			_attriValueItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SkillRating>((UIBase)(this));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_TeamRoleBase)(this)).u_ComStatusUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnLeaderStatusClick)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_TeamRoleBase)(this)).u_ComBtnUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickBtn)));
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
			_openTeamAction = null;
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_TeamRoleBase)(this)).u_ComStatusUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnLeaderStatusClick)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_TeamRoleBase)(this)).u_ComBtnUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickBtn)));
		}

		protected override void OnEventClickAction()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action();
					return;
				}
				System.Action openTeamAction = _openTeamAction;
				if (openTeamAction == null)
				{
					action = openTeamAction;
					num = 0;
				}
				else
				{
					action = openTeamAction;
					num = 1;
				}
			}
		}

		private void OnClickBtn()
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
				System.Action openTeamAction = _openTeamAction;
				if (openTeamAction == null)
				{
					action = openTeamAction;
					num = 0;
				}
				else
				{
					action = openTeamAction;
					num = 2;
				}
			}
		}

		public void SetClickAction(System.Action action)
		{
			_openTeamAction = action;
		}

		public void SetEditable(bool editable)
		{
			_editable = editable;
		}

		public void SetData(IPCharacterData characterData, bool isCaptain, bool playShow = false)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Item_Dungeon_TeamRole)(this)).SetEmpty((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
					_characterData = characterData;
					((Item_Dungeon_TeamRole)(this)).RefreshCommissionMask();
					num = ((_characterData != null) ? 1 : 0);
					break;
				case 1:
					((Item_Dungeon_TeamRole)(this)).ApplyRoleState((((byte)(1))) != 0);
					((Item_Dungeon_TeamRole)(this)).UpdateUI();
					((Item_Dungeon_TeamRole)(this)).UpdateCaptain(((isCaptain ? ((byte)1) : ((byte)0))) != 0);
					((Item_Dungeon_TeamRole)(this)).UpdateLeaderStatus();
					((ETTask)(((Item_Dungeon_TeamRole)(this)).UpdateSpecialitiesAsync(((playShow ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					((ETTask)(((Item_Dungeon_TeamRole)(this)).UpdateAttributesAsync(((playShow ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				}
			}
		}

		public void RefreshCommissionMask()
		{
			((GameObject)(((UnityEngine.Component)(((Item_Dungeon_TeamRoleBase)(this)).u_ComImg_MaskProceduralImage)).gameObject)).SetActive(((CommissionPrepUtil.IsRunning() ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ApplyRoleState(bool normal)
		{
						goto __obf_state_661_default;
			__obf_state_661_3:
				((GameObject)(((UnityEngine.Component)(((Item_Dungeon_TeamRoleBase)(this)).u_ComNormalRectTransform)).gameObject)).SetActive(((normal ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00bb;
			__obf_state_661_default:
				if ((UnityEngine.Object)(((Item_Dungeon_TeamRoleBase)(this)).u_ComNormalRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_661_3;
				}
				goto IL_00bb;
			__obf_state_661_1:
				((GameObject)(((UnityEngine.Component)(((Item_Dungeon_TeamRoleBase)(this)).u_ComEmptyRectTransform)).gameObject)).SetActive(((((normal ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_661_2:
				{
					if ((UnityEngine.Object)(((Item_Dungeon_TeamRoleBase)(this)).u_ComEmptyRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_661_1;
					}
					return;
				}
			IL_00bb:
				goto __obf_state_661_2;


		}

		public void SetDragEmpty(bool show)
		{
			int num = 0;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					_dragEmptyOriginActive = ((GameObject)(gameObject)).activeSelf;
					((GameObject)(gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_Dungeon_TeamRoleBase)(this)).ApplyStateEmptyStates((Item_Dungeon_TeamRoleBase.EEmptyStates)(0));
					return;
				case 3:
					gameObject = ((UnityEngine.Component)(((Item_Dungeon_TeamRoleBase)(this)).u_ComEmptyRectTransform)).gameObject;
					num = ((!show) ? 1 : 2);
					continue;
				case 1:
					((GameObject)(gameObject)).SetActive(((_dragEmptyOriginActive ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (!(UnityEngine.Object)(((Item_Dungeon_TeamRoleBase)(this)).u_ComEmptyRectTransform) == (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		public void SetEmpty(bool locked = false)
		{
			int num = 8;
			Item_Dungeon_TeamRole item_Dungeon_TeamRole = default;
			Item_Dungeon_TeamRole item_Dungeon_TeamRole3 = default;
			Item_Dungeon_TeamRole item_Dungeon_TeamRole5 = default;
			int num3 = default;
			while (true)
			{
				Item_Dungeon_TeamRole item_Dungeon_TeamRole4;
				int num2;
				switch (num)
				{
				case 1:
				{
					Item_Dungeon_TeamRole item_Dungeon_TeamRole2 = item_Dungeon_TeamRole;
					if (!locked)
					{
						item_Dungeon_TeamRole3 = item_Dungeon_TeamRole2;
						num = 4;
					}
					else
					{
						item_Dungeon_TeamRole3 = item_Dungeon_TeamRole2;
						num = 6;
					}
					continue;
				}
				case 2:
					((TMP_Text)(((Item_Dungeon_TeamRoleBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 7:
					if ((UnityEngine.Object)(((Item_Dungeon_TeamRoleBase)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 6:
					item_Dungeon_TeamRole4 = item_Dungeon_TeamRole3;
					num2 = 1;
					break;
				case 0:
					((Item_Dungeon_TeamRoleBase)(item_Dungeon_TeamRole5)).ApplyStateEmptyStates((Item_Dungeon_TeamRoleBase.EEmptyStates)(num3));
					((Item_Dungeon_TeamRole)(this)).UpdateCaptain((((byte)(0))) != 0);
					if ((UnityEngine.Object)(((Item_Dungeon_TeamRoleBase)(this)).u_ComTxt_NameTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0091;
				case 3:
					item_Dungeon_TeamRole4 = item_Dungeon_TeamRole;
					num2 = 2;
					break;
				case 4:
					item_Dungeon_TeamRole4 = item_Dungeon_TeamRole3;
					num2 = 0;
					break;
				default:
					_characterData = null;
					((Item_Dungeon_TeamRole)(this)).RefreshCommissionMask();
					((Item_Dungeon_TeamRole)(this)).ApplyRoleState((((byte)(0))) != 0);
					if (_editable)
					{
						item_Dungeon_TeamRole = this;
						num = 1;
					}
					else
					{
						item_Dungeon_TeamRole = this;
						num = 3;
					}
					continue;
				case 5:
					{
						((TMP_Text)(((Item_Dungeon_TeamRoleBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(string.Empty);
						goto IL_0091;
					}
					IL_0091:
					num = 7;
					continue;
				}
				num3 = num2;
				item_Dungeon_TeamRole5 = item_Dungeon_TeamRole4;
				num = 0;
			}
		}

		private void UpdateUI()
		{
			cfg.ip_character.CIPCharacter cIPCharacter = default;
						goto __obf_state_662_default;
			__obf_state_662_1:
				((RawImage)(((Item_Dungeon_TeamRoleBase)(this)).u_ComImg_CharacterImage)).SetCharacterIllustrationByIP((cfg.ip_character.IPCharacterEnum)((int)_characterData.IP), (((byte)(0))) != 0, (System.Action)(null), (((byte)(0))) != 0);
				goto IL_00f7;
			__obf_state_662_default:
				cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)_characterData.IP));
				if ((UnityEngine.Object)(((Item_Dungeon_TeamRoleBase)(this)).u_ComTxt_NameTextMeshProUGUI) != (UnityEngine.Object)(null) && cIPCharacter != null)
				{
					goto __obf_state_662_3;
				}
				goto IL_00cc;
			__obf_state_662_2:
				if ((UnityEngine.Object)(((Item_Dungeon_TeamRoleBase)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_662_5;
				}
				return;
			__obf_state_662_3:
				((TMP_Text)(((Item_Dungeon_TeamRoleBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
				goto IL_00cc;
			__obf_state_662_5:
				((TMP_Text)(((Item_Dungeon_TeamRoleBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(_characterData.FavorLevel.ToString());
				return;
			__obf_state_662_4:
				{
					if ((UnityEngine.Object)(((Item_Dungeon_TeamRoleBase)(this)).u_ComImg_CharacterImage) != (UnityEngine.Object)(null))
					{
						goto __obf_state_662_1;
					}
					goto IL_00f7;
				}
			IL_00f7:
				goto __obf_state_662_2;
			IL_00cc:
				goto __obf_state_662_4;


		}

		private void UpdateCaptain(bool isCaptain)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_Dungeon_TeamRoleBase)(this)).u_ComCaptainRectTransform)).gameObject)).SetActive(((isCaptain ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(((Item_Dungeon_TeamRoleBase)(this)).u_ComCaptainRectTransform) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void UpdateLeaderStatus()
		{
			int num2 = default;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
						goto __obf_state_663_default;
			__obf_state_663_0:
				num2 = LeaderStatusPreviewHelper.GetPreviewLeaderStatusId((cfg.ip_character.IPCharacterEnum)((int)_characterData.IP));
				goto IL_003b;
			__obf_state_663_4:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_663_3;
			__obf_state_663_default:
				((GameObject)(((UnityEngine.Component)(((Item_Dungeon_TeamRoleBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(0))) != 0);
				_leaderStatusCfg = null;
				num2 = _characterData.LeaderStatusID;
				if (num2 <= 0)
				{
					goto __obf_state_663_0;
				}
				goto IL_003b;
			__obf_state_663_3:
				cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((num2));
				if (cCultivationStatus == null)
				{
					return;
				}
				goto __obf_state_663_2;
			__obf_state_663_2:
				{
					_leaderStatusCfg = cCultivationStatus;
					((Graphic)(((Item_Dungeon_TeamRoleBase)(this)).u_ComImg_IconImage)).color = (Color.white);
					((GameObject)(((UnityEngine.Component)(((Item_Dungeon_TeamRoleBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((Image)(((Item_Dungeon_TeamRoleBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				}
			IL_003b:
				goto __obf_state_663_4;


		}

		private void OnLeaderStatusClick()
		{
			int num = 1;
			Action<object> onOpenAction = default;
			LoadPrefabData loadPrefabData3 = default;
			LoadPrefabData loadPrefabData2 = default;
			PanelMgr panelMgr2 = default;
			while (true)
			{
				PanelMgr panelMgr3;
				LoadPrefabData loadPrefabData5;
				LoadPrefabData loadPrefabData4;
				Action<object> action;
				switch (num)
				{
				case 2:
					panelMgr3 = YIUIFramework.Singleton<PanelMgr>.Inst;
					loadPrefabData5 = new LoadPrefabData
					{
						ContentPrefabPath = "VGameUI/Common/Prefabs/CommonStatusTips.prefab",
						Position = ((Graphic)(((Item_Dungeon_TeamRoleBase)(this)).u_ComImg_IconImage)).rectTransform,
						UIType = typeof(CommonStatusTips),
						SetupUIAction = (object ui) =>
						{
							int num2 = 0;
							CommonStatusTips commonStatusTips = default;
							while (true)
							{
								switch (num2)
								{
								default:
									commonStatusTips = ui as CommonStatusTips;
									if (commonStatusTips == null)
									{
										return;
									}
									break;
								case 1:
									((CommonStatusTips)(commonStatusTips)).OpenTips((cfg.Cultivation.CCultivationStatus)(_leaderStatusCfg), (0), (Action<bool>)(null));
									return;
								}
								num2 = 1;
							}
						}
					};
					loadPrefabData4 = loadPrefabData5;
					action = <>c.<>9__26_1;
					if (action == null)
					{
						onOpenAction = action;
						loadPrefabData3 = loadPrefabData4;
						loadPrefabData2 = loadPrefabData5;
						panelMgr2 = panelMgr3;
						num = 3;
						break;
					}
					goto IL_00cf;
				case 3:
					panelMgr3 = panelMgr2;
					loadPrefabData5 = loadPrefabData2;
					loadPrefabData4 = loadPrefabData3;
					action = (<>c.<>9__26_1 = (object ui) =>
					{
						int num2 = 5;
						CommonStatusTips commonStatusTips3 = default;
						CommonStatusTips commonStatusTips4 = default;
						int num5 = default;
						RectTransform ownerRectTransform = default;
						CommonStatusTips commonStatusTips2 = default;
						int num3 = default;
						while (true)
						{
							CommonStatusTips commonStatusTips5;
							int num6;
							int num4;
							switch (num2)
							{
							case 0:
								commonStatusTips5 = commonStatusTips3;
								num6 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0151;
							case 4:
								((CommonStatusTips)(commonStatusTips4)).SetArrowDir((num5));
								return;
							case 3:
								ownerRectTransform = commonStatusTips2.OwnerRectTransform;
								if (((RectTransform)(ownerRectTransform)).pivot.x == 1913848805)
								{
									num2 = 6;
									break;
								}
								num4 = -1;
								goto IL_012a;
							default:
								commonStatusTips2 = ui as CommonStatusTips;
								if (commonStatusTips2 == null)
								{
									return;
								}
								num2 = 3;
								break;
							case 2:
								commonStatusTips5 = commonStatusTips3;
								num6 = 1;
								goto IL_0151;
							case 6:
								num4 = 1;
								goto IL_012a;
							case 1:
								{
									float x = (float)num3 * 479382049;
									RectTransform rectTransform = ownerRectTransform;
									((Transform)(rectTransform)).localPosition = ((((Transform)(rectTransform)).localPosition) + (new Vector3(x, 942803408)));
									CommonStatusTips commonStatusTips = commonStatusTips2;
									if (!(Mathf.Abs((((RectTransform)(ownerRectTransform)).pivot.x)) < -787880427))
									{
										commonStatusTips3 = commonStatusTips;
										num2 = 2;
									}
									else
									{
										commonStatusTips3 = commonStatusTips;
										num2 = 0;
									}
									break;
								}
								IL_012a:
								num3 = num4;
								num2 = 1;
								break;
								IL_0151:
								num5 = num6;
								commonStatusTips4 = commonStatusTips5;
								num2 = 4;
								break;
							}
						}
					});
					goto IL_00cf;
				default:
					if (_leaderStatusCfg != null)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					{
						PanelMgr panelMgr = panelMgr2;
						LoadPrefabData loadPrefabData = loadPrefabData2;
						loadPrefabData3.OnOpenAction = onOpenAction;
						((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<LoadPrefabPanel, LoadPrefabData>((LoadPrefabData)(loadPrefabData), (EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_00cf:
					onOpenAction = action;
					loadPrefabData3 = loadPrefabData4;
					loadPrefabData2 = loadPrefabData5;
					panelMgr2 = panelMgr3;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<UpdateSpecialitiesAsync>d__27))]
		private unsafe ETTask UpdateSpecialitiesAsync(bool playShow)
		{
			<UpdateSpecialitiesAsync>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.playShow = playShow;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UpdateAttributesAsync>d__28))]
		private unsafe ETTask UpdateAttributesAsync(bool playShow)
		{
			<UpdateAttributesAsync>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.playShow = playShow;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
