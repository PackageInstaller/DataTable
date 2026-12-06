using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HKIGLBNDGFE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private bool MHPOPKKHILL;

	private List<HNPPFPGFFLC> BINHHGBPFAD = new List<HNPPFPGFFLC>();

	private List<HNPPFPGFFLC> FNHNKMHAAAM = new List<HNPPFPGFFLC>();

	private List<HNPPFPGFFLC> CGOABBLADJN = new List<HNPPFPGFFLC>();

	private List<MJHJCPICCOD> GBPOJKBELCI = new List<MJHJCPICCOD>();

	private List<MJHJCPICCOD> LGFOCDBJOHL = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text PNDCIAEAIHM;

	private Button GDAFPBPJKPG;

	private GFButton HODGBGKGAPM;

	private Animator IIELBLPBLKC;

	private Animator BKLLGDHPMHG;

	private VirtualListEx KPPGCAKODOM;

	private VirtualListEx HEOBNCFCOBG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private ScrollListChild JDDFHDLEILD;

	private ScrollListChild MLABGDADPNB;

	private RectTransform FCAKPGMLIIC;

	public HKIGLBNDGFE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void HOLNGGADBOO()
	{
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
		Dictionary<int, uint> mNOHMJFLONP = new Dictionary<int, uint>();
		PKBHHGBHEAG.EJJLNKCOOKD(dictionary, mNOHMJFLONP);
		if (dictionary.Count > 0)
		{
			PKBHHGBHEAG.BIKEAGGNKOO = PNNKLEKEGNE.BpOneKey;
			LPNFGIFOKLH.FCILEIKPBAI fCILEIKPBAI = new LPNFGIFOKLH.FCILEIKPBAI
			{
				JGADINCEKHB = new List<LPNFGIFOKLH.FDENLHEFCDH>()
			};
			foreach (KeyValuePair<int, uint> item2 in dictionary)
			{
				LPNFGIFOKLH.FDENLHEFCDH item = new LPNFGIFOKLH.FDENLHEFCDH
				{
					HFECNFHCGGM = item2.Value,
					BAGOAGCKDPI = true,
					CBLHHMLLKCE = item2.Key
				};
				fCILEIKPBAI.JGADINCEKHB.Add(item);
			}
			fCILEIKPBAI.EKNGGLBKLLF = CNDEDCDMLAG.MPOCKPGKCOG;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonRewardBoxDialog, fCILEIKPBAI);
		}
		else
		{
			Singleton<CNDEDCDMLAG>.Instance.PFLNGHNENDM(Singleton<CNDEDCDMLAG>.Instance.OCJNIGJJBJF, 0u, HBDLCJFLECG.GetTypeAll);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private void OHOFNONJEPE()
	{
		int num = 0;
		for (int i = 0; i < CGOABBLADJN.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (i >= GBPOJKBELCI.Count)
			{
				mJHJCPICCOD = new MJHJCPICCOD(JDDFHDLEILD.transform, OCGOGGDCOFE: true);
				GBPOJKBELCI.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = GBPOJKBELCI.get_Item(i);
			}
			mJHJCPICCOD.OEFDOBHINHI((uint)CGOABBLADJN.get_Item(i).HFECNFHCGGM, CGOABBLADJN.get_Item(i).MBDABOECGJH, 0L);
			num++;
			bool jMIBAFKJDJF = HOMJKCMHFCE.OMFPOKKFHHO(CGOABBLADJN.get_Item(i).HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
			mJHJCPICCOD.EMEKLHGJJBL(jMIBAFKJDJF);
		}
		for (int j = 0; j < BINHHGBPFAD.Count; j++)
		{
			MJHJCPICCOD mJHJCPICCOD2;
			if (num + j >= GBPOJKBELCI.Count)
			{
				mJHJCPICCOD2 = new MJHJCPICCOD(JDDFHDLEILD.transform, OCGOGGDCOFE: true);
				GBPOJKBELCI.Add(mJHJCPICCOD2);
			}
			else
			{
				mJHJCPICCOD2 = GBPOJKBELCI.get_Item(num + j);
			}
			mJHJCPICCOD2.OEFDOBHINHI((uint)BINHHGBPFAD.get_Item(j).HFECNFHCGGM, BINHHGBPFAD.get_Item(j).MBDABOECGJH, 0L);
			num++;
			bool jMIBAFKJDJF2 = HOMJKCMHFCE.OMFPOKKFHHO(BINHHGBPFAD.get_Item(j).HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
			mJHJCPICCOD2.EMEKLHGJJBL(jMIBAFKJDJF2);
		}
		for (int k = 0; k < FNHNKMHAAAM.Count; k++)
		{
			MJHJCPICCOD mJHJCPICCOD3;
			if (k >= LGFOCDBJOHL.Count)
			{
				mJHJCPICCOD3 = ((!MHPOPKKHILL) ? new MJHJCPICCOD(JDDFHDLEILD.transform, OCGOGGDCOFE: true) : new MJHJCPICCOD(MLABGDADPNB.transform, OCGOGGDCOFE: true));
				LGFOCDBJOHL.Add(mJHJCPICCOD3);
			}
			else
			{
				mJHJCPICCOD3 = LGFOCDBJOHL.get_Item(num);
			}
			mJHJCPICCOD3.OEFDOBHINHI((uint)FNHNKMHAAAM.get_Item(k).HFECNFHCGGM, FNHNKMHAAAM.get_Item(k).MBDABOECGJH, 0L);
			bool jMIBAFKJDJF3 = HOMJKCMHFCE.OMFPOKKFHHO(FNHNKMHAAAM.get_Item(k).HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
			mJHJCPICCOD3.EMEKLHGJJBL(jMIBAFKJDJF3);
		}
	}

	private void NHLOMINDDPJ(GameObject PJIBLJBPEAO)
	{
		HOLNGGADBOO();
	}

	private void HOHIFCAPLGA(List<HNPPFPGFFLC> NMLMPFEBAHA, uint KOKKEMABOMA, uint KKNJLNOCKJM)
	{
		int num = 0;
		for (int i = 0; i < NMLMPFEBAHA.Count; i++)
		{
			if (NMLMPFEBAHA.get_Item(i).HFECNFHCGGM == KOKKEMABOMA)
			{
				num = NMLMPFEBAHA.get_Item(i).MBDABOECGJH;
				NMLMPFEBAHA.get_Item(i).MBDABOECGJH = (int)(num + KKNJLNOCKJM);
			}
		}
		if (num == 0)
		{
			NMLMPFEBAHA.Add(new HNPPFPGFFLC
			{
				HFECNFHCGGM = (int)KOKKEMABOMA,
				MBDABOECGJH = (int)KKNJLNOCKJM
			});
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HODGBGKGAPM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Unlock");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		BKLLGDHPMHG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Unlock");
		KPPGCAKODOM = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVList_GrpLvUpRewardList");
		HEOBNCFCOBG = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVList_GrpPaidRewardList");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		MLABGDADPNB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content1");
		FCAKPGMLIIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PaidRewardRoot");
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void LBAOLIPKPGO(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRegressBpUnlockDialog);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = NHLOMINDDPJ;
		MHCKECCEIAH.DCCGIKDBLPO(HODGBGKGAPM).onClick = LBAOLIPKPGO;
		PNDCIAEAIHM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192034), Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB);
		JPNFKMCHMOO();
		OHOFNONJEPE();
	}

	private void JPNFKMCHMOO()
	{
		OEGLCICNAOB oEGLCICNAOB = Singleton<CNDEDCDMLAG>.Instance.OCJNIGJJBJF;
		MHPOPKKHILL = oEGLCICNAOB == OEGLCICNAOB.Normal;
		for (uint num = Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB; num >= 1; num--)
		{
			if (Singleton<CNDEDCDMLAG>.Instance.JFOHCHJKKKG(BPLAIKECKJD: true, num))
			{
				OKHABBCCACK dataById = LKPKEOCIFAI.CGOIELNFHFL.GetDataById(Singleton<CNDEDCDMLAG>.Instance.KLKFILKBPDC * 1000 + num, ignoreEmpty: true);
				if (dataById != null)
				{
					foreach (KeyValuePair<uint, uint> item in dataById.INIJCFJPPFG)
					{
						HOHIFCAPLGA(BINHHGBPFAD, item.Key, item.Value);
					}
				}
			}
			if (Singleton<CNDEDCDMLAG>.Instance.JFOHCHJKKKG(BPLAIKECKJD: false, num))
			{
				OKHABBCCACK dataById2 = LKPKEOCIFAI.CGOIELNFHFL.GetDataById(Singleton<CNDEDCDMLAG>.Instance.KLKFILKBPDC * 1000 + num, ignoreEmpty: true);
				if (dataById2 != null)
				{
					foreach (KeyValuePair<uint, uint> item2 in dataById2.LCMNOPGILLF)
					{
						HOHIFCAPLGA(FNHNKMHAAAM, item2.Key, item2.Value);
					}
				}
			}
		}
		int num2 = (int)Mathf.Floor((float)Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA * 1f / (float)Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH);
		if (num2 >= 1)
		{
			foreach (KeyValuePair<uint, uint> item3 in Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.MHCMBJDGLPF)
			{
				HOHIFCAPLGA(CGOABBLADJN, item3.Key, (uint)(item3.Value * num2));
			}
			PNDCIAEAIHM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192079), Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA);
		}
		FCAKPGMLIIC.gameObject.JMHGAPHAOEO(MHPOPKKHILL);
	}
}
