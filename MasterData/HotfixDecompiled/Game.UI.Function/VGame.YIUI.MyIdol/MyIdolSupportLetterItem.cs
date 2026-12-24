namespace VGame.YIUI.MyIdol
{
	public sealed class MyIdolSupportLetterItem : MyIdolSupportLetterItemBase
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

		public void SetSupportLetterData(SupportLetterData data, int topIndex)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIStateBinder)(((MyIdolSupportLetterItemBase)(this)).u_ComQuantityStatistics)).ApplyState((topIndex));
					((TMP_Text)(((MyIdolSupportLetterItemBase)(this)).u_ComTopText)).text = (string)(ZString.Format((string)("TOP.{0}"), (topIndex + (1))));
					goto IL_001e;
				default:
					num = ((ExprUtility.Add((topIndex), (1)) > 3) ? 3 : 1);
					break;
				case 3:
					((UIStateBinder)(((MyIdolSupportLetterItemBase)(this)).u_ComQuantityStatistics)).ApplyState((3));
					((TMP_Text)(((MyIdolSupportLetterItemBase)(this)).u_ComTopText)).text = (string)("");
					goto IL_001e;
				case 0:
					{
						((TMP_Text)(((MyIdolSupportLetterItemBase)(this)).u_ComNumTex)).text = (string)(data.Num.ToString());
						CStreamerLetterTagID cStreamerLetterTagID = ((TbStreamerLetterTagID)(((Tables)(CfgManager.tables)).TbStreamerLetterTagID)).GetOrDefault((data.ID));
						((TMP_Text)(((MyIdolSupportLetterItemBase)(this)).u_ComNameTex)).text = (string)(Lang.GetText((((CStreamerLetterTagID)(cStreamerLetterTagID)).LetterTextID), (((byte)(0))) != 0));
						return;
					}
					IL_001e:
					num = 0;
					break;
				}
			}
		}

		public void ResetState()
		{
			((TMP_Text)(((MyIdolSupportLetterItemBase)(this)).u_ComTopText)).text = (string)("");
			((TMP_Text)(((MyIdolSupportLetterItemBase)(this)).u_ComNameTex)).text = (string)("");
			((TMP_Text)(((MyIdolSupportLetterItemBase)(this)).u_ComNumTex)).text = (string)("");
			((UIStateBinder)(((MyIdolSupportLetterItemBase)(this)).u_ComQuantityStatistics)).ApplyState((3));
		}
	}
}
