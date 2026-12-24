namespace VGame.YIUI.AssistCard
{
	public sealed class Item_AssCardSkill : Item_AssCardSkillBase
	{
		private int _effectId;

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

		public void SetData(int effectId, int effectLv, bool isLocked)
		{
			int num = 0;
			CAssistEffectConf cAssistEffectConf = default;
			Item_AssCardSkill item_AssCardSkill3 = default;
			Item_AssCardSkill item_AssCardSkill = default;
			int num2 = default;
			while (true)
			{
				Item_AssCardSkill item_AssCardSkill2;
				int num3;
				switch (num)
				{
				case 2:
					((ETTask)(((Image)(((Item_AssCardSkillBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CAssistEffectConf)(cAssistEffectConf)).AssistEffectIcon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_0026;
				default:
					_effectId = effectId;
					cAssistEffectConf = ((TbAssistEffectConf)(((Tables)(CfgManager.tables)).TbAssistEffectConf)).Get((effectId), (effectLv));
					if (cAssistEffectConf != null)
					{
						num = 2;
						break;
					}
					goto IL_0026;
				case 1:
					item_AssCardSkill2 = item_AssCardSkill3;
					num3 = 0;
					goto IL_0100;
				case 3:
					((Item_AssCardSkillBase)(this)).ApplyStateIconStyle((Item_AssCardSkillBase.EIconStyle)(4));
					if (!isLocked)
					{
						item_AssCardSkill3 = this;
						num = 1;
					}
					else
					{
						item_AssCardSkill3 = this;
						num = 5;
					}
					break;
				case 5:
					item_AssCardSkill2 = item_AssCardSkill3;
					num3 = 1;
					goto IL_0100;
				case 4:
					{
						((Item_AssCardSkillBase)(item_AssCardSkill)).ApplyStateSkillStattus((Item_AssCardSkillBase.ESkillStattus)(num2));
						return;
					}
					IL_0026:
					num = 3;
					break;
					IL_0100:
					num2 = num3;
					item_AssCardSkill = item_AssCardSkill2;
					num = 4;
					break;
				}
			}
		}

		public int GetEffectId()
		{
			return _effectId;
		}
	}
}
