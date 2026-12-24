namespace VGame.YIUI.SideHud
{
	public sealed class Item_SkillBarRight : Item_SkillBarRightBase
	{
		private readonly List<Item_SkillBar_SkillData> _skills = new List<Item_SkillBar_SkillData>();

		private Item_SkillBar_SkillData _ultimate;

		private List<Item_SkillBar_Skill> item_Skills = new List<Item_SkillBar_Skill>();

		private Action<RectTransform, string, string> _onLongPressShowTips;

		private System.Action _onPointUpHideTips;

		private const int RuntimeRefreshFrameInterval = 3;

		private int _refreshFrameCounter;

		private bool _initialized;

		private int _logicId;

		private int _configId;

		private int _styleId = -1;

		private bool _isMain;

		private bool _hasTarget;

		protected override void OnEnable()
		{
			YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
		}

		protected override void OnDisable()
		{
			YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
		}

		private unsafe void Update()
		{
			int num = 2;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					if (!_hasTarget)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((_logicId));
					goto IL_00d9;
				case 1:
					num2 = num4;
					if (num2 < 0)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					_refreshFrameCounter += 1;
					if (_refreshFrameCounter < 3)
					{
						return;
					}
					num = 5;
					break;
				case 5:
					_refreshFrameCounter = 0;
					battleWorldSnapshot = SkillBarData.ReadSnapshot();
					if (battleWorldSnapshot != null)
					{
						num = 0;
						break;
					}
					num3 = -1;
					goto IL_00d9;
				case 3:
					{
						SkillBarData.FillRuntime((BattleWorldSnapshot)(battleWorldSnapshot), in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2)))), (List<Item_SkillBar_SkillData>)(_skills), ref _ultimate);
						((Item_SkillBarRight)(this)).RenderData();
						return;
					}
					IL_00d9:
					num4 = num3;
					num = 1;
					break;
				}
			}
		}

		public unsafe void ApplyCharacter(BattleWorldSnapshot snap, int logicId, bool isMain)
		{
			if (snap == null || logicId == 0)
			{
				return;
			}
			int num = 7;
			int num3 = default;
			ref BattleWorldUnit reference = default;
			bool flag = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_033c;
				case 9:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_02a4;
				case 0:
					if (reference.ConfigId == _configId)
					{
						num = 6;
						break;
					}
					goto IL_0101;
				case 13:
					((Item_SkillBar_Skill)(((Item_SkillBarRightBase)(this)).u_UIPanel_UltimateSkill)).ResetDisplayState();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a4;
				case 16:
					flag = (byte)num4 != 0;
					if (flag)
					{
						num = 13;
						break;
					}
					goto IL_0089;
				default:
					num5 = ((BattleWorldSnapshot)(snap)).UnitIndexOf((logicId));
					if (num5 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					return;
				case 8:
					reference = ref ((BattleWorldSnapshot)(snap)).UnitAt((num5));
					if (_initialized)
					{
						num = 12;
						break;
					}
					goto IL_0101;
				case 10:
					((Item_SkillBar_Skill)(item_Skills[num3])).ResetDisplayState();
					goto IL_0065;
				case 15:
					num = ((num3 < item_Skills.Count) ? 2 : 5);
					break;
				case 11:
					_logicId = logicId;
					_hasTarget = (byte)(1) != 0;
					_refreshFrameCounter = ExprUtility.Multiply((-1691519837), (0));
					SkillBarData.FillRuntime((BattleWorldSnapshot)(snap), in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (List<Item_SkillBar_SkillData>)(_skills), ref _ultimate);
					if (flag)
					{
						num = 3;
						break;
					}
					goto IL_006e;
				case 6:
					if (reference.Style == _styleId)
					{
						num = 4;
						break;
					}
					goto IL_0101;
				case 4:
					num2 = ((((isMain == _isMain) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_033c;
				case 3:
					((Item_SkillBarRight)(this)).MatchSkillItems();
					goto IL_006e;
				case 2:
					if (item_Skills[num3] != null)
					{
						num = 10;
						break;
					}
					goto IL_0065;
				case 12:
					if (logicId == _logicId)
					{
						num = 0;
						break;
					}
					goto IL_0101;
				case 5:
					SkillBarData.BuildBar((BattleWorldSnapshot)(snap), in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (List<Item_SkillBar_SkillData>)(_skills), out _ultimate, (string)("[Item_SkillBarRight]"));
					((Item_SkillBarRight)(this)).ApplySupportPanel(((isMain ? ((byte)1) : ((byte)0))) != 0, (reference.ConfigId));
					_initialized = (byte)(1) != 0;
					_configId = reference.ConfigId;
					_styleId = reference.Style;
					_isMain = isMain;
					goto IL_0089;
				case 14:
					{
						((Item_SkillBarRight)(this)).RenderData();
						return;
					}
					IL_0089:
					num = 11;
					break;
					IL_006e:
					num = 14;
					break;
					IL_033c:
					num4 = num2;
					num = 16;
					break;
					IL_0101:
					num = 1;
					break;
					IL_0065:
					num = 9;
					break;
					IL_02a4:
					num = 15;
					break;
				}
			}
		}

		public void SetTipsCallback(Action<RectTransform, string, string> onLongPressShowTips, System.Action onPointUpHideTips)
		{
			int num = 3;
			int num2 = default;
			Item_SkillBar_Skill item_SkillBar_Skill2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					Item_SkillBar_Skill item_SkillBar_Skill = item_Skills[num2];
					if (item_SkillBar_Skill == null)
					{
						item_SkillBar_Skill2 = item_SkillBar_Skill;
						num = 2;
					}
					else
					{
						item_SkillBar_Skill2 = item_SkillBar_Skill;
						num = 5;
					}
					continue;
				}
				case 5:
					((Item_SkillBar_Skill)(item_SkillBar_Skill2)).SetTipsCallback((Action<RectTransform, string, string>)(_onLongPressShowTips), (System.Action)(_onPointUpHideTips));
					break;
				case 0:
					if (num2 < item_Skills.Count)
					{
						num = 4;
						continue;
					}
					return;
				default:
					_onLongPressShowTips = onLongPressShowTips;
					_onPointUpHideTips = onPointUpHideTips;
					((Item_SkillBar_Skill)(((Item_SkillBarRightBase)(this)).u_UIPanel_UltimateSkill)).SetTeam((((byte)(1))) != 0);
					((Item_SkillBar_Skill)(((Item_SkillBarRightBase)(this)).u_UIPanel_UltimateSkill)).SetTipsCallback((Action<RectTransform, string, string>)(_onLongPressShowTips), (System.Action)(_onPointUpHideTips));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002e;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002e;
				case 2:
					break;
					IL_002e:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public void OnSkillTrigger(int logicId, int skillId, int skillLv, bool show)
		{
			int num = 7;
			Item_SkillBar_Skill item_SkillBar_Skill = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((ETTask)(((Item_SkillBar_Skill)(item_SkillBar_Skill)).PlayTriggerShow())).Coroutine();
					return;
				case 9:
					if (_ultimate.Level == skillLv)
					{
						num = ((!show) ? 1 : 8);
						break;
					}
					goto IL_0170;
				default:
					if (logicId != _logicId)
					{
						return;
					}
					num = 3;
					break;
				case 8:
					((ETTask)(((Item_SkillBar_Skill)(((Item_SkillBarRightBase)(this)).u_UIPanel_UltimateSkill)).PlayTriggerShow())).Coroutine();
					return;
				case 2:
					item_SkillBar_Skill = item_Skills[num2];
					if (item_SkillBar_Skill == null)
					{
						return;
					}
					num = ((!show) ? 4 : 5);
					break;
				case 3:
					if (_ultimate.ID == skillId)
					{
						num = 9;
						break;
					}
					goto IL_0170;
				case 6:
					if (num2 >= item_Skills.Count)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					num2 = SkillBarData.IndexOfSkill((List<Item_SkillBar_SkillData>)(_skills), (skillId), (skillLv));
					if (num2 < 0)
					{
						return;
					}
					num = 6;
					break;
				case 1:
					((Item_SkillBar_Skill)(((Item_SkillBarRightBase)(this)).u_UIPanel_UltimateSkill)).PlayTriggerHide();
					return;
				case 4:
					{
						((Item_SkillBar_Skill)(item_SkillBar_Skill)).PlayTriggerHide();
						return;
					}
					IL_0170:
					num = 0;
					break;
				}
			}
		}

		private void ApplySupportPanel(bool isMain, int configId)
		{
			int num = ((!isMain) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((configId)) != null) ? 1 : 2);
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_SkillBarRightBase)(this)).u_ComPanel_SupportRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				default:
					((GameObject)(((UnityEngine.Component)(((Item_SkillBarRightBase)(this)).u_ComPanel_SupportRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 1:
					((ETTask)(((Image)(((Item_SkillBarRightBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByID((configId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(0)))).Coroutine();
					((GameObject)(((UnityEngine.Component)(((Item_SkillBarRightBase)(this)).u_ComPanel_SupportRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
			}
		}

		private void MatchSkillItems()
		{
			YIUIMatchUIElementHelper.MatchUIElement((List<Item_SkillBar_SkillData>)(_skills), (List<Item_SkillBar_Skill>)(item_Skills), (Func<int, Item_SkillBar_Skill>)(new Func<int, Item_SkillBar_Skill>(Create)), (Action<Item_SkillBar_SkillData, Item_SkillBar_Skill, int>)(new Action<Item_SkillBar_SkillData, Item_SkillBar_Skill, int>(SetItem_SkillData)), (RectTransform)(((Item_SkillBarRightBase)(this)).u_ComPanel_NormalSkillYIUIPrefabSlot.rectTransform));
		}

		private void RenderData()
		{
			Item_SkillBar_Skill item_SkillBar_Skill = default;
			int num2 = default;
			bool flag = default;
						goto __obf_state_232_default;
			__obf_state_232_4:
				item_SkillBar_Skill = item_Skills[num2];
				if (item_SkillBar_Skill != null)
				{
					goto __obf_state_232_3;
				}
				goto IL_0172;
			__obf_state_232_6:
				((Item_SkillBar_Skill)(((Item_SkillBarRightBase)(this)).u_UIPanel_UltimateSkill)).SetTipsCallback((Action<RectTransform, string, string>)(_onLongPressShowTips), (System.Action)(_onPointUpHideTips));
				((Item_SkillBar_Skill)(((Item_SkillBarRightBase)(this)).u_UIPanel_UltimateSkill)).SetData((_ultimate), (((byte)(0))) != 0);
				goto IL_017d;
			__obf_state_232_7:
				if (num2 < item_Skills.Count)
				{
					goto __obf_state_232_4;
				}
				return;
			__obf_state_232_1:
				if (num2 < _skills.Count)
				{
					goto __obf_state_232_7;
				}
				return;
			__obf_state_232_3:
				((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetData((_skills[num2]), (((byte)(0))) != 0);
				goto IL_0172;
			__obf_state_232_5:
				((UIBase)(((Item_SkillBarRightBase)(this)).u_UIPanel_UltimateSkill)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				num2 = 0;
				goto IL_00b5;
			__obf_state_232_default:
				flag = (string.IsNullOrEmpty(_ultimate.Icon) ? 1 : 0) == 0;
				if (flag)
				{
					goto __obf_state_232_6;
				}
				goto IL_017d;
			__obf_state_232_2:
				{
					num2 += 1;
					goto IL_00b5;
				}
			IL_017d:
				goto __obf_state_232_5;
			IL_00b5:
				goto __obf_state_232_1;
			IL_0172:
				goto __obf_state_232_2;


		}

		private Item_SkillBar_Skill Create(int idx)
		{
			Item_SkillBar_Skill item_SkillBar_Skill = YIUIFactory.Instantiate<Item_SkillBar_Skill>((RectTransform)(((Item_SkillBarRightBase)(this)).u_ComPanel_NormalSkillYIUIPrefabSlot.rectTransform));
			((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetTeam((((byte)(1))) != 0);
			((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetTipsCallback((Action<RectTransform, string, string>)(_onLongPressShowTips), (System.Action)(_onPointUpHideTips));
			return item_SkillBar_Skill;
		}

		private void SetItem_SkillData(Item_SkillBar_SkillData item_SkillCardData, Item_SkillBar_Skill item_SkillBar, int idx)
		{
			((Item_SkillBar_Skill)(item_SkillBar)).SetTipsCallback((Action<RectTransform, string, string>)(_onLongPressShowTips), (System.Action)(_onPointUpHideTips));
			((Item_SkillBar_Skill)(item_SkillBar)).SetData((item_SkillCardData), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}
	}
}
