using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine.Chasm;

public static class ChasmHelper
{
	public static bool CheckNodeCompletedCond(this ConfigDataChasmNodeInfo p1, long p2, long p3, long p4)
	{
		if (p1.ChasmNodeOpenCond.Count == 0)
		{
			return true;
		}
		ChasmNodeInfoChasmNodeOpenCond chasmNodeInfoChasmNodeOpenCond = p1.ChasmNodeOpenCond.get_Item(0);
		return chasmNodeInfoChasmNodeOpenCond.OpenCondType switch
		{
			ChasmNodeOpenCondType.ChasmNodeOpenCondType_SystemPoint => p3 >= chasmNodeInfoChasmNodeOpenCond.P1, 
			ChasmNodeOpenCondType.ChasmNodeOpenCondType_TotalPoint => p2 >= chasmNodeInfoChasmNodeOpenCond.P1, 
			_ => false, 
		};
	}
}
