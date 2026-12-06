using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPEFIEDPMJP
{
	private bool JJACHJOEOLD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KODCGDNPBPJ;

	private GFButton EIKEJBEIJJP;

	private RectTransform ONAHKCACMHK;

	private RectTransform KLNMLLALOHJ;

	private Animator HJEIEOLKEDN;

	private Text MDPHBEDHNFI;

	private RectTransform HFGHFMJGDEH;

	private void NBEGJIJFEBJ(List<uint> HLBEEJFCCFL, HEDJCNKCCCK MPMNFCICPNM)
	{
		for (int i = 0; i < ONAHKCACMHK.childCount; i++)
		{
			ONAHKCACMHK.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int j = 0; j < HLBEEJFCCFL.Count; j++)
		{
			uint iMFCKLDDMND = HLBEEJFCCFL.get_Item(j);
			Transform iIFNEBFEMAN = null;
			if (ONAHKCACMHK.childCount > j)
			{
				iIFNEBFEMAN = ONAHKCACMHK.GetChild(j);
			}
			JFHENMMIEMO jFHENMMIEMO = new JFHENMMIEMO(ONAHKCACMHK, KLNMLLALOHJ, iIFNEBFEMAN);
			jFHENMMIEMO.AONJLCPNJDK(iMFCKLDDMND, MPMNFCICPNM);
			jFHENMMIEMO.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public MPEFIEDPMJP(Transform NMMILDIJDLE, Transform LFKLGBPNKOF, Transform IIFNEBFEMAN = null)
	{
		if (null == IIFNEBFEMAN)
		{
			IIFNEBFEMAN = Object.Instantiate(LFKLGBPNKOF, NMMILDIJDLE, worldPositionStays: false);
		}
		CABFAEFNFJI(IIFNEBFEMAN);
	}

	public void JAFBHAPKPPP(uint KPCMHDOHKKI, FDNIAPHOKEI GEGNGKAEBIN, HEDJCNKCCCK MPMNFCICPNM)
	{
		JJACHJOEOLD = true;
		ANIDGCJGPFG();
		if (KPCMHDOHKKI <= 2)
		{
			KODCGDNPBPJ.text = HOMJKCMHFCE.OEFJKLGKDEC((int)(251020 + KPCMHDOHKKI));
		}
		else
		{
			KODCGDNPBPJ.text = HOMJKCMHFCE.OEFJKLGKDEC((int)(251052 + KPCMHDOHKKI));
		}
		ButtonEventTriggerListener.GMBACJEEACH(EIKEJBEIJJP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			GINGKKAFKPM();
		};
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(251004, GEGNGKAEBIN.EGCOAJNHLFH);
		NBEGJIJFEBJ(GEGNGKAEBIN.CCCAPBJCJFE, MPMNFCICPNM);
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
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
		KLNMLLALOHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info1");
		HJEIEOLKEDN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_TopTitle");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void MGKALOHGGEE(GameObject PJIBLJBPEAO)
	{
		GINGKKAFKPM();
	}

	private void ANIDGCJGPFG()
	{
		HJEIEOLKEDN.SetBool("Selected", !JJACHJOEOLD);
		HFGHFMJGDEH.KJKHOEOBEPE(JJACHJOEOLD);
	}
}
