namespace VGame.YIUI.SideHud
{
	public struct Item_SkillBar_SkillData
	{
		public int ID;

		public string Icon;

		public string Name;

		public string Desc;

		public int NumericSkillId;

		public NumericSkillDescriptionKind DescriptionKind;

		public int Cnt;

		public bool isLock;

		public bool suppressLockTipsSuffix;

		public bool isSilenced;

		public bool isInsufficient;

		public ECharacterPassiveType EChangeSkillType;

		public int Charge;

		public int MaxCharge;

		public int CntKey;

		public int Level;

		public string GetDescription()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return Desc;
				case 0:
					return NumericSkillDescription.GetText((NumericSkillId), (NumericSkillDescriptionKind)((int)DescriptionKind), (((byte)(0))) != 0);
				}
				num = ((NumericSkillId != 0) ? 0 : 2);
			}
		}
	}
}
