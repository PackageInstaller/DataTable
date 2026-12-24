namespace VGame.YIUI.PVPSelectCharacter
{
	public sealed class PVPCharacterItem : PVPCharacterItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlaySelectAnim>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPCharacterItem <>4__this;

			public bool select;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPCharacterItem pVPCharacterItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					PVPCharacterItem pVPCharacterItem3 = default;
					UnityEngine.Animation animation = default;
					UnityEngine.AnimationState animationState = default;
					object obj = default;
					PVPCharacterItem pVPCharacterItem4 = default;
					object obj3 = default;
					while (true)
					{
						PVPCharacterItem pVPCharacterItem2;
						string text;
						object obj2;
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							pVPCharacterItem2 = pVPCharacterItem3;
							text = "UI_PVPCharacterItem_New_Pressed";
							goto IL_029d;
						case 10:
							if (!((GameObject)(pVPCharacterItem.OwnerGameObject)).activeInHierarchy)
							{
								break;
							}
							num2 = 5;
							continue;
						case 12:
							((ETTask)(eTTask)).GetResult();
							if (!select)
							{
								break;
							}
							num2 = 9;
							continue;
						case 5:
							animation = ((GameObject)(pVPCharacterItem.OwnerGameObject)).GetComponent<UnityEngine.Animation>();
							if (!(UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
							{
								obj2 = null;
								goto IL_02ad;
							}
							num2 = 7;
							continue;
						case 7:
							obj2 = ((UnityEngine.Animation)(animation))[(string)("UI_PVPCharacterItem_New_Loop")];
							goto IL_02ad;
						case 13:
							animationState = (UnityEngine.AnimationState)obj;
							if ((TrackedReference)(animationState) != (TrackedReference)(null))
							{
								num2 = 2;
								continue;
							}
							goto IL_024f;
						case 9:
							if (version != pVPCharacterItem._selectAnimVersion)
							{
								break;
							}
							num2 = 11;
							continue;
						case 8:
							eTTask = ((ETTask)(((UIBase)(pVPCharacterItem4)).PlayByCustomAnimEvent((string)(obj3)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01ea;
						case 2:
							((UnityEngine.AnimationState)(animationState)).wrapMode = (WrapMode)(2);
							goto IL_024f;
						default:
							if (!select)
							{
								pVPCharacterItem3 = pVPCharacterItem;
								num2 = 4;
							}
							else
							{
								pVPCharacterItem3 = pVPCharacterItem;
								num2 = 6;
							}
							continue;
						case 4:
							pVPCharacterItem2 = pVPCharacterItem3;
							text = "UI_PVPCharacterItem_New_Selected";
							goto IL_029d;
						case 11:
							if ((UnityEngine.Object)(pVPCharacterItem.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 10;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ea;
						case 14:
							{
								((ETTask)(((UIBase)(pVPCharacterItem)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(2), (0)))).Coroutine();
								break;
							}
							IL_02ad:
							obj = obj2;
							num2 = 13;
							continue;
							IL_01ea:
							num2 = 12;
							continue;
							IL_029d:
							obj3 = text;
							pVPCharacterItem4 = pVPCharacterItem2;
							num2 = 8;
							continue;
							IL_024f:
							num2 = 14;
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
		private struct <RefreshAttributesAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPCharacterItem <>4__this;

			public bool holdShow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPCharacterItem pVPCharacterItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					int num3 = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					Item_PvpAttribute item_PvpAttribute2 = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0244;
						case 9:
							((PVPCharacterItem)(pVPCharacterItem)).RefreshAttributes((PVPIPCharacterData)(pVPCharacterItem._ipCharacterData));
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<int>)(pVPCharacterItem._attrValues), (PooledUIElementCollection<Item_PvpAttribute>)(pVPCharacterItem._attrItems), (Action<int, Item_PvpAttribute, int>)(new Action<int, Item_PvpAttribute, int>(pVPCharacterItem.SetAttrData)), (RectTransform)(((PVPCharacterItemBase)(pVPCharacterItem)).u_ComPanel_AttributesYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01d2;
						case 8:
						{
							Item_PvpAttribute item_PvpAttribute = ((PooledUIElementCollection<Item_PvpAttribute>)(pVPCharacterItem._attrItems))[(num3)];
							if (item_PvpAttribute == null)
							{
								item_PvpAttribute2 = item_PvpAttribute;
								num2 = 0;
							}
							else
							{
								item_PvpAttribute2 = item_PvpAttribute;
								num2 = 4;
							}
							continue;
						}
						default:
							if (pVPCharacterItem._ipCharacterData == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 3:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d2;
						case 2:
						{
							YIUIAsyncMatchResult yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (!holdShow || yIUIAsyncMatchResult != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 7;
							continue;
						}
						case 4:
							((Item_PvpAttribute)(item_PvpAttribute2)).HoldShowStart();
							goto case 0;
						case 7:
							num3 = 0;
							goto IL_0244;
						case 6:
							if (pVPCharacterItem._attrItems == null)
							{
								break;
							}
							num2 = 9;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							num2 = 10;
							continue;
						case 11:
							{
								if (num3 < ((PooledUIElementCollection<Item_PvpAttribute>)(pVPCharacterItem._attrItems)).Count)
								{
									num2 = 8;
									continue;
								}
								break;
							}
							IL_01d2:
							num2 = 2;
							continue;
							IL_0244:
							num2 = 11;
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

		private static readonly cfg.Cultivation.EAttributeType[] AttrTypes;

		private PooledUIElementCollection<Item_PvpAttribute> _attrItems;

		private readonly List<int> _attrValues = new List<int>(3);

		private const string AnimPressed = "UI_PVPCharacterItem_New_Pressed";

		private const string AnimSelected = "UI_PVPCharacterItem_New_Selected";

		private const string AnimLoop = "UI_PVPCharacterItem_New_Loop";

		private PVPIPCharacterData _ipCharacterData;

		private bool _selected;

		private int _selectAnimVersion;

		public PVPIPCharacterData IPCharacterData => _ipCharacterData;

		protected override void Initialize()
		{
			_attrItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_PvpAttribute>((UIBase)(this));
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
			int num = 0;
			PooledUIElementCollection<Item_PvpAttribute> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 2;
					continue;
				case 1:
					((PooledUIElementCollection<Item_PvpAttribute>)(pooledUIElementCollection)).Dispose();
					goto case 3;
				case 2:
					_attrItems = null;
					return;
				}
				PooledUIElementCollection<Item_PvpAttribute> attrItems = _attrItems;
				if (attrItems == null)
				{
					pooledUIElementCollection = attrItems;
					num = 3;
				}
				else
				{
					pooledUIElementCollection = attrItems;
					num = 1;
				}
			}
		}

		public void UpdateData(PVPIPCharacterData data, int index, bool select)
		{
			int num = ((data != null) ? 4 : 2);
			TextMeshProUGUI textMeshProUGUI3 = default;
			CCharacter cCharacter = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				switch (num)
				{
				case 7:
					((PVPIPCharacterData)(data)).BattleCharacterID = (((PVPBattleCharacterData)(((PVPIPCharacterData)(data)).BattleCharacters[0])).CharacterID);
					goto IL_0095;
				case 4:
					_ipCharacterData = data;
					if (((PVPIPCharacterData)(data)).BattleCharacterID == 0)
					{
						num = 1;
						break;
					}
					goto IL_0095;
				case 1:
					if (((PVPIPCharacterData)(data)).BattleCharacters != null)
					{
						num = 5;
						break;
					}
					goto IL_0095;
				case 6:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = ZString.Format((string)("[{0}]"), (string)(((CUnit)(cCharacter)).Name));
					goto IL_029f;
				case 10:
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)((PVPIPCharacterData)(data)).IP));
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((PVPIPCharacterData)(data)).BattleCharacterID));
					((TMP_Text)(((PVPCharacterItemBase)(this)).u_ComTxt_IndexTextMeshProUGUI)).SetText((string)((index + (1)).ToString("00")), (((byte)(1))) != 0);
					if (cIPCharacter != null)
					{
						num = 3;
						break;
					}
					goto IL_0187;
				case 5:
					if (((PVPIPCharacterData)(data)).BattleCharacters.Count > 0)
					{
						num = 7;
						break;
					}
					goto IL_0095;
				case 3:
					((TMP_Text)(((PVPCharacterItemBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name), (((byte)(1))) != 0);
					((ETTask)(((Image)(((PVPCharacterItemBase)(this)).u_ComImg_RoleIconImage)).SetCharacterIconByID((((PVPIPCharacterData)(data)).BattleCharacterID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (ECharacterIconSize)(1)))).Coroutine();
					goto IL_0187;
				default:
					Log.Info((string)("角色为Null"));
					return;
				case 9:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_029f;
				case 8:
				{
					TextMeshProUGUI textMeshProUGUI2 = ((PVPCharacterItemBase)(this)).u_ComTxt_Name1TextMeshProUGUI;
					if (cCharacter == null)
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 9;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 6;
					}
					break;
				}
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).SetText((string)(obj), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						PVPCharacterItem.EnsureAttributes((PVPIPCharacterData)(data));
						((PVPCharacterItem)(this)).RefreshAttributes((PVPIPCharacterData)(data));
						((PVPCharacterItem)(this)).SetSelect(((select ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
						return;
					}
					IL_0095:
					num = 10;
					break;
					IL_0187:
					num = 8;
					break;
					IL_029f:
					obj = text;
					textMeshProUGUI = textMeshProUGUI4;
					num = 0;
					break;
				}
			}
		}

		public void HoldShowStart()
		{
			int num = 2;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleInitHide();
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = base.uIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 1;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshAttributesAsync>d__18))]
		public unsafe ETTask RefreshAttributesAsync(bool holdShow = false)
		{
			<RefreshAttributesAsync>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.holdShow = holdShow;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetSelect(bool select, bool playAnim = false)
		{
			int num = 3;
			bool flag = default;
			int num4 = default;
			int num5 = default;
			PVPCharacterItem pVPCharacterItem3 = default;
			bool selected = default;
			PVPCharacterItem pVPCharacterItem = default;
			int num2 = default;
			while (true)
			{
				PVPCharacterItem pVPCharacterItem2;
				int num3;
				int num6;
				switch (num)
				{
				case 7:
					flag = (byte)num4 != 0;
					num5 = 0;
					goto IL_0153;
				case 1:
					pVPCharacterItem2 = pVPCharacterItem3;
					num3 = 0;
					goto IL_017b;
				case 4:
					if (num5 >= ((PooledUIElementCollection<Item_PvpAttribute>)(_attrItems)).Count)
					{
						if (!flag)
						{
							return;
						}
						num = 2;
					}
					else
					{
						num = 5;
					}
					continue;
				case 8:
					pVPCharacterItem2 = pVPCharacterItem3;
					num3 = 1;
					goto IL_017b;
				case 6:
					num6 = 0;
					goto IL_018b;
				case 5:
					((Item_PvpAttribute)(((PooledUIElementCollection<Item_PvpAttribute>)(_attrItems))[(num5)])).SetSelected(((select ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0153;
				case 0:
					num6 = ((((selected == select) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_018b;
				case 9:
					((PVPCharacterItemBase)(pVPCharacterItem)).ApplyStateSelect((PVPCharacterItemBase.ESelect)(num2));
					num = ((!playAnim) ? 6 : 0);
					continue;
				case 2:
					{
						((ETTask)(((PVPCharacterItem)(this)).PlaySelectAnim(((select ? ((byte)1) : ((byte)0))) != 0, (_selectAnimVersion = ExprUtility.Add((_selectAnimVersion), (ExprUtility.Xor((-2097817526), (-2097817525)))))))).Coroutine();
						return;
					}
					IL_017b:
					num2 = num3;
					pVPCharacterItem = pVPCharacterItem2;
					num = 9;
					continue;
					IL_0153:
					num = 4;
					continue;
					IL_018b:
					num4 = num6;
					num = 7;
					continue;
				}
				selected = _selected;
				_selected = select;
				if (!select)
				{
					pVPCharacterItem3 = this;
					num = 8;
				}
				else
				{
					pVPCharacterItem3 = this;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlaySelectAnim>d__20))]
		private unsafe ETTask PlaySelectAnim(bool select, int version)
		{
			<PlaySelectAnim>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.select = select;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshAttributes(PVPIPCharacterData data)
		{
			int num = 2;
			int key = default;
			int num2 = default;
			int item = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					key = (int)AttrTypes[num2];
					item = ExprUtility.Multiply((-1691519837), (0));
					if (((PVPIPCharacterData)(data)).Attributes != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (num2 < AttrTypes.Length)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
				{
					if (((PVPIPCharacterData)(data)).Attributes.TryGetValue(key, out var value))
					{
						item = value;
					}
					break;
				}
				case 0:
					_attrValues.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b7;
				default:
					{
						_attrValues.Clear();
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00b7;
					}
					IL_00b7:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public ETTask PlayAttributeShow()
		{
			return YIUIMatchUIElementHelper.PlayElementsAnimAsync((IReadOnlyList<Item_PvpAttribute>)(_attrItems), (RectTransform)(((PVPCharacterItemBase)(this)).u_ComPanel_AttributesYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)(0));
		}

		private void SetAttrData(int value, Item_PvpAttribute item, int idx)
		{
			((Item_PvpAttribute)(item)).SetData((cfg.Cultivation.EAttributeType)((int)AttrTypes[idx]), (value), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private static void EnsureAttributes(PVPIPCharacterData data)
		{
			int num2 = default;
			int key = default;
						goto __obf_state_322_default;
			__obf_state_322_2:
				((PVPIPCharacterData)(data)).Attributes = (Dictionary<int, int>)(new Dictionary<int, int>());
				goto IL_0079;
			__obf_state_322_6:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00b7;
			__obf_state_322_0:
				((PVPIPCharacterData)(data)).Attributes.Add(key, 0);
				goto IL_002a;
			__obf_state_322_5:
				num2 += 1;
				goto IL_00b7;
			__obf_state_322_default:
				if (((PVPIPCharacterData)(data)).Attributes == null)
				{
					goto __obf_state_322_2;
				}
				goto IL_0079;
			__obf_state_322_4:
				if (num2 >= AttrTypes.Length)
				{
					return;
				}
				goto __obf_state_322_3;
			__obf_state_322_3:
				{
					key = (int)AttrTypes[num2];
					if (!((PVPIPCharacterData)(data)).Attributes.ContainsKey(key))
					{
						goto __obf_state_322_0;
					}
					goto IL_002a;
				}
			IL_00b7:
				goto __obf_state_322_4;
			IL_0079:
				goto __obf_state_322_6;
			IL_002a:
				goto __obf_state_322_5;


		}

		public void SetToggleInteractable(bool interactable)
		{
			((Selectable)(((PVPCharacterItemBase)(this)).u_ComRootVGameToggle)).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
		}

		static PVPCharacterItem()
		{
			cfg.Cultivation.EAttributeType[] array = new cfg.Cultivation.EAttributeType[3];
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = (cfg.Cultivation.EAttributeType)(1);
			array[2] = (cfg.Cultivation.EAttributeType)2;
			AttrTypes = array;
		}
	}
}
