using CfgTable;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class UIN_OneItemGet : UIN_OneItem
{
	public bool Show(ItemShowPOD pod)
	{
		if (pod == null)
		{
			return false;
		}
		CfgItem cfg = TableCenter.item.Get(pod.cid);
		if (!Show(cfg))
		{
			return false;
		}
		SetCount(pod.num, isActive: true);
		return true;
	}
}
