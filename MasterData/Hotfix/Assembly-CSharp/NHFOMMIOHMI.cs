using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NHFOMMIOHMI
{
	private Transform HOODHEPCCMM;

	private Transform MLHAOKECLEE;

	private ScrollListChild ODBIDBKPEJG;

	private Text JLANDIPLNBF;

	private Animator KNLOEPNJDIK;

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		HOODHEPCCMM.gameObject.KLCJCELOAKB(JLDANEKNAAH);
	}

	public void OGGCIBGBFGL(string EFBNCCHMFCE)
	{
		JLANDIPLNBF.text = EFBNCCHMFCE;
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(HOODHEPCCMM.gameObject);
	}

	public void EPABFMENDJL(bool CEDIIINDDMP)
	{
		KNLOEPNJDIK.SetBool("Finish", CEDIIINDDMP);
	}

	public NHFOMMIOHMI(Transform IIHMKDNGOAA)
	{
		HOODHEPCCMM = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ODBIDBKPEJG = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Info");
		MLHAOKECLEE = ODBIDBKPEJG.GHHMGPGKEBD();
		component = MLHAOKECLEE.GetComponent<LuaBindingNew>();
		JLANDIPLNBF = component.GMBACJEEACH<Text>("mText_Description");
		KNLOEPNJDIK = component.GMBACJEEACH<Animator>("mAnimator_Root");
	}
}
