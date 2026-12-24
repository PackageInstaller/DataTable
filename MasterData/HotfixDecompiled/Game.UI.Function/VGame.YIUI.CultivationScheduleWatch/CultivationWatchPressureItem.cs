namespace VGame.YIUI.CultivationScheduleWatch
{
	public sealed class CultivationWatchPressureItem : CultivationWatchPressureItemBase, ICultivationWatchItem
	{
		public ICultivationWatchItemData Data { get; set; }

		public GameObject Owner => OwnerGameObject;

		public void Update(int idx)
		{
			int num = 1;
			CultivationWatchPressureData cultivationWatchPressureData = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationWatchPressureData = ((CultivationWatchPressureItem)(this)).Data as CultivationWatchPressureData;
					num = ((cultivationWatchPressureData == null) ? 0 : 2);
					break;
				case 0:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 2:
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((CultivationWatchPressureItem)(this)).Update((CultivationWatchPressureData)(cultivationWatchPressureData));
					return;
				}
			}
		}

		private void Update(CultivationWatchPressureData data)
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = data.Pressure.ToString();
					goto IL_00c2;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("-{0}"), (data.Pressure));
					goto IL_00c2;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_00c2:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					continue;
				}
				((ETTask)(((Image)(((CultivationWatchPressureItemBase)(this)).u_ComImg_AvatarImage)).SetCharacterIconByID((data.StoryCharacterID), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
				TextMeshProUGUI textMeshProUGUI4 = ((CultivationWatchPressureItemBase)(this)).u_ComText_PressureTextMeshProUGUI;
				if (!data.Increase)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 3;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
			}
		}
	}
}
