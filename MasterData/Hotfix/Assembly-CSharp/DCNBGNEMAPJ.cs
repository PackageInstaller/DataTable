using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DCNBGNEMAPJ
{
	[CompilerGenerated]
	private sealed class MACAFCEKMEB
	{
		public GNHHLMOFCEC.LIDIICAHPEO targetType;

		internal void DNDPOJBCACP(GameObject go)
		{
			GNHHLMOFCEC.GNHFFGNCPFF lCHDHKPOFMB = new GNHHLMOFCEC.GNHFFGNCPFF(null, targetType);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, lCHDHKPOFMB);
		}

		public MACAFCEKMEB()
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

	private LDLDDKKCPLH AEMNBFLDPLA;

	private KHLHEMECDPM LIBJHDKCLGM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image PIHHNALLFAB;

	private Text MOLKAKNPFID;

	private RectTransform OKLDBLBAHGG;

	private RectTransform KPLMBLGFGHB;

	private RectTransform NLCPIPOFGGN;

	private RectTransform GPODBHLHPDP;

	private Text AEAEMNGPIFA;

	private Text MCKDIJJNMLD;

	private GFButton NILJJOGEGOD;

	private Image GEJDEBKKECA;

	private RectTransform KFNGKILPOML;

	private RectTransform KPAMJKOGOPL;

	private Image DCPLJNHJGOP;

	private RectTransform PPMDFHMGJJI;

	private Text LNEJPONACNL;

	private Button JNANCDEFBOB;

	private void DHCEEFBBIEA()
	{
		GPODBHLHPDP.KJKHOEOBEPE(AEMNBFLDPLA.PAIJGOBEIGO);
		NLCPIPOFGGN.KJKHOEOBEPE(AEMNBFLDPLA.IIDGNIKJDOP);
		OKLDBLBAHGG.KJKHOEOBEPE(AEMNBFLDPLA.CCOBLPIKEFE);
		AEAEMNGPIFA.text = AEMNBFLDPLA.OEMMIPHLAGD;
		PPMDFHMGJJI.KJKHOEOBEPE(JLDANEKNAAH: false);
		KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (AEMNBFLDPLA.KFLGEBPKECI())
		{
		case GMALPIDMFKE.DiscountTicket:
		{
			PPMDFHMGJJI.KJKHOEOBEPE(JLDANEKNAAH: true);
			long num = AEMNBFLDPLA.ODNGELELIJA();
			if (num >= 0)
			{
				TimeSpan lFKBGHAIOAA = TimeSpan.FromSeconds(num);
				string text = Singleton<OILGONAIODM>.Instance.GOEHHCNAMDM(lFKBGHAIOAA);
				LNEJPONACNL.text = HOMJKCMHFCE.OEFJKLGKDEC(279054, text);
			}
			break;
		}
		case GMALPIDMFKE.Default:
			KPLMBLGFGHB.KJKHOEOBEPE(AEMNBFLDPLA.JOPFAHLGKHJ || AEMNBFLDPLA.OBEKMJGNOBK);
			IJEJOMCEIAJ.MEIHNLPJNHI(MCKDIJJNMLD, AEMNBFLDPLA);
			break;
		}
	}

	public void JBPKCCPHNCO(bool PHDCIMGMGJH, LDLDDKKCPLH AEMNBFLDPLA)
	{
		this.AEMNBFLDPLA = AEMNBFLDPLA;
		LIBJHDKCLGM = AEMNBFLDPLA.NDNLKANMBJF();
		if (this.AEMNBFLDPLA == null || LIBJHDKCLGM == null)
		{
			return;
		}
		if (PHDCIMGMGJH)
		{
			KFNGKILPOML.gameObject.SetActive(value: true);
			KPAMJKOGOPL.gameObject.SetActive(value: false);
			PIHHNALLFAB.sprite = APCFNMEIDEM.NHGGKBLHKCC("Weapon/" + LIBJHDKCLGM.GPCAEFFCAME + "_Store");
			GEJDEBKKECA.color = HOMJKCMHFCE.BNKHNBLJLLJ(LIBJHDKCLGM.LLHOLOLDGHL);
		}
		else
		{
			KFNGKILPOML.gameObject.SetActive(value: false);
			KPAMJKOGOPL.gameObject.SetActive(value: true);
			DCPLJNHJGOP.sprite = APCFNMEIDEM.NHGGKBLHKCC(LIBJHDKCLGM.GPCAEFFCAME ?? "");
		}
		DHCEEFBBIEA();
		int iMJMMNPMIEH = AEMNBFLDPLA.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(iMJMMNPMIEH);
		if (oIJFLKHENML == null)
		{
			return;
		}
		if (PHDCIMGMGJH)
		{
			NILJJOGEGOD.interactable = true;
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(NILJJOGEGOD.gameObject, oIJFLKHENML, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
		else
		{
			NILJJOGEGOD.interactable = false;
		}
		uint num = (uint)Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.WeaponSkin.GetHashCode(), (uint)iMJMMNPMIEH);
		uint num2 = ((LIBJHDKCLGM.ADMFKLMEHJJ >= num) ? (LIBJHDKCLGM.ADMFKLMEHJJ - num) : 0u);
		MOLKAKNPFID.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(106050), $"{num2}/{LIBJHDKCLGM.ADMFKLMEHJJ}");
		JNANCDEFBOB.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (oIJFLKHENML.PAPJDGEPNMB != 60)
		{
			return;
		}
		MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(iMJMMNPMIEH);
		if (dataById != null)
		{
			MACAFCEKMEB CS_0024_003C_003E8__locals2 = new MACAFCEKMEB();
			JNANCDEFBOB.EJIOKCJNFOL(JMIBAFKJDJF: true);
			CS_0024_003C_003E8__locals2.targetType = (dataById.IICELMMHJHB ? GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinEffect : GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinNormal);
			MHCKECCEIAH.DCCGIKDBLPO(JNANCDEFBOB).onClick = (GameObject go) =>
			{
				GNHHLMOFCEC.GNHFFGNCPFF lCHDHKPOFMB = new GNHHLMOFCEC.GNHFFGNCPFF(null, CS_0024_003C_003E8__locals2.targetType);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, lCHDHKPOFMB);
			};
			RectTransform rectTransform = JNANCDEFBOB.transform.Find("Root/Trans_IconPaint")?.GetComponent<RectTransform>();
			RectTransform rectTransform2 = JNANCDEFBOB.transform.Find("Root/Trans_IconEffect")?.GetComponent<RectTransform>();
			rectTransform?.EJIOKCJNFOL(!dataById.IICELMMHJHB);
			if ((object)rectTransform2 != null)
			{
				rectTransform2.EJIOKCJNFOL(dataById.IICELMMHJHB);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PIHHNALLFAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponIcon");
		MOLKAKNPFID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Limit");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		KPLMBLGFGHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Discount");
		NLCPIPOFGGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hot");
		GPODBHLHPDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MCKDIJJNMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		KFNGKILPOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Weapon");
		KPAMJKOGOPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Gift");
		DCPLJNHJGOP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GiftIcon");
		PPMDFHMGJJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DiscountTicket");
		LNEJPONACNL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DiscountTicket");
		JNANCDEFBOB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Effect");
	}

	public DCNBGNEMAPJ(RectTransform OFMMBJAKPIN)
	{
		CABFAEFNFJI(OFMMBJAKPIN);
	}
}
