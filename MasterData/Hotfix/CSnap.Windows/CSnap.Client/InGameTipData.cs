using cfg.client;

namespace CSnap.Client;

public class InGameTipData
{
	public int idx;

	public int tipsConfigId;

	public TipsConfig tipsConfig;

	public object[] paramData;

	public uint endFrame;

	public bool isPlay;

	public bool isOver;
}
