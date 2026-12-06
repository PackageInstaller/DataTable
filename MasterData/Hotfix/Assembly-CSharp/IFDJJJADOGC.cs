using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IFDJJJADOGC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint FGPLKPDODEB;

	private long DCAPNIDPBNK;

	private long ODAHENDGBND;

	private readonly List<GEBJCEIANIH> HELOOIAINKK = new List<GEBJCEIANIH>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Animator KNLOEPNJDIK;

	private void FNDPOPNPFMI(LoopGridViewItem FJBGLHBOJJI)
	{
		PFPNIOLHBFH iMBDBDFDNLH = new PFPNIOLHBFH(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void OOBMAFNFHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void NGOGNOKEMDK()
	{
		string fGEANDDHBBM = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(64L).NHIJNFCHPLL);
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(3300127);
		MessageBox.FJCKNDEFDKB(fGEANDDHBBM, fCMKJABEDAA, null, (object obj) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}, ONFDAMPJGNA: true, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	private void PJCKJGLAEDP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AKGDNFPHLID(JMIBAFKJDJF: false);
	}

	protected override void HEIOIBOCHLK()
	{
	}

	[CompilerGenerated]
	private void FCHHKKICFOG(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO.PDGJBGCPCDD())
		{
			KNEOGMJJKMF(Singleton<JMFPODHBGBC>.Instance.OPCKGEOCIDD());
		}
	}

	private void KNEOGMJJKMF(uint OAENJCJJELG)
	{
		FGPLKPDODEB = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG).JJJJFNFNCAI.First();
		DCAPNIDPBNK = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG).INGKKACELNO;
		ODAHENDGBND = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG).ONICPOLHFEP;
		List<Color> colorList = MLLNNPOCEDM.GetComponentInChildren<TestColor>(includeInactive: true).colorList;
		int num = 0;
		foreach (uint item in LKPKEOCIFAI.ENOJLJJCLIK.GetDataById(FGPLKPDODEB).FCCAHKPPJDL)
		{
			HELOOIAINKK.Add(new GEBJCEIANIH(item, DCAPNIDPBNK));
			if (num < colorList.Count)
			{
				Singleton<JMFPODHBGBC>.Instance.GPAHFGCPCKK(item, colorList.get_Item(num));
				num++;
			}
		}
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ONDNFIIFLAJ();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EOEFCKDNDBN.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KPOGOABHMPI();
		};
		ButtonEventTriggerListener.GMBACJEEACH(CNIINIAEBBJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KFKKOJBDCNC();
		};
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.TaskStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.RewardStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.ChapterPanelClosed, ECMPHAGNCMN);
		Singleton<MessageSystemEx>.Instance.AddListener(GHJFOOCMCDJ.BattleDialogOpen, PJCKJGLAEDP);
		JMNKAHAFJKC(ODAHENDGBND - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), (object BPNAMLNEDMJ) =>
		{
			NGOGNOKEMDK();
		});
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
		CMKMNMPAKDE.FHFAPLPACHG(HELOOIAINKK.Count);
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void ECMPHAGNCMN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KNLOEPNJDIK.ResetTrigger("List_FadeIn");
		KNLOEPNJDIK.SetTrigger("List_FadeOut");
		foreach (LoopGridViewItem item in CMKMNMPAKDE.MPMPDFCPKKC())
		{
			PFPNIOLHBFH pFPNIOLHBFH = (PFPNIOLHBFH)item.DMLAAAJAFLL;
			pFPNIOLHBFH.EHMDJBPDNHP("FadeIn");
			pFPNIOLHBFH.CIAEDPEJOJI("FadeOut");
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override void HEKGDJBHLCE()
	{
		AKGDNFPHLID(JMIBAFKJDJF: true);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		HELOOIAINKK.Clear();
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.TaskStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.RewardStatusChanged, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.ChapterPanelClosed, ECMPHAGNCMN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GHJFOOCMCDJ.BattleDialogOpen, PJCKJGLAEDP);
	}

	[CompilerGenerated]
	private void MDIFIOFKKAJ(GameObject PJIBLJBPEAO)
	{
		ONDNFIIFLAJ();
	}

	private void KPOGOABHMPI()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void AKGDNFPHLID(bool JMIBAFKJDJF)
	{
		if (JMIBAFKJDJF)
		{
			KNLOEPNJDIK.ResetTrigger("List_FadeOut");
			KNLOEPNJDIK.SetTrigger("List_FadeIn");
			foreach (LoopGridViewItem item in CMKMNMPAKDE.MPMPDFCPKKC())
			{
				PFPNIOLHBFH pFPNIOLHBFH = (PFPNIOLHBFH)item.DMLAAAJAFLL;
				pFPNIOLHBFH.EHMDJBPDNHP("FadeOut");
				pFPNIOLHBFH.CIAEDPEJOJI("FadeIn");
			}
		}
		else
		{
			KNLOEPNJDIK.ResetTrigger("List_FadeIn");
			KNLOEPNJDIK.SetTrigger("List_FadeOut");
		}
		CMKMNMPAKDE.gameObject.SetActive(JMIBAFKJDJF);
	}

	private void ONDNFIIFLAJ()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void HAJJLIHCDNK(GameObject PJIBLJBPEAO)
	{
		KPOGOABHMPI();
	}

	private void KFKKOJBDCNC()
	{
		CPCHHGOFGPK.DFPNIAJFIDH(88);
	}

	[CompilerGenerated]
	private void NPCIHABGOAL(object BPNAMLNEDMJ)
	{
		NGOGNOKEMDK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		uint num = Singleton<JMFPODHBGBC>.Instance.OPCKGEOCIDD();
		if (num == 0)
		{
			Singleton<JMFPODHBGBC>.Instance.CFFOIAHKENB((int JENJHNLHGFO) =>
			{
				if (JENJHNLHGFO.PDGJBGCPCDD())
				{
					KNEOGMJJKMF(Singleton<JMFPODHBGBC>.Instance.OPCKGEOCIDD());
				}
			});
		}
		else
		{
			KNEOGMJJKMF(num);
		}
	}

	[CompilerGenerated]
	private void ENBLECPGIJG(GameObject PJIBLJBPEAO)
	{
		KFKKOJBDCNC();
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		((PFPNIOLHBFH)FJBGLHBOJJI.DMLAAAJAFLL).AGBIEHDPONB(HELOOIAINKK.get_Item(JFDBEBMJNEE));
	}

	public IFDJJJADOGC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}
}
