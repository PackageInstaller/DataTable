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

public class LHKNFLKFBAM : CFLBLKFNEDD
{
	public class FGDDIBFGICI : ODBPJMAPHKG
	{
		public bool BCDLIDLDECB;

		public int EMJFPDEDCPB
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public FGDDIBFGICI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public void LKOLLIOIEBI()
		{
		}
	}

	private class MJEHPKCLPNB
	{
		[CompilerGenerated]
		private int KIDODLABFEO__BackingField;

		private Text MJMIPKLNPOA;

		private SuperGridScrollerController KFDOFOGLDPM;

		private Button HHLCCPMCHCB;

		private RectTransform GMJGMENDLDL;

		private RectTransform KKMMGECEJFO;

		private RectTransform FFILPKPMCIB;

		private Action<int> KDEPGKAGGLB;

		private List<(uint, uint)> JHDGFPINPLC = new List<(uint, uint)>(6);

		private uint IMGBCMKNNKN;

		private int AGJGCDIDOIH;

		public int JGHOMMNALCB
		{
			[CompilerGenerated]
			get
			{
				return KIDODLABFEO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KIDODLABFEO__BackingField = value;
			}
		}

		private void LFOBCGNGCPB()
		{
			KDEPGKAGGLB?.Invoke(JGHOMMNALCB);
		}

		private void LKBFDGLCEHM(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
		{
			if (HPPBJHDCLJE.DMLAAAJAFLL is MJHJCPICCOD mJHJCPICCOD)
			{
				mJHJCPICCOD.OEFDOBHINHI(JHDGFPINPLC.get_Item(JFDBEBMJNEE).Item1, (int)JHDGFPINPLC.get_Item(JFDBEBMJNEE).Item2, 0L);
				bool jMIBAFKJDJF = JFDBEBMJNEE < IMGBCMKNNKN;
				mJHJCPICCOD.EMEKLHGJJBL(jMIBAFKJDJF);
				mJHJCPICCOD.FJMNGEOGJKF(AGJGCDIDOIH == 1);
			}
		}

		public void LPPAJJGAGKC(int DCNCKLOKFJM, bool OOFNKNIGGKG)
		{
			AGJGCDIDOIH = DCNCKLOKFJM;
			KKMMGECEJFO.gameObject.SetActive(DCNCKLOKFJM == -1);
			HHLCCPMCHCB.gameObject.SetActive((DCNCKLOKFJM == 0) & OOFNKNIGGKG);
			FFILPKPMCIB.gameObject.SetActive(DCNCKLOKFJM == 0 && !OOFNKNIGGKG);
			GMJGMENDLDL.gameObject.SetActive(DCNCKLOKFJM == 1);
		}

		public void PKBKGFGNFBL(int JFDBEBMJNEE, JAILAIGBMAJ OEDJAIAEONJ)
		{
			uint num = OEDJAIAEONJ.EPGCFMFACNF;
			MapField<uint, uint> mapField = OEDJAIAEONJ.EMPMEEGDDMO;
			RepeatedField<uint> repeatedField = OEDJAIAEONJ.KNMCAFCENPC;
			IMGBCMKNNKN = OEDJAIAEONJ.CHAJIAMHKEB;
			JGHOMMNALCB = JFDBEBMJNEE;
			MJMIPKLNPOA.text = num.ToString();
			JHDGFPINPLC.Clear();
			foreach (uint item in repeatedField)
			{
				if (mapField.TryGetValue(item, out var value))
				{
					JHDGFPINPLC.Add((item, value));
				}
				else
				{
					ICGIBJMKKJL.HCACLDKOOCC("在reward_list_show中有配置但reward_list中没有, 索引id:{0}, 组id:{1}, rewardId:{2}", OEDJAIAEONJ.IHCHOJFOAAJ, OEDJAIAEONJ.KCIPJFKDOHH, item);
				}
			}
			foreach (KeyValuePair<uint, uint> item2 in mapField)
			{
				if (!repeatedField.Contains(item2.Key))
				{
					ICGIBJMKKJL.HCACLDKOOCC("在reward_list中有配置但reward_list_show中没有,  索引id:{0}, 组id:{1}, rewardId:{2}", OEDJAIAEONJ.IHCHOJFOAAJ, OEDJAIAEONJ.KCIPJFKDOHH, item2.Key);
					JHDGFPINPLC.Add((item2.Key, item2.Value));
				}
			}
			KFDOFOGLDPM.NDHGHLJMJKB = JHDGFPINPLC.Count;
			KFDOFOGLDPM.OOBMAFNFHCM();
		}

		public MJEHPKCLPNB(Transform IIHMKDNGOAA, Action<int> CFDNLPJPICF)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Text>("mText_Score", out MJMIPKLNPOA);
			component.DEEGNNPPAOH<SuperGridScrollerController>("mList_Reward", out KFDOFOGLDPM);
			component.DEEGNNPPAOH<Button>("mBtn_Receive", out HHLCCPMCHCB);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Finished", out GMJGMENDLDL);
			component.DEEGNNPPAOH<RectTransform>("mTrans_NotFinished", out KKMMGECEJFO);
			component.DEEGNNPPAOH<RectTransform>("mTrans_CanReceive", out FFILPKPMCIB);
			KFDOFOGLDPM.FNDPOPNPFMI = OPEELEFKAFI;
			KFDOFOGLDPM.PLPAJEHLGFB = LKBFDGLCEHM;
			HHLCCPMCHCB.onClick.RemoveListener(LFOBCGNGCPB);
			HHLCCPMCHCB.onClick.AddListener(LFOBCGNGCPB);
			KDEPGKAGGLB = CFDNLPJPICF;
		}

