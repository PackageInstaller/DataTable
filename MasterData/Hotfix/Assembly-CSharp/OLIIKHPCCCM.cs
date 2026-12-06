using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLIIKHPCCCM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum KBHKHHBIFIK
	{
		Small = 1,
		Medium,
		Large
	}

	public enum NAHFHAHDNLB
	{
		Normal,
		Jackpot
	}

	private enum PLPIBNFJGEE
	{
		NoReward,
		Item,
		Jackpot
	}

	public class NEBGIAKMDNP
	{
		public uint BLJAOABPEEF;

		public KBHKHHBIFIK NLCEOGLCJCH = KBHKHHBIFIK.Large;

		public Sprite IENFAKKIPEM;

		public List<JBPHAKJJJHI.NGJAGBLHHFK> CDLGLPAMBLK = new List<JBPHAKJJJHI.NGJAGBLHHFK>();
	}

	public class AHHDMGBFBKG
	{
		public bool NAKOOJHAIBA;

		public bool KFELHIGIMGK;

		public int MINCOOPPMND;

		public List<NEBGIAKMDNP> DLPFEINKOFO = new List<NEBGIAKMDNP>();

		public Action<bool> JJPJKJCPJNG;

		public Action<int> BILNJMFANJJ;

		public Action<int, int> ENMPFPFMGHF;

		public Action<AHHDMGBFBKG> NHMNLLPJGGG;

		public Action IDNFMHKAINI;
	}

	private AHHDMGBFBKG GCEMMBPAAFA;

	private readonly List<JBPHAKJJJHI> ILGGFPCLDGM = new List<JBPHAKJJJHI>();

	private readonly List<FCLCEEHDEDC> LMIBPHFIBDL = new List<FCLCEEHDEDC>();

	private ScrollListChild HKHPLEGEKGJ;

	private GJLLHNIDDDH LBKKHGLGIPH;

	private RectTransform HOKEMLLEGDJ;

	private bool IGLDIFEEBGM;

	private bool KFJBNEHDDLC;

	private bool KHJGNCFHDKG;

	private float CIBABFKLNAK = -1f;

	private const float BNGOBJPCACD = 0.8f;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator JODIKCJCEIP;

	private Button DFKHKPJCBEP;

	private Button KOBDCEGGJPP;

	private RectTransform KLBBEPIBKAI;

	private RectTransform MMFLBHBHOPF;

	private RectTransform IFMKHEEIDAH;

	private Image MHPNNDGPKKK;

	private Image JNBJEFFDMKF;

	private Image OAAMCNLDDEI;

	private ScrollListChild DBIHDCGLJNI;

	private ScrollListChild KEEPOLHCEHC;

	private ScrollListChild OAEFDGDCFHP;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private RectTransform JKOHDPMFACP;

	private ScrollListChild BLEJMPNFAIP;

	private GFButton HCABFINJLFN;

	private Animator DPOHGBJPFFE;

	private ScrollListChild HKJBEKPGENM;

	private int ICGPNFHCMJP => GCEMMBPAAFA?.DLPFEINKOFO?.Count ?? 0;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (GCEMMBPAAFA == null || KHJGNCFHDKG || ICGPNFHCMJP == 0)
		{
			return;
		}
		bool flag = false;
		foreach (JBPHAKJJJHI item in ILGGFPCLDGM)
		{
			item.LKOLLIOIEBI();
			flag |= item.KJDKOKGMLNP;
		}
		if (flag || (!IGLDIFEEBGM && !KFJBNEHDDLC && !CIFAJLDMFMH()))
		{
			CIBABFKLNAK = -1f;
			return;
		}
		if (CIBABFKLNAK < 0f)
		{
			CIBABFKLNAK = Time.unscaledTime + (IGLDIFEEBGM ? 0.8f : 0f);
		}
		if (Time.unscaledTime < CIBABFKLNAK)
		{
			return;
		}
		if (CIFAJLDMFMH())
		{
			IBNGOMEDHEE();
			return;
		}
		for (int i = 1; i <= ICGPNFHCMJP; i++)
		{
			int num = (GCEMMBPAAFA.MINCOOPPMND + i) % ICGPNFHCMJP;
			if (!NFGFHMFLDFC(num))
			{
				int mINCOOPPMND = GCEMMBPAAFA.MINCOOPPMND;
				GCEMMBPAAFA.MINCOOPPMND = num;
				GOPPJIGNJPL();
				AHHDMGBFBKG gCEMMBPAAFA = GCEMMBPAAFA;
				if (IGLDIFEEBGM)
				{
					KAKDOBHPNEC();
				}
				if (GCEMMBPAAFA == gCEMMBPAAFA && !BDMIKEEGEHP)
				{
					KOMCGNCMJOO(mINCOOPPMND, num);
					gCEMMBPAAFA.BILNJMFANJJ?.Invoke(num);
				}
				break;
			}
		}
	}

	private void CEOKCIDFECE()
	{
		foreach (JBPHAKJJJHI item in ILGGFPCLDGM)
		{
			if (item.GEGFPOOFMCO != null)
			{
				item.GEGFPOOFMCO.LFOBCGNGCPB = null;
			}
			item.MHEEICBDOEE();
		}
		ILGGFPCLDGM.Clear();
		HKHPLEGEKGJ?.PNIJEOPHBEE();
		HKHPLEGEKGJ = null;
	}

	private void MNHEJLIKPGH()
	{
		NHAIILKHBBD(GCEMMBPAAFA.MINCOOPPMND + 1);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AGAKLCLLJEN.IBMAIAPBOFM(DFKHKPJCBEP, DAMKHKPEJFA);
		AGAKLCLLJEN.IBMAIAPBOFM(KOBDCEGGJPP, OKAKFFGPNNE);
		AGAKLCLLJEN.IBMAIAPBOFM(NDHJMEADGPD, PKGHBINKBIP);
		AGAKLCLLJEN.IBMAIAPBOFM(NMLPJKFKOEG, MNHEJLIKPGH);
		AGAKLCLLJEN.IBMAIAPBOFM(HCABFINJLFN, NOMHCGKFOFA);
		BLEJMPNFAIP.childItem.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		DPOHGBJPFFE.SetLayerWeight(DPOHGBJPFFE.GetLayerIndex("Bool"), 1f);
		PKBKGFGNFBL(GCEMMBPAAFA ?? (MMCIMBBDCPD.CEGOMBCLFEM as AHHDMGBFBKG));
	}

	private void PKGHBINKBIP()
	{
		NHAIILKHBBD(GCEMMBPAAFA.MINCOOPPMND - 1);
	}

	private void FKKHFNPNKLA(JBPHAKJJJHI OIAPNLFMIFI)
	{
		if (!IGLDIFEEBGM && !KHJGNCFHDKG)
		{
			if (OIAPNLFMIFI.GEGFPOOFMCO.JBGNPIIMCGA)
			{
				CALHMLENJBK(OIAPNLFMIFI);
				return;
			}
			EGKBLNBLLPO();
			OIAPNLFMIFI.KHBMDDCJILC(KOFFMKJAAGL: false);
			CGBMGEDJEOK.GIHGGCIHBLK(LHFAIECNCLM(OHKDGKPGBHO(OIAPNLFMIFI.GEGFPOOFMCO)));
			KFJBNEHDDLC = NFGFHMFLDFC(GCEMMBPAAFA.MINCOOPPMND);
			AJFPOGNOKHE();
			GCEMMBPAAFA.ENMPFPFMGHF?.Invoke(GCEMMBPAAFA.MINCOOPPMND, ILGGFPCLDGM.IndexOf(OIAPNLFMIFI));
		}
	}

	private void DAMKHKPEJFA()
	{
		EGKBLNBLLPO();
	}

	private void AJFPOGNOKHE()
	{
		JKOHDPMFACP.gameObject.JMHGAPHAOEO(ICGPNFHCMJP > 1);
		NDHJMEADGPD.gameObject.JMHGAPHAOEO(GCEMMBPAAFA.MINCOOPPMND > 0);
		NMLPJKFKOEG.gameObject.JMHGAPHAOEO(GCEMMBPAAFA.MINCOOPPMND + 1 < ICGPNFHCMJP);
		NDHJMEADGPD.interactable = !IGLDIFEEBGM && !KHJGNCFHDKG;
		NMLPJKFKOEG.interactable = !IGLDIFEEBGM && !KHJGNCFHDKG;
		KOBDCEGGJPP.interactable = ICGPNFHCMJP > 0 && !IGLDIFEEBGM && !KHJGNCFHDKG;
		HCABFINJLFN.interactable = !IGLDIFEEBGM && !KHJGNCFHDKG;
		BLEJMPNFAIP.gameObject.JMHGAPHAOEO(ICGPNFHCMJP > 1);
		for (int i = 0; i < LMIBPHFIBDL.Count; i++)
		{
			LMIBPHFIBDL.get_Item(i).PKBKGFGNFBL(new FCLCEEHDEDC.MJLCANKAJGA
			{
				DOGHIDEMFJP = (i == GCEMMBPAAFA.MINCOOPPMND),
				CHBHOPHEGHL = NFGFHMFLDFC(i)
			});
		}
		foreach (JBPHAKJJJHI item in ILGGFPCLDGM)
		{
			item.GHFBIPNAGJM(!IGLDIFEEBGM && !KHJGNCFHDKG);
		}
	}

	private void KOMCGNCMJOO(int NHLLDNKMFMG, int GCJPMPHCKAN)
	{
		if (GCJPMPHCKAN > NHLLDNKMFMG)
		{
			JODIKCJCEIP.SetTrigger("SwitchRight");
		}
		else if (GCJPMPHCKAN < NHLLDNKMFMG)
		{
			JODIKCJCEIP.SetTrigger("SwitchLeft");
		}
	}

	protected override void FALCDMCOLAO()
	{
		AGAKLCLLJEN.IHDPIKDLLLP(DFKHKPJCBEP, DAMKHKPEJFA);
		AGAKLCLLJEN.IHDPIKDLLLP(KOBDCEGGJPP, OKAKFFGPNNE);
		AGAKLCLLJEN.IHDPIKDLLLP(NDHJMEADGPD, PKGHBINKBIP);
		AGAKLCLLJEN.IHDPIKDLLLP(NMLPJKFKOEG, MNHEJLIKPGH);
		AGAKLCLLJEN.IHDPIKDLLLP(HCABFINJLFN, NOMHCGKFOFA);
		CEOKCIDFECE();
		IGLPEFHEKKP();
		LBKKHGLGIPH?.MHEEICBDOEE();
		LBKKHGLGIPH = null;
		HOKEMLLEGDJ = null;
		HKJBEKPGENM.PNIJEOPHBEE();
		GCEMMBPAAFA = null;
		EBPOFLJGDIC = null;
		IGLDIFEEBGM = false;
		base.FALCDMCOLAO();
	}

	private void IGLPEFHEKKP()
	{
		foreach (FCLCEEHDEDC item in LMIBPHFIBDL)
		{
			item.MHEEICBDOEE();
		}
		LMIBPHFIBDL.Clear();
		BLEJMPNFAIP.PNIJEOPHBEE();
	}

	private void BNOLMELDINH()
	{
		if (LBKKHGLGIPH != null && HOKEMLLEGDJ != null)
		{
			LOONBGNPPGE.BMPKMJAHGJB(LBKKHGLGIPH.EDICDGJFIHB(), HOKEMLLEGDJ);
		}
	}

	private bool NFGFHMFLDFC(int JFDBEBMJNEE)
	{
		List<JBPHAKJJJHI.NGJAGBLHHFK> list = GCEMMBPAAFA.DLPFEINKOFO.get_Item(JFDBEBMJNEE)?.CDLGLPAMBLK;
		if (list == null || list.Count == 0)
		{
			return true;
		}
		foreach (JBPHAKJJJHI.NGJAGBLHHFK item in list)
		{
			if (item == null || !item.JBGNPIIMCGA)
			{
				return false;
			}
		}
		return true;
	}

	private bool CIFAJLDMFMH()
	{
		if (ICGPNFHCMJP == 0)
		{
			return false;
		}
		for (int i = 0; i < ICGPNFHCMJP; i++)
		{
			if (!NFGFHMFLDFC(i))
			{
				return false;
			}
		}
		return true;
	}

	public OLIIKHPCCCM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void EGKBLNBLLPO()
	{
		LBKKHGLGIPH?.AGHHMENBCAK(IDJOLHPECMD: false);
		HOKEMLLEGDJ = null;
		HKJBEKPGENM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JODIKCJCEIP = EBPOFLJGDIC.GMBACJEEACH<Animator>("animator");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		KOBDCEGGJPP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Ok");
		KLBBEPIBKAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LotteryL");
		MMFLBHBHOPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LotteryM");
		IFMKHEEIDAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LotteryS");
		MHPNNDGPKKK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LotteryL");
		JNBJEFFDMKF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LotteryM");
		OAAMCNLDDEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LotteryS");
		DBIHDCGLJNI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_RewardsL");
		KEEPOLHCEHC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_RewardsM");
		OAEFDGDCFHP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_RewardsS");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		JKOHDPMFACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		BLEJMPNFAIP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Dots");
		HCABFINJLFN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Skip");
		DPOHGBJPFFE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Skip");
		HKJBEKPGENM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_ItemProps");
	}

	public void PKBKGFGNFBL(AHHDMGBFBKG DMLAAAJAFLL)
	{
		GCEMMBPAAFA = DMLAAAJAFLL ?? new AHHDMGBFBKG();
		IGLDIFEEBGM = false;
		KFJBNEHDDLC = false;
		KHJGNCFHDKG = false;
		CIBABFKLNAK = -1f;
		if (EBPOFLJGDIC != null)
		{
			IPPHGLHMOEI();
		}
	}

	private void OKAKFFGPNNE()
	{
		if (IGLDIFEEBGM || KHJGNCFHDKG || ICGPNFHCMJP == 0)
		{
			return;
		}
		EGKBLNBLLPO();
		IGLDIFEEBGM = true;
		if (GCEMMBPAAFA.KFELHIGIMGK)
		{
			AHHDMGBFBKG gCEMMBPAAFA = GCEMMBPAAFA;
			List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
			PLPIBNFJGEE? jOCLPKEJGPM = null;
			for (int i = 0; i < ICGPNFHCMJP; i++)
			{
				List<JBPHAKJJJHI.NGJAGBLHHFK> list2 = GCEMMBPAAFA.DLPFEINKOFO.get_Item(i)?.CDLGLPAMBLK;
				if (list2 == null)
				{
					continue;
				}
				for (int j = 0; j < list2.Count; j++)
				{
					if (list2.get_Item(j) == null)
					{
						list2.set_Item(j, new JBPHAKJJJHI.NGJAGBLHHFK());
					}
					if (!list2.get_Item(j).JBGNPIIMCGA)
					{
						list.Add(new KeyValuePair<int, int>(i, j));
						if (i == gCEMMBPAAFA.MINCOOPPMND)
						{
							jOCLPKEJGPM = NGIMDNEGFAK(jOCLPKEJGPM, OHKDGKPGBHO(list2.get_Item(j)));
						}
					}
					list2.get_Item(j).JBGNPIIMCGA = true;
				}
			}
			if (jOCLPKEJGPM.HasValue)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(LHFAIECNCLM(jOCLPKEJGPM.Value));
			}
			foreach (KeyValuePair<int, int> item in list)
			{
				gCEMMBPAAFA.ENMPFPFMGHF?.Invoke(item.Key, item.Value);
				if (GCEMMBPAAFA != gCEMMBPAAFA || BDMIKEEGEHP)
				{
					return;
				}
			}
			IBNGOMEDHEE();
		}
		else
		{
			KAKDOBHPNEC();
		}
	}

	private static int LHFAIECNCLM(PLPIBNFJGEE PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			PLPIBNFJGEE.NoReward => 9705026, 
			PLPIBNFJGEE.Item => 9705027, 
			PLPIBNFJGEE.Jackpot => 9705028, 
			_ => 0, 
		};
	}

	protected override void JGJOPCJFIDH()
	{
		DAMKHKPEJFA();
	}

	private void NOMHCGKFOFA()
	{
		if (!IGLDIFEEBGM && !KHJGNCFHDKG)
		{
			EGKBLNBLLPO();
			GCEMMBPAAFA.KFELHIGIMGK = !GCEMMBPAAFA.KFELHIGIMGK;
			DPOHGBJPFFE.SetBool("Bool", GCEMMBPAAFA.KFELHIGIMGK);
			GCEMMBPAAFA.JJPJKJCPJNG?.Invoke(GCEMMBPAAFA.KFELHIGIMGK);
		}
	}

	private void CALHMLENJBK(JBPHAKJJJHI OIAPNLFMIFI)
	{
		JBPHAKJJJHI.NGJAGBLHHFK nGJAGBLHHFK = OIAPNLFMIFI.GEGFPOOFMCO;
		if (!nGJAGBLHHFK.KCCMFLEKIJF || nGJAGBLHHFK.HFECNFHCGGM == 0)
		{
			return;
		}
		if (LBKKHGLGIPH == null)
		{
			RectTransform rectTransform = HKJBEKPGENM.transform as RectTransform;
			VerticalLayoutGroup component = rectTransform.GetComponent<VerticalLayoutGroup>();
			if (component != null)
			{
				component.enabled = false;
			}
			ContentSizeFitter component2 = rectTransform.GetComponent<ContentSizeFitter>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
			RectTransform rectTransform2 = HKJBEKPGENM.JBJILGPFMHJ() as RectTransform;
			Vector2 anchorMin = (rectTransform2.anchorMax = new Vector2(0.5f, 0.5f));
			rectTransform2.anchorMin = anchorMin;
			rectTransform2.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, rectTransform.rect.width);
			LBKKHGLGIPH = new GJLLHNIDDDH(rectTransform2);
			LBKKHGLGIPH.FHDOCAGAKBK(IKJOHEINOBO: false);
			LBKKHGLGIPH.NKLKOPNMBPJ(IKJOHEINOBO: false);
			LBKKHGLGIPH.NAOMPDDNLFK(EGKBLNBLLPO);
			LBKKHGLGIPH.KDFGIBAMGCN(BNOLMELDINH);
		}
		HOKEMLLEGDJ = OIAPNLFMIFI.IIOABMACGMK as RectTransform;
		HKJBEKPGENM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		uint hFECNFHCGGM = nGJAGBLHHFK.HFECNFHCGGM;
		int iNBEPFFJIJG = (int)Math.Min(nGJAGBLHHFK.PLOJGEPEHHL, 2147483647u);
		int num = HIHIFAFGBPG.ABHIINOGDJE(hFECNFHCGGM);
		HIHIFAFGBPG nHLEBPEOJLC = new HIHIFAFGBPG(hFECNFHCGGM, iNBEPFFJIJG, 0L, -1, 0, num, num, 0, 0, 0, MDGMOALONOI: false, 0u, 0uL);
		LBKKHGLGIPH.AGBIEHDPONB(new EEMEEGIEHAE(nHLEBPEOJLC), null);
		BNOLMELDINH();
	}

	private static PLPIBNFJGEE OHKDGKPGBHO(JBPHAKJJJHI.NGJAGBLHHFK DMLAAAJAFLL)
	{
		if (!DMLAAAJAFLL.KCCMFLEKIJF)
		{
			return PLPIBNFJGEE.NoReward;
		}
		if (!DMLAAAJAFLL.BBLMCHADOPG)
		{
			return PLPIBNFJGEE.Item;
		}
		return PLPIBNFJGEE.Jackpot;
	}

	private void KAKDOBHPNEC()
	{
		AHHDMGBFBKG gCEMMBPAAFA = GCEMMBPAAFA;
		int mINCOOPPMND = gCEMMBPAAFA.MINCOOPPMND;
		List<int> list = new List<int>();
		PLPIBNFJGEE? jOCLPKEJGPM = null;
		for (int i = 0; i < ILGGFPCLDGM.Count; i++)
		{
			JBPHAKJJJHI jBPHAKJJJHI = ILGGFPCLDGM.get_Item(i);
			if (!jBPHAKJJJHI.GEGFPOOFMCO.JBGNPIIMCGA)
			{
				list.Add(i);
				jOCLPKEJGPM = NGIMDNEGFAK(jOCLPKEJGPM, OHKDGKPGBHO(jBPHAKJJJHI.GEGFPOOFMCO));
			}
			jBPHAKJJJHI.KHBMDDCJILC(KOFFMKJAAGL: false);
		}
		if (jOCLPKEJGPM.HasValue)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(LHFAIECNCLM(jOCLPKEJGPM.Value));
		}
		AJFPOGNOKHE();
		foreach (int item in list)
		{
			gCEMMBPAAFA.ENMPFPFMGHF?.Invoke(mINCOOPPMND, item);
			if (GCEMMBPAAFA != gCEMMBPAAFA || BDMIKEEGEHP)
			{
				break;
			}
		}
	}

	private void NHAIILKHBBD(int JFDBEBMJNEE)
	{
		if (!IGLDIFEEBGM && !KHJGNCFHDKG && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < ICGPNFHCMJP)
		{
			int mINCOOPPMND = GCEMMBPAAFA.MINCOOPPMND;
			GCEMMBPAAFA.MINCOOPPMND = JFDBEBMJNEE;
			GOPPJIGNJPL();
			KOMCGNCMJOO(mINCOOPPMND, JFDBEBMJNEE);
			GCEMMBPAAFA.BILNJMFANJJ?.Invoke(JFDBEBMJNEE);
		}
	}

	private void IBNGOMEDHEE()
	{
		if (!KHJGNCFHDKG)
		{
			KHJGNCFHDKG = true;
			IGLDIFEEBGM = false;
			EGKBLNBLLPO();
			AJFPOGNOKHE();
			AHHDMGBFBKG aHHDMGBFBKG = (KHJGNCFHDKG ? GCEMMBPAAFA : null);
			if (aHHDMGBFBKG != null && aHHDMGBFBKG.NHMNLLPJGGG != null)
			{
				aHHDMGBFBKG.IDNFMHKAINI = OBBAHOMKLNP;
				aHHDMGBFBKG.NHMNLLPJGGG(aHHDMGBFBKG);
			}
			else
			{
				OBBAHOMKLNP();
			}
		}
	}

	private void GOPPJIGNJPL()
	{
		EGKBLNBLLPO();
		CEOKCIDFECE();
		CIBABFKLNAK = -1f;
		KFJBNEHDDLC = false;
		NEBGIAKMDNP nEBGIAKMDNP = ((ICGPNFHCMJP > 0) ? GCEMMBPAAFA.DLPFEINKOFO.get_Item(GCEMMBPAAFA.MINCOOPPMND) : null);
		KBHKHHBIFIK kBHKHHBIFIK = nEBGIAKMDNP?.NLCEOGLCJCH ?? KBHKHHBIFIK.Large;
		KLBBEPIBKAI.gameObject.JMHGAPHAOEO(nEBGIAKMDNP != null && kBHKHHBIFIK == KBHKHHBIFIK.Large);
		MMFLBHBHOPF.gameObject.JMHGAPHAOEO(nEBGIAKMDNP != null && kBHKHHBIFIK == KBHKHHBIFIK.Medium);
		IFMKHEEIDAH.gameObject.JMHGAPHAOEO(nEBGIAKMDNP != null && kBHKHHBIFIK == KBHKHHBIFIK.Small);
		HKHPLEGEKGJ = ((nEBGIAKMDNP == null) ? null : (kBHKHHBIFIK switch
		{
			KBHKHHBIFIK.Medium => KEEPOLHCEHC, 
			KBHKHHBIFIK.Large => DBIHDCGLJNI, 
			_ => OAEFDGDCFHP, 
		}));
		Sprite sprite = nEBGIAKMDNP?.IENFAKKIPEM;
		MHPNNDGPKKK.sprite = sprite;
		JNBJEFFDMKF.sprite = sprite;
		OAAMCNLDDEI.sprite = sprite;
		MHPNNDGPKKK.enabled = sprite != null;
		JNBJEFFDMKF.enabled = sprite != null;
		OAAMCNLDDEI.enabled = sprite != null;
		if (ICGPNFHCMJP > 0)
		{
			List<JBPHAKJJJHI.NGJAGBLHHFK> list = nEBGIAKMDNP?.CDLGLPAMBLK;
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					JBPHAKJJJHI jBPHAKJJJHI = new JBPHAKJJJHI(HKHPLEGEKGJ.JBJILGPFMHJ());
					JBPHAKJJJHI.NGJAGBLHHFK nGJAGBLHHFK = list.get_Item(i) ?? new JBPHAKJJJHI.NGJAGBLHHFK();
					list.set_Item(i, nGJAGBLHHFK);
					nGJAGBLHHFK.LFOBCGNGCPB = FKKHFNPNKLA;
					jBPHAKJJJHI.PKBKGFGNFBL(nGJAGBLHHFK);
					ILGGFPCLDGM.Add(jBPHAKJJJHI);
				}
			}
		}
		AJFPOGNOKHE();
	}

	private void IPPHGLHMOEI()
	{
		EGKBLNBLLPO();
		CEOKCIDFECE();
		IGLPEFHEKKP();
		GCEMMBPAAFA.MINCOOPPMND = Mathf.Clamp(GCEMMBPAAFA.MINCOOPPMND, 0, Mathf.Max(0, ICGPNFHCMJP - 1));
		DPOHGBJPFFE.SetBool("Bool", GCEMMBPAAFA.KFELHIGIMGK);
		for (int i = 0; i < ICGPNFHCMJP; i++)
		{
			LMIBPHFIBDL.Add(new FCLCEEHDEDC(BLEJMPNFAIP.JBJILGPFMHJ()));
		}
		GOPPJIGNJPL();
	}

	private static PLPIBNFJGEE NGIMDNEGFAK(PLPIBNFJGEE? JOCLPKEJGPM, PLPIBNFJGEE AHDNMPCLDBC)
	{
		if (!JOCLPKEJGPM.HasValue || AHDNMPCLDBC == PLPIBNFJGEE.Jackpot || (AHDNMPCLDBC == PLPIBNFJGEE.Item && JOCLPKEJGPM.Value == PLPIBNFJGEE.NoReward))
		{
			return AHDNMPCLDBC;
		}
		return JOCLPKEJGPM.Value;
	}
}
