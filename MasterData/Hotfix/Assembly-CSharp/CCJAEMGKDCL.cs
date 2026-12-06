using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CCJAEMGKDCL
{
	public struct HPOKIPBCJME
	{
		public uint DBPBCKCJNBE;
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animation IIELBLPBLKC;

	private Text IGALKHHMKNF;

	private void HMNMPANNJAG()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void EFLFJBFAGAF()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		AnimationWatcher.KDDFGHGBFJK(IIELBLPBLKC, HMNMPANNJAG);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(HPOKIPBCJME OGJOFFJOEAO)
	{
		IGALKHHMKNF.text = OGJOFFJOEAO.DBPBCKCJNBE.ToString();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public CCJAEMGKDCL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAni_Root");
		IGALKHHMKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InvestigationPoint");
	}
}
