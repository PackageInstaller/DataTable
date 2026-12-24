namespace VGame.YIUI.PVECoachAssessment
{
	public sealed class Item_Team : Item_TeamBase
	{
		private int teamID;

		private List<Item_Tag> _tagItemList = new List<Item_Tag>();

		private List<Item_Head> _headItemList = new List<Item_Head>();

		private GloryMemorySlotBriefData _teamInfo;

		private int _showTeamId;

		private int _showSlotId;

		private bool _isSelected;

		protected override void Initialize()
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
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CoachChangeTeam>)(new Action<Evt_CoachChangeTeam>(OnTeamChange)), (((byte)(0))) != 0);
					return;
				}
				_tagItemList.Add(((Item_TeamBase)(this)).u_UIItem_Tag_1);
				_tagItemList.Add(((Item_TeamBase)(this)).u_UIItem_Tag_2);
				_tagItemList.Add(((Item_TeamBase)(this)).u_UIItem_Tag_3);
				_tagItemList.Add(((Item_TeamBase)(this)).u_UIItem_Tag_4);
				_headItemList.Add(((Item_TeamBase)(this)).u_UIItem_Head_1);
				_headItemList.Add(((Item_TeamBase)(this)).u_UIItem_Head_2);
				_headItemList.Add(((Item_TeamBase)(this)).u_UIItem_Head_3);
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
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CoachChangeTeam>)(new Action<Evt_CoachChangeTeam>(OnTeamChange)));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
			}
		}

		protected override void OnEventClickSelectTeamAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_isSelected)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_CoachChangeTeam
					{
						TeamId = teamID,
						SlotId = _teamInfo.SlotId
					}));
					return;
				}
				num = 0;
			}
		}

		public void SetTeamInfo(GloryMemorySlotBriefData teamInfo, int teamId, int showTeamId, int showSlotId, string teamName = "")
		{
			int num = 4;
			TextMeshProUGUI textMeshProUGUI = default;
			Item_Team item_Team5 = default;
			object obj = default;
			Item_Team item_Team6 = default;
			int isSelected = default;
			Item_Team item_Team3 = default;
			Item_Team item_Team = default;
			int num2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				Item_Team item_Team4;
				int num4;
				Item_Team item_Team2;
				int num3;
				switch (num)
				{
				case 6:
					textMeshProUGUI2 = textMeshProUGUI;
					text = string.Empty;
					goto IL_00f5;
				case 2:
					item_Team4 = item_Team5;
					num4 = 0;
					goto IL_011a;
				default:
					teamID = teamId;
					_teamInfo = teamInfo;
					_showTeamId = showTeamId;
					_showSlotId = showSlotId;
					textMeshProUGUI2 = ((Item_TeamBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					text = teamName;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI = textMeshProUGUI2;
						num = 6;
						break;
					}
					goto IL_00f5;
				case 5:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					if (teamId == showTeamId)
					{
						item_Team5 = this;
						num = 7;
					}
					else
					{
						item_Team5 = this;
						num = 2;
					}
					break;
				case 0:
					item_Team6._isSelected = (byte)isSelected != 0;
					if (!_isSelected)
					{
						item_Team3 = this;
						num = 1;
					}
					else
					{
						item_Team3 = this;
						num = 3;
					}
					break;
				case 1:
					item_Team2 = item_Team3;
					num3 = 1;
					goto IL_0143;
				case 7:
					item_Team4 = item_Team5;
					num4 = ((showSlotId == teamInfo.SlotId) ? 1 : 0);
					goto IL_011a;
				case 3:
					item_Team2 = item_Team3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0143;
				case 8:
					{
						((Item_TeamBase)(item_Team)).ApplyStateSelectionState((Item_TeamBase.ESelectionState)(num2));
						((Item_Team)(this)).ApplyRankText((GloryMemorySlotBriefData)(teamInfo));
						((Item_Team)(this)).SetTags((List<string>)(teamInfo.TagList));
						((Item_Team)(this)).SetHeads((List<GloryMemorySlotMemberBriefData>)(teamInfo.MemberBriefList));
						return;
					}
					IL_0143:
					num2 = num3;
					item_Team = item_Team2;
					num = 8;
					break;
					IL_00f5:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 5;
					break;
					IL_011a:
					isSelected = num4;
					item_Team6 = item_Team4;
					num = 0;
					break;
				}
			}
		}

		public void SetHeadIpIds(List<int> ipIds)
		{
			int num = 4;
			int num4 = default;
			Item_Head item_Head = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
				{
					bool flag = (byte)num4 != 0;
					((Item_Head)(item_Head)).SetState(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 8;
						continue;
					}
					goto IL_006c;
				}
				default:
					num2 = 0;
					goto IL_003a;
				case 3:
					num2 += 1;
					goto IL_003a;
				case 5:
					item_Head = _headItemList[num2];
					if (ipIds != null)
					{
						num = 0;
						continue;
					}
					goto IL_00ca;
				case 8:
					((Item_Head)(item_Head)).SetData((num2), (ipIds[num2]));
					goto IL_006c;
				case 2:
					num3 = ((ipIds[num2] > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				case 0:
					if (num2 < ipIds.Count)
					{
						num = 2;
						continue;
					}
					goto IL_00ca;
				case 1:
					num3 = 0;
					break;
				case 7:
					{
						if (num2 < 3)
						{
							num = 5;
							continue;
						}
						return;
					}
					IL_003a:
					num = 7;
					continue;
					IL_006c:
					num = 3;
					continue;
					IL_00ca:
					num = 1;
					continue;
				}
				num4 = num3;
				num = 6;
			}
		}

		private void ApplyRankText(GloryMemorySlotBriefData teamInfo)
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI3 = default;
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_00a7;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = Lang.GetText((((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).GradeName), (((byte)(0))) != 0);
					goto IL_00a7;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).SetText((string)(obj), (((byte)(1))) != 0);
						return;
					}
					IL_00a7:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					continue;
				}
				cCultivationRatingStyle = ((cfg.Cultivation.TbCultivationRating)(((Tables)(CfgManager.tables)).TbCultivationRating)).GetStyle((teamInfo.ScriptID), (teamInfo.Grade));
				TextMeshProUGUI textMeshProUGUI4 = ((Item_TeamBase)(this)).u_ComTxt_RankLevelTextMeshProUGUI;
				if (cCultivationRatingStyle != null)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 3;
				}
			}
		}

		private void SetHeads(List<GloryMemorySlotMemberBriefData> headList)
		{
			int num = 0;
			Item_Head item_Head = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					item_Head = _headItemList[num2];
					bool flag = num2 < headList.Count;
					((Item_Head)(item_Head)).SetState(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 1;
						continue;
					}
					goto IL_0081;
				}
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
					num2 += 1;
					break;
				case 1:
					((Item_Head)(item_Head)).SetData((num2), (headList[num2].IpId));
					goto IL_0081;
				case 3:
					{
						if (num2 < 3)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0081:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		private void SetTags(List<string> tagList)
		{
			int num;
			if (tagList != null)
			{
				num = tagList.Count;
				goto IL_0195;
			}
			int num2 = 7;
			goto IL_0008;
			IL_0195:
			int num3 = num;
			num2 = 6;
			goto IL_0008;
			IL_0008:
			int num5 = default;
			int num4 = default;
			Item_Tag item_Tag = default;
			while (true)
			{
				switch (num2)
				{
				case 6:
					num5 = num3;
					num4 = 0;
					goto IL_018a;
				case 0:
					if (num4 >= 4)
					{
						return;
					}
					num2 = 4;
					continue;
				case 3:
					((UIStateBinder)(((Item_TagBase)(item_Tag)).u_ComItem_TagUIStateBinder)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
					((TMP_Text)(((Item_TagBase)(item_Tag)).u_ComTxtTextMeshProUGUI)).text = (string)(tagList[num4]);
					goto IL_017f;
				case 5:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_018a;
				case 4:
					item_Tag = _tagItemList[num4];
					if (num4 < num5)
					{
						num2 = 1;
						continue;
					}
					goto IL_0033;
				case 1:
					if (!string.IsNullOrEmpty(tagList[num4]))
					{
						num2 = 3;
						continue;
					}
					goto IL_0033;
				case 2:
					{
						((UIStateBinder)(((Item_TagBase)(item_Tag)).u_ComItem_TagUIStateBinder)).ApplyState((0));
						((TMP_Text)(((Item_TagBase)(item_Tag)).u_ComTxtTextMeshProUGUI)).text = (string)("");
						goto IL_017f;
					}
					IL_018a:
					num2 = 0;
					continue;
					IL_0033:
					num2 = 2;
					continue;
					IL_017f:
					num2 = 5;
					continue;
				}
				break;
			}
			num = 0;
			goto IL_0195;
		}

		private void OnTeamChange(Evt_CoachChangeTeam evt)
		{
			int num = 6;
			Item_Team item_Team2 = default;
			int num4 = default;
			Item_Team item_Team = default;
			int num2 = default;
			while (true)
			{
				Item_Team item_Team3;
				int num5;
				int num3;
				switch (num)
				{
				case 3:
					item_Team3 = item_Team2;
					num5 = 1;
					goto IL_00f2;
				case 2:
				{
					bool flag = (byte)num4 != 0;
					_isSelected = flag;
					if (!flag)
					{
						item_Team2 = this;
						num = 3;
					}
					else
					{
						item_Team2 = this;
						num = 1;
					}
					break;
				}
				default:
					if (_teamInfo == null)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					item_Team3 = item_Team2;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f2;
				case 5:
					num = ((teamID != evt.TeamId) ? 0 : 7);
					break;
				case 0:
					num3 = 0;
					goto IL_00ce;
				case 7:
					num3 = ((evt.SlotId == _teamInfo.SlotId) ? 1 : 0);
					goto IL_00ce;
				case 4:
					{
						((Item_TeamBase)(item_Team)).ApplyStateSelectionState((Item_TeamBase.ESelectionState)(num2));
						return;
					}
					IL_00ce:
					num4 = num3;
					num = 2;
					break;
					IL_00f2:
					num2 = num5;
					item_Team = item_Team3;
					num = 4;
					break;
				}
			}
		}
	}
}
