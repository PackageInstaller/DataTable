using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BFFHKLOFMKK : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	public class MAKKONKEPNN
	{
		public uint HEEEOGDNPJA;

		public uint APKDMNOIPMM;

		public int MAHLCDNNBGM;

		public int OGCCPIJNOAM;

		public uint KJPJCLPDAMB;

		public MAKKONKEPNN()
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

	public class OKAPEKPKDFD
	{
		public List<MAKKONKEPNN> NJNHBOEMPFD;

		public MapField<int, int> OJCPHOACFJD;

		public long ODCEBLHGCAF;

		public OKAPEKPKDFD()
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

	public class AEJBEBOHKBD
	{
		private Image GCLAMIDCKEG;

		private Text IOJBJAMMPDH;

		private Text MJMIPKLNPOA;

		private Transform EANLGNOHIBE;

		public void PKBKGFGNFBL(int JOAGHNNAEOK, int APHANDKEJDG, int HIIEBLHKJGL)
		{
			if (JOAGHNNAEOK != 99)
			{
				LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(JOAGHNNAEOK);
				if (dataById != null)
				{
					GCLAMIDCKEG.sprite = APCFNMEIDEM.LJKFCBPIPDA(dataById.GPCAEFFCAME);
					IOJBJAMMPDH.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
					int num = Math.Max(0, HIIEBLHKJGL - APHANDKEJDG);
					MJMIPKLNPOA.text = $"{HIIEBLHKJGL} ({APHANDKEJDG}+<color=#f26c1c>{num}</color>)";
				}
			}
			else
			{
				PNENEHKELPM dataById2 = LKPKEOCIFAI.BIIPAPPFFCK.GetDataById(JOAGHNNAEOK);
				if (dataById2 != null)
				{
					IOJBJAMMPDH.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
					MJMIPKLNPOA.text = HIIEBLHKJGL.ToString();
				}
			}
		}

		public AEJBEBOHKBD(Transform IIHMKDNGOAA)
		{
			EANLGNOHIBE = IIHMKDNGOAA;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			GCLAMIDCKEG = component.GMBACJEEACH<Image>("mImg_Icon");
			IOJBJAMMPDH = component.GMBACJEEACH<Text>("mText_Target");
			MJMIPKLNPOA = component.GMBACJEEACH<Text>("mText_Score");
		}

		public void GCOIBHGFMOC()
		{
			if (EANLGNOHIBE != null)
			{
				UnityEngine.Object.Destroy(EANLGNOHIBE.gameObject);
			}
		}
	}

	private List<AEJBEBOHKBD> DJGEKMHGNPA = new List<AEJBEBOHKBD>();

	private ScrollListChild GFDHHKJNIFA;

	private ScrollListChild PDDLPFJBCBI;

	private ScrollListChild NEICJGDIFFP;

	private ScrollListChild OECOJPOMADE;

	private Transform GNHBEGJJEED;

	private List<GameObject> MMGJLNOIMII = new List<GameObject>();

	private GameObject PBFJJAJHICJ;

	private Transform GOIFNBNAMII;

	private Button LNBCPIMEHFM;

	private OKAPEKPKDFD PENPPFHAHML;

	private SortedDictionary<int, int> CIAHLLMOAPE;

	private long MGIFOAJLKNM;

	private void FCIIEMICPAB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long num = (long)IHIJNGMLPPK.PGLIFEADPLM;
		if (num != MGIFOAJLKNM)
		{
			return;
		}
		uint num2 = (uint)IHIJNGMLPPK.NGKDJOAJPGD;
		for (int i = 0; i < PENPPFHAHML.NJNHBOEMPFD.Count; i++)
		{
			if (PENPPFHAHML.NJNHBOEMPFD.get_Item(i) == null || PENPPFHAHML.NJNHBOEMPFD.get_Item(i).HEEEOGDNPJA != num2)
			{
				continue;
			}
			HDNNIADDKFP hDNNIADDKFP = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JOJMBLJNNMO(num);
			if (hDNNIADDKFP != null)
			{
				HDNNIADDKFP.BJNMEKJOMEP bJNMEKJOMEP = hDNNIADDKFP.DKINGJJOJHC(num2);
				if (bJNMEKJOMEP != null)
				{
					PENPPFHAHML.NJNHBOEMPFD.get_Item(i).MAHLCDNNBGM = bJNMEKJOMEP.MAHLCDNNBGM;
					PENPPFHAHML.NJNHBOEMPFD.get_Item(i).OGCCPIJNOAM = bJNMEKJOMEP.OGCCPIJNOAM;
					break;
				}
			}
			return;
		}
		HPENAOJMLLP();
		CBLMJNIKHFN();
	}

	public BFFHKLOFMKK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FAGHHFMMNLH()
	{
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		GFDHHKJNIFA = component.GMBACJEEACH<ScrollListChild>("mGrpAttribute");
		NEICJGDIFFP = component.GMBACJEEACH<ScrollListChild>("mGrpAttributeOnly");
		PDDLPFJBCBI = component.GMBACJEEACH<ScrollListChild>("mGrpActiveSkill");
		OECOJPOMADE = component.GMBACJEEACH<ScrollListChild>("mGrpPassiveSKill");
		GNHBEGJJEED = component.GMBACJEEACH<Transform>("mActiveSkill");
		LNBCPIMEHFM = component.GMBACJEEACH<Button>("mBtnClose");
		LNBCPIMEHFM.ABKMCKCGHPF(GPPHFCCOBHM);
		GOIFNBNAMII = component.GMBACJEEACH<Transform>("mPassive");
		GOIFNBNAMII.KJKHOEOBEPE(JLDANEKNAAH: false);
		PENPPFHAHML = (OKAPEKPKDFD)MDOEPDEILIN;
		MGIFOAJLKNM = PENPPFHAHML.ODCEBLHGCAF;
		if (PENPPFHAHML.OJCPHOACFJD != null)
		{
			CIAHLLMOAPE = new SortedDictionary<int, int>(PENPPFHAHML.OJCPHOACFJD);
		}
		MHCKECCEIAH.LAHMENLJLNI(component.GMBACJEEACH<Transform>("mGrpClose")).ABKMCKCGHPF(GPPHFCCOBHM);
		Singleton<MessageSystemEx>.Instance.AddListener(97u, FCIIEMICPAB);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		int num = 0;
		if (CIAHLLMOAPE != null)
		{
			List<uint> list = CHBCOICEBKF.JOHNBBIBBNC(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
			foreach (KeyValuePair<int, int> item in CIAHLLMOAPE)
			{
				uint aPHANDKEJDG = 0u;
				int num2 = item.Key - 1;
				if (num2 >= 0 && num2 < list.Count)
				{
					aPHANDKEJDG = list.get_Item(num2);
				}
				if (DJGEKMHGNPA.Count <= num)
				{
					ScrollListChild scrollListChild = null;
					if (item.Key == 99)
					{
						GFDHHKJNIFA.KJKHOEOBEPE(JLDANEKNAAH: false);
						scrollListChild = NEICJGDIFFP;
					}
					else
					{
						NEICJGDIFFP.KJKHOEOBEPE(JLDANEKNAAH: false);
						scrollListChild = GFDHHKJNIFA;
					}
					scrollListChild.KJKHOEOBEPE(JLDANEKNAAH: true);
					AEJBEBOHKBD aEJBEBOHKBD = new AEJBEBOHKBD(scrollListChild.GHHMGPGKEBD(scrollListChild.transform));
					aEJBEBOHKBD.PKBKGFGNFBL(item.Key, (int)aPHANDKEJDG, item.Value);
					DJGEKMHGNPA.Add(aEJBEBOHKBD);
				}
				else
				{
					DJGEKMHGNPA.get_Item(num).PKBKGFGNFBL(item.Key, 0, item.Value);
				}
				num++;
			}
		}
		HPENAOJMLLP();
		CBLMJNIKHFN();
	}

	private void CBLMJNIKHFN()
	{
		foreach (GameObject item in MMGJLNOIMII)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GOIFNBNAMII.KJKHOEOBEPE(PENPPFHAHML.NJNHBOEMPFD.Count > 1);
		for (int i = 1; i < PENPPFHAHML.NJNHBOEMPFD.Count; i++)
		{
			MAKKONKEPNN kLCFBEJPPAH = PENPPFHAHML.NJNHBOEMPFD.get_Item(i);
			int num = i - 1;
			if (MMGJLNOIMII.Count <= num)
			{
				MMGJLNOIMII.Add(OECOJPOMADE.GHHMGPGKEBD(OECOJPOMADE.transform).gameObject);
			}
			MMGJLNOIMII.get_Item(num).KJKHOEOBEPE(JLDANEKNAAH: true);
			OBPNFKJFBJO(MMGJLNOIMII.get_Item(num), kLCFBEJPPAH);
		}
	}

	private void GPPHFCCOBHM()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(97u, FCIIEMICPAB);
		base.FALCDMCOLAO();
		foreach (AEJBEBOHKBD item in DJGEKMHGNPA)
		{
			item.GCOIBHGFMOC();
		}
		DJGEKMHGNPA.Clear();
		if (PBFJJAJHICJ != null)
		{
			UnityEngine.Object.Destroy(PBFJJAJHICJ);
		}
		foreach (GameObject item2 in MMGJLNOIMII)
		{
			if (item2 != null)
			{
				UnityEngine.Object.Destroy(item2);
			}
		}
		MMGJLNOIMII.Clear();
	}

	private void OBPNFKJFBJO(GameObject IIHMKDNGOAA, MAKKONKEPNN KLCFBEJPPAH)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		UIRichText uIRichText = component.GMBACJEEACH<UIRichText>("mTextDesc");
		Text text = component.GMBACJEEACH<Text>("mTextSteay");
		Image image = component.GMBACJEEACH<Image>("mIcon");
		Text text2 = component.GMBACJEEACH<Text>("mTextName");
		Text text3 = component.GMBACJEEACH<Text>("mTextType");
		Text text4 = component.GMBACJEEACH<Text>("mTextCostName");
		Text text5 = component.GMBACJEEACH<Text>("mTextCostNum");
		UIRichText uIRichText2 = component.GMBACJEEACH<UIRichText>("mTextCostDes");
		component.GMBACJEEACH<ScrollListChild>("mGrpTab");
		Transform aAKDAINNPBB = component.GMBACJEEACH<Transform>("mGrpTabNum");
		Transform aAKDAINNPBB2 = component.GMBACJEEACH<Transform>("mGrpCD");
		Text text6 = component.GMBACJEEACH<Text>("mTextCD");
		Transform aAKDAINNPBB3 = component.GMBACJEEACH<Transform>("mGrpRange");
		Text text7 = component.GMBACJEEACH<Text>("mTextRang");
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(KLCFBEJPPAH.HEEEOGDNPJA);
		BGEEAGJOFJG dataById2 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(KLCFBEJPPAH.APKDMNOIPMM);
		image.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById.HJANMMINPGN);
		text2.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM) + " " + string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), dataById2.OBOANGJFEJP);
		string aHNGDJFGGCL = FKMFKJHEBJL.EFNLGEADBIC(dataById.BJHIGAPDGBP, PIICEPJKBHJ: false, 0u, null, StageSide.Player1, HDOJJLEPBFK: false);
		uIRichText.text = EOICOPLMKAL.JGDNDCLHBNO(dataById.BJHIGAPDGBP, aHNGDJFGGCL);
		uIRichText.EDGMLECEGOB(null, LMIFAPIKJAL: true, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		string text8 = FKMFKJHEBJL.KBGHPMDONAK(dataById);
		if (!string.IsNullOrEmpty(text8))
		{
			uint result = uint.MaxValue;
			if (uint.TryParse(text8, out result) && result == 0)
			{
				text.gameObject.SetActive(value: false);
			}
			else
			{
				text.text = HOMJKCMHFCE.OEFJKLGKDEC(80344) + text8;
				text.gameObject.SetActive(value: true);
			}
		}
		else
		{
			text.gameObject.SetActive(value: false);
		}
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.ODOBCCGIBNF)))
		{
			text3.text = dataById.ODOBCCGIBNF.EFBNCCHMFCE;
			text3.gameObject.SetActive(value: true);
		}
		else
		{
			text3.gameObject.SetActive(value: false);
		}
		uIRichText2.text = dataById2.CNNHHFENDHO.EFBNCCHMFCE;
		text4.text = string.Concat(str1: (dataById2.FBBDFIPODGI != -1) ? dataById2.FBBDFIPODGI.ToString() : KLCFBEJPPAH.MAHLCDNNBGM.ToString(), str0: LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6074L).NHIJNFCHPLL.EFBNCCHMFCE);
		text5.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6075L).NHIJNFCHPLL.EFBNCCHMFCE + KLCFBEJPPAH.MAHLCDNNBGM + "/" + KLCFBEJPPAH.OGCCPIJNOAM;
		aAKDAINNPBB2.KJKHOEOBEPE(dataById.LMFMNLLOOPJ != 0);
		text6.text = dataById.LMFMNLLOOPJ.ToString();
		if (KLCFBEJPPAH.KJPJCLPDAMB != 0)
		{
			aAKDAINNPBB3.KJKHOEOBEPE(JLDANEKNAAH: true);
			text7.text = KLCFBEJPPAH.KJPJCLPDAMB.ToString();
		}
		else
		{
			aAKDAINNPBB3.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		aAKDAINNPBB.KJKHOEOBEPE(dataById.LMFMNLLOOPJ != 0 || KLCFBEJPPAH.KJPJCLPDAMB != 0);
	}

	private void HPENAOJMLLP()
	{
		MAKKONKEPNN mAKKONKEPNN = PENPPFHAHML.NJNHBOEMPFD.get_Item(0);
		GNHBEGJJEED.KJKHOEOBEPE(mAKKONKEPNN != null);
		if (mAKKONKEPNN != null)
		{
			if (PBFJJAJHICJ == null)
			{
				PBFJJAJHICJ = PDDLPFJBCBI.GHHMGPGKEBD(PDDLPFJBCBI.transform).gameObject;
			}
			OBPNFKJFBJO(PBFJJAJHICJ, mAKKONKEPNN);
		}
	}
}
