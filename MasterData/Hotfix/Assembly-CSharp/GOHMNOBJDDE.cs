using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOHMNOBJDDE
{
	private bool JJACHJOEOLD;

	private static readonly int MOMJPJODJGC = Animator.StringToHash("Selected");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KODCGDNPBPJ;

	private GFButton EIKEJBEIJJP;

	private Animator HJEIEOLKEDN;

	private RectTransform HFGHFMJGDEH;

	public GOHMNOBJDDE(Transform NMMILDIJDLE, Transform LFKLGBPNKOF, Transform IIFNEBFEMAN = null)
	{
		if (null == IIFNEBFEMAN)
		{
			IIFNEBFEMAN = Object.Instantiate(LFKLGBPNKOF, NMMILDIJDLE, worldPositionStays: false);
		}
		CABFAEFNFJI(IIFNEBFEMAN);
	}

	[CompilerGenerated]
	private void HNBPJMJBBMC(GameObject PJIBLJBPEAO)
	{
		GINGKKAFKPM();
	}

	private void EPINPGKKGAG(Transform FCMKJABEDAA, string GPALAOGNKJC, List<uint> GDFKNGDGPMK)
	{
		LuaBindingNew component = FCMKJABEDAA.GetComponent<LuaBindingNew>();
		Transform transform = component.GMBACJEEACH<Transform>("mTrans_Info");
		Transform lFKLGBPNKOF = component.GMBACJEEACH<Transform>("mTrans_Info1");
		component.GMBACJEEACH<Text>("mText_Title").text = GPALAOGNKJC;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int j = 0; j < GDFKNGDGPMK.Count; j++)
		{
			uint dONIJOKCEHD = GDFKNGDGPMK.get_Item(j);
			Transform iIFNEBFEMAN = null;
			if (transform.childCount > j)
			{
				iIFNEBFEMAN = transform.GetChild(j);
			}
			AJOKALPGKDE aJOKALPGKDE = new AJOKALPGKDE(transform, lFKLGBPNKOF, iIFNEBFEMAN);
			aJOKALPGKDE.AONJLCPNJDK(dONIJOKCEHD);
			aJOKALPGKDE.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void ANIDGCJGPFG()
	{
		HJEIEOLKEDN.SetBool(MOMJPJODJGC, !JJACHJOEOLD);
		IIOABMACGMK.GetChild(1).KJKHOEOBEPE(JJACHJOEOLD);
		IIOABMACGMK.GetChild(2).KJKHOEOBEPE(JJACHJOEOLD);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void GINGKKAFKPM()
	{
		JJACHJOEOLD = !JJACHJOEOLD;
		ANIDGCJGPFG();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KODCGDNPBPJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTittle");
		EIKEJBEIJJP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TopTitle");
		HJEIEOLKEDN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_TopTitle");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	public void JAFBHAPKPPP(int KPCMHDOHKKI, ONAFGOPJOGC MIAMLNCMEHO, PGJDCMEEDAG JEDKNGKDHFA)
	{
		JJACHJOEOLD = true;
		if (IIOABMACGMK.childCount < 3)
		{
			Object.Instantiate(HFGHFMJGDEH, IIOABMACGMK, worldPositionStays: false);
		}
		ANIDGCJGPFG();
		KODCGDNPBPJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(398121), KPCMHDOHKKI + 1);
		ButtonEventTriggerListener.GMBACJEEACH(EIKEJBEIJJP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			GINGKKAFKPM();
		};
		string gPALAOGNKJC = HOMJKCMHFCE.OEFJKLGKDEC(398104);
		EPINPGKKGAG(IIOABMACGMK.GetChild(1), gPALAOGNKJC, MIAMLNCMEHO.FGACGPHLKOD);
		string gPALAOGNKJC2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(398105), MIAMLNCMEHO.HAPGIMCMEOO);
		EPINPGKKGAG(IIOABMACGMK.GetChild(2), gPALAOGNKJC2, MIAMLNCMEHO.CPEGMHICFBN);
	}

	public void MHEEICBDOEE()
	{
	}
}
