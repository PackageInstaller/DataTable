namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_ScheduleList_Head_Small : Item_ScheduleList_Head_SmallBase
	{
		public void Update(cfg.ip_character.IPCharacterEnum characterIP, bool showHost, bool liveHelp)
		{
			int num = 1;
			Item_ScheduleList_Head_Small item_ScheduleList_Head_Small3 = default;
			Item_ScheduleList_Head_Small item_ScheduleList_Head_Small = default;
			int num2 = default;
			while (true)
			{
				Item_ScheduleList_Head_Small item_ScheduleList_Head_Small2;
				int num3;
				switch (num)
				{
				case 0:
					item_ScheduleList_Head_Small2 = item_ScheduleList_Head_Small3;
					num3 = 0;
					goto IL_00c1;
				case 2:
					item_ScheduleList_Head_Small2 = item_ScheduleList_Head_Small3;
					num3 = 1;
					goto IL_00c1;
				case 3:
					{
						((Item_ScheduleList_Head_SmallBase)(item_ScheduleList_Head_Small)).ApplyStateisSupport((Item_ScheduleList_Head_SmallBase.EisSupport)(num2));
						return;
					}
					IL_00c1:
					num2 = num3;
					item_ScheduleList_Head_Small = item_ScheduleList_Head_Small2;
					num = 3;
					continue;
				}
				((ETTask)(((Image)(((Item_ScheduleList_Head_SmallBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
				((GameObject)(((UnityEngine.Component)(((Item_ScheduleList_Head_SmallBase)(this)).u_ComImg_HostRectTransform)).gameObject)).SetActive(((showHost ? ((byte)1) : ((byte)0))) != 0);
				if (!liveHelp)
				{
					item_ScheduleList_Head_Small3 = this;
					num = 0;
				}
				else
				{
					item_ScheduleList_Head_Small3 = this;
					num = 2;
				}
			}
		}
	}
}
