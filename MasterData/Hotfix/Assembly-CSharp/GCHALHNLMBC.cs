using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCHALHNLMBC
{
	public class BIMCPHFNFBD
	{
		public uint EGKGCKCLHHJ;

		public int PNBPKKLHCFL;

		public int DOEHJPFKLKB;

		public uint AKEOICHKLHE;

		public uint EBPNDHLMNPO;

		public uint JNPLCJELDEL;

		public BIMCPHFNFBD()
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
	}

	public static Dictionary<uint, BIMCPHFNFBD> OCNIMIBCIFK;

	public static BIMCPHFNFBD CDDKDKDHOIF;

	public static List<BIMCPHFNFBD> HILAABBFJJK;

	private int IPECNGCHNGO;

	private int KNANNLAAHBJ;

	private int GBOCHNIMIFF;

	private float FCIMADDPAHC;

	private float EDGPCBKGKMI;

	private float ADPBOHLMKBJ;

	private float DGFMKLJFBMG;

	public float OJGNECENELD = 1f;

	private Dictionary<uint, EKFOMOJNKGE> AAINOFFMGAM = new Dictionary<uint, EKFOMOJNKGE>();

	private List<AGNFILFHBCB> KNNDOJMEFAE = new List<AGNFILFHBCB>();

	private List<int> EFJGFKNJMLJ = new List<int>();

	private NMHDNKPNEFD FCCAIMEGIKH;

	private Vector2 GHABIJICMBD;

	private bool CDPMGMCEJNF;

	private float BNBLPPCHNGP;

	private bool PAPIHIPJJIN;

	private Vector2 OEJLADFEAJP = Vector2.zero;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild AJEMLADMOJJ;

	private Text GAPBBEOBNKF;

	private SmoothMask BFOOEHPLIBB;

	private Component CDMHCAJBMCM;

	private Text ALECGJNLLNK;

	private Image FDDLDACIDGD;

	private RectTransform HFGHFMJGDEH;

	private GFButton HIGLKNNEFLP;

	private Animator KNLOEPNJDIK;

	[CompilerGenerated]
	private void OINPIOKKDDM(GameObject PJIBLJBPEAO)
	{
		LPIEOEAHMAG(0u);
	}

	private void LJFLJGFCBHF()
	{
		LKPKEOCIFAI.PMEFIGEBGOE.ForcePreLoadAll();
		OCNIMIBCIFK = new Dictionary<uint, BIMCPHFNFBD>();
		HILAABBFJJK = new List<BIMCPHFNFBD>();
		foreach (LAKKNGLBGFN item in LKPKEOCIFAI.PMEFIGEBGOE.GetList())
		{
			if (!OCNIMIBCIFK.ContainsKey(item.BJHIGAPDGBP))
			{
				OCNIMIBCIFK.Add(item.BJHIGAPDGBP, new BIMCPHFNFBD
				{
					EGKGCKCLHHJ = item.BJHIGAPDGBP
				});
			}
			if (item.JHKALBHFGFN != 0 && !OCNIMIBCIFK.ContainsKey(item.JHKALBHFGFN))
			{
				OCNIMIBCIFK.Add(item.JHKALBHFGFN, new BIMCPHFNFBD
				{
					EGKGCKCLHHJ = item.JHKALBHFGFN
				});
			}
			if (item.JHKALBHFGFN != 0)
			{
				if (item.NMMAOCKAJHG == 0)
				{
					OCNIMIBCIFK.get_Item(item.JHKALBHFGFN).AKEOICHKLHE = item.BJHIGAPDGBP;
				}
				if (item.NMMAOCKAJHG == 1)
				{
					OCNIMIBCIFK.get_Item(item.JHKALBHFGFN).EBPNDHLMNPO = item.BJHIGAPDGBP;
				}
				if (item.NMMAOCKAJHG == 2)
				{
					OCNIMIBCIFK.get_Item(item.JHKALBHFGFN).JNPLCJELDEL = item.BJHIGAPDGBP;
				}
				if (item.NGMKFKOODNE != 0)
				{
					HILAABBFJJK.Add(OCNIMIBCIFK.get_Item(item.BJHIGAPDGBP));
				}
			}
			else
			{
				CDDKDKDHOIF = OCNIMIBCIFK.get_Item(item.BJHIGAPDGBP);
			}
		}
		ICOGBBEABJB(CDDKDKDHOIF);
		HILAABBFJJK.Sort((BIMCPHFNFBD a, BIMCPHFNFBD b) => a.PNBPKKLHCFL - b.PNBPKKLHCFL);
	}

	private void NPCGIPDKIAJ()
	{
		Rect rect = HFGHFMJGDEH.parent.GetComponent<RectTransform>().rect;
		FCIMADDPAHC = (float)(-(IPECNGCHNGO + 1)) * 178f * OJGNECENELD + rect.width;
		FCIMADDPAHC = Mathf.Min(FCIMADDPAHC, 0f);
		ADPBOHLMKBJ = (float)(-(KNANNLAAHBJ + 1)) * 154f * OJGNECENELD + rect.height / 2f;
		ADPBOHLMKBJ = Mathf.Min(ADPBOHLMKBJ, 0f);
		DGFMKLJFBMG = ((float)(-GBOCHNIMIFF) + 1.5f) * 154f * OJGNECENELD - rect.height / 2f;
		DGFMKLJFBMG = Mathf.Max(DGFMKLJFBMG, 0f);
		Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
		anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, FCIMADDPAHC, EDGPCBKGKMI);
		anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, ADPBOHLMKBJ, DGFMKLJFBMG);
		HFGHFMJGDEH.anchoredPosition = anchoredPosition;
	}

	private async void IFECGGFBCEK()
	{
		(int, bool, bool, int, int) tuple = DNGPEKOHODC.BPFMKFIILKJ((int)Singleton<MHJIIPMGNOD>.Instance.MOMMBKHJCOP.LDGIGHCJCIM);
		var (num, _, _, _, _) = tuple;
		GAPBBEOBNKF.text = num.ToString();
		BFOOEHPLIBB.FillAmount = (float)tuple.Item4 / (float)tuple.Item5;
		FDDLDACIDGD.sprite = APCFNMEIDEM.NKNPPPJIJLH(LKPKEOCIFAI.PBKDJDIEMAG.JNOPFEMBNPM);
		ALECGJNLLNK.text = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.PBKDJDIEMAG.JNOPFEMBNPM, 0L).ToString();
		for (int i = 0; i < HILAABBFJJK.Count; i++)
		{
			BIMCPHFNFBD bIMCPHFNFBD = HILAABBFJJK.get_Item(i);
			LAKKNGLBGFN dataById = LKPKEOCIFAI.PMEFIGEBGOE.GetDataById(bIMCPHFNFBD.EGKGCKCLHHJ);
			if (dataById.DOOMPPCCIDO > num)
			{
				AGNFILFHBCB aGNFILFHBCB = new AGNFILFHBCB(AJEMLADMOJJ.GHHMGPGKEBD());
				aGNFILFHBCB.IIOABMACGMK.parent = HFGHFMJGDEH;
				KNNDOJMEFAE.Add(aGNFILFHBCB);
				aGNFILFHBCB.PKBKGFGNFBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2008010), dataById.DOOMPPCCIDO));
				int num2 = bIMCPHFNFBD.PNBPKKLHCFL + EFJGFKNJMLJ.Count + 1;
				aGNFILFHBCB.IIOABMACGMK.GetComponent<RectTransform>().anchoredPosition = new Vector2((float)num2 * 178f, (float)bIMCPHFNFBD.DOEHJPFKLKB * 154f);
				EFJGFKNJMLJ.Add(bIMCPHFNFBD.PNBPKKLHCFL);
			}
		}
		int index = 0;
		foreach (KeyValuePair<uint, BIMCPHFNFBD> VARIABLE in OCNIMIBCIFK)
		{
			index++;
			if (index % 10 == 0)
			{
				await UniTask.DelayFrame(1);
			}
			EKFOMOJNKGE eKFOMOJNKGE = new EKFOMOJNKGE(FAALMOIFKAC.GHHMGPGKEBD(), this);
			eKFOMOJNKGE.LCOBBBDGKOL(VARIABLE.Key);
			eKFOMOJNKGE.IIOABMACGMK.parent = HFGHFMJGDEH;
			AAINOFFMGAM.Add(VARIABLE.Key, eKFOMOJNKGE);
			int num3 = VARIABLE.Value.PNBPKKLHCFL + 1;
			foreach (int item in EFJGFKNJMLJ)
			{
				if (item <= VARIABLE.Value.PNBPKKLHCFL)
				{
					num3++;
				}
			}
			eKFOMOJNKGE.IIOABMACGMK.GetComponent<RectTransform>().anchoredPosition = new Vector2((float)num3 * 178f, (float)VARIABLE.Value.DOEHJPFKLKB * 154f);
			IPECNGCHNGO = Mathf.Max(IPECNGCHNGO, num3);
			KNANNLAAHBJ = Mathf.Max(KNANNLAAHBJ, VARIABLE.Value.DOEHJPFKLKB);
			GBOCHNIMIFF = Mathf.Min(GBOCHNIMIFF, VARIABLE.Value.DOEHJPFKLKB);
		}
		List<Transform> list = new List<Transform>();
		for (int j = 0; j < HFGHFMJGDEH.childCount; j++)
		{
			list.Add(HFGHFMJGDEH.GetChild(j));
		}
		list.Sort((Transform a, Transform b) =>
		{
			Vector3 localPosition = a.GetComponent<RectTransform>().localPosition;
			Vector3 localPosition2 = b.GetComponent<RectTransform>().localPosition;
			return (!Mathf.Approximately(localPosition.x, localPosition2.x)) ? ((int)(localPosition2.x - localPosition.x)) : ((int)(Mathf.Abs(localPosition2.y) - Mathf.Abs(localPosition.y)));
		});
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			list.get_Item(num4).SetSiblingIndex(num4);
		}
		int num5 = PGCDLFJOLEL.OOCOIBFDPPE("ESTalentView");
		if (num5 != 0)
		{
			ODADJEHOMHM((uint)num5);
		}
		NPCGIPDKIAJ();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public GCHALHNLMBC(Transform IIHMKDNGOAA, NMHDNKPNEFD NMMILDIJDLE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FCCAIMEGIKH = NMMILDIJDLE;
		if (OCNIMIBCIFK == null)
		{
			LJFLJGFCBHF();
		}
		CDMHCAJBMCM.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(HIGLKNNEFLP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LPIEOEAHMAG(0u);
		};
	}

	private void BPOKKMBHHMJ()
	{
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (Mathf.Abs(axis) > 0.01f)
		{
			MAKLGGOEBJD(OJGNECENELD + axis * 0.3f, Input.mousePosition);
		}
		if (Input.touchCount == 2)
		{
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			if (touch.phase == TouchPhase.Began || touch2.phase == TouchPhase.Began)
			{
				BNBLPPCHNGP = Vector2.Distance(touch.position, touch2.position);
				OEJLADFEAJP = (touch.position + touch2.position) * 0.5f;
				PAPIHIPJJIN = true;
			}
			else if (touch.phase == TouchPhase.Moved || touch2.phase == TouchPhase.Moved)
			{
				float num = Vector2.Distance(touch.position, touch2.position);
				float num2 = num - BNBLPPCHNGP;
				BNBLPPCHNGP = num;
				Vector2 lLEFBNOPGNC = (OEJLADFEAJP = (touch.position + touch2.position) * 0.5f);
				float nFAKDAMLPFE = OJGNECENELD + num2 * 0.005f;
				MAKLGGOEBJD(nFAKDAMLPFE, lLEFBNOPGNC);
			}
			if (touch.phase == TouchPhase.Ended || touch2.phase == TouchPhase.Ended)
			{
				PAPIHIPJJIN = false;
			}
		}
		else
		{
			PAPIHIPJJIN = false;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void CHFHCNLNBDG()
	{
		if (Input.GetMouseButtonDown(0))
		{
			CDPMGMCEJNF = true;
			GHABIJICMBD = Input.mousePosition;
		}
		if (Input.GetMouseButtonUp(0))
		{
			CDPMGMCEJNF = false;
		}
		if (CDPMGMCEJNF && !PAPIHIPJJIN)
		{
			Vector2 vector = Input.mousePosition;
			Vector2 vector2 = vector - GHABIJICMBD;
			GHABIJICMBD = vector;
			Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
			anchoredPosition += vector2;
			anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, FCIMADDPAHC, EDGPCBKGKMI);
			anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, ADPBOHLMKBJ, DGFMKLJFBMG);
			HFGHFMJGDEH.anchoredPosition = anchoredPosition;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		AJEMLADMOJJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentLock");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		BFOOEHPLIBB = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_LvExp");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_Info");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		HIGLKNNEFLP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CloseInfo");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void ODADJEHOMHM(uint EGKGCKCLHHJ)
	{
		EKFOMOJNKGE eKFOMOJNKGE = AAINOFFMGAM.get_Item(EGKGCKCLHHJ);
		Rect rect = (HFGHFMJGDEH.parent as RectTransform).rect;
		Vector2 vector = eKFOMOJNKGE.IIOABMACGMK.GetComponent<RectTransform>().anchoredPosition * OJGNECENELD - Vector2.right * rect.width;
		HFGHFMJGDEH.anchoredPosition = -vector;
		NPCGIPDKIAJ();
	}

	[CompilerGenerated]
	internal static void ICOGBBEABJB(BIMCPHFNFBD CDDKDKDHOIF)
	{
		if (CDDKDKDHOIF.AKEOICHKLHE != 0)
		{
			OCNIMIBCIFK.get_Item(CDDKDKDHOIF.AKEOICHKLHE).DOEHJPFKLKB = CDDKDKDHOIF.DOEHJPFKLKB + 1;
			OCNIMIBCIFK.get_Item(CDDKDKDHOIF.AKEOICHKLHE).PNBPKKLHCFL = CDDKDKDHOIF.PNBPKKLHCFL;
			ICOGBBEABJB(OCNIMIBCIFK.get_Item(CDDKDKDHOIF.AKEOICHKLHE));
		}
		if (CDDKDKDHOIF.EBPNDHLMNPO != 0)
		{
			OCNIMIBCIFK.get_Item(CDDKDKDHOIF.EBPNDHLMNPO).DOEHJPFKLKB = CDDKDKDHOIF.DOEHJPFKLKB;
			OCNIMIBCIFK.get_Item(CDDKDKDHOIF.EBPNDHLMNPO).PNBPKKLHCFL = CDDKDKDHOIF.PNBPKKLHCFL + 1;
			ICOGBBEABJB(OCNIMIBCIFK.get_Item(CDDKDKDHOIF.EBPNDHLMNPO));
		}
		if (CDDKDKDHOIF.JNPLCJELDEL != 0)
		{
			OCNIMIBCIFK.get_Item(CDDKDKDHOIF.JNPLCJELDEL).DOEHJPFKLKB = CDDKDKDHOIF.DOEHJPFKLKB - 1;
			OCNIMIBCIFK.get_Item(CDDKDKDHOIF.JNPLCJELDEL).PNBPKKLHCFL = CDDKDKDHOIF.PNBPKKLHCFL;
			ICOGBBEABJB(OCNIMIBCIFK.get_Item(CDDKDKDHOIF.JNPLCJELDEL));
		}
	}

	public async void PHDODLPGOMD()
	{
		IFECGGFBCEK();
	}

	private void MAKLGGOEBJD(float NFAKDAMLPFE, Vector2 LLEFBNOPGNC)
	{
		Rect rect = (HFGHFMJGDEH.parent as RectTransform).rect;
		Vector2 vector = LLEFBNOPGNC - rect.size / 2f;
		float num = Mathf.Clamp(NFAKDAMLPFE, 0.5f, 2f);
		HFGHFMJGDEH.localScale = Vector3.one * num;
		Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
		Vector2 vector2 = new Vector2(0f - anchoredPosition.x + rect.width / 2f + vector.x, 0f - anchoredPosition.y + vector.y) * (num / OJGNECENELD) - vector - Vector2.right * rect.width / 2f;
		HFGHFMJGDEH.anchoredPosition = -vector2;
		OJGNECENELD = num;
		NPCGIPDKIAJ();
	}

	public void LPIEOEAHMAG(uint EGKGCKCLHHJ)
	{
		FCCAIMEGIKH.LPIEOEAHMAG(EGKGCKCLHHJ);
		foreach (KeyValuePair<uint, EKFOMOJNKGE> item in AAINOFFMGAM)
		{
			item.Value.NKKEJDKGIKJ(EGKGCKCLHHJ == item.Key);
		}
		if (EGKGCKCLHHJ != 0)
		{
			PGCDLFJOLEL.JLMFMPLFJFL("ESTalentView", (int)EGKGCKCLHHJ);
			ODADJEHOMHM(EGKGCKCLHHJ);
		}
	}

	public void OPKEEBGFJPB()
	{
		foreach (KeyValuePair<uint, EKFOMOJNKGE> item in AAINOFFMGAM)
		{
			item.Value.LCOBBBDGKOL(item.Key);
		}
		ALECGJNLLNK.text = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.PBKDJDIEMAG.JNOPFEMBNPM, 0L).ToString();
	}

	public void KOGPBNFAJAA()
	{
		KNLOEPNJDIK.SetTrigger("FadeOut");
	}

	public void LKOLLIOIEBI()
	{
		foreach (KeyValuePair<uint, EKFOMOJNKGE> item in AAINOFFMGAM)
		{
			item.Value.LKOLLIOIEBI();
		}
		CHFHCNLNBDG();
		BPOKKMBHHMJ();
	}
}