		private void OPEELEFKAFI(LoopGridViewItem HPPBJHDCLJE)
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xBC*/;
		}
	}

	private Button GDAFPBPJKPG;

	private Text MJMIPKLNPOA;

	private SuperGridScrollerController KFDOFOGLDPM;

	private Button JPEDFMKLAKP;

	private Button IBIKBPNLGAF;

	private FGDDIBFGICI KIFPDPMGEFC;

	private List<uint> EGFKALGOKJJ = new List<uint>();

	private AJKNCHEJGEA DAJCDMAMFBD;

	private bool NCAAHOAFGOM;

	public override int EMJFPDEDCPB
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string AJGKFGJFPIE => "DarkzoneExplore/DarkzoneExploreScoreRewardDialog.prefab";

	protected override void OONPKLNIDAK()
	{
	}

	private void PMFPKGHKKNI()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarkzoneEthnicScoreDialog);
	}

	private void OCEEPBAAFDE(BIBMLBAHONO FJIJPJEHALB)
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(FJIJPJEHALB, (int errorCode) =>
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		});
	}

	private void EEGLNPABPGO(List<LPNFGIFOKLH.ONMNEJFKIOG> JPFCMHEDDEJ)
	{
		BIBMLBAHONO bIBMLBAHONO = new BIBMLBAHONO();
		foreach (uint item2 in EGFKALGOKJJ)
		{
			bIBMLBAHONO.DJNBHOBFNNP.Add(item2, new NCLIIKPBGEM());
		}
		foreach (LPNFGIFOKLH.ONMNEJFKIOG item3 in JPFCMHEDDEJ)
		{
			OKPJCFPGMEH oKPJCFPGMEH = new OKPJCFPGMEH();
			oKPJCFPGMEH.BJHIGAPDGBP = item3.HFECNFHCGGM;
			oKPJCFPGMEH.JKKJOLEOOJO = new KOBCEEDIILF();
			uint[] aAEFJDFEPPA = item3.AAEFJDFEPPA;
			foreach (uint item in aAEFJDFEPPA)
			{
				oKPJCFPGMEH.JKKJOLEOOJO.MOMJPJODJGC.Add(item);
			}
			bIBMLBAHONO.DJNBHOBFNNP[(uint)item3.CBLHHMLLKCE].CDLGLPAMBLK.Add(oKPJCFPGMEH);
		}
		OCEEPBAAFDE(bIBMLBAHONO);
		LFIIKMPHFOM();
	}

	public void HJKILINFAHF(COBHINDJCJH IHIJNGMLPPK)
	{
		LGDHHIKONKA(null);
		if (DAJCDMAMFBD != null && !DAJCDMAMFBD.LLLONELJNAG)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
		}
		BLNADMDHGNK();
	}

	private void LKBFDGLCEHM(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		if (HPPBJHDCLJE.DMLAAAJAFLL is MJEHPKCLPNB mJEHPKCLPNB)
		{
			JAILAIGBMAJ jAILAIGBMAJ = EDHAMJHELMD.IMEHFOJFKKB.BGDLBAIONEN.get_Item(JFDBEBMJNEE);
			if (jAILAIGBMAJ.EPGCFMFACNF > EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.DNKINNAGKKE)
			{
				mJEHPKCLPNB.LPPAJJGAGKC(-1, !KIFPDPMGEFC.BCDLIDLDECB);
			}
			else if (EDHAMJHELMD.IMEHFOJFKKB.AFNMNLPOIOI.Contains(jAILAIGBMAJ.IHCHOJFOAAJ))
			{
				mJEHPKCLPNB.LPPAJJGAGKC(1, !KIFPDPMGEFC.BCDLIDLDECB);
			}
			else
			{
				mJEHPKCLPNB.LPPAJJGAGKC(0, !KIFPDPMGEFC.BCDLIDLDECB);
			}
			mJEHPKCLPNB.PKBKGFGNFBL(JFDBEBMJNEE, jAILAIGBMAJ);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
	}

	private void LFIIKMPHFOM()
	{
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(5f, LGDHHIKONKA);
		NCAAHOAFGOM = true;
	}

	private void LGDHHIKONKA(object BPHHALPPCME)
	{
		NCAAHOAFGOM = false;
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<Button>("mBtn_Close", out GDAFPBPJKPG);
		JFECKPKINIC.DEEGNNPPAOH<Text>("mText_Score", out MJMIPKLNPOA);
		JFECKPKINIC.DEEGNNPPAOH<SuperGridScrollerController>("mList_Reward", out KFDOFOGLDPM);
		JFECKPKINIC.DEEGNNPPAOH<Button>("mBtn_OneKey", out JPEDFMKLAKP);
		JFECKPKINIC.DEEGNNPPAOH<Button>("mBtn_CloseW", out IBIKBPNLGAF);
		GDAFPBPJKPG.onClick.RemoveListener(PMFPKGHKKNI);
		GDAFPBPJKPG.onClick.AddListener(PMFPKGHKKNI);
		JPEDFMKLAKP.onClick.RemoveListener(ICJJMKJDJOB);
		JPEDFMKLAKP.onClick.AddListener(ICJJMKJDJOB);
		IBIKBPNLGAF.onClick.RemoveListener(PMFPKGHKKNI);
		IBIKBPNLGAF.onClick.AddListener(PMFPKGHKKNI);
	}

	private void ICJJMKJDJOB()
	{
		if (KIFPDPMGEFC.BCDLIDLDECB)
		{
			return;
		}
		Dictionary<uint, List<uint>> dictionary = new Dictionary<uint, List<uint>>(8);
		foreach (JAILAIGBMAJ item in EDHAMJHELMD.IMEHFOJFKKB.BGDLBAIONEN)
		{
			if (item.EPGCFMFACNF > EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.DNKINNAGKKE || EDHAMJHELMD.IMEHFOJFKKB.AFNMNLPOIOI.Contains(item.BJHIGAPDGBP))
			{
				continue;
			}
			List<uint> list = new List<uint>();
			foreach (uint key in item.EMPMEEGDDMO.Keys)
			{
				if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key).NLCEOGLCJCH == LGKMAACCKOO.Giftpick.GetHashCode())
				{
					list.Add(key);
				}
			}
			dictionary.Add(item.BJHIGAPDGBP, list);
		}
		KEINALGJMCF(dictionary);
	}

	private void IHJGELIDOOG(int JFDBEBMJNEE)
	{
		if (KIFPDPMGEFC.BCDLIDLDECB || NCAAHOAFGOM)
		{
			return;
		}
		JAILAIGBMAJ jAILAIGBMAJ = EDHAMJHELMD.IMEHFOJFKKB.BGDLBAIONEN.get_Item(JFDBEBMJNEE);
		List<uint> list = new List<uint>(8);
		foreach (uint key in jAILAIGBMAJ.EMPMEEGDDMO.Keys)
		{
			if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key).NLCEOGLCJCH == LGKMAACCKOO.Giftpick.GetHashCode())
			{
				list.Add(key);
			}
		}
		if (list.Count == 0)
		{
			BIBMLBAHONO bIBMLBAHONO = new BIBMLBAHONO();
			bIBMLBAHONO.DJNBHOBFNNP.Add(jAILAIGBMAJ.IHCHOJFOAAJ, new NCLIIKPBGEM());
			OCEEPBAAFDE(bIBMLBAHONO);
			LFIIKMPHFOM();
		}
		else
		{
			KEINALGJMCF(new Dictionary<uint, List<uint>> { { jAILAIGBMAJ.IHCHOJFOAAJ, list } });
		}
	}

	private void BLNADMDHGNK()
	{
		MJMIPKLNPOA.text = EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.DNKINNAGKKE.ToString();
		KFDOFOGLDPM.OOBMAFNFHCM();
		int num = 0;
		foreach (JAILAIGBMAJ item in EDHAMJHELMD.IMEHFOJFKKB.BGDLBAIONEN)
		{
			if (item.EPGCFMFACNF <= EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.DNKINNAGKKE && !EDHAMJHELMD.IMEHFOJFKKB.AFNMNLPOIOI.Contains(item.IHCHOJFOAAJ))
			{
				num++;
			}
		}
		JPEDFMKLAKP.gameObject.SetActive(!KIFPDPMGEFC.BCDLIDLDECB && num >= 1);
		KFDOFOGLDPM.CHMBEHKCGJE(0);
	}

	private void OPEELEFKAFI(LoopGridViewItem HPPBJHDCLJE)
	{
		MJEHPKCLPNB iMBDBDFDNLH = new MJEHPKCLPNB(HPPBJHDCLJE.transform, IHJGELIDOOG);
		HPPBJHDCLJE.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void KHKKOIACPJF(ODBPJMAPHKG DMLAAAJAFLL)
	{
		base.KHKKOIACPJF(DMLAAAJAFLL);
		KIFPDPMGEFC = DMLAAAJAFLL as FGDDIBFGICI;
		KFDOFOGLDPM.FNDPOPNPFMI = OPEELEFKAFI;
		KFDOFOGLDPM.PLPAJEHLGFB = LKBFDGLCEHM;
		KFDOFOGLDPM.NDHGHLJMJKB = EDHAMJHELMD.IMEHFOJFKKB.BGDLBAIONEN.Count;
		BLNADMDHGNK();
	}

	private void KEINALGJMCF(Dictionary<uint, List<uint>> MKEOLDGOINF)
	{
		if (NCAAHOAFGOM || MKEOLDGOINF.Count == 0)
		{
			return;
		}
		EGFKALGOKJJ.Clear();
		List<LPNFGIFOKLH.FDENLHEFCDH> list = new List<LPNFGIFOKLH.FDENLHEFCDH>(8);
		foreach (KeyValuePair<uint, List<uint>> item2 in MKEOLDGOINF)
		{
			EGFKALGOKJJ.Add(item2.Key);
			if (item2.Value.Count == 0)
			{
				continue;
			}
			foreach (uint item3 in item2.Value)
			{
				LPNFGIFOKLH.FDENLHEFCDH item = new LPNFGIFOKLH.FDENLHEFCDH
				{
					HFECNFHCGGM = item3,
					BAGOAGCKDPI = true,
					CBLHHMLLKCE = (int)item2.Key
				};
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			BIBMLBAHONO bIBMLBAHONO = new BIBMLBAHONO();
			foreach (uint item4 in EGFKALGOKJJ)
			{
				bIBMLBAHONO.DJNBHOBFNNP.Add(item4, new NCLIIKPBGEM());
			}
			OCEEPBAAFDE(bIBMLBAHONO);
			LFIIKMPHFOM();
		}
		else
		{
			LPNFGIFOKLH.FCILEIKPBAI fCILEIKPBAI = new LPNFGIFOKLH.FCILEIKPBAI
			{
				JGADINCEKHB = list,
				EKNGGLBKLLF = EEGLNPABPGO
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonRewardBoxDialog, fCILEIKPBAI);
		}
	}
}
