namespace VGame.YIUI.Common
{
	public struct Item_SkillCardData
	{
		public string BG;

		public string Icon;

		public string Name;

		public string Desc;

		public int NumericSkillId;

		public bool isLock;

		public int Level;

		public ECharacterPassiveType EChangeSkillType;

		public string GetDescription()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return Desc;
				case 1:
					return NumericSkillDescription.GetText((NumericSkillId), (NumericSkillDescriptionKind)(2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				}
				num = ((NumericSkillId != 0) ? 1 : 0);
			}
		}
	}
}
