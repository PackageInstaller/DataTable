namespace VGame.Model
{
	public class ScheduleDataTag : IndexTag<List<IScheduleDetailData>, Type>
	{
		public override Type GetKey(List<IScheduleDetailData> item)
		{
			if (item != null)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return item[0].GetType();
					}
					if (item.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					break;
				}
			}
			return null;
		}
	}
}
