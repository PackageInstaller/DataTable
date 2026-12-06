using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EHGCFCAFKJG
{
	private Action<EHGCFCAFKJG> LOGBMNGBADA;

	private uint CHAJHAJOLMC;

	private bool IGEOKNILOCF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton POFMNNHAAEL;

	private Animator JAJMNNHIIBI;

	private Image FLDNEBCDBOK;

	private RectTransform NDKDJMEBOGA;

	public uint BJHIGAPDGBP => CHAJHAJOLMC;

	public void KJFKOMLDANH(uint KLMEBCMCADN, Action<EHGCFCAFKJG> NJDAGJHMCED)
	{
		LOGBMNGBADA = NJDAGJHMCED;
		CHAJHAJOLMC = KLMEBCMCADN;
		IGEOKNILOCF = false;
		if (LKPKEOCIFAI.JLILODKNCMD.GetDataById(KLMEBCMCADN, ignoreEmpty: true) == null)
		{
			CHMLBMPKIFC dataById = LKPKEOCIFAI.COGEOKLKCHD.GetDataById(CHAJHAJOLMC);
			if (dataById != null && HOMJKCMHFCE.LCKCNCHCODK(CHAJHAJOLMC, HOMJKCMHFCE.AMIMOHLAOML.ChatEmojiGroup))
			{
				FLDNEBCDBOK.sprite = APCFNMEIDEM.ICELCMNAENC(dataById.GPCAEFFCAME);
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(dataById.AKJFLNJEBCF);
				IGEOKNILOCF = eOICOPLMKAL != null;
				if (eOICOPLMKAL != null)
				{
					bool jLDANEKNAAH = Singleton<EFGLCGLPMEC>.Instance.BBKJPEIENBE((uint)eOICOPLMKAL.BJHIGAPDGBP);
					NDKDJMEBOGA.KJKHOEOBEPE(jLDANEKNAAH);
					Singleton<EFGLCGLPMEC>.Instance.LPPHHKCLIHG((uint)eOICOPLMKAL.BJHIGAPDGBP);
				}
			}
		}
		else
		{
			if (CHAJHAJOLMC == 1)
			{
				IGEOKNILOCF = true;
				NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				OLNHKKBPACK dataById2 = LKPKEOCIFAI.ICFKGNNFGOI.GetDataById(CHAJHAJOLMC);
				if (dataById2 != null)
				{
					foreach (uint item in dataById2.BHKLIAFGFBL)
					{
						IHLIMPKMAMA dataById3 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(item);
						if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById3.CICBJAGANKJ, 0L) > 0)
						{
							IGEOKNILOCF = true;
							break;
						}
					}
				}
				bool flag = Singleton<EFGLCGLPMEC>.Instance.OODJEFLOJLI(CHAJHAJOLMC);
				NDKDJMEBOGA.KJKHOEOBEPE(flag && IGEOKNILOCF);
			}
			NKGECKMOJDA dataById4 = LKPKEOCIFAI.JLILODKNCMD.GetDataById(CHAJHAJOLMC);
			FLDNEBCDBOK.sprite = APCFNMEIDEM.FMDKIMCMDMB(dataById4.EHBOIAJGJIN);
		}
		JAJMNNHIIBI.SetBool("Bool", !IGEOKNILOCF);
	}

	public void OnSelect(bool GFDABLKFBKG)
	{
		POFMNNHAAEL.interactable = !GFDABLKFBKG;
	}

	public void MHEEICBDOEE()
	{
	}

	public EHGCFCAFKJG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		POFMNNHAAEL.ABKMCKCGHPF(LFOBCGNGCPB);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		POFMNNHAAEL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyEditAppearanceStickersTabItem");
		JAJMNNHIIBI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyEditAppearanceStickersTabItem");
		FLDNEBCDBOK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Sticker");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
	}

	private void LFOBCGNGCPB()
	{
		NKGECKMOJDA dataById = LKPKEOCIFAI.JLILODKNCMD.GetDataById(CHAJHAJOLMC, ignoreEmpty: true);
		if (!IGEOKNILOCF)
		{
			if (dataById == null)
			{
				CHMLBMPKIFC dataById2 = LKPKEOCIFAI.COGEOKLKCHD.GetDataById(CHAJHAJOLMC);
				PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById2.AKJFLNJEBCF);
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(801812), dataById3.MOLMKCBPIAH.EFBNCCHMFCE));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(dataById.PGDJCAMPOBP.EFBNCCHMFCE);
			}
		}
		else
		{
			LOGBMNGBADA?.Invoke(this);
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (dataById != null)
			{
				Singleton<EFGLCGLPMEC>.Instance.AHDFBIKMBLN(CHAJHAJOLMC);
			}
		}
	}
}
