namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_BoxLogicHead : Item_BoxLogicHeadBase
	{
		public void Update(cfg.ip_character.IPCharacterEnum ip)
		{
			int num;
			if (ip != cfg.ip_character.IPCharacterEnum.None)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0027;
			IL_0027:
			num = 3;
			goto IL_000b;
			IL_000b:
			Item_BoxLogicHead item_BoxLogicHead3 = default;
			Item_BoxLogicHead item_BoxLogicHead = default;
			int num2 = default;
			while (true)
			{
				Item_BoxLogicHead item_BoxLogicHead2;
				int num3;
				switch (num)
				{
				case 4:
					item_BoxLogicHead2 = item_BoxLogicHead3;
					num3 = 0;
					goto IL_00b9;
				case 3:
					if (ip != cfg.ip_character.IPCharacterEnum.None)
					{
						item_BoxLogicHead3 = this;
						num = 4;
					}
					else
					{
						item_BoxLogicHead3 = this;
						num = 2;
					}
					continue;
				case 2:
					item_BoxLogicHead2 = item_BoxLogicHead3;
					num3 = 1;
					goto IL_00b9;
				case 1:
					{
						((Item_BoxLogicHeadBase)(item_BoxLogicHead)).ApplyStatestates((Item_BoxLogicHeadBase.Estates)(num2));
						return;
					}
					IL_00b9:
					num2 = num3;
					item_BoxLogicHead = item_BoxLogicHead2;
					num = 1;
					continue;
				}
				break;
			}
			((ETTask)(((Image)(((Item_BoxLogicHeadBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)ip), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
			goto IL_0027;
		}
	}
}
