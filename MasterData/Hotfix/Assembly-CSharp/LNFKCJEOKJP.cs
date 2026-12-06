using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LNFKCJEOKJP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<uint> ILJFEAPINCG = new List<uint>();

	private List<PNHMIKPKGML> FGEGKBBOEAJ = new List<PNHMIKPKGML>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button DCIBENLFOJL;

	private Button GDAFPBPJKPG;

	private Button EKLHLCICAGO;

	private Button HLBCLDBCECP;

	private SuperGridScrollerController JBOBDDPIHMG;

	private Text JEIEEMAKCPJ;

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = null;
		JBOBDDPIHMG.FNDPOPNPFMI = null;
		JBOBDDPIHMG.PLPAJEHLGFB = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(42400u, NAOPGECBGFL);
	}

	private void KHOKCMHMJHN()
	{
		ILJFEAPINCG.Clear();
		int num = Singleton<JEPOOGBMJDN>.Instance.FNEKOHMKHBM();
		for (int i = 0; i < num; i++)
		{
			uint num2 = Singleton<JEPOOGBMJDN>.Instance.MIIJJDDAKGD(i);
			if (num2 != 0)
			{
				ILJFEAPINCG.Add(num2);
			}
		}
	}

	private void NAOPGECBGFL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JBOBDDPIHMG.OOBMAFNFHCM();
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

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		HPKMOOEKLPN hPKMOOEKLPN = (HPKMOOEKLPN)(OIAPNLFMIFI.DMLAAAJAFLL = new HPKMOOEKLPN(OIAPNLFMIFI.HEBBAPGFALO));
		hPKMOOEKLPN.BIAOPJMJOEO(CFHIPHDPNFF);
	}

	private void CFHIPHDPNFF(FAMJDPHBNPO DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		PNHMIKPKGML dataById = LKPKEOCIFAI.PLDAANPLJJC.GetDataById(DMLAAAJAFLL.BJHIGAPDGBP);
		if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)dataById.IDFIBFNELBG))
		{
			return;
		}
		uint num = DMLAAAJAFLL.BJHIGAPDGBP;
		int num2 = Singleton<JEPOOGBMJDN>.Instance.FNEKOHMKHBM();
		for (int i = 0; i < ILJFEAPINCG.Count; i++)
		{
			if (ILJFEAPINCG.get_Item(i) == num)
			{
				ILJFEAPINCG.RemoveAt(i);
				BBAHFHJFANH();
				NCCICGACDCF();
				return;
			}
		}
		if (ILJFEAPINCG.Count < num2)
		{
			ILJFEAPINCG.Add(num);
			BBAHFHJFANH();
			NCCICGACDCF();
			return;
		}
		for (int j = 0; j < ILJFEAPINCG.Count - 1; j++)
		{
			ILJFEAPINCG.set_Item(j, ILJFEAPINCG.get_Item(j + 1));
		}
		ILJFEAPINCG.set_Item(ILJFEAPINCG.Count - 1, num);
		BBAHFHJFANH();
		NCCICGACDCF();
	}

	private void IFIBHFNAELA(GameObject ILBHDFODPJI)
	{
		int num = Singleton<JEPOOGBMJDN>.Instance.FNEKOHMKHBM();
		List<uint> list = new List<uint>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add((i < ILJFEAPINCG.Count) ? ILJFEAPINCG.get_Item(i) : 0u);
		}
		Singleton<JEPOOGBMJDN>.Instance.GLHBKCDLMLP(list);
		OBBAHOMKLNP();
	}

	public LNFKCJEOKJP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI.DMLAAAJAFLL is HPKMOOEKLPN hPKMOOEKLPN))
		{
			return;
		}
		PNHMIKPKGML pNHMIKPKGML = FGEGKBBOEAJ.get_Item(JFDBEBMJNEE);
		hPKMOOEKLPN.LEFEMHFPPKA(pNHMIKPKGML);
		Singleton<JEPOOGBMJDN>.Instance.OOEOFBKMBPC(pNHMIKPKGML.IHCHOJFOAAJ, out var DMLAAAJAFLL);
		hPKMOOEKLPN.PKBKGFGNFBL(DMLAAAJAFLL);
		hPKMOOEKLPN.NEKENOLFAJM(!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(pNHMIKPKGML.IDFIBFNELBG));
		int num = -1;
		for (int i = 0; i < ILJFEAPINCG.Count; i++)
		{
			if (ILJFEAPINCG.get_Item(i) == pNHMIKPKGML.IHCHOJFOAAJ)
			{
				num = i;
				break;
			}
		}
		hPKMOOEKLPN.OCJHPGDFPFE(num >= 0, Mathf.Max(0, num));
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		Singleton<JEPOOGBMJDN>.Instance.AAGKJCLFEMB();
		LKPKEOCIFAI.PLDAANPLJJC.ForcePreLoadAll();
		FGEGKBBOEAJ.AddRange(LKPKEOCIFAI.PLDAANPLJJC.GetList());
		FGEGKBBOEAJ.Sort((PNHMIKPKGML l, PNHMIKPKGML r) =>
		{
			bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(l.IDFIBFNELBG);
			bool flag2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(r.IDFIBFNELBG);
			return (flag != flag2) ? (-flag.CompareTo(flag2)) : l.CJNEODFGAGP.CompareTo(r.CJNEODFGAGP);
		});
		KHOKCMHMJHN();
		NCCICGACDCF();
		JBOBDDPIHMG.FHFAPLPACHG(FGEGKBBOEAJ.Count);
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Content");
		JEIEEMAKCPJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChoiseInfo");
	}

	private void NCCICGACDCF()
	{
		int num = Singleton<JEPOOGBMJDN>.Instance.FNEKOHMKHBM();
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			if (i < ILJFEAPINCG.Count && ILJFEAPINCG.get_Item(i) != 0)
			{
				num2++;
			}
		}
		JEIEEMAKCPJ.text = HOMJKCMHFCE.OEFJKLGKDEC(631031, num2, num);
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = IFIBHFNAELA;
		JBOBDDPIHMG.FNDPOPNPFMI = GMEFNBIMCGK;
		JBOBDDPIHMG.PLPAJEHLGFB = LONFKADMIAH;
		Singleton<MessageSystemEx>.Instance.AddListener(42400u, NAOPGECBGFL);
	}

	private void BBAHFHJFANH()
	{
		List<LoopGridViewItem> list = JBOBDDPIHMG.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			LoopGridViewItem loopGridViewItem = list.get_Item(i);
			if (loopGridViewItem.GHBBPPICJHA)
			{
				LONFKADMIAH(loopGridViewItem.CKBCDPFIMLH, loopGridViewItem);
			}
		}
	}
}
