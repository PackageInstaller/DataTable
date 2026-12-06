using System.Collections.Generic;

public class AAADGGJANGO
{
	private GEDOJPFMCMG CBIJMMCFJHF;

	private List<OFGOLGMIBEG> OOHHBOOEFGD;

	private List<int> OANODFCOMPL = new List<int>();

	private List<int> EAJMPLAAACL = new List<int>();

	public List<OFGOLGMIBEG> BGFHJCLALAG => OOHHBOOEFGD;

	public AAADGGJANGO(GEDOJPFMCMG MJCGECFOFLP)
	{
		OOHHBOOEFGD = new List<OFGOLGMIBEG>();
		CBIJMMCFJHF = MJCGECFOFLP;
		HIFJHEGMBHF();
	}

	private void HIFJHEGMBHF()
	{
		OANODFCOMPL = new List<int>();
		EAJMPLAAACL = new List<int>();
		OOHHBOOEFGD.Clear();
		CICBDNJLIBA.LCKBDCGFPHC(CBIJMMCFJHF.LMBCPBEHLAE(), OANODFCOMPL);
		EAJMPLAAACL = FKMFKJHEBJL.IPPGDILDPGC(CBIJMMCFJHF.PCDAKFAEODG());
		if (OANODFCOMPL != null && OANODFCOMPL.Count > 0)
		{
			OFGOLGMIBEG item = default;
			foreach (int item3 in OANODFCOMPL)
			{
				item.BJHIGAPDGBP = item3;
				item.DLGPCKOHPFI = AMEELOFALDJ.Element;
				OOHHBOOEFGD.Add(item);
			}
		}
		if (EAJMPLAAACL == null || EAJMPLAAACL.Count <= 0)
		{
			return;
		}
		OFGOLGMIBEG item2 = default;
		foreach (int item4 in EAJMPLAAACL)
		{
			if (item4 != 0)
			{
				item2.BJHIGAPDGBP = item4;
				item2.DLGPCKOHPFI = AMEELOFALDJ.Weapon;
				OOHHBOOEFGD.Add(item2);
			}
		}
	}

	public void GGMBBFPLMHH(GEDOJPFMCMG IOJPEFJHEJM)
	{
		CBIJMMCFJHF = IOJPEFJHEJM;
		HIFJHEGMBHF();
	}
}
