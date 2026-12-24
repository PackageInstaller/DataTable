namespace VGame.YIUI.PreBattleSystemProgress
{
	public class YIUI_PreBattleSystemProgressComponent : Entity, IAwake, IDestroy
	{
		private List<int> _itemStatus;

		public List<int> ItemStatus
		{
			get
			{
				int num = 2;
				List<int> result = default;
				while (true)
				{
					List<int> list;
					switch (num)
					{
					case 1:
					{
						List<int> list2 = new List<int>
						{
							ExprUtility.Multiply((-1691519837), (0)),
							ExprUtility.Multiply((-1691519837), (0)),
							ExprUtility.Multiply((-1691519837), (0)),
							0,
							0,
							ExprUtility.Multiply((-1691519837), (0))
						};
						List<int> list3 = list2;
						_itemStatus = list2;
						list = list3;
						goto IL_00db;
					}
					default:
						list = _itemStatus;
						if (list == null)
						{
							result = list;
							num = 1;
							break;
						}
						goto IL_00db;
					case 0:
						{
							return result;
						}
						IL_00db:
						result = list;
						num = 0;
						break;
					}
				}
			}
		}
	}
}
