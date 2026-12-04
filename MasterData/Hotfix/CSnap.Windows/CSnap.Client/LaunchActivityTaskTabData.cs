namespace CSnap.Client;

public class LaunchActivityTaskTabData : CommonTabData
{
	public int actId;

	public LaunchActivityTaskTabData(int index, ulong titleId, int iconId = -1)
		: base(index, titleId, iconId)
	{
	}
}
