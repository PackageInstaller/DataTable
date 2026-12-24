namespace VGame.YIUI.Common
{
	public sealed class Item_SkillCard_1 : Item_SkillCard_1Base, IUIBasePoolable
	{
		private int _characterId;

		private int _skillId;

		private bool _isUnlock;

		private Action<string, string, string> _actionTips;

		private const int LikePrefixTextID = 300611;

		protected override void OnEventClickAction()
		{
			int num = 1;
			Action<string, string, string> action = default;
			CCharacterSkill cCharacterSkill = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 0:
				{
					Action<string, string, string> actionTips = _actionTips;
					if (actionTips == null)
					{
						action = actionTips;
						num = 3;
					}
					else
					{
						action = actionTips;
						num = 2;
					}
					break;
				}
				default:
					cCharacterSkill = ((TBCharacterSkill)(((Tables)(CfgManager.tables)).TBCharacterSkill)).Get((_characterId), (_skillId));
					if (cCharacterSkill != null)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					action(((CCharacterSkill)(cCharacterSkill)).Name, ((CCharacterSkill)(cCharacterSkill)).Desc, ((CCharacterSkill)(cCharacterSkill)).VideoPath);
					return;
				}
			}
		}

		public void OnUpdate(int characterId, int skillId, bool isUnlock, Action<string, string, string> actionTips)
		{
			int num = 0;
			CCharacterSkill cCharacterSkill = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCharacterSkill = ((TBCharacterSkill)(((Tables)(CfgManager.tables)).TBCharacterSkill)).Get((characterId), (skillId));
					if (cCharacterSkill == null)
					{
						return;
					}
					break;
				case 1:
					_characterId = characterId;
					_skillId = skillId;
					_isUnlock = isUnlock;
					_actionTips = actionTips;
					((ETTask)(((Image)(((Item_SkillCard_1Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CCharacterSkill)(cCharacterSkill)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((GameObject)(((UnityEngine.Component)(((Item_SkillCard_1Base)(this)).u_ComLockedImage)).gameObject)).SetActive(((((_isUnlock ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((Item_SkillCard_1Base)(this)).u_ComTxtLevelTextMeshProUGUI)).text = (string)(ZString.Format((string)(YIUIL10N.GetText((300611))), (((CCharacterSkill)(cCharacterSkill)).UnlockShowValue)));
					return;
				}
				num = 1;
			}
		}

		public void OnRelease()
		{
		}
	}
}
