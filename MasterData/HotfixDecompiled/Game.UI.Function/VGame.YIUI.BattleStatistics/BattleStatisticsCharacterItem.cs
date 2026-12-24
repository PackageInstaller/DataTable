namespace VGame.YIUI.BattleStatistics
{
	public sealed class BattleStatisticsCharacterItem : BattleStatisticsCharacterItemBase
	{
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

		public void SetData(int characterId, int num, bool isWin)
		{
			int num2 = 2;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num2)
				{
				case 3:
					((UIDataValueBase<string>)(((BattleStatisticsCharacterItemBase)(this)).u_DataName)).SetValue((string)(((CUnit)(cCharacter)).Name), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((UIDataValueBase<string>)(((BattleStatisticsCharacterItemBase)(this)).u_DataIPName)).SetValue((string)(((cfg.ip_character.CIPCharacter)(((CCharacter)(cCharacter)).IpId_Ref)).Name), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((ETTask)(((Image)(((BattleStatisticsCharacterItemBase)(this)).u_ComImageCharacterIconImage)).SetImageSpriteByIconStr((string)(((CCharacter)(cCharacter)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					num2 = ((num == (1)) ? 0 : 1);
					continue;
				case 0:
					((GameObject)(((UnityEngine.Component)(((BattleStatisticsCharacterItemBase)(this)).u_ComImg_MVPRectTransform)).gameObject)).SetActive(((isWin ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattleStatisticsCharacterItemBase)(this)).u_ComImg_SVPRectTransform)).gameObject)).SetActive(((((isWin ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((BattleStatisticsCharacterItemBase)(this)).ApplyStateRank((BattleStatisticsCharacterItemBase.ERank)(0));
					return;
				case 1:
					((BattleStatisticsCharacterItemBase)(this)).ApplyStateRank((BattleStatisticsCharacterItemBase.ERank)(1));
					return;
				}
				((TMP_Text)(((BattleStatisticsCharacterItemBase)(this)).u_ComTextNumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0:00}"), (num)));
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((characterId));
				if (cCharacter != null)
				{
					num2 = 3;
					continue;
				}
				return;
			}
		}
	}
}
