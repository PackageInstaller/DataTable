using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KPBACEGLIKD : EHKDLBMHLFP
{
	private uint JDELLKJPCJH;

	private long DFENLGALDEA;

	private uint BFOHDBDONAK;

	private int KFMKBPHHLDB;

	private CIIBKOIIONJ FIPFLGBAFEC;

	private List<CIIBKOIIONJ> HGKJJODBDFJ = new List<CIIBKOIIONJ>();

	private List<uint> GOFEHDHDGLO = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild LLKJNOPPFOK;

	private ScrollListChild BNDIALGGEMJ;

	private Button AHPKDCHMMLK;

	private SuperGridScrollerController CMKMNMPAKDE;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CCKIFCANLOO();
		FCLHDLIDHAN();
		MODICEEOPPK();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public KPBACEGLIKD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			EEMGOEADEHD eEMGOEADEHD = (EEMGOEADEHD)BLBAOLKJKLI.CEGOMBCLFEM;
			JDELLKJPCJH = eEMGOEADEHD.HADLJHNHFNC;
			DFENLGALDEA = eEMGOEADEHD.ONICPOLHFEP;
			KFMKBPHHLDB = eEMGOEADEHD.IFOOHGMBOJB;
		}
	}

	private void FCLHDLIDHAN()
	{
		GOFEHDHDGLO.Clear();
	}

	private void MDEOHDGLICJ()
	{
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
	}

	private void MKDPDNKBCNM()
	{
		AHPKDCHMMLK.gameObject.SetActive(Singleton<JEFAJDDPMFO>.Instance.OLIKIAHLAEB(BFOHDBDONAK, out var _));
	}

	private void LLAGMMBPLNF()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NILAKOEJPDC.GetDataById(JDELLKJPCJH).NIGNAOPNOIE;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			CIIBKOIIONJ cIIBKOIIONJ = new CIIBKOIIONJ(LLKJNOPPFOK.GHHMGPGKEBD());
			OHBBGEIKFKE dataById = LKPKEOCIFAI.KENICLHIHPO.GetDataById(num);
			cIIBKOIIONJ.PKBKGFGNFBL(num, JPKBLHJDOAI.MEKONCAOKFG(dataById.DPFGPFKGCJO), i, NBMAJOAFAGO);
			HGKJJODBDFJ.Add(cIIBKOIIONJ);
		}
	}

	protected override long DMOHGDOLALP()
	{
		return DFENLGALDEA;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		LLKJNOPPFOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tab");
		BNDIALGGEMJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Mission");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
	}

	private void MODICEEOPPK()
	{
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
	}

	private void LONFKADMIAH(int LMOJOLOLOCJ, LoopGridViewItem MHKAFCPGLBK)
	{
		uint iHCHOJFOAAJ = GOFEHDHDGLO.get_Item(LMOJOLOLOCJ);
		MPEKJJEANNN mPEKJJEANNN = (MPEKJJEANNN)MHKAFCPGLBK.DMLAAAJAFLL;
		mPEKJJEANNN.PKBKGFGNFBL(iHCHOJFOAAJ);
		mPEKJJEANNN.JMBIMIDECAE(GIHDLJJCEOL);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CCKIFCANLOO()
	{
		for (int i = 0; i < HGKJJODBDFJ.Count; i++)
		{
			HGKJJODBDFJ.get_Item(i).MHEEICBDOEE();
		}
		HGKJJODBDFJ.Clear();
	}

	[CompilerGenerated]
	private void CJDNPEMFPBD(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != -1000001)
		{
			return;
		}
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			if (!(MLLNNPOCEDM == null))
			{
				for (int i = 0; i < HGKJJODBDFJ.Count; i++)
				{
					HGKJJODBDFJ.get_Item(i).OJHGAFLCGFF();
				}
				CMKMNMPAKDE.OOBMAFNFHCM();
				MKDPDNKBCNM();
			}
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		Singleton<JEFAJDDPMFO>.Instance.OLIKIAHLAEB(BFOHDBDONAK, out var HNPMAKOFEGO);
		AMKPMKJCBOL(HNPMAKOFEGO);
	}

	private void GIHDLJJCEOL(uint CALAGKJPPDG)
	{
		List<uint> bLPPMOENDDC = new List<uint> { CALAGKJPPDG };
		AMKPMKJCBOL(bLPPMOENDDC);
	}

	private void GPHNFJHIPEF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CBFEHLMNHLO()
	{
		if (HGKJJODBDFJ.Count > 0)
		{
			if (KFMKBPHHLDB >= 0 && KFMKBPHHLDB < HGKJJODBDFJ.Count)
			{
				FIPFLGBAFEC = HGKJJODBDFJ.get_Item(KFMKBPHHLDB);
			}
			else
			{
				FIPFLGBAFEC = HGKJJODBDFJ.get_Item(0);
			}
			FIPFLGBAFEC.IEBLDFNOPHO();
			FIPFLGBAFEC.NKKEJDKGIKJ(BBIDFCCAKMM: true);
			BFOHDBDONAK = FIPFLGBAFEC.CIILIDMFNII();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MDEOHDGLICJ();
		OJEBPCEDGBL();
		LLAGMMBPLNF();
		CBFEHLMNHLO();
	}

	private void AMKPMKJCBOL(List<uint> BLPPMOENDDC)
	{
		if (BLPPMOENDDC.Count <= 0 || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<JEFAJDDPMFO>.Instance.AMKPMKJCBOL(BLPPMOENDDC, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					if (!(MLLNNPOCEDM == null))
					{
						for (int i = 0; i < HGKJJODBDFJ.Count; i++)
						{
							HGKJJODBDFJ.get_Item(i).OJHGAFLCGFF();
						}
						CMKMNMPAKDE.OOBMAFNFHCM();
						MKDPDNKBCNM();
					}
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = FHFNGGGOEKD;
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		MPEKJJEANNN iMBDBDFDNLH = new MPEKJJEANNN(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void NBMAJOAFAGO(int JFDBEBMJNEE)
	{
		FCLHDLIDHAN();
		if (FIPFLGBAFEC != null)
		{
			FIPFLGBAFEC.NKKEJDKGIKJ(BBIDFCCAKMM: false);
		}
		FIPFLGBAFEC = HGKJJODBDFJ.get_Item(JFDBEBMJNEE);
		FIPFLGBAFEC.NKKEJDKGIKJ(BBIDFCCAKMM: true);
		BFOHDBDONAK = FIPFLGBAFEC.CIILIDMFNII();
		BNACCIHFDLJ(BFOHDBDONAK);
		CMKMNMPAKDE.NDHGHLJMJKB = GOFEHDHDGLO.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		MKDPDNKBCNM();
	}

	[CompilerGenerated]
	private void HGKAPMCECGK()
	{
		if (!(MLLNNPOCEDM == null))
		{
			for (int i = 0; i < HGKJJODBDFJ.Count; i++)
			{
				HGKJJODBDFJ.get_Item(i).OJHGAFLCGFF();
			}
			CMKMNMPAKDE.OOBMAFNFHCM();
			MKDPDNKBCNM();
		}
	}

	private void BNACCIHFDLJ(uint DONIJOKCEHD)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IOCGABHBCNG.GetDataById(DONIJOKCEHD).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint item = repeatedField[i];
			GOFEHDHDGLO.Add(item);
		}
	}
}
