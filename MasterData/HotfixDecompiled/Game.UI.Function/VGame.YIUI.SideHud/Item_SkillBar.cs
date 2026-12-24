namespace VGame.YIUI.SideHud
{
	public sealed class Item_SkillBar : Item_SkillBarBase
	{
		private readonly List<Item_SkillBar_SkillData> _skills = new List<Item_SkillBar_SkillData>();

		private Item_SkillBar_SkillData _ultimate;

		private PooledUIElementCollection<Item_SkillBar_Skill> item_Skills;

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

		protected override void Initialize()
		{
			item_Skills = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SkillBar_Skill>((UIBase)(this));
		}

		protected override void OnEnable()
		{
			YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
		}

		protected override void OnDisable()
		{
			YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
		}

		protected override void OnDestroy()
		{
			int num = 0;
			PooledUIElementCollection<Item_SkillBar_Skill> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((PooledUIElementCollection<Item_SkillBar_Skill>)(pooledUIElementCollection)).Dispose();
					return;
				}
				PooledUIElementCollection<Item_SkillBar_Skill> pooledUIElementCollection2 = item_Skills;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 1;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 2;
				}
			}
		}

		private unsafe void Update()
		{
			int num = 3;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 5:
					_refreshFrameCounter = ExprUtility.Multiply((-1691519837), (0));
					battleWorldSnapshot = SkillBarData.ReadSnapshot();
					if (battleWorldSnapshot == null)
					{
						num4 = -1;
						goto IL_0103;
					}
					num = 2;
					break;
				case 4:
					num2 = num3;
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					_refreshFrameCounter = ExprUtility.Add((_refreshFrameCounter), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (_refreshFrameCounter >= 3)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((_logicId));
					goto IL_0103;
				default:
					if (!_hasTarget)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					{
						SkillBarData.FillRuntime((BattleWorldSnapshot)(battleWorldSnapshot), in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2)))), (List<Item_SkillBar_SkillData>)(_skills), ref _ultimate);
						((Item_SkillBar)(this)).RenderData();
						return;
					}
					IL_0103:
					num3 = num4;
					num = 4;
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
			int num = 13;
			ref BattleWorldUnit reference = default;
			int num2 = default;
			int num5 = default;
			bool flag = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					SkillBarData.BuildBar((BattleWorldSnapshot)(snap), in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (List<Item_SkillBar_SkillData>)(_skills), out _ultimate, (string)("[Item_SkillBar]"));
					((Item_SkillBar)(this)).ApplySupportPanel(((isMain ? ((byte)1) : ((byte)0))) != 0, (reference.ConfigId));
					_initialized = (byte)(1) != 0;
					_configId = reference.ConfigId;
					_styleId = reference.Style;
					_isMain = isMain;
					goto IL_010a;
				case 16:
					if (((PooledUIElementCollection<Item_SkillBar_Skill>)(item_Skills))[(num2)] != null)
					{
						num = 5;
						break;
					}
					goto IL_0204;
				case 5:
					((Item_SkillBar_Skill)(((PooledUIElementCollection<Item_SkillBar_Skill>)(item_Skills))[(num2)])).ResetDisplayState();
					goto IL_0204;
				default:
					num5 = ((BattleWorldSnapshot)(snap)).UnitIndexOf((logicId));
					if (num5 < 0)
					{
						return;
					}
					num = 9;
					break;
				case 10:
					num3 = ((((isMain == _isMain) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0327;
				case 3:
					if (reference.Style == _styleId)
					{
						num = 10;
						break;
					}
					goto IL_01bb;
				case 7:
					num3 = 1;
					goto IL_0327;
				case 12:
					((Item_SkillBar)(this)).MatchSkillItems();
					goto IL_018c;
				case 8:
					_logicId = logicId;
					_hasTarget = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_refreshFrameCounter = 0;
					SkillBarData.FillRuntime((BattleWorldSnapshot)(snap), in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (List<Item_SkillBar_SkillData>)(_skills), ref _ultimate);
					if (flag)
					{
						num = 12;
						break;
					}
					goto IL_018c;
				case 2:
					if (reference.ConfigId == _configId)
					{
						num = 3;
						break;
					}
					goto IL_01bb;
				case 15:
					if (logicId == _logicId)
					{
						num = 2;
						break;
					}
					goto IL_01bb;
				case 9:
					reference = ref ((BattleWorldSnapshot)(snap)).UnitAt((num5));
					if (_initialized)
					{
						num = 15;
						break;
					}
					goto IL_01bb;
				case 14:
					flag = (byte)num4 != 0;
					if (flag)
					{
						num = 1;
						break;
					}
					goto IL_010a;
				case 6:
					num2 += 1;
					goto IL_0290;
				case 0:
					num = ((num2 >= ((PooledUIElementCollection<Item_SkillBar_Skill>)(item_Skills)).Count) ? 4 : 16);
					break;
				case 1:
					((Item_SkillBar_Skill)(((Item_SkillBarBase)(this)).u_UIPanel_UltimateSkill)).ResetDisplayState();
					num2 = 0;
					goto IL_0290;
				case 11:
					{
						((Item_SkillBar)(this)).RenderData();
						return;
					}
					IL_0327:
					num4 = num3;
					num = 14;
					break;
					IL_0290:
					num = 0;
					break;
					IL_010a:
					num = 8;
					break;
					IL_018c:
					num = 11;
					break;
					IL_0204:
					num = 6;
					break;
					IL_01bb:
					num = 7;
					break;
				}
			}
		}

		public void SetTipsCallback(Action<RectTransform, string, string> onLongPressShowTips, System.Action onPointUpHideTips)
		{
			int num = 4;
			int num2 = default;
			Item_SkillBar_Skill item_SkillBar_Skill = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0026;
				case 1:
				{
					Item_SkillBar_Skill item_SkillBar_Skill2 = ((PooledUIElementCollection<Item_SkillBar_Skill>)(item_Skills))[(num2)];
					if (item_SkillBar_Skill2 == null)
					{
						item_SkillBar_Skill = item_SkillBar_Skill2;
						num = 3;
					}
					else
					{
						item_SkillBar_Skill = item_SkillBar_Skill2;
						num = 2;
					}
					break;
				}
				default:
					_onLongPressShowTips = onLongPressShowTips;
					_onPointUpHideTips = onPointUpHideTips;
					((Item_SkillBar_Skill)(((Item_SkillBarBase)(this)).u_UIPanel_UltimateSkill)).SetTeam((((byte)(0))) != 0);
					((Item_SkillBar_Skill)(((Item_SkillBarBase)(this)).u_UIPanel_UltimateSkill)).SetTipsCallback((Action<RectTransform, string, string>)(_onLongPressShowTips), (System.Action)(_onPointUpHideTips));
					num2 = 0;
					goto IL_0026;
				case 3:
					num = 0;
					break;
				case 2:
					((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetTipsCallback((Action<RectTransform, string, string>)(_onLongPressShowTips), (System.Action)(_onPointUpHideTips));
					goto case 3;
				case 5:
					{
						if (num2 < ((PooledUIElementCollection<Item_SkillBar_Skill>)(item_Skills)).Count)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_0026:
					num = 5;
					break;
				}
			}
		}

		public void OnSkillTrigger(int logicId, int skillId, int skillLv, bool show)
		{
			int num = 6;
			Item_SkillBar_Skill item_SkillBar_Skill = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					item_SkillBar_Skill = ((PooledUIElementCollection<Item_SkillBar_Skill>)(item_Skills))[(num2)];
					if (item_SkillBar_Skill == null)
					{
						return;
					}
					num = ((!show) ? 4 : 5);
					break;
				case 7:
					if (num2 >= ((PooledUIElementCollection<Item_SkillBar_Skill>)(item_Skills)).Count)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					((Item_SkillBar_Skill)(((Item_SkillBarBase)(this)).u_UIPanel_UltimateSkill)).PlayTriggerHide();
					return;
				case 2:
					if (_ultimate.ID == skillId)
					{
						num = 9;
						break;
					}
					goto IL_00f3;
				default:
					if (logicId != _logicId)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					((ETTask)(((Item_SkillBar_Skill)(((Item_SkillBarBase)(this)).u_UIPanel_UltimateSkill)).PlayTriggerShow())).Coroutine();
					return;
				case 8:
					num2 = SkillBarData.IndexOfSkill((List<Item_SkillBar_SkillData>)(_skills), (skillId), (skillLv));
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 7;
					break;
				case 9:
					if (_ultimate.Level == skillLv)
					{
						num = (show ? 3 : 0);
						break;
					}
					goto IL_00f3;
				case 5:
					((ETTask)(((Item_SkillBar_Skill)(item_SkillBar_Skill)).PlayTriggerShow())).Coroutine();
					return;
				case 4:
					{
						((Item_SkillBar_Skill)(item_SkillBar_Skill)).PlayTriggerHide();
						return;
					}
					IL_00f3:
					num = 8;
					break;
				}
			}
		}

		private void ApplySupportPanel(bool isMain, int configId)
		{
			int num = (isMain ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((Item_SkillBarBase)(this)).u_ComPanel_SupportRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					num = ((((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((configId)) != null) ? 1 : 3);
					break;
				case 3:
					((GameObject)(((UnityEngine.Component)(((Item_SkillBarBase)(this)).u_ComPanel_SupportRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 1:
					((ETTask)(((Image)(((Item_SkillBarBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByID((configId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					((GameObject)(((UnityEngine.Component)(((Item_SkillBarBase)(this)).u_ComPanel_SupportRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
			}
		}

		private void MatchSkillItems()
		{
			((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_SkillBar_SkillData>)(_skills), (PooledUIElementCollection<Item_SkillBar_Skill>)(item_Skills), (Action<Item_SkillBar_SkillData, Item_SkillBar_Skill, int>)(new Action<Item_SkillBar_SkillData, Item_SkillBar_Skill, int>(SetItem_SkillData)), (RectTransform)(((Item_SkillBarBase)(this)).u_ComPanel_NormalSkillYIUIPrefabSlot.rectTransform), (default)))).Coroutine();
		}

		private void RenderData()
		{
			Item_SkillBar_Skill item_SkillBar_Skill = default;
			int num2 = default;
			bool flag = default;
						goto __obf_state_231_default;
			__obf_state_231_2:
				item_SkillBar_Skill = ((PooledUIElementCollection<Item_SkillBar_Skill>)(item_Skills))[(num2)];
				if (item_SkillBar_Skill != null)
				{
					goto __obf_state_231_4;
				}
				goto IL_00e9;
			__obf_state_231_1:
				if (num2 >= ((PooledUIElementCollection<Item_SkillBar_Skill>)(item_Skills)).Count)
				{
					return;
				}
				goto __obf_state_231_2;
			__obf_state_231_3:
				((Item_SkillBar_Skill)(((Item_SkillBarBase)(this)).u_UIPanel_UltimateSkill)).SetTipsCallback((Action<RectTransform, string, string>)(_onLongPressShowTips), (System.Action)(_onPointUpHideTips));
				((Item_SkillBar_Skill)(((Item_SkillBarBase)(this)).u_UIPanel_UltimateSkill)).SetData((_ultimate), (((byte)(0))) != 0);
				goto IL_018f;
			__obf_state_231_4:
				((Item_SkillBar_Skill)(item_SkillBar_Skill)).SetData((_skills[num2]), (((byte)(0))) != 0);
				goto IL_00e9;
			__obf_state_231_0:
				if (num2 < _skills.Count)
				{
					goto __obf_state_231_1;
				}
				return;
			__obf_state_231_5:
				((UIBase)(((Item_SkillBarBase)(this)).u_UIPanel_UltimateSkill)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_004e;
			__obf_state_231_default:
				flag = (string.IsNullOrEmpty(_ultimate.Icon) ? 1 : 0) == 0;
				if (flag)
				{
					goto __obf_state_231_3;
				}
				goto IL_018f;
			__obf_state_231_7:
				{
					num2 = ExprUtility.Add((num2), (1));
					goto IL_004e;
				}
			IL_00e9:
				goto __obf_state_231_7;
			IL_004e:
				goto __obf_state_231_0;
			IL_018f:
				goto __obf_state_231_5;


		}

		private void SetItem_SkillData(Item_SkillBar_SkillData item_SkillCardData, Item_SkillBar_Skill item_SkillBar, int idx)
		{
			((Item_SkillBar_Skill)(item_SkillBar)).SetTipsCallback((Action<RectTransform, string, string>)(_onLongPressShowTips), (System.Action)(_onPointUpHideTips));
			((Item_SkillBar_Skill)(item_SkillBar)).SetData((item_SkillCardData), (((byte)(0))) != 0);
		}
	}
}
