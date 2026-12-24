namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_SwitchListCell : Item_SwitchListCellBase, IUIBasePoolable
	{
		private int _teamId;

		private Action<int> _onTeamClicked;

		private YIUI_GloryMemoryComponent _uiComp => ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_GloryMemoryComponent>();

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			RedPointComponent redPointComponent = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
			System.Action action = OnBadgeOrChapterRedPointChanged;
			int[] array = new int[2];
			array[0] = 25;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = 26;
			((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
			((Item_SwitchListCell)(this)).OnBadgeOrChapterRedPointChanged();
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).UnSubscribeRedPointChange((System.Action)(new System.Action(OnBadgeOrChapterRedPointChanged)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEventClickAction()
		{
			int num = 1;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "GloryMemoryTeamSwitchListCellWithSlot"
					}));
					return;
				case 3:
					action(_teamId);
					goto case 0;
				case 2:
				{
					Action<int> onTeamClicked = _onTeamClicked;
					if (onTeamClicked == null)
					{
						action = onTeamClicked;
						num = 0;
					}
					else
					{
						action = onTeamClicked;
						num = 3;
					}
					break;
				}
				case 0:
					num = 4;
					break;
				default:
					if (_teamId >= 0)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int num = 3;
			int result = default;
			object obj2 = default;
			int num3 = default;
			object obj4 = default;
			int num5 = default;
			object obj5 = default;
			int num6 = default;
			object obj6 = default;
			int num7 = default;
			object obj7 = default;
			while (true)
			{
				object obj;
				int num2;
				object obj3;
				int num4;
				string text;
				switch (num)
				{
				case 9:
					Log.LogInfo((string)("[GloryMemory][Guide] OnFindGuideTarget match success: teamId={0}, answer rect"), (_teamId));
					evt.Result = OwnerRectTransform;
					return;
				case 0:
					if (_teamId == result)
					{
						num = 9;
						continue;
					}
					goto IL_00e8;
				case 1:
					num = (string.IsNullOrEmpty(evt.Param) ? 6 : 10);
					continue;
				case 6:
					result = ((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).GetFirstTeamIdWithSlot();
					Log.LogInfo((string)("[GloryMemory][Guide] OnFindGuideTarget auto find first team with slot: targetTeamId={0}"), (result));
					goto IL_006b;
				case 11:
					obj = obj2;
					num2 = num3;
					obj3 = obj4;
					num4 = num5;
					text = "null";
					goto IL_01e8;
				case 5:
					if (evt.Type != (EGuideSpecialTargetType)5801)
					{
						return;
					}
					num = 1;
					continue;
				case 10:
					if (!int.TryParse(evt.Param.Trim(), out result))
					{
						num = 2;
						continue;
					}
					goto IL_006b;
				case 7:
					Log.LogInfo((string)(obj5), (EGuideSpecialTargetType)(num6), (string)(obj6), (num7), (string)(obj7));
					if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					continue;
				case 2:
					Log.LogWarning((string)("[GloryMemory][Guide] OnFindGuideTarget invalid param (not empty/not number): param={0}"), (string)(evt.Param));
					return;
				case 4:
					obj = obj2;
					num2 = num3;
					obj3 = obj4;
					num4 = num5;
					text = "set";
					goto IL_01e8;
				case 8:
					{
						Log.LogInfo((string)("[GloryMemory][Guide] OnFindGuideTarget not match: targetTeamId={0} selfTeamId={1}"), (result), (_teamId));
						return;
					}
					IL_006b:
					if (result != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e8;
					IL_00e8:
					num = 8;
					continue;
					IL_01e8:
					obj7 = text;
					num7 = num4;
					obj6 = obj3;
					num6 = num2;
					obj5 = obj;
					num = 7;
					continue;
				}
				EGuideSpecialTargetType eGuideSpecialTargetType = evt.Type;
				string param = evt.Param;
				int teamId = _teamId;
				if (!(UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					num5 = teamId;
					obj4 = param;
					num3 = (int)eGuideSpecialTargetType;
					obj2 = "[GloryMemory][Guide] OnFindGuideTarget enter: type={0} param={1} teamId={2} result={3}";
					num = 11;
				}
				else
				{
					num5 = teamId;
					obj4 = param;
					num3 = (int)eGuideSpecialTargetType;
					obj2 = "[GloryMemory][Guide] OnFindGuideTarget enter: type={0} param={1} teamId={2} result={3}";
					num = 4;
				}
			}
		}

		public void SetData(int teamId, string teamName, bool isSelected)
		{
			int num = 1;
			Item_SwitchListCell item_SwitchListCell4 = default;
			Item_SwitchListCell item_SwitchListCell3 = default;
			int num3 = default;
			Image image3 = default;
			CTeamsNameConf cTeamsNameConf = default;
			Item_SwitchListCell item_SwitchListCell2 = default;
			Image image = default;
			object obj = default;
			Item_SwitchListCell item_SwitchListCell = default;
			int num2 = default;
			while (true)
			{
				Item_SwitchListCell item_SwitchListCell5;
				int num4;
				Image image2;
				object obj2;
				Item_SwitchListCell item_SwitchListCell6;
				int num5;
				switch (num)
				{
				case 9:
					item_SwitchListCell5 = item_SwitchListCell4;
					num4 = (((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).HasNewBadge((teamId)) ? 1 : 0);
					goto IL_01d1;
				case 2:
					((Item_SwitchListCellBase)(item_SwitchListCell3)).ApplyStateIsSelect((Item_SwitchListCellBase.EIsSelect)(num3));
					if (!isSelected)
					{
						item_SwitchListCell4 = this;
						num = 9;
					}
					else
					{
						item_SwitchListCell4 = this;
						num = 4;
					}
					continue;
				case 0:
					image2 = image3;
					obj2 = ((CTeamsNameConf)(cTeamsNameConf)).IconSmall;
					goto IL_0180;
				case 8:
					item_SwitchListCell6 = item_SwitchListCell2;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a8;
				case 6:
					image2 = image3;
					obj2 = null;
					goto IL_0180;
				case 7:
					item_SwitchListCell6 = item_SwitchListCell2;
					num5 = 1;
					goto IL_01a8;
				case 4:
					item_SwitchListCell5 = item_SwitchListCell4;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d1;
				case 5:
					((ETTask)(((Image)(image)).SetImageSpriteByIconStr((string)(obj), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0))).Coroutine();
					if (!isSelected)
					{
						item_SwitchListCell2 = this;
						num = 7;
					}
					else
					{
						item_SwitchListCell2 = this;
						num = 8;
					}
					continue;
				case 3:
					{
						((Item_SwitchListCell)(item_SwitchListCell)).SetRedPointActive((((byte)num2)) != 0);
						return;
					}
					IL_0180:
					obj = obj2;
					image = image2;
					num = 5;
					continue;
					IL_01d1:
					num2 = num4;
					item_SwitchListCell = item_SwitchListCell5;
					num = 3;
					continue;
					IL_01a8:
					num3 = num5;
					item_SwitchListCell3 = item_SwitchListCell6;
					num = 2;
					continue;
				}
				_teamId = teamId;
				((TMP_Text)(((Item_SwitchListCellBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(teamName);
				cTeamsNameConf = ((TBTeamsNameConf)(((Tables)(CfgManager.tables)).TBTeamsNameConf)).GetOrDefault((cfg.TeamName.TeamID)(teamId));
				Image image4 = ((Item_SwitchListCellBase)(this)).u_ComImg_IconImage;
				if (cTeamsNameConf == null)
				{
					image3 = image4;
					num = 6;
				}
				else
				{
					image3 = image4;
					num = 0;
				}
			}
		}

		public void SetTeamClickAction(Action<int> callback)
		{
			_onTeamClicked = callback;
		}

		public void SetRedPointActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((Item_SwitchListCellBase)(this)).u_ComItem_RedPointRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnBadgeOrChapterRedPointChanged()
		{
			int num = 1;
			Item_SwitchListCell item_SwitchListCell3 = default;
			Item_SwitchListCell item_SwitchListCell = default;
			int num2 = default;
			while (true)
			{
				Item_SwitchListCell item_SwitchListCell2;
				int num3;
				switch (num)
				{
				case 3:
					item_SwitchListCell2 = item_SwitchListCell3;
					num3 = (((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).HasNewBadge((_teamId)) ? 1 : 0);
					goto IL_0083;
				case 0:
					item_SwitchListCell2 = item_SwitchListCell3;
					num3 = 0;
					goto IL_0083;
				case 2:
					{
						((Item_SwitchListCell)(item_SwitchListCell)).SetRedPointActive((((byte)num2)) != 0);
						return;
					}
					IL_0083:
					num2 = num3;
					item_SwitchListCell = item_SwitchListCell2;
					num = 2;
					continue;
				}
				if (((Item_SwitchListCell)(this))._uiComp.CurrentTeamId != _teamId)
				{
					item_SwitchListCell3 = this;
					num = 3;
				}
				else
				{
					item_SwitchListCell3 = this;
					num = 0;
				}
			}
		}

		public void OnRelease()
		{
			_onTeamClicked = null;
		}
	}
}
