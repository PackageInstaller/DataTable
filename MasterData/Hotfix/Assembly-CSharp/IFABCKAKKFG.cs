using System.Collections.Generic;

public class IFABCKAKKFG : global::HBIALFADHHH<GMMFOCLGFHO>, DNCIBNMFBAA, HCEJBJJELAC, GBGKODMIKAO
{
	private Dictionary<uint, IReadOnlyList<double>> PCDAGLBOOCE = new Dictionary<uint, IReadOnlyList<double>>(100);

	public float IANLOEEHLAD(uint HBHJPAJAFIH, int JFDBEBMJNEE)
	{
		float num = 0f;
		if (PCDAGLBOOCE.TryGetValue(HBHJPAJAFIH, out var value))
		{
			num = (float)value.get_Item(JFDBEBMJNEE);
		}
		if (num == 0f)
		{
			num = OEOECJDKKGM.LCHIKOHPDMJ.AEGDKGKFIEC();
		}
		return num;
	}

	public void MPEHMKBMIGM(List<FHOACECHAHK> IAJICCNPHAP, JPFPHPAMBKA MCFCFONAKIL)
	{
		JOLNKPIFMMJ.EAMGOEHBCKG(IAJICCNPHAP, out var OJOGFPJBHBF, out var KCGMBNDFIFH, out var BKGAKCHNKIM);
		foreach (KeyValuePair<uint, ABEJLANANON> item in OJOGFPJBHBF)
		{
			NLOOBNJEODE(new GMMFOCLGFHO(item.Value));
		}
		foreach (KeyValuePair<uint, FNKJIDMIGKP> item2 in KCGMBNDFIFH)
		{
			GMMFOCLGFHO mMOHFEEAEBN = new GMMFOCLGFHO(MCFCFONAKIL, item2.Value);
			KAJECDMOBLH(mMOHFEEAEBN, item2.Value.PPGIAPCPFCP);
		}
		foreach (KeyValuePair<uint, IReadOnlyList<double>> item3 in BKGAKCHNKIM)
		{
			PCDAGLBOOCE.Add(item3.Key, item3.Value);
		}
	}
}
