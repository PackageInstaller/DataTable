using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine.Chasm;

public static class ChasmHelper
{
	public static bool CheckNodeCompletedCond(this ConfigDataChasmNodeInfo _1, long _1, long _1, long _1)
	{
		if (_1.ChasmNodeOpenCond.Count == 0)
		{
			return true;
		}
		ChasmNodeInfoChasmNodeOpenCond chasmNodeInfoChasmNodeOpenCond = _1.ChasmNodeOpenCond.get_Item(0);
		return chasmNodeInfoChasmNodeOpenCond.OpenCondType switch
		{
			ChasmNodeOpenCondType.ChasmNodeOpenCondType_SystemPoint => _1 >= chasmNodeInfoChasmNodeOpenCond.P1, 
			ChasmNodeOpenCondType.ChasmNodeOpenCondType_TotalPoint => _1 >= chasmNodeInfoChasmNodeOpenCond.P1, 
			_ => false, 
		};
	}
}
