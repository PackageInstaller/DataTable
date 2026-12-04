namespace CSnap.Client;

public class BPTaskTabData : CommonTabData
{
	public int actId;

	public BPTaskTabData(int index, ulong titleId, int iconId = -1)
		: base(index, titleId, iconId)
	{
	}
}
