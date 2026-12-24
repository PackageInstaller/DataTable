namespace VGame.Mono.MagCloth
{
	[Serializable]
	public struct ClothSlotInfo
	{
		public MagicaCloth cloth;

		public EClothCategory category;

		private static ValueDropdownList<EClothCategory> CategoryDropdown()
		{
			ValueDropdownList<EClothCategory> valueDropdownList = new ValueDropdownList<EClothCategory>();
			((ValueDropdownList<EClothCategory>)(valueDropdownList)).Add((string)("头发类"), (EClothCategory)(((byte)(0))));
			((ValueDropdownList<EClothCategory>)(valueDropdownList)).Add((string)("裙摆类"), (EClothCategory)(((byte)(1))));
			((ValueDropdownList<EClothCategory>)(valueDropdownList)).Add((string)("衣物类"), (EClothCategory)(((byte)2)));
			((ValueDropdownList<EClothCategory>)(valueDropdownList)).Add((string)("飘带装饰"), (EClothCategory)(((byte)3)));
			((ValueDropdownList<EClothCategory>)(valueDropdownList)).Add((string)("尾巴特殊"), (EClothCategory)(((byte)ExprUtility.Add((2018297415), (-2018297411)))));
			((ValueDropdownList<EClothCategory>)(valueDropdownList)).Add((string)("其他"), (EClothCategory)(((byte)5)));
			return valueDropdownList;
		}
	}
}
