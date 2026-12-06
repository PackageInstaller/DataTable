using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JFGHMHGKCKD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<GIKJMJEKJGH> IJPJFKGKJDJ = new List<GIKJMJEKJGH>();

	private List<uint> AIBOALDMOBG = new List<uint>();

	private NNEOCBHOGND KCLFMBKIAKP;

	private NNEOCBHOGND FNDDDDPBIBI;

	private NNEOCBHOGND GGEFHMKMADG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button EOEFCKDNDBN;

	private ScrollListChild PKLDIJLOHMI;

	private Button HOIMNAEEHHG;

	private Button MHHPOAJOIHF;

	private Button BPPDIOAPJOG;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		PKLDIJLOHMI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_MerchantList");
		HOIMNAEEHHG = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_GoodsMaxCount");
		MHHPOAJOIHF = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_MaxDiscount");
		BPPDIOAPJOG = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_EventPossibility");
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = MCLMDBMMILG;
	}

	public JFGHMHGKCKD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = true;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		for (int i = 0; i < IJPJFKGKJDJ.Count; i++)
		{
			IJPJFKGKJDJ.get_Item(i).MHEEICBDOEE();
		}
		IJPJFKGKJDJ.Clear();
		PKLDIJLOHMI.PNIJEOPHBEE();
		base.FALCDMCOLAO();
	}

	private void PLPCEDGMCEH()
	{
		long count = LKPKEOCIFAI.GBAKKJLPGPN.Count;
		AIBOALDMOBG.Clear();
		for (int i = 0; i < count; i++)
		{
			OHDGMEALJJP dataByIndex = LKPKEOCIFAI.GBAKKJLPGPN.GetDataByIndex(i);
			GIKJMJEKJGH gIKJMJEKJGH;
			if (i < IJPJFKGKJDJ.Count)
			{
				gIKJMJEKJGH = IJPJFKGKJDJ.get_Item(i);
			}
			else
			{
				gIKJMJEKJGH = new GIKJMJEKJGH(PKLDIJLOHMI.JBJILGPFMHJ());
				gIKJMJEKJGH.BIAOPJMJOEO(FCONFHNLGOP);
			}
			gIKJMJEKJGH.PKBKGFGNFBL(dataByIndex);
			if (Singleton<KILCFJOMFKF>.Instance.ELMGPJIFNHD(dataByIndex.IHCHOJFOAAJ))
			{
				AIBOALDMOBG.Add(dataByIndex.IHCHOJFOAAJ);
				gIKJMJEKJGH.OKDGDDLGOAH(OLNJLCGMCGL: false);
				gIKJMJEKJGH.ABAGOKIGIEJ(Singleton<KILCFJOMFKF>.Instance.KOLMHEOEHGN(dataByIndex.IHCHOJFOAAJ));
			}
			else
			{
				gIKJMJEKJGH.OKDGDDLGOAH(OLNJLCGMCGL: true);
			}
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = null;
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void FCONFHNLGOP(uint IHCHOJFOAAJ)
	{
		if (Singleton<KILCFJOMFKF>.Instance.ELMGPJIFNHD(IHCHOJFOAAJ))
		{
			OHBELBHPPPJ.OLBFCFLMHNI oLBFCFLMHNI = new OHBELBHPPPJ.OLBFCFLMHNI();
			oLBFCFLMHNI.DGCMFJOIBPA = AIBOALDMOBG;
			for (int i = 0; i < AIBOALDMOBG.Count; i++)
			{
				if (AIBOALDMOBG.get_Item(i) == IHCHOJFOAAJ)
				{
					oLBFCFLMHNI.PLNDEKDFFBJ = i;
					break;
				}
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescoSupplierDetailsPanel, oLBFCFLMHNI);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(LKPKEOCIFAI.GBAKKJLPGPN.GetDataById(IHCHOJFOAAJ).FIEIIJMPKJK));
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		KCLFMBKIAKP = new NNEOCBHOGND(HOIMNAEEHHG.transform);
		FNDDDDPBIBI = new NNEOCBHOGND(MHHPOAJOIHF.transform);
		GGEFHMKMADG = new NNEOCBHOGND(BPPDIOAPJOG.transform);
		BAPLPIKFMKH();
		PLPCEDGMCEH();
		KCLFMBKIAKP.NLIODEOLIOF(Singleton<KILCFJOMFKF>.Instance.BMLJIBIDOOK().ToString());
		FNDDDDPBIBI.NLIODEOLIOF($"{Singleton<KILCFJOMFKF>.Instance.PINLGMFFLIK()}%");
		GGEFHMKMADG.NLIODEOLIOF(Singleton<KILCFJOMFKF>.Instance.KBLDBGDGJAB().ToString());
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
