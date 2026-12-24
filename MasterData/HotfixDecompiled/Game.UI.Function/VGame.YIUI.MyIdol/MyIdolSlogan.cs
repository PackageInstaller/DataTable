namespace VGame.YIUI.MyIdol
{
	public sealed class MyIdolSlogan : MyIdolSloganBase, ISnapScrollItem
	{
		private CStreamerLetterTagID _letterCfg;

		private int _curTagId;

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

		public void SetData(int tagId)
		{
			_curTagId = tagId;
			_letterCfg = ((TbStreamerLetterTagID)(((Tables)(CfgManager.tables)).TbStreamerLetterTagID)).Get((_curTagId));
			((MyIdolSlogan)(this)).RefreshText();
		}

		public void OnSnapStateChanged(float centerRatio, bool isCenter)
		{
			int num = 1;
			MyIdolSlogan myIdolSlogan3 = default;
			MyIdolSlogan myIdolSlogan = default;
			int num2 = default;
			while (true)
			{
				MyIdolSlogan myIdolSlogan2;
				int num3;
				switch (num)
				{
				case 2:
					myIdolSlogan2 = myIdolSlogan3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0063;
				case 0:
					myIdolSlogan2 = myIdolSlogan3;
					num3 = 1;
					goto IL_0063;
				case 3:
					{
						((MyIdolSloganBase)(myIdolSlogan)).ApplyStateSwitch((MyIdolSloganBase.ESwitch)(num2));
						((MyIdolSlogan)(this)).RefreshText();
						return;
					}
					IL_0063:
					num2 = num3;
					myIdolSlogan = myIdolSlogan2;
					num = 3;
					continue;
				}
				if (!isCenter)
				{
					myIdolSlogan3 = this;
					num = 2;
				}
				else
				{
					myIdolSlogan3 = this;
					num = 0;
				}
			}
		}

		public int GetTagId()
		{
			return _curTagId;
		}

		private void RefreshText()
		{
			((TMP_Text)(((MyIdolSloganBase)(this)).u_ComTxt_SloganTextMeshProUGUI)).text = (string)(Lang.GetText((((CStreamerLetterTagID)(_letterCfg)).LetterTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			((TMP_Text)(((MyIdolSloganBase)(this)).u_ComTxt_SloganTextMeshProUGUI_1)).text = (string)(Lang.GetText((((CStreamerLetterTagID)(_letterCfg)).LetterTextID), (((byte)(0))) != 0));
		}
	}
}
