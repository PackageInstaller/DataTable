namespace VGame.YIUI.BattleSkill
{
	public sealed class BattleSkillISmalltem : BattleSkillISmalltemBase, IUIBasePoolable
	{
		private string _assPath;

		private bool isActive;

		private float activeTime = 1671585825;

		private int _countDownGuid;

		private int _hideCountDown;

		protected override void Initialize()
		{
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
		}

		public void SetData(BattleSkillItemData battleSkillItemData, string assPath)
		{
			int num = 7;
			int num4 = default;
			bool flag = default;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 0:
					num5 = ((battleSkillItemData.battleSkillItemBelong == (BattleSkillItemBelong)ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 0);
					goto IL_01c4;
				case 2:
					((Image)(((BattleSkillISmalltemBase)(this)).u_ComCharacterIconImage)).SetCharacterIconByID((num4), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0));
					goto IL_016c;
				case 8:
					flag = (byte)num3 != 0;
					if (flag)
					{
						num = 1;
						break;
					}
					goto IL_016c;
				case 1:
				{
					num4 = 0;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((128236063));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 5;
						break;
					}
					goto IL_006a;
				}
				case 4:
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01c4;
				default:
					_assPath = assPath;
					num = ((battleSkillItemData.battleSkillItemBelong == (BattleSkillItemBelong)2) ? 4 : 0);
					break;
				case 6:
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2)).ConfigId;
					goto IL_006a;
				case 5:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((battleSkillItemData.logicId));
					if (num2 >= 0)
					{
						num = 6;
						break;
					}
					goto IL_006a;
				case 3:
					{
						((GameObject)(((UnityEngine.Component)(((BattleSkillISmalltemBase)(this)).u_ComCharacterIconImage)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						PassiveSkill passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((battleSkillItemData.skillId), (battleSkillItemData.skillLv));
						((Image)(((BattleSkillISmalltemBase)(this)).u_ComSkillIconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((TMP_Text)(((BattleSkillISmalltemBase)(this)).u_ComSkillNameTextMeshProUGUI)).text = (string)(((PassiveSkill)(passiveSkill)).Name);
						string text = ZString.Format((string)("Skill/zdjn_ldi{0}.png"), ((int)battleSkillItemData.battleSkillItemBelong));
						((Image)(((BattleSkillISmalltemBase)(this)).u_ComSkillIconBgImage)).SetImageSprite((string)(text), (((byte)(0))) != 0, (((byte)(0))) != 0);
						((GameObject)(((UnityEngine.Component)(((BattleSkillISmalltemBase)(this)).u_ComImageLightImage)).gameObject)).SetActive(((isActive ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((BattleSkillISmalltemBase)(this)).u_ComImageBgImage)).gameObject)).SetActive(((isActive ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01c4:
					num3 = num5;
					num = 8;
					break;
					IL_016c:
					num = 3;
					break;
					IL_006a:
					if (num4 != 0)
					{
						num = 2;
						break;
					}
					goto IL_016c;
				}
			}
		}

		public unsafe void HandleStateOpActive()
		{
						goto __obf_state_998_default;
			__obf_state_998_1:
				((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_countDownGuid));
				goto IL_0049;
			__obf_state_998_default:
				if (isActive)
				{
					goto __obf_state_998_1;
				}
				goto IL_0049;
			__obf_state_998_0:
				{
					((BattleSkillISmalltem)(this)).SetOpActive((((byte)(1))) != 0);
					((Animator)(((BattleSkillISmalltemBase)(this)).u_ComBattleSkillISmalltemAnimator)).Play((string)("SmallActive"), (ExprUtility.Multiply((-1691519837), (0))), (1913848805));
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _countDownGuid, (activeTime), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(OnActiveOver)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_0049:
				goto __obf_state_998_0;


		}

		private void OnActiveOver(double residuetime, double elapsetime, double totaltime)
		{
			((BattleSkillISmalltem)(this)).SetOpActive((((byte)(0))) != 0);
		}

		public void SetOpActive(bool active)
		{
			isActive = active;
			((GameObject)(((UnityEngine.Component)(((BattleSkillISmalltemBase)(this)).u_ComImageLightImage)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((BattleSkillISmalltemBase)(this)).u_ComImageBgImage)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		public unsafe void Hide()
		{
			((Animator)(((BattleSkillISmalltemBase)(this)).u_ComBattleSkillISmalltemAnimator)).Play((string)("SmallHide"), (0), (1913848805));
			((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_hideCountDown));
			((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _hideCountDown, (-1012284628), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(OnHideOver)), (((byte)(0))) != 0);
		}

		private void OnHideOver(double residuetime, double elapsetime, double totaltime)
		{
			UIBasePoolManager<BattleSkillISmalltem>.Release((string)(_assPath), (BattleSkillISmalltem)(this));
		}

		public void OnRelease()
		{
			int num = 0;
			Animator animator2 = default;
			Animator animator3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = 2;
					break;
				case 5:
					((Animator)(animator2)).Rebind();
					goto case 6;
				case 1:
					num = 4;
					break;
				case 3:
					((Animator)(animator3)).StopPlayback();
					goto case 1;
				default:
				{
					Animator animator4 = ((BattleSkillISmalltemBase)(this)).u_ComBattleSkillISmalltemAnimator;
					if ((object)animator4 == null)
					{
						animator3 = animator4;
						num = 1;
					}
					else
					{
						animator3 = animator4;
						num = 3;
					}
					break;
				}
				case 4:
				{
					Animator animator = ((BattleSkillISmalltemBase)(this)).u_ComBattleSkillISmalltemAnimator;
					if ((object)animator == null)
					{
						animator2 = animator;
						num = 6;
					}
					else
					{
						animator2 = animator;
						num = 5;
					}
					break;
				}
				case 2:
					((UnityEngine.Component)(OwnerRectTransform)).DOKill((((byte)(1))) != 0);
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_hideCountDown));
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_countDownGuid));
					((BattleSkillISmalltem)(this)).SetOpActive((((byte)(0))) != 0);
					return;
				}
			}
		}
	}
}
