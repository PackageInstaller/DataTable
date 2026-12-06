using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHHOMPIBIFI
{
	private INKNCPAOFIM HNDLBOPIKLK;

	private readonly List<JHEPKEMFDEH> MAOHOFNBLIC = new List<JHEPKEMFDEH>();

	private readonly List<MJHJCPICCOD> MOLLBAIAKEA = new List<MJHJCPICCOD>();

	private GameObject FKPIOHEJEJI;

	private GameObject HCDJBFDDCEK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private Button MFOACPGPPMN;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform GNKBEFFADIE;

	private RectTransform KEHGLNKGCKO;

	private Animator KNLOEPNJDIK;

	public void MHEEICBDOEE()
	{
		if (HCDJBFDDCEK != null)
		{
			Object.Destroy(HCDJBFDDCEK);
			HCDJBFDDCEK = null;
		}
		if (FKPIOHEJEJI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(FKPIOHEJEJI);
			FKPIOHEJEJI = null;
		}
		foreach (MJHJCPICCOD item in MOLLBAIAKEA)
		{
			item.MHEEICBDOEE();
		}
		MOLLBAIAKEA.Clear();
	}

	[CompilerGenerated]
	private void NCHGKOHGDBP(GameObject PJIBLJBPEAO)
	{
		DLDGKFGCFBG();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void PKBKGFGNFBL(INKNCPAOFIM EEAAHFOAPGH)
	{
		HNDLBOPIKLK = EEAAHFOAPGH;
		foreach (uint item in LKPKEOCIFAI.EJPGAMENCMK.GetDataById(HNDLBOPIKLK.EKHBJHLEMNL).GICFPAGICGE)
		{
			MAOHOFNBLIC.Add(LKPKEOCIFAI.OJHCGNKKCCL.GetDataById(item));
		}
		FKPIOHEJEJI = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("CombatEX/" + HNDLBOPIKLK.OLBPLGGNIJM + ".prefab", MOAEJIFDJCF: false);
		HCDJBFDDCEK = Object.Instantiate(FKPIOHEJEJI, KEHGLNKGCKO);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(HNDLBOPIKLK.PDPCNIKKCKL);
		JLANDIPLNBF.text = JPKBLHJDOAI.MEKONCAOKFG(HNDLBOPIKLK.NCOOFCCCBOO);
		foreach (KeyValuePair<uint, uint> item2 in HNDLBOPIKLK.NCHHFGFICIE)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
			mJHJCPICCOD.OEFDOBHINHI(item2.Key, (int)item2.Value, 0L);
			MOLLBAIAKEA.Add(mJHJCPICCOD);
		}
		ButtonEventTriggerListener.GMBACJEEACH(MFOACPGPPMN.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DLDGKFGCFBG();
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void DLDGKFGCFBG()
	{
		MLHJJBCEHCP lCHDHKPOFMB = new MLHJJBCEHCP(HNDLBOPIKLK, MAOHOFNBLIC);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICombatEXLevelPanel, lCHDHKPOFMB);
	}

	public void OOBMAFNFHCM()
	{
		GNKBEFFADIE.gameObject.SetActive(AOGGAFGABJK());
		IIOABMACGMK.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTrans_RedPoint").gameObject.SetActive(Singleton<MNCPMBBNIBD>.Instance.FLGCEOHEMFD(HNDLBOPIKLK));
		if (AOGGAFGABJK())
		{
			foreach (MJHJCPICCOD item in MOLLBAIAKEA)
			{
				item.OEHACFHOMIH(CEBFNMDHFAA: true);
				item.LIECKMJFODD(JMIBAFKJDJF: false);
				Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(item.IGPGPFPFPKL().gameObject, item.JPCDKDEOKMG, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
			}
			return;
		}
		if (Singleton<MNCPMBBNIBD>.Instance.AJMLPPECDOJ(HNDLBOPIKLK))
		{
			foreach (MJHJCPICCOD item2 in MOLLBAIAKEA)
			{
				item2.OEHACFHOMIH(CEBFNMDHFAA: false);
				item2.LIECKMJFODD(JMIBAFKJDJF: true);
				item2.PPCLPDHBEPJ(KIEAGGMMEJB);
			}
			return;
		}
		foreach (MJHJCPICCOD item3 in MOLLBAIAKEA)
		{
			item3.OEHACFHOMIH(CEBFNMDHFAA: false);
			item3.LIECKMJFODD(JMIBAFKJDJF: false);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(item3.IGPGPFPFPKL().gameObject, item3.JPCDKDEOKMG, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		if (AEGBDPPNNHC)
		{
			PGCDLFJOLEL.JLMFMPLFJFL(Singleton<MNCPMBBNIBD>.Instance.MOJEFBLMNEP(HNDLBOPIKLK.BJHIGAPDGBP), 1);
			KNLOEPNJDIK.SetBool("Lock", value: true);
		}
		else
		{
			KNLOEPNJDIK.SetBool("Lock", value: false);
		}
	}

	private void KIEAGGMMEJB(MJHJCPICCOD KIJBNCELOOG)
	{
		KIJBNCELOOG.PPCLPDHBEPJ(null);
		Singleton<MNCPMBBNIBD>.Instance.KIEAGGMMEJB(HNDLBOPIKLK.BJHIGAPDGBP, (int errorCode) =>
		{
			if (errorCode.PDGJBGCPCDD())
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				Singleton<MessageSystemEx>.Instance.SendMessage(HCAAMFHNMPN.OnGetReward, null, null);
			}
		});
	}

	public bool AOGGAFGABJK()
	{
		return Singleton<MNCPMBBNIBD>.Instance.IAGNNPPCJEL(HNDLBOPIKLK.BJHIGAPDGBP);
	}

	public OHHOMPIBIFI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
