using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JCOGPNGFLLA
{
	private Transform KMJIHGABOMM;

	private LuaBindingNew CHGDHFKLIFB;

	public Animator OKFLJFIDGIM;

	public Text FCHCNDAIAKP;

	public JCOGPNGFLLA(Transform KMJIHGABOMM)
	{
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		this.KMJIHGABOMM = KMJIHGABOMM;
		OKFLJFIDGIM = BJELBPNBMGF.HFDJAMHIMAA<Animator>(CHGDHFKLIFB.JOKJKBCBJAG("m_Animator") as Transform);
		FCHCNDAIAKP = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("m_InfoText") as Transform);
	}
}
