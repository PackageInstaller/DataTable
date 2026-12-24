namespace VGame.YIUI.DungeonPrep
{
	public sealed class Item_Dungeon_MatchRecord : Item_Dungeon_MatchRecordBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass16_0
		{
			public System.Action action;

			internal void <SetAddAction>b__0(MemoryCardBriefData _)
			{
				action();
			}
		}

		private System.Action _openSelectAction;

		private System.Action _lockedClickAction;

		private bool _lockedEmpty;

		private bool _editable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		protected override void Initialize()
		{
			((Item_Dungeon_MatchRecordBase)(this)).u_ComBtnUIButton.btnAudioId = 9999;
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_MatchRecordBase)(this)).u_ComBtnUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickBtn)));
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
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_MatchRecordBase)(this)).u_ComBtnUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickBtn)));
			_openSelectAction = null;
			_lockedClickAction = null;
		}

		protected override void OnEventBtnAddAction()
		{
			int num = 3;
			System.Action action = default;
			System.Action action2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					System.Action openSelectAction = _openSelectAction;
					if (openSelectAction == null)
					{
						action = openSelectAction;
						num = 5;
					}
					else
					{
						action = openSelectAction;
						num = 4;
					}
					break;
				}
				case 5:
					return;
				case 0:
					action2();
					return;
				default:
					num = ((!_lockedEmpty) ? 1 : 6);
					break;
				case 2:
					return;
				case 6:
				{
					System.Action lockedClickAction = _lockedClickAction;
					if (lockedClickAction == null)
					{
						action2 = lockedClickAction;
						num = 2;
					}
					else
					{
						action2 = lockedClickAction;
						num = 0;
					}
					break;
				}
				case 4:
					action();
					return;
				}
			}
		}

		private void OnClickBtn()
		{
			((Item_Dungeon_MatchRecordBase)(this)).OnEventBtnAddAction();
		}

		public void SetEditable(bool editable)
		{
			_editable = editable;
		}

		public void SetUpperRow(bool upper)
		{
			((GameObject)(((UnityEngine.Component)(((Item_Dungeon_MatchRecordBase)(this)).u_ComBg_Item_UpRectTransform)).gameObject)).SetActive(((upper ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_Dungeon_MatchRecordBase)(this)).u_ComBg_Item_DownRectTransform)).gameObject)).SetActive(((((upper ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetData(MemoryCardBriefData data, bool locked)
		{
			int num = 3;
			GameObject gameObject = default;
			int num7 = default;
			GameObject gameObject3 = default;
			bool flag = default;
			int num9 = default;
			UIButton uIButton2 = default;
			UIButton uIButton3 = default;
			int num4 = default;
			Item_Dungeon_MatchRecord item_Dungeon_MatchRecord3 = default;
			Item_Dungeon_MatchRecord item_Dungeon_MatchRecord = default;
			int num2 = default;
			while (true)
			{
				int num6;
				GameObject gameObject4;
				int num8;
				Item_Dungeon_MatchRecord item_Dungeon_MatchRecord2;
				int num5;
				UIButton uIButton;
				int num3;
				switch (num)
				{
				case 14:
					((GameObject)(gameObject)).SetActive((((byte)num7)) != 0);
					num = ((data == null) ? 0 : 12);
					break;
				case 5:
					num6 = 1;
					goto IL_0298;
				case 0:
					((Item_Dungeon_MatchRecordBase)(this)).ApplyStateRecordStates((Item_Dungeon_MatchRecordBase.ERecordStates)(1));
					num = (locked ? 6 : 2);
					break;
				case 9:
					gameObject4 = gameObject3;
					num8 = 0;
					goto IL_02e5;
				case 8:
				{
					flag = (byte)num9 != 0;
					UIButton uIButton4 = ((Item_Dungeon_MatchRecordBase)(this)).u_ComBtnUIButton;
					if (!flag)
					{
						uIButton2 = uIButton4;
						num = 1;
					}
					else
					{
						uIButton2 = uIButton4;
						num = 13;
					}
					break;
				}
				case 15:
					gameObject4 = gameObject3;
					num8 = (CommissionPrepUtil.IsRunning() ? 1 : 0);
					goto IL_02e5;
				case 6:
					((Item_Dungeon_MatchRecordBase)(this)).ApplyStateEmptyStates((Item_Dungeon_MatchRecordBase.EEmptyStates)(2));
					return;
				default:
					_lockedEmpty = (data == null) & locked;
					num = (_editable ? 5 : 7);
					break;
				case 11:
				{
					((Selectable)(uIButton3)).transition = (Selectable.Transition)(num4);
					((Selectable)(((Item_Dungeon_MatchRecordBase)(this)).u_ComBtnUIButton)).interactable = ((flag ? ((byte)1) : ((byte)0))) != 0;
					GameObject gameObject2 = ((UnityEngine.Component)(((Item_Dungeon_MatchRecordBase)(this)).u_ComImg_MaskProceduralImage)).gameObject;
					if (_editable)
					{
						gameObject3 = gameObject2;
						num = 15;
					}
					else
					{
						gameObject3 = gameObject2;
						num = 9;
					}
					break;
				}
				case 2:
					if (!_editable)
					{
						item_Dungeon_MatchRecord3 = this;
						num = 10;
					}
					else
					{
						item_Dungeon_MatchRecord3 = this;
						num = 4;
					}
					break;
				case 7:
					num6 = ((data != null) ? 1 : 0);
					goto IL_0298;
				case 4:
					item_Dungeon_MatchRecord2 = item_Dungeon_MatchRecord3;
					num5 = 0;
					goto IL_030e;
				case 10:
					item_Dungeon_MatchRecord2 = item_Dungeon_MatchRecord3;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_030e;
				case 13:
					uIButton = uIButton2;
					num3 = 3;
					goto IL_02bc;
				case 1:
					uIButton = uIButton2;
					num3 = 0;
					goto IL_02bc;
				case 12:
					((Item_Dungeon_MatchRecordBase)(this)).ApplyStateRecordStates((Item_Dungeon_MatchRecordBase.ERecordStates)(0));
					((MatchRecordInfoItem)(((Item_Dungeon_MatchRecordBase)(this)).u_UIMatchRecordInfoItem)).SetShowCommissionOccupy((((byte)(0))) != 0);
					((MatchRecordInfoItem)(((Item_Dungeon_MatchRecordBase)(this)).u_UIMatchRecordInfoItem)).SetOpenDetailAction((Action<MemoryCardBriefData>)(new Action<MemoryCardBriefData>(OpenRecordDetails)));
					((MatchRecordInfoItem)(((Item_Dungeon_MatchRecordBase)(this)).u_UIMatchRecordInfoItem)).SetLoading((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((MatchRecordInfoItem)(((Item_Dungeon_MatchRecordBase)(this)).u_UIMatchRecordInfoItem)).UpdateData((MemoryCardBriefData)(data), (((byte)(0))) != 0, (((byte)(1))) != 0);
					return;
				case 16:
					{
						((Item_Dungeon_MatchRecordBase)(item_Dungeon_MatchRecord)).ApplyStateEmptyStates((Item_Dungeon_MatchRecordBase.EEmptyStates)(num2));
						return;
					}
					IL_02bc:
					num4 = num3;
					uIButton3 = uIButton;
					num = 11;
					break;
					IL_030e:
					num2 = num5;
					item_Dungeon_MatchRecord = item_Dungeon_MatchRecord2;
					num = 16;
					break;
					IL_02e5:
					num7 = num8;
					gameObject = gameObject4;
					num = 14;
					break;
					IL_0298:
					num9 = num6;
					num = 8;
					break;
				}
			}
		}

		public void SetEmptyText(string condition)
		{
			((TMP_Text)(((Item_Dungeon_MatchRecordBase)(this)).u_ComTxt_ConditionTextMeshProUGUI)).text = (string)(condition);
		}

		public void SetLockedClickAction(System.Action action)
		{
			_lockedClickAction = action;
		}

		public void SetAddAction(System.Action action)
		{
			int num = 3;
			MatchRecordInfoItem matchRecordInfoItem3 = default;
			MatchRecordInfoItem matchRecordInfoItem5 = default;
			<>c__DisplayClass16_0 obj3 = default;
			MatchRecordInfoItem matchRecordInfoItem = default;
			object obj = default;
			while (true)
			{
				MatchRecordInfoItem matchRecordInfoItem2;
				object obj2;
				switch (num)
				{
				case 4:
					matchRecordInfoItem2 = matchRecordInfoItem3;
					obj2 = null;
					goto IL_00a5;
				case 5:
				{
					MatchRecordInfoItem matchRecordInfoItem4 = matchRecordInfoItem5;
					if (obj3.action == null)
					{
						matchRecordInfoItem3 = matchRecordInfoItem4;
						num = 4;
					}
					else
					{
						matchRecordInfoItem3 = matchRecordInfoItem4;
						num = 1;
					}
					continue;
				}
				case 2:
					return;
				case 1:
					matchRecordInfoItem2 = matchRecordInfoItem3;
					obj2 = new Action<MemoryCardBriefData>(obj3.<SetAddAction>b__0);
					goto IL_00a5;
				case 0:
					{
						((MatchRecordInfoItem)(matchRecordInfoItem)).SetClickAction((Action<MemoryCardBriefData>)(obj));
						return;
					}
					IL_00a5:
					obj = obj2;
					matchRecordInfoItem = matchRecordInfoItem2;
					num = 0;
					continue;
				}
				obj3 = new <>c__DisplayClass16_0();
				obj3.action = action;
				_openSelectAction = obj3.action;
				MatchRecordInfoItem matchRecordInfoItem6 = ((Item_Dungeon_MatchRecordBase)(this)).u_UIMatchRecordInfoItem;
				if (matchRecordInfoItem6 == null)
				{
					matchRecordInfoItem5 = matchRecordInfoItem6;
					num = 2;
				}
				else
				{
					matchRecordInfoItem5 = matchRecordInfoItem6;
					num = 5;
				}
			}
		}

		private void OpenRecordDetails(MemoryCardBriefData data)
		{
			int num = 1;
			DungeonPrepPanel dungeonPrepPanel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((DungeonPrepPanel)(dungeonPrepPanel)).OpenRecordDetailsView((MemoryCardBriefData)(data)))).Coroutine();
					return;
				}
				dungeonPrepPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<DungeonPrepPanel>();
				if (dungeonPrepPanel != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void SetDetailEnabled(bool enabled)
		{
			int num = 0;
			MatchRecordInfoItem matchRecordInfoItem3 = default;
			MatchRecordInfoItem matchRecordInfoItem = default;
			object obj = default;
			while (true)
			{
				MatchRecordInfoItem matchRecordInfoItem2;
				object obj2;
				switch (num)
				{
				case 1:
					matchRecordInfoItem2 = matchRecordInfoItem3;
					obj2 = null;
					goto IL_005b;
				case 3:
					matchRecordInfoItem2 = matchRecordInfoItem3;
					obj2 = new Action<MemoryCardBriefData>(OpenRecordDetails);
					goto IL_005b;
				case 2:
					{
						((MatchRecordInfoItem)(matchRecordInfoItem)).SetOpenDetailAction((Action<MemoryCardBriefData>)(obj));
						return;
					}
					IL_005b:
					obj = obj2;
					matchRecordInfoItem = matchRecordInfoItem2;
					num = 2;
					continue;
				}
				MatchRecordInfoItem matchRecordInfoItem4 = ((Item_Dungeon_MatchRecordBase)(this)).u_UIMatchRecordInfoItem;
				if (!enabled)
				{
					matchRecordInfoItem3 = matchRecordInfoItem4;
					num = 1;
				}
				else
				{
					matchRecordInfoItem3 = matchRecordInfoItem4;
					num = 3;
				}
			}
		}
	}
}
