namespace Lens.Gameplay.UI;

public class PartTypeDataConfig
{
	public string rTrans { get; private set; }

	public int regionNum { get; private set; }

	public bool hasStyle { get; private set; }

	public int order { get; private set; }

	public string assetNameF { get; private set; }

	public string assetNameM { get; private set; }

	public PartTypeDataConfig(string rt, int regionNum, int order, bool hasStyle, string assetName)
	{
		rTrans = rt;
		this.regionNum = regionNum;
		this.order = order;
		this.hasStyle = hasStyle;
		assetNameF = ((rt == "HairTab") ? assetName : ("06" + assetName));
		assetNameM = ((rt == "HairTab") ? assetName : ("15" + assetName));
	}
}
