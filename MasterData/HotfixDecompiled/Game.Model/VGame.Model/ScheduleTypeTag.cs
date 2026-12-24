namespace VGame.Model
{
	public class ScheduleTypeTag : IndexTag<List<IScheduleDetailData>, cfg.Cultivation.ECharacterScheduleType>
	{
		public override cfg.Cultivation.ECharacterScheduleType GetKey(List<IScheduleDetailData> item)
		{
			int num;
			if (item != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0045;
			IL_0045:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return (cfg.Cultivation.ECharacterScheduleType)(0);
				case 1:
					return ((IScheduleDetailData)(item[0])).ScheduleType;
				}
				if (item.Count <= 0)
				{
					break;
				}
				num = 1;
			}
			goto IL_0045;
		}
	}
}
