using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CBLHHLNOIPO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Dictionary<uint, bool> DOIHACNNOGH = new Dictionary<uint, bool>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DCIBENLFOJL;

	private Button EKLHLCICAGO;

	private SuperGridScrollerController JBOBDDPIHMG;

	private Button GABEIPKJALG;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
	}

	private void INKFJDGGOPM(int JFDBEBMJNEE)
	{
		JNHKBCFNBFL dataByIndex = LKPKEOCIFAI.HBMEPDMGDEA.GetDataByIndex(JFDBEBMJNEE);
		if (dataByIndex != null)
		{
			bool flag = OHNFIFNJECF(dataByIndex.IHCHOJFOAAJ);
			DOIHACNNOGH.set_Item(dataByIndex.IHCHOJFOAAJ, !flag);
			JBOBDDPIHMG.OOBMAFNFHCM(JFDBEBMJNEE);
		}
	}

	private bool OHNFIFNJECF(uint IHCHOJFOAAJ)
	{
		if (!DOIHACNNOGH.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value = Singleton<JEPOOGBMJDN>.Instance.ACCCDGAGELO(IHCHOJFOAAJ);
			DOIHACNNOGH.set_Item(IHCHOJFOAAJ, value);
		}
		return value;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(GABEIPKJALG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = IFIBHFNAELA;
		JBOBDDPIHMG.FNDPOPNPFMI = GKLOCCJHCMN;
		JBOBDDPIHMG.PLPAJEHLGFB = LHHHPBKIBJF;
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

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void GKLOCCJHCMN(LoopGridViewItem OIAPNLFMIFI)
	{
		MBOJFOMKFFI mBOJFOMKFFI = (MBOJFOMKFFI)(OIAPNLFMIFI.DMLAAAJAFLL = new MBOJFOMKFFI(OIAPNLFMIFI.HEBBAPGFALO));
		mBOJFOMKFFI.OBELMAJNHHK(INKFJDGGOPM);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GABEIPKJALG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = null;
		JBOBDDPIHMG.FNDPOPNPFMI = null;
		JBOBDDPIHMG.PLPAJEHLGFB = null;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JBOBDDPIHMG.FHFAPLPACHG((int)LKPKEOCIFAI.HBMEPDMGDEA.Count);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Content");
		GABEIPKJALG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close2");
	}

	private void IFIBHFNAELA(GameObject ILBHDFODPJI)
	{
		List<LBPBNEKFEJC> list = new List<LBPBNEKFEJC>();
		foreach (KeyValuePair<uint, bool> item in DOIHACNNOGH)
		{
			if (Singleton<JEPOOGBMJDN>.Instance.ACCCDGAGELO(item.Key) != item.Value)
			{
				list.Add(new LBPBNEKFEJC
				{
					IHCHOJFOAAJ = item.Key,
					DCNCKLOKFJM = item.Value
				});
			}
		}
		if (list.Count > 0)
		{
			Singleton<JEPOOGBMJDN>.Instance.NIMNECEHDIN(list);
		}
		OBBAHOMKLNP();
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is MBOJFOMKFFI mBOJFOMKFFI)
		{
			JNHKBCFNBFL dataByIndex = LKPKEOCIFAI.HBMEPDMGDEA.GetDataByIndex(JFDBEBMJNEE);
			mBOJFOMKFFI.NLIODEOLIOF(JFDBEBMJNEE, dataByIndex.LOFOELMBDBM.EFBNCCHMFCE);
			mBOJFOMKFFI.BHGGDOCCCPF(OHNFIFNJECF(dataByIndex.IHCHOJFOAAJ));
		}
	}

	public CBLHHLNOIPO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}
}
