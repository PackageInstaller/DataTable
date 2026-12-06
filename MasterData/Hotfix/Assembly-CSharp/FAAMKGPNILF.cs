using System.Collections.Generic;

public class FAAMKGPNILF
{
	private Dictionary<int, DLMHLIPNFLC> JCKOLHIHHID = new Dictionary<int, DLMHLIPNFLC>();

	public int ENKNGDHMLHD(uint PFOFOFKENKO, out bool HCBCKKLFLBA)
	{
		int result = 0;
		HCBCKKLFLBA = false;
		HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(PFOFOFKENKO);
		if (hOOKCBGHHLC != null)
		{
			foreach (KeyValuePair<int, DLMHLIPNFLC> item in JCKOLHIHHID)
			{
				if ((item.Value.ODOFLNLEEJO == PFOFOFKENKO || item.Value.CKANBPFNOLO == (int)hOOKCBGHHLC.FNGNHJPJPJA || (item.Value.GKEKLBEPFOE & hOOKCBGHHLC.LCHEENAAGGA) != 0) && (!HCBCKKLFLBA || item.Value.EDPMNHMFJKE))
				{
					result = item.Value.HIKHCJAHPLN;
					HCBCKKLFLBA = item.Value.EDPMNHMFJKE;
				}
			}
		}
		return result;
	}
}
