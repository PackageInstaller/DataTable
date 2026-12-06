using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GBAGAGLJNAD
{
	[CompilerGenerated]
	private sealed class EINEPOOHPML
	{
		public OIJFLKHENML item;

		public int itemNum;

		public long relateId;

		public KOOODOBOGBA.OFPKOLFGBEM uiGroupType;

		public Button button;

		public MPCAEBJJGFD transItem;

		public Image icon;

		public Image rank;

		public Text textNum;

		public Transform qualityNum;

		public LuaBindingNew bindingNew;

		public EINEPOOHPML()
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

		internal void FCONHNFENPO()
		{
			MFHKLOCOCCF(item, itemNum, relateId, uiGroupType);
		}

		internal void IKMHCALOHOC(object _)
		{
			PLCBAEFCBIO CS_0024_003C_003E8__locals9 = new PLCBAEFCBIO();
			CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1 = this;
			button.interactable = true;
			CS_0024_003C_003E8__locals9.itemConfig = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(transItem.IMJMMNPMIEH);
			icon.sprite = APCFNMEIDEM.JDOODAFMHIC((int)CS_0024_003C_003E8__locals9.itemConfig.IHCHOJFOAAJ);
			if ((bool)rank)
			{
				rank.color = HOMJKCMHFCE.BNKHNBLJLLJ(CS_0024_003C_003E8__locals9.itemConfig.LLHOLOLDGHL, rank.color.a);
			}
			if (transItem.INBEPFFJIJG == 0)
			{
				textNum.text = "";
			}
			else
			{
				textNum.text = transItem.INBEPFFJIJG.ToString();
			}
			textNum.KJKHOEOBEPE(JLDANEKNAAH: true);
			qualityNum.KJKHOEOBEPE(JLDANEKNAAH: true);
			bindingNew.GMBACJEEACH<Image>("mImage_Rank").color = HOMJKCMHFCE.BNKHNBLJLLJ(CS_0024_003C_003E8__locals9.itemConfig.LLHOLOLDGHL);
			button.onClick.AddListener(() =>
			{
				MFHKLOCOCCF(CS_0024_003C_003E8__locals9.itemConfig, CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.transItem.INBEPFFJIJG, CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.relateId, CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.uiGroupType);
			});
		}
	}

	[CompilerGenerated]
	private sealed class PLCBAEFCBIO
	{
		public OIJFLKHENML itemConfig;

		public EINEPOOHPML CS_0024_003C_003E8__locals1;

		internal void JENNENDBFEG()
		{
			MFHKLOCOCCF(itemConfig, CS_0024_003C_003E8__locals1.transItem.INBEPFFJIJG, CS_0024_003C_003E8__locals1.relateId, CS_0024_003C_003E8__locals1.uiGroupType);
		}

		public PLCBAEFCBIO()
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

	private static List<GameObject> BNHJFJNDFOE = new List<GameObject>();

	private static List<AJKNCHEJGEA> AIBAMMOKPLI = new List<AJKNCHEJGEA>();

	private static Dictionary<ulong, Transform> DCNJKKLGHLH = new Dictionary<ulong, Transform>();

	private static bool IONACGPJEEN = false;

	public static void FIGAEPEAOKO(uint KOKKEMABOMA, uint KKNJLNOCKJM, Transform GLBFMEOGCKC, MDGFLBGGDFO.OPJHIDONIBK LMHAKMJOBEO, IPJEBGDPLAL FHHHHHIMABG = IPJEBGDPLAL.NormalStage, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		FIGAEPEAOKO(HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA), (int)KKNJLNOCKJM, 1001L, GLBFMEOGCKC, LMHAKMJOBEO, FHHHHHIMABG, NCIOMIIICEK);
	}

	public static void GCOIBHGFMOC()
	{
		foreach (AJKNCHEJGEA item in AIBAMMOKPLI)
		{
			item.OFCHJEBIIKP();
		}
		AIBAMMOKPLI.Clear();
		foreach (GameObject item2 in BNHJFJNDFOE)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2);
		}
		BNHJFJNDFOE.Clear();
		DCNJKKLGHLH.Clear();
		IONACGPJEEN = false;
	}

	public static void FIGAEPEAOKO(OIJFLKHENML OIAPNLFMIFI, int KKNJLNOCKJM, long FLHJHNHEODB, Transform GLBFMEOGCKC, MDGFLBGGDFO.OPJHIDONIBK LMHAKMJOBEO, IPJEBGDPLAL FHHHHHIMABG = IPJEBGDPLAL.NormalStage, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default, MPCAEBJJGFD JAEDOOLNAIE = null)
	{
		EINEPOOHPML CS_0024_003C_003E8__locals77 = new EINEPOOHPML();
		CS_0024_003C_003E8__locals77.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals77.itemNum = KKNJLNOCKJM;
		CS_0024_003C_003E8__locals77.relateId = FLHJHNHEODB;
		CS_0024_003C_003E8__locals77.uiGroupType = NCIOMIIICEK;
		CS_0024_003C_003E8__locals77.transItem = JAEDOOLNAIE;
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComItem.prefab");
		gameObject.gameObject.transform.SetParent(GLBFMEOGCKC, worldPositionStays: false);
		BNHJFJNDFOE.Add(gameObject);
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		CS_0024_003C_003E8__locals77.bindingNew = gameObject.GetComponent<LuaBindingNew>();
		CS_0024_003C_003E8__locals77.icon = CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Image>("mImage_Icon");
		CS_0024_003C_003E8__locals77.qualityNum = CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Transform>("mTrans_QualityNum");
		CS_0024_003C_003E8__locals77.textNum = CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Text>("mText_Num");
		CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Image>("mImage_Rank").color = HOMJKCMHFCE.BNKHNBLJLLJ(CS_0024_003C_003E8__locals77.item.LLHOLOLDGHL);
		CS_0024_003C_003E8__locals77.rank = CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Image>("mImage_Rank2");
		Transform transform = CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Transform>("mTrans_SpIcon");
		Transform transform2 = CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Transform>("mTrans_SuitRoot");
		Image image = CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Image>("mImage_SuitIcon");
		Transform transform3 = CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Transform>("mTrans_Lock");
		transform3.KJKHOEOBEPE(JLDANEKNAAH: false);
		DCNJKKLGHLH.set_Item((ulong)CS_0024_003C_003E8__locals77.relateId, transform3);
		if ((bool)CS_0024_003C_003E8__locals77.rank)
		{
			CS_0024_003C_003E8__locals77.rank.color = HOMJKCMHFCE.BNKHNBLJLLJ(CS_0024_003C_003E8__locals77.item.LLHOLOLDGHL, CS_0024_003C_003E8__locals77.rank.color.a);
		}
		if (CS_0024_003C_003E8__locals77.item.PAPJDGEPNMB == 20)
		{
			CS_0024_003C_003E8__locals77.textNum.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), "1");
			EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CS_0024_003C_003E8__locals77.item.FJOHFBDLKDH[0]);
			CS_0024_003C_003E8__locals77.icon.sprite = APCFNMEIDEM.DFDJADKKMKI(dataById.NOAHFPNCGBI);
			CS_0024_003C_003E8__locals77.qualityNum?.gameObject.SetActive(value: true);
		}
		else if (CS_0024_003C_003E8__locals77.item.PAPJDGEPNMB == 21)
		{
			PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL((ulong)CS_0024_003C_003E8__locals77.relateId);
			CS_0024_003C_003E8__locals77.qualityNum.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (pACDLCIAFCK != null)
			{
				PACDLCIAFCK.JIICLDIDBJN(CS_0024_003C_003E8__locals77.textNum, pACDLCIAFCK);
				transform.gameObject.SetActive(pACDLCIAFCK.AJNDDJCCPAL);
				if (Singleton<PCJKIFLOMPO>.Instance.CPFDFBDLDFF)
				{
					PACDLCIAFCK pACDLCIAFCK2 = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL((ulong)CS_0024_003C_003E8__locals77.relateId);
					if (pACDLCIAFCK2 != null)
					{
						transform3.KJKHOEOBEPE(Singleton<PCJKIFLOMPO>.Instance.FHIPFDHBNCI(pACDLCIAFCK2));
					}
				}
				if (pACDLCIAFCK.NJHNENBKMKG != null && pACDLCIAFCK.NJHNENBKMKG.GIJACPNFDLI == 3)
				{
					transform2.gameObject.SetActive(value: true);
					MNBCNOONEKO dataById2 = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(pACDLCIAFCK.INOOHKKLAAB, ignoreEmpty: true);
					if (dataById2 != null)
					{
						image.sprite = APCFNMEIDEM.FBMOGCADFJD(dataById2.HOLIGFLIEDK, LEMLBJJJKHP: false);
					}
				}
			}
		}
		else
		{
			Image image2 = CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Image>("mImg_RightTop");
			CS_0024_003C_003E8__locals77.qualityNum?.gameObject.SetActive(CS_0024_003C_003E8__locals77.itemNum > 0);
			if (CS_0024_003C_003E8__locals77.itemNum == 0)
			{
				CS_0024_003C_003E8__locals77.textNum.text = "";
			}
			else
			{
				CS_0024_003C_003E8__locals77.textNum.text = CS_0024_003C_003E8__locals77.itemNum.ToString();
			}
			switch (LMHAKMJOBEO)
			{
			case MDGFLBGGDFO.OPJHIDONIBK.firstDrop:
				image2.gameObject.SetActive(value: true);
				image2.sprite = APCFNMEIDEM.ACHCGHOFJCD("Icon_First");
				break;
			case MDGFLBGGDFO.OPJHIDONIBK.extra:
				image2.gameObject.SetActive(value: true);
				image2.sprite = APCFNMEIDEM.ACHCGHOFJCD("Icon_ItemExtra");
				break;
			case MDGFLBGGDFO.OPJHIDONIBK.Sp:
				image2.gameObject.SetActive(value: true);
				NMKGHEGLCDG(image2, MDGFLBGGDFO.OPJHIDONIBK.Sp, FHHHHHIMABG);
				break;
			case MDGFLBGGDFO.OPJHIDONIBK.S:
				image2.gameObject.SetActive(value: true);
				NMKGHEGLCDG(image2, MDGFLBGGDFO.OPJHIDONIBK.S, FHHHHHIMABG);
				break;
			case MDGFLBGGDFO.OPJHIDONIBK.A:
				image2.gameObject.SetActive(value: true);
				NMKGHEGLCDG(image2, MDGFLBGGDFO.OPJHIDONIBK.A, FHHHHHIMABG);
				break;
			case MDGFLBGGDFO.OPJHIDONIBK.B:
				image2.gameObject.SetActive(value: true);
				NMKGHEGLCDG(image2, MDGFLBGGDFO.OPJHIDONIBK.B, FHHHHHIMABG);
				break;
			case MDGFLBGGDFO.OPJHIDONIBK.treasureBox:
				image2.gameObject.SetActive(value: true);
				image2.sprite = APCFNMEIDEM.ACHCGHOFJCD("Icon_Treasure");
				break;
			case MDGFLBGGDFO.OPJHIDONIBK.lobbyStaminaTransfer:
				image2.gameObject.SetActive(value: true);
				APCFNMEIDEM.KCDPEBICDPI("Icon_LobbyBuff", image2);
				break;
			}
		}
		if (LMHAKMJOBEO == MDGFLBGGDFO.OPJHIDONIBK.actDropUp)
		{
			Image image3 = CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Image>("mImg_RightTop");
			image3.gameObject.SetActive(value: true);
			image3.sprite = APCFNMEIDEM.ACHCGHOFJCD("Icon_Dropup");
		}
		CS_0024_003C_003E8__locals77.button = gameObject.transform.GetComponent<Button>();
		CS_0024_003C_003E8__locals77.button.onClick.AddListener(() =>
		{
			MFHKLOCOCCF(CS_0024_003C_003E8__locals77.item, CS_0024_003C_003E8__locals77.itemNum, CS_0024_003C_003E8__locals77.relateId, CS_0024_003C_003E8__locals77.uiGroupType);
		});
		if (CS_0024_003C_003E8__locals77.item.PAPJDGEPNMB != 20)
		{
			CS_0024_003C_003E8__locals77.icon.sprite = APCFNMEIDEM.JDOODAFMHIC((int)CS_0024_003C_003E8__locals77.item.IHCHOJFOAAJ);
		}
		if (CS_0024_003C_003E8__locals77.transItem == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals77.button.interactable = false;
		CS_0024_003C_003E8__locals77.button.onClick.RemoveAllListeners();
		CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Transform>("mTrans_CardDisplay").KJKHOEOBEPE(JLDANEKNAAH: true);
		AJKNCHEJGEA item = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object _) =>
		{
			PLCBAEFCBIO CS_0024_003C_003E8__locals81 = new PLCBAEFCBIO();
			CS_0024_003C_003E8__locals81.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals77;
			CS_0024_003C_003E8__locals77.button.interactable = true;
			CS_0024_003C_003E8__locals81.itemConfig = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals77.transItem.IMJMMNPMIEH);
			CS_0024_003C_003E8__locals77.icon.sprite = APCFNMEIDEM.JDOODAFMHIC((int)CS_0024_003C_003E8__locals81.itemConfig.IHCHOJFOAAJ);
			if ((bool)CS_0024_003C_003E8__locals77.rank)
			{
				CS_0024_003C_003E8__locals77.rank.color = HOMJKCMHFCE.BNKHNBLJLLJ(CS_0024_003C_003E8__locals81.itemConfig.LLHOLOLDGHL, CS_0024_003C_003E8__locals77.rank.color.a);
			}
			if (CS_0024_003C_003E8__locals77.transItem.INBEPFFJIJG == 0)
			{
				CS_0024_003C_003E8__locals77.textNum.text = "";
			}
			else
			{
				CS_0024_003C_003E8__locals77.textNum.text = CS_0024_003C_003E8__locals77.transItem.INBEPFFJIJG.ToString();
			}
			CS_0024_003C_003E8__locals77.textNum.KJKHOEOBEPE(JLDANEKNAAH: true);
			CS_0024_003C_003E8__locals77.qualityNum.KJKHOEOBEPE(JLDANEKNAAH: true);
			CS_0024_003C_003E8__locals77.bindingNew.GMBACJEEACH<Image>("mImage_Rank").color = HOMJKCMHFCE.BNKHNBLJLLJ(CS_0024_003C_003E8__locals81.itemConfig.LLHOLOLDGHL);
			CS_0024_003C_003E8__locals77.button.onClick.AddListener(() =>
			{
				MFHKLOCOCCF(CS_0024_003C_003E8__locals81.itemConfig, CS_0024_003C_003E8__locals81.CS_0024_003C_003E8__locals1.transItem.INBEPFFJIJG, CS_0024_003C_003E8__locals81.CS_0024_003C_003E8__locals1.relateId, CS_0024_003C_003E8__locals81.CS_0024_003C_003E8__locals1.uiGroupType);
			});
		});
		AIBAMMOKPLI.Add(item);
	}

	public static void FIGAEPEAOKO(OBLKDALNBPJ KBCLEDBADHK, Transform GLBFMEOGCKC, MDGFLBGGDFO.OPJHIDONIBK LMHAKMJOBEO, IPJEBGDPLAL FHHHHHIMABG = IPJEBGDPLAL.NormalStage)
	{
		FIGAEPEAOKO(HOMJKCMHFCE.OMFPOKKFHHO(KBCLEDBADHK.HFECNFHCGGM), KBCLEDBADHK.MBDABOECGJH, KBCLEDBADHK.ABKBJNOANEB, GLBFMEOGCKC, LMHAKMJOBEO, FHHHHHIMABG, KOOODOBOGBA.OFPKOLFGBEM.Default, KBCLEDBADHK.JAEDOOLNAIE);
	}

	public static void AJICKLGBPIO()
	{
		IONACGPJEEN = true;
	}

	private static void MFHKLOCOCCF(OIJFLKHENML OEDJAIAEONJ, int KKNJLNOCKJM, long FLHJHNHEODB, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		if (OEDJAIAEONJ.PAPJDGEPNMB == 10)
		{
			Singleton<BAOMMGKLFOI>.Instance.NFGAIENEODE((uint)OEDJAIAEONJ.FJOHFBDLKDH[0], KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		else
		{
			NLMJDPDDGON.JLKLAKGIIAK(OEDJAIAEONJ, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, (ulong)FLHJHNHEODB, null, LEOJMAMPPDH: true, FIODDCNPDGO: false, OEAHHPPIFJI: false, NCIOMIIICEK == KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	public static void BAIODOJLDJJ()
	{
		foreach (KeyValuePair<ulong, Transform> item in DCNJKKLGHLH)
		{
			ulong key = item.Key;
			Transform value = item.Value;
			PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(key);
			if (pACDLCIAFCK != null && value != null)
			{
				value.KJKHOEOBEPE(pACDLCIAFCK.OCPCPAPOHFG);
			}
		}
	}

	public GBAGAGLJNAD()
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

	private static void MFHKLOCOCCF(OBLKDALNBPJ KHODIPABKJM)
	{
		MFHKLOCOCCF(HOMJKCMHFCE.OMFPOKKFHHO(KHODIPABKJM.HFECNFHCGGM), KHODIPABKJM.MBDABOECGJH, KHODIPABKJM.ABKBJNOANEB);
	}

	private static void NMKGHEGLCDG(Image HOLIGFLIEDK, MDGFLBGGDFO.OPJHIDONIBK LMHAKMJOBEO, IPJEBGDPLAL FHHHHHIMABG = IPJEBGDPLAL.NormalStage)
	{
		if (FHHHHHIMABG == IPJEBGDPLAL.EventScoreStage)
		{
			APCFNMEIDEM.PHILPLBDEFB(HOLIGFLIEDK, (uint)LMHAKMJOBEO);
		}
		else
		{
			HOLIGFLIEDK.sprite = APCFNMEIDEM.ACHCGHOFJCD($"Icon_GoldRated{(uint)LMHAKMJOBEO}");
		}
	}
}
