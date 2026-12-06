using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HNJEEIACKEL
{
	private enum POHHKLIKHBF
	{
		None,
		Common,
		CanReceive,
		Complete
	}

	[CompilerGenerated]
	private sealed class PINJACJJBIF
	{
		public GBPBKGDMPIM taskData;

		internal void IONALCKIEOG(GameObject o)
		{
			if (taskData.CGLOBFDDGLJ != "")
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(taskData.CGLOBFDDGLJ));
			}
		}

		public PINJACJJBIF()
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

	private GBPBKGDMPIM OMHKNCEOJCI;

	private POHHKLIKHBF HOEPENOLMLG;

	private List<MJHJCPICCOD> ILGGFPCLDGM = new List<MJHJCPICCOD>();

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

	public void MHEEICBDOEE()
	{
		foreach (MJHJCPICCOD item in ILGGFPCLDGM)
		{
			item.MHEEICBDOEE();
		}
		ILGGFPCLDGM.Clear();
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

	public HNJEEIACKEL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ScrollListChild component = HJACHMMDFAL.gameObject.GetComponent<ScrollListChild>();
		ILGGFPCLDGM.Add(new MJHJCPICCOD(component.JBJILGPFMHJ().transform));
		ILGGFPCLDGM.Add(new MJHJCPICCOD(component.JBJILGPFMHJ().transform));
	}

	public void PKBKGFGNFBL(GBPBKGDMPIM OMHKNCEOJCI)
	{
		PINJACJJBIF CS_0024_003C_003E8__locals8 = new PINJACJJBIF();
		CS_0024_003C_003E8__locals8.taskData = OMHKNCEOJCI;
		this.OMHKNCEOJCI = CS_0024_003C_003E8__locals8.taskData;
		EGGFMCMCMOK.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals8.taskData.CBKAMNBKFLA);
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals8.taskData.MOLMKCBPIAH);
		MFCKFJOLPDG.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals8.taskData.IIBBFIKLKGA == 1);
		if (HJACHMMDFAL.gameObject.GetComponent<ScrollListChild>() != null)
		{
			int num = 0;
			foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals8.taskData.BAAFFGEDLBK)
			{
				if (ILGGFPCLDGM.Count >= num)
				{
					ILGGFPCLDGM.get_Item(num).OEFDOBHINHI(item.Key, (int)item.Value, 0L);
					ILGGFPCLDGM.get_Item(num).HOODHEPCCMM.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				num++;
			}
			for (int i = num; i < ILGGFPCLDGM.Count; i++)
			{
				ILGGFPCLDGM.get_Item(i).HOODHEPCCMM.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		MHCKECCEIAH.DCCGIKDBLPO(KFGNJDOPHKP).onClick = (GameObject o) =>
		{
			if (CS_0024_003C_003E8__locals8.taskData.CGLOBFDDGLJ != "")
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(CS_0024_003C_003E8__locals8.taskData.CGLOBFDDGLJ));
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(HALLABBNHJO).onClick = (GameObject o) =>
		{
			Singleton<CAJOFAFDGAI>.Instance.BPDBAKNNFEP(checked((int ret) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Not a type handle*/;
			}));
		};
		DNAPAKMOOCN();
	}

	public void DNAPAKMOOCN()
	{
		switch (Singleton<CAJOFAFDGAI>.Instance.MHGFFEGFPMA(OMHKNCEOJCI.BJHIGAPDGBP))
		{
		case 0:
			HOEPENOLMLG = POHHKLIKHBF.Common;
			break;
		case 1:
			HOEPENOLMLG = POHHKLIKHBF.CanReceive;
			break;
		case 2:
			HOEPENOLMLG = POHHKLIKHBF.Complete;
			break;
		}
		AKKAKMDIPAL.gameObject.KLCJCELOAKB(HOEPENOLMLG == POHHKLIKHBF.Common && OMHKNCEOJCI.CGLOBFDDGLJ != string.Empty);
		bool flag = HOEPENOLMLG == POHHKLIKHBF.Common && OMHKNCEOJCI.CGLOBFDDGLJ == string.Empty;
		EPMPLPGCNAN.gameObject.KLCJCELOAKB(flag);
		AKMLCAIGNKN dataById = LKPKEOCIFAI.DHBBCODCMMP.GetDataById(Singleton<CAJOFAFDGAI>.Instance.HADLJHNHFNC);
		if (flag && dataById != null && EPMPLPGCNAN.childCount > 0 && dataById.BJHIGAPDGBP.Count > 4)
		{
			FCPPJNHBKLF dataById2 = LKPKEOCIFAI.GMGAAHGEBEN.GetDataById(dataById.BJHIGAPDGBP[4]);
			Text component = EPMPLPGCNAN.GetChild(0).GetComponent<Text>();
			if (component != null)
			{
				component.text = dataById2?.EIMFKKINHMG.EFBNCCHMFCE;
			}
		}
		OLOGEPBAGOD.gameObject.KLCJCELOAKB(HOEPENOLMLG == POHHKLIKHBF.CanReceive);
		GKDDENBLEGI.gameObject.KLCJCELOAKB(HOEPENOLMLG == POHHKLIKHBF.Complete);
		foreach (MJHJCPICCOD item in ILGGFPCLDGM)
		{
			item.OEHACFHOMIH(HOEPENOLMLG == POHHKLIKHBF.Complete);
		}
		uint num = Singleton<CAJOFAFDGAI>.Instance.IKLBCPMGGEG(OMHKNCEOJCI.BJHIGAPDGBP);
		num = ((num > OMHKNCEOJCI.JANBCAGKDBA) ? OMHKNCEOJCI.JANBCAGKDBA : num);
		string text = MHCKECCEIAH.PMCCOBJEEKE(num);
		string text2 = MHCKECCEIAH.PMCCOBJEEKE(OMHKNCEOJCI.JANBCAGKDBA);
		if ((bool)CACFOENHGOB)
		{
			CACFOENHGOB.text = text2;
			PGNJGOFEKHH.text = text;
		}
		else if (dataById != null && dataById.BJHIGAPDGBP.Count > 2)
		{
			FCPPJNHBKLF dataById3 = LKPKEOCIFAI.GMGAAHGEBEN.GetDataById(dataById.BJHIGAPDGBP[1]);
			if (dataById3 != null)
			{
				PGNJGOFEKHH.text = string.Format(dataById3.EIMFKKINHMG.EFBNCCHMFCE, text, text2);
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
		AGOKBDPADPF.fillAmount = (float)num / (float)OMHKNCEOJCI.JANBCAGKDBA;
		FCPPJNHBKLF dataById4 = LKPKEOCIFAI.GMGAAHGEBEN.GetDataById(dataById.BJHIGAPDGBP[3]);
		if (dataById4 != null)
		{
			GBMPAFPBPKM.text = dataById4.EIMFKKINHMG.EFBNCCHMFCE;
		}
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
}
