using UnityEngine;

public class NMALJOGBDLG : ALMIDPEKNDB
{
	private BLLPPACJLHH CJOKJMGDBHP;

	private int IBOMAPIMPFG;

	private int LJMDMEJBEKI;

	private DebugTestSmallGrid KFBNGFBHJJN;

	private Transform NMMILDIJDLE;

	protected override void MHEEICBDOEE()
	{
		KFBNGFBHJJN = null;
		NMMILDIJDLE = null;
	}

	public void ANNJIIBNGBM(int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		IBOMAPIMPFG = MDLJCPCEJCM;
		LJMDMEJBEKI = JNMGEKPDOCF;
	}

	public void OOBMAFNFHCM()
	{
		KFBNGFBHJJN?.ANNJIIBNGBM(IBOMAPIMPFG, LJMDMEJBEKI, CJOKJMGDBHP);
	}

	protected override void CPEILANIBLM(GameObject LLJMDMEOLKJ)
	{
		LLJMDMEOLKJ.transform.parent = NMMILDIJDLE;
		LLJMDMEOLKJ.gameObject.SetActive(value: true);
		KFBNGFBHJJN = LLJMDMEOLKJ.GetComponent<DebugTestSmallGrid>();
		KFBNGFBHJJN.ANNJIIBNGBM(IBOMAPIMPFG, LJMDMEJBEKI, CJOKJMGDBHP);
	}

	public NMALJOGBDLG()
	{
		BEDLNMOFOIA = "Assets/ArtsResource/DarkSpace/prefab/DebugAssets/DzTestSmallGrid.prefab";
	}

	public void GHIJLOBDMGE(BLLPPACJLHH PLBJLNMMDCI, Transform FCCAIMEGIKH)
	{
		CJOKJMGDBHP = PLBJLNMMDCI;
		NMMILDIJDLE = FCCAIMEGIKH;
		CBBBACEDFIK();
	}
}
