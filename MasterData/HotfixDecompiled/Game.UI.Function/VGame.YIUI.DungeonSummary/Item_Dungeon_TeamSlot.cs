namespace VGame.YIUI.DungeonSummary
{
	public sealed class Item_Dungeon_TeamSlot : Item_Dungeon_TeamSlotBase
	{
		protected override void Initialize()
		{
		}

		public void SetData(IPCharacterData character, bool isCaptain)
		{
			int num = 3;
			Item_Dungeon_TeamSlot item_Dungeon_TeamSlot = default;
			Item_Dungeon_TeamSlot item_Dungeon_TeamSlot3 = default;
			int num3 = default;
			while (true)
			{
				Item_Dungeon_TeamSlot item_Dungeon_TeamSlot2;
				int num2;
				switch (num)
				{
				case 1:
					((Item_Dungeon_TeamSlotBase)(this)).ApplyStateSlotStates((Item_Dungeon_TeamSlotBase.ESlotStates)(ExprUtility.Multiply((-1691519837), (0))));
					if ((UnityEngine.Object)(((Item_Dungeon_TeamSlotBase)(this)).u_ComImg_CharavterRawImage) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					item_Dungeon_TeamSlot2 = item_Dungeon_TeamSlot;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 7:
					item_Dungeon_TeamSlot2 = item_Dungeon_TeamSlot;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 6:
					((GameObject)(((UnityEngine.Component)(((Item_Dungeon_TeamSlotBase)(this)).u_ComImg_CharavterRawImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((RawImage)(((Item_Dungeon_TeamSlotBase)(this)).u_ComImg_CharavterRawImage)).SetCharacterIllustrationByIP((cfg.ip_character.IPCharacterEnum)((int)character.IP), (((byte)(0))) != 0, (System.Action)(null), (((byte)(0))) != 0);
					return;
				case 4:
					((Item_Dungeon_TeamSlotBase)(item_Dungeon_TeamSlot3)).ApplyStateIsCaptain((Item_Dungeon_TeamSlotBase.EIsCaptain)(num3));
					num = ((character != null) ? 1 : 0);
					continue;
				default:
					if (!isCaptain)
					{
						item_Dungeon_TeamSlot = this;
						num = 7;
					}
					else
					{
						item_Dungeon_TeamSlot = this;
						num = 2;
					}
					continue;
				case 5:
					((GameObject)(((UnityEngine.Component)(((Item_Dungeon_TeamSlotBase)(this)).u_ComImg_CharavterRawImage)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					((Item_Dungeon_TeamSlotBase)(this)).ApplyStateSlotStates((Item_Dungeon_TeamSlotBase.ESlotStates)(1));
					if (!(UnityEngine.Object)(((Item_Dungeon_TeamSlotBase)(this)).u_ComImg_CharavterRawImage) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					continue;
				}
				num3 = num2;
				item_Dungeon_TeamSlot3 = item_Dungeon_TeamSlot2;
				num = 4;
			}
		}
	}
}
