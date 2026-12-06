using System.Collections.Generic;

[AKKEFECJKHH]
internal class MNPPFIFMLKF : MHENBDMLMAE
{
	public Dictionary<uint, FFODADNBDCG> GIKJOGBIHOC = new Dictionary<uint, FFODADNBDCG>();

	public List<JEEHGJACPBC> JMEPELCAFGL = new List<JEEHGJACPBC>();

	public Dictionary<uint, ENOMOPKDNHL> ALCANHHMILH = new Dictionary<uint, ENOMOPKDNHL>();

	public Dictionary<uint, ALBENMPKFAH> KDBMDEKPCEF = new Dictionary<uint, ALBENMPKFAH>();

	public Dictionary<uint, List<DBKEBCOMBHH>> JIHHOFBPGPC = new Dictionary<uint, List<DBKEBCOMBHH>>();

	public Dictionary<int, DHHIMADFAGO> AFAIMIINNAE = new Dictionary<int, DHHIMADFAGO>();

	public Dictionary<int, CMNJMPFNKHI> LGIJGJHKALF = new Dictionary<int, CMNJMPFNKHI>();

	public bool GFPJPBIDHMH;

	public List<uint> ILEMBCNCPNE = new List<uint>();

	public List<uint> ENJJHGOCPOL = new List<uint>();

	public Dictionary<uint, List<uint>> LEABFFPELGB = new Dictionary<uint, List<uint>>();

	public void Clear()
	{
		GIKJOGBIHOC.Clear();
		JMEPELCAFGL.Clear();
		ALCANHHMILH.Clear();
		KDBMDEKPCEF.Clear();
		AFAIMIINNAE.Clear();
		LGIJGJHKALF.Clear();
		ILEMBCNCPNE.Clear();
		foreach (KeyValuePair<uint, List<DBKEBCOMBHH>> item in JIHHOFBPGPC)
		{
			item.Value.Clear();
		}
		JIHHOFBPGPC.Clear();
		GFPJPBIDHMH = false;
		ENJJHGOCPOL.Clear();
		LEABFFPELGB.Clear();
	}
}
