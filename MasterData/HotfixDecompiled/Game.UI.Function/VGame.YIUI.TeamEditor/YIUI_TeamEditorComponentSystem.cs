namespace VGame.YIUI.TeamEditor
{
	[FriendOf(typeof(YIUI_TeamEditorComponent))]
	public static class YIUI_TeamEditorComponentSystem
	{
		public static void SwitchRecycleSlot(this YIUI_TeamEditorComponent self, bool bOn)
		{
			self.recycleSlot.bCanReleaseItem = bOn;
		}

		public static void OnPSkillPointUpAtRoundPause(this YIUI_TeamEditorComponent self)
		{
			int num = 3;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).RoundTotal;
					num2 = 0;
					goto IL_010f;
				case 1:
					((Item_TacticOnStageSlot)(self.TacticOnStageSlot[num2])).ResetCanRelease();
					num2 = ExprUtility.Add((num2), (1));
					goto IL_010f;
				case 5:
					if (num2 < num3)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (num2 >= self.TacticOnStageSlot.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					{
						if (((BattleWorldSnapshot)(battleWorldSnapshot)).WaitPauseTeamId == -1)
						{
							return;
						}
						num = 0;
						continue;
					}
					IL_010f:
					num = 5;
					continue;
				}
				Scene scene = ((Entity)(self)).CurrentScene();
				TraceRt.ViewEnter((ExprUtility.Xor((1035181561), (1070154943))));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot != null)
				{
					num = 4;
					continue;
				}
				return;
			}
		}

		public static void OnTeamMemberPointUp(this YIUI_TeamEditorComponent self, DragItem item)
		{
			int num2 = default;
			int teamCode = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			int num3 = default;
			Item_TeamMember item_TeamMember3 = default;
			int curIdx = default;
			int num4 = default;
			Item_TeamMember item_TeamMember = default;
			int targetIdx = default;
						goto __obf_state_181_default;
			__obf_state_181_7:
				num2 += 1;
				goto IL_00c9;
			__obf_state_181_3:
				teamCode = ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitAt((num3)).TeamCode;
				goto IL_011a;
			__obf_state_181_4:
				{
					Item_TeamMember item_TeamMember2 = self.TeamMemberDic[item_TeamMember3.item];
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitIndexOf((item_TeamMember2.logicId));
					if (num3 >= 0)
					{
						goto __obf_state_181_3;
					}
					goto IL_011a;
				}
			__obf_state_181_6:
				curIdx = ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitAt((num4)).MemberIndex;
				goto IL_010e;
			__obf_state_181_2:
				item_TeamMember3 = self.TeamMember[num2];
				if (((Transform)(((UnityEngine.Component)(item_TeamMember3.item.curSlot)).transform)).GetSiblingIndex() != 0)
				{
					goto __obf_state_181_7;
				}
				if (battleWorldSnapshot2 != null)
				{
					goto __obf_state_181_4;
				}
				goto IL_011a;
			__obf_state_181_1:
				num4 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitIndexOf((item_TeamMember.logicId));
				if (num4 >= 0)
				{
					goto __obf_state_181_6;
				}
				goto IL_010e;
			__obf_state_181_default:
				{
					((UIDOTweenEx)(((UnityEngine.Component)(((UnityEngine.Component)(item)).transform)).GetComponent<UIDOTweenEx>())).PlayAnime((string)("Release"), (943836882), (1913848805));
					targetIdx = ((Transform)(((UnityEngine.Component)(item.curSlot)).transform)).GetSiblingIndex();
					item_TeamMember = self.TeamMemberDic[item];
					((GameObject)(((UnityEngine.Component)(((TeamMemberSlotItemBase)(((Item_TeamMemberSlot)(item_TeamMember.parent)).GetView())).u_ComRT_BackUpRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					Scene scene2 = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((373283134));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					curIdx = -1;
					if (battleWorldSnapshot2 != null)
					{
						goto __obf_state_181_1;
					}
					goto IL_010e;
				}
			__obf_state_181_9:
				teamCode = -1;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00c9;
			__obf_state_181_5:
				if (num2 < self.TeamMember.Count)
				{
					goto __obf_state_181_2;
				}
				goto IL_011a;
			__obf_state_181_0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Entity)(self)).CurrentScene();
					Evt_ChangeTeamUnit evt_ChangeTeamUnit = new Evt_ChangeTeamUnit
					{
						curIdx = curIdx,
						targetIdx = targetIdx,
						teamCode = teamCode
					};
					TraceRt.ViewEnter((174565673));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ChangeTeamUnit));
					TraceRt.ViewExit();
					return;
				}
			IL_010e:
				goto __obf_state_181_9;
			IL_00c9:
				goto __obf_state_181_5;
			IL_011a:
				goto __obf_state_181_0;


		}

		public unsafe static void TeamMemberReleaseToPool(this YIUI_TeamEditorComponent self, DragItem item)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((YIUI_TeamEditorComponent)(self)).RemoveItem(ref self.TeamMember, (Item_TeamMember)(self.TeamMemberDic[item]));
					self.TeamMemberDic.Remove(item);
					return;
				}
				if (self.TeamMemberDic.ContainsKey(item))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void OnExitAnimeEnd(this YIUI_TeamEditorComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					self.animeCnt -= 1;
					if (self.animeCnt <= 0)
					{
						break;
					}
					return;
				case 1:
					((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<TeamEditorPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				}
				num = 1;
			}
		}

		public static void FreashTeamTactic(this YIUI_TeamEditorComponent self)
		{
			int num = 2;
			int num4 = default;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 5:
					if (num4 < self.TacticOnStageSlot.Count)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					((Item_TacticOnStageSlot)(self.TacticOnStageSlot[num4])).FreshTactic();
					num4 += 1;
					goto IL_0032;
				case 1:
					num5 = 0;
					goto IL_0119;
				case 3:
					if (num4 < num2)
					{
						num = 5;
						break;
					}
					return;
				default:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((0x7E7895D4 ^ 1988428431));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot != null) ? 6 : 1);
					break;
				}
				case 6:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).RoundTotal;
					goto IL_0119;
				case 0:
					{
						num2 = num3;
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0032;
					}
					IL_0032:
					num = 3;
					break;
					IL_0119:
					num3 = num5;
					num = 0;
					break;
				}
			}
		}
	}
}
