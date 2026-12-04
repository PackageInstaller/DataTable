using CSnap.UIFramework;
using cfg.client;

namespace CSnap.Client;

public class BroadCastTraceData : IParameterData
{
	public int tipsConfigId;

	public int state;

	public TipsConfig tbTipConfig;

	public int time;

	public int iParam1;

	public uint uiParam1;

	public object[] userData;

	public int audioIdx;
}
