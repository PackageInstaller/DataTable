namespace VGame.YIUI.BattleTopHud
{
	public sealed class Item_Head_Big : Item_Head_BigBase
	{
		private bool _bEmpty = (byte)(1) != 0;

		private int curLogicId;

		private int teamID;

		private TeamColor _teamColor;

		private long _jumpTextUnitId;

		private static readonly int BlueLoopHash = Animator.StringToHash((string)("Blue_Loop"));

		private static readonly int RedLoopHash = Animator.StringToHash((string)("Red_Loop"));

		private static readonly int IdleHash = Animator.StringToHash((string)("Normal"));

		protected override void Initialize()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TeamMemberStateChange>)(new Action<Evt_TeamMemberStateChange>(OnTeamMemberStateChange)), (((byte)(0))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((GameObject)(((UnityEngine.Component)(((Item_Head_BigBase)(this)).u_ComTxt_Action_BlueTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_Head_BigBase)(this)).u_ComTxt_Action_RedTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamMemberStateChange>)(new Action<Evt_TeamMemberStateChange>(OnTeamMemberStateChange)));
					return;
				}
				((Item_Head_Big)(this)).UnbindJumpTextMount((((byte)(1))) != 0);
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		public void SetIsEmpty(bool bEmpty)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UIStateBinder)(((Item_Head_BigBase)(this)).u_ComType)).ApplyState((2));
					((Item_Head_Big)(this)).UnbindJumpTextMount((((byte)(1))) != 0);
					return;
				}
				_bEmpty = bEmpty;
				if (_bEmpty)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void SetData(BattleWorldSnapshot snapshot, int teamId, int logicId, TeamColor teamColor)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_bEmpty || snapshot == null || logicId == 0)
					{
						return;
					}
					break;
				case 1:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SetUnitHeadPos
					{
						characterId = logicId,
						Pos = ((Transform)(OwnerRectTransform)).position
					}));
					teamID = teamId;
					_teamColor = teamColor;
					((UIStateBinder)(((Item_Head_BigBase)(this)).u_ComType)).ApplyState(((int)_teamColor));
					((GameObject)(((UnityEngine.Component)(((Item_Head_BigBase)(this)).u_ComTxt_Action_BlueTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Head_BigBase)(this)).u_ComTxt_Action_RedTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((Item_Head_Big)(this)).FreshAllData((BattleWorldSnapshot)(snapshot), (logicId));
					((Item_Head_Big)(this)).BindJumpTextMount((logicId));
					return;
				}
				num = 1;
			}
		}

		private void BindJumpTextMount(int logicId)
		{
			int num;
			if (logicId != 0)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_004c;
			IL_004c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					HeadJumpTextMount.Set((logicId), (RectTransform)(((Item_Head_BigBase)(this)).u_ComNode_JumpTextRectTransform));
					return;
				case 2:
					((Item_Head_Big)(this)).UnbindJumpTextMount((((byte)(1))) != 0);
					if (logicId == 0)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					if ((UnityEngine.Object)(((Item_Head_BigBase)(this)).u_ComNode_JumpTextRectTransform))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					_jumpTextUnitId = logicId;
					HeadJumpTextMount.Set((logicId), (RectTransform)(((Item_Head_BigBase)(this)).u_ComNode_JumpTextRectTransform));
					return;
				}
				if (logicId != _jumpTextUnitId)
				{
					break;
				}
				num = 0;
			}
			goto IL_004c;
		}

		private void UnbindJumpTextMount(bool detachChildren)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_jumpTextUnitId == 0L && !detachChildren)
					{
						return;
					}
					break;
				case 0:
					HeadJumpTextMount.Remove((_jumpTextUnitId), (RectTransform)(((Item_Head_BigBase)(this)).u_ComNode_JumpTextRectTransform), ((detachChildren ? ((byte)1) : ((byte)0))) != 0);
					_jumpTextUnitId = 0;
					return;
				}
				num = 0;
			}
		}

		public unsafe void FreshAllData(BattleWorldSnapshot snapshot, int logicId)
		{
			int num2 = default;
						goto __obf_state_936_default;
			__obf_state_936_0:
				num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
				if (num2 < 0)
				{
					return;
				}
				goto __obf_state_936_1;
			__obf_state_936_2:
				if (logicId != curLogicId)
				{
					goto __obf_state_936_0;
				}
				return;
			__obf_state_936_default:
				if (_bEmpty || snapshot == null || logicId == 0)
				{
					return;
				}
				goto __obf_state_936_2;
			__obf_state_936_1:
				{
					BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
					curLogicId = logicId;
					((ETTask)(((Image)(((Item_Head_BigBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByID((battleWorldUnit.ConfigId), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					BattleTopHudHelper.GetAttackTokenState((EAttackResult)((int)BattleTopHudHelper.HighestAttack(in *(BattleWorldUnit*)((UIntPtr)(&battleWorldUnit)))));
					return;
				}


		}

		public void OnTeamMemberStateChange(Evt_TeamMemberStateChange argv)
		{
						goto __obf_state_937_default;
			__obf_state_937_0:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((40561017));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
					((Item_Head_Big)(this)).FreshAllData((BattleWorldSnapshot)(battleWorldSnapshot2), (argv.UnitId));
					return;
				}
			__obf_state_937_default:
				if (curLogicId != 0)
				{
					goto __obf_state_937_2;
				}
				return;
			__obf_state_937_2:
				if (curLogicId == argv.UnitId)
				{
					goto __obf_state_937_0;
				}
				return;


		}

		public void ProcessChangeExecutant(Evt_ChangeExecutant argv)
		{
			int num2 = default;
						goto __obf_state_938_default;
			__obf_state_938_2:
				num2 = ((_teamColor == TeamColor.Blue) ? BlueLoopHash : RedLoopHash);
				goto __obf_state_938_1;
			__obf_state_938_default:
				if (_bEmpty)
				{
					return;
				}
				goto __obf_state_938_3;
			__obf_state_938_1:
				{
					int num3 = num2;
					((Animator)(((Item_Head_BigBase)(this)).u_ComItem_Head_BigAnimator)).Play((num3), (0), (1913848805));
					((GameObject)(((UnityEngine.Component)(((Item_Head_BigBase)(this)).u_ComTxt_Action_BlueTextMeshProUGUI)).gameObject)).SetActive((((_teamColor == (TeamColor)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Head_BigBase)(this)).u_ComTxt_Action_RedTextMeshProUGUI)).gameObject)).SetActive((((_teamColor == (TeamColor)(1)) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			__obf_state_938_4:
				if (argv.TeamId == teamID)
				{
					goto __obf_state_938_2;
				}
				goto IL_0128;
			__obf_state_938_3:
				if (teamID != 0)
				{
					goto __obf_state_938_4;
				}
				goto IL_0128;
			__obf_state_938_5:
				{
					((GameObject)(((UnityEngine.Component)(((Item_Head_BigBase)(this)).u_ComTxt_Action_BlueTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Head_BigBase)(this)).u_ComTxt_Action_RedTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((Animator)(((Item_Head_BigBase)(this)).u_ComItem_Head_BigAnimator)).Play((IdleHash), (ExprUtility.Multiply((-1691519837), (0))), (1913848805));
					return;
				}
			IL_0128:
				goto __obf_state_938_5;


		}

		public void ProcessActionTag(bool enable)
		{
			((GameObject)(((UnityEngine.Component)(((Item_Head_BigBase)(this)).u_ComTxt_Action_BlueTextMeshProUGUI)).gameObject)).SetActive(((enable ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_Head_BigBase)(this)).u_ComTxt_Action_RedTextMeshProUGUI)).gameObject)).SetActive(((enable ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
