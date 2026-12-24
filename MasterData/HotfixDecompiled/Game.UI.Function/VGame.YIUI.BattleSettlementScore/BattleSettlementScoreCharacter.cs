namespace VGame.YIUI.BattleSettlementScore
{
	public sealed class BattleSettlementScoreCharacter : BattleSettlementScoreCharacterBase
	{
		public void Update(VGame.ModelView.BattleSettlementScore data, bool isWin, int idx)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIStateBinder)(((BattleSettlementScoreCharacterBase)(this)).u_ComIsMvp)).ApplyState((2));
					goto IL_012f;
				case 3:
					((UIStateBinder)(((BattleSettlementScoreCharacterBase)(this)).u_ComIsMvp)).ApplyState((0));
					goto IL_012f;
				case 4:
					((UIStateBinder)(((BattleSettlementScoreCharacterBase)(this)).u_ComIsMvp)).ApplyState((1));
					goto IL_012f;
				case 2:
					{
						((UIStateBinder)(((BattleSettlementScoreCharacterBase)(this)).u_ComRank)).ApplyState((idx));
						return;
					}
					IL_012f:
					num = 2;
					continue;
				}
				((TMP_Text)(((BattleSettlementScoreCharacterBase)(this)).u_ComText_OutputDamageTextMeshProUGUI)).text = (string)(data.outputDamage.ToString());
				((TMP_Text)(((BattleSettlementScoreCharacterBase)(this)).u_ComText_ExplosivePointCountTextMeshProUGUI)).text = (string)(data.explosivePointCount.ToString());
				((TMP_Text)(((BattleSettlementScoreCharacterBase)(this)).u_ComText_TakeDamageTextMeshProUGUI)).text = (string)(data.takeDamage.ToString());
				((TMP_Text)(((BattleSettlementScoreCharacterBase)(this)).u_ComText_KillCountTextMeshProUGUI)).text = (string)(data.killCount.ToString());
				((TMP_Text)(((BattleSettlementScoreCharacterBase)(this)).u_ComText_ScoreTextMeshProUGUI)).text = (string)(((float)data.score / -649406715).ToString("F1", CultureInfo.InvariantCulture));
				((TMP_Text)(((BattleSettlementScoreCharacterBase)(this)).u_ComText_TotalTreatmentTextMeshProUGUI)).text = (string)(data.TotalTreatment.ToString());
				if (data.isMvp)
				{
					num = ((!isWin) ? 1 : 4);
				}
				else
				{
					num = 3;
				}
			}
		}

		public void SetDetailsExpanded(bool expanded)
		{
			((GameObject)(((UnityEngine.Component)(((BattleSettlementScoreCharacterBase)(this)).u_ComLayoutRectTransform)).gameObject)).SetActive(((expanded ? ((byte)1) : ((byte)0))) != 0);
		}

		public void ShowCharacter()
		{
			((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((ETTask)(((UIBase)(this)).PlayByAnimEventShow())).Coroutine();
		}

		public void HideCharacter()
		{
			((UIBase)(this)).SetActive((((byte)(0))) != 0);
		}
	}
}
