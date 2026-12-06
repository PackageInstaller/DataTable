using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BLHPNPDCHLA
{
	private enum ONDNNMJECLP
	{
		None,
		Common,
		CanReceive,
		Complete
	}

	[CompilerGenerated]
	private sealed class PGLDKADIAPD
	{
		public PCKJBOOBLFM taskData;

		internal void AHJGIHDPLNG(GameObject o)
		{
			Singleton<MMDKDKCBNDC>.Instance.IEAHAKCACPP(taskData.IHCHOJFOAAJ);
		}

		public PGLDKADIAPD()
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

		internal void IONALCKIEOG(GameObject o)
		{
			if (taskData.HDJGHIGNODI != "")
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(taskData.HDJGHIGNODI));
			}
		}
	}

	private PCKJBOOBLFM OMHKNCEOJCI;

	private ONDNNMJECLP HOEPENOLMLG;

	private MJHJCPICCOD GLDNHPMNLLD;

	private GameObject OOGBJHCAIFM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EGGFMCMCMOK;

	private RectTransform HJACHMMDFAL;

	private RectTransform GKDDENBLEGI;

	private Button KFGNJDOPHKP;

	private Button HALLABBNHJO;

	private Text MDPHBEDHNFI;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private Image AGOKBDPADPF;

	private RectTransform AKKAKMDIPAL;

	private RectTransform OLOGEPBAGOD;

	private RectTransform EPMPLPGCNAN;

	private RectTransform MFCKFJOLPDG;

	private Image GBPKIOJKBPO;

	private Image PJMHFCOBPOM;

	private Image OOMDAIFGPNL;

	private Image HLBPEKCLBLB;

	private Image GMAJHGAKANP;

	private Text GBMPAFPBPKM;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(PCKJBOOBLFM OMHKNCEOJCI)
	{
		PGLDKADIAPD CS_0024_003C_003E8__locals9 = new PGLDKADIAPD();
		CS_0024_003C_003E8__locals9.taskData = OMHKNCEOJCI;
		this.OMHKNCEOJCI = CS_0024_003C_003E8__locals9.taskData;
		EGGFMCMCMOK.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals9.taskData.JNKJGPLPKNN);
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals9.taskData.LOFOELMBDBM);
		MFCKFJOLPDG.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals9.taskData.NLCEOGLCJCH == 1);
		if (OOGBJHCAIFM == null)
		{
			ScrollListChild component = HJACHMMDFAL.gameObject.GetComponent<ScrollListChild>();
			if (component != null)
			{
				OOGBJHCAIFM = component.GHHMGPGKEBD().gameObject;
			}
		}
		GLDNHPMNLLD = new MJHJCPICCOD(OOGBJHCAIFM.transform);
		foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals9.taskData.EMPMEEGDDMO)
		{
			GLDNHPMNLLD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
		}
		MHCKECCEIAH.DCCGIKDBLPO(KFGNJDOPHKP).onClick = (GameObject o) =>
		{
			if (CS_0024_003C_003E8__locals9.taskData.HDJGHIGNODI != "")
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(CS_0024_003C_003E8__locals9.taskData.HDJGHIGNODI));
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(HALLABBNHJO).onClick = (GameObject o) =>
		{
			Singleton<MMDKDKCBNDC>.Instance.IEAHAKCACPP(CS_0024_003C_003E8__locals9.taskData.IHCHOJFOAAJ);
		};
		DNAPAKMOOCN();
	}

	public void DNAPAKMOOCN()
	{
		switch (Singleton<MMDKDKCBNDC>.Instance.MHGFFEGFPMA(OMHKNCEOJCI.IHCHOJFOAAJ))
		{
		case 0:
			HOEPENOLMLG = ONDNNMJECLP.Common;
			break;
		case 1:
			HOEPENOLMLG = ONDNNMJECLP.CanReceive;
			break;
		case 2:
			HOEPENOLMLG = ONDNNMJECLP.Complete;
			break;
		}
		AKKAKMDIPAL.gameObject.KLCJCELOAKB(HOEPENOLMLG == ONDNNMJECLP.Common && OMHKNCEOJCI.HDJGHIGNODI != string.Empty);
		bool flag = HOEPENOLMLG == ONDNNMJECLP.Common && OMHKNCEOJCI.HDJGHIGNODI == string.Empty;
		EPMPLPGCNAN.gameObject.KLCJCELOAKB(flag);
		if (flag)
		{
			KCPJHJLMNHF dataById = LKPKEOCIFAI.GOLKNMDLNKE.GetDataById(Singleton<MMDKDKCBNDC>.Instance.HADLJHNHFNC, ignoreEmpty: true);
			if (dataById != null && EPMPLPGCNAN.childCount > 0)
			{
				int num = (int)dataById.DAJEJNAGDLM;
				if (num > 0)
				{
					int num2 = num * 100;
					Text component = EPMPLPGCNAN.GetChild(0).GetComponent<Text>();
					if (component != null)
					{
						component.text = LKPKEOCIFAI.EGACLIHFKDP.GetDataById(num2 + 4)?.NHIJNFCHPLL.EFBNCCHMFCE;
					}
				}
			}
		}
		OLOGEPBAGOD.gameObject.KLCJCELOAKB(HOEPENOLMLG == ONDNNMJECLP.CanReceive);
		GKDDENBLEGI.gameObject.KLCJCELOAKB(HOEPENOLMLG == ONDNNMJECLP.Complete);
		if (GLDNHPMNLLD != null)
		{
			GLDNHPMNLLD.OEHACFHOMIH(HOEPENOLMLG == ONDNNMJECLP.Complete);
		}
		uint num3 = Singleton<MMDKDKCBNDC>.Instance.IKLBCPMGGEG(OMHKNCEOJCI.IHCHOJFOAAJ);
		num3 = ((num3 > OMHKNCEOJCI.HBKAGACFDJP) ? OMHKNCEOJCI.HBKAGACFDJP : num3);
		string text = MHCKECCEIAH.PMCCOBJEEKE(num3);
		string text2 = MHCKECCEIAH.PMCCOBJEEKE(OMHKNCEOJCI.HBKAGACFDJP);
		if ((bool)CACFOENHGOB)
		{
			CACFOENHGOB.text = text2;
			PGNJGOFEKHH.text = text;
		}
		else
		{
			KCPJHJLMNHF dataById2 = LKPKEOCIFAI.GOLKNMDLNKE.GetDataById(Singleton<MMDKDKCBNDC>.Instance.HADLJHNHFNC, ignoreEmpty: true);
			if (dataById2 != null)
			{
				int num4 = (int)dataById2.DAJEJNAGDLM;
				if (num4 > 0)
				{
					int num5 = num4 * 100;
					PGNJGOFEKHH.text = string.Format(LKPKEOCIFAI.EGACLIHFKDP.GetDataById(num5 + 2)?.NHIJNFCHPLL.EFBNCCHMFCE, text, text2);
				}
				else
				{
					PGNJGOFEKHH.text = text + "/" + text2;
				}
			}
			else
			{
				PGNJGOFEKHH.text = text + "/" + text2;
			}
		}
		AGOKBDPADPF.fillAmount = (float)num3 / (float)OMHKNCEOJCI.HBKAGACFDJP;
	}

	public void MHEEICBDOEE()
	{
		OOGBJHCAIFM = null;
		GLDNHPMNLLD.MHEEICBDOEE();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		KFGNJDOPHKP = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_Go");
		HALLABBNHJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_Can");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		AKKAKMDIPAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnGoto");
		OLOGEPBAGOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnReceive");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		MFCKFJOLPDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_Time");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		PJMHFCOBPOM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DecoL");
		OOMDAIFGPNL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DecoR");
		HLBPEKCLBLB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TitleBg");
		GMAJHGAKANP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBg");
		GBMPAFPBPKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpNone");
	}

	public BLHPNPDCHLA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void JIFODDGFOKN(string FMFEGLDFNON)
	{
		GBPKIOJKBPO.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGiveLsitItem_Bg");
		PJMHFCOBPOM.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGiveLsitItem_DecoL");
		OOMDAIFGPNL.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGiveLsitItem_DecoR");
		HLBPEKCLBLB.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGiveLsitItem_TitleBg");
		AGOKBDPADPF.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGiveLsitItem_Progress");
		GMAJHGAKANP.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGiveLsitItem_ProgressBg");
	}
}
