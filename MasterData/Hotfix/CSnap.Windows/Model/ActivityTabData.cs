using CSnap.Client;

namespace Model;

public class ActivityTabData : CommonTabData
{
	public int actId;

	public int mouldPlayIndex;

	public void SetActData(int actId)
	{
		this.actId = actId;
	}

	public void SetActData(int actId, int mouldPlayIndex)
	{
		this.actId = actId;
		this.mouldPlayIndex = mouldPlayIndex;
	}

	public ActivityTabData(int index, ulong titleId, int iconId = -1, int cfgid = 0)
	{
		base.index = index;
		titleTxt = titleId;
		base.iconId = iconId;
		cfgId = cfgid;
	}
}
