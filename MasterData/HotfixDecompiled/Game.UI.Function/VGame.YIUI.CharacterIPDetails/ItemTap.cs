namespace VGame.YIUI.CharacterIPDetails
{
	public sealed class ItemTap : ItemTapBase
	{
		public void SetInfo(string info)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((TMP_Text)(((ItemTapBase)(this)).u_ComTxtTextMeshProUGUI)).text = (string)(info);
					return;
				default:
					num = ((!string.IsNullOrEmpty(info)) ? 2 : 1);
					break;
				case 1:
					((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
			}
		}
	}
}
