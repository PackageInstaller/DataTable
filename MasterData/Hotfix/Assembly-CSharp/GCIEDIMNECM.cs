using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCIEDIMNECM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private string FCMKJABEDAA = string.Empty;

	private uint JDOAEINPJFL;

	private uint OAGOCGIFFLP;

	private bool OALOOBLNCEH;

	private bool KKDOFHADEIG;

	private Action CAKAKIFAGDA;

	private bool HCHHNJLOAPC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private Button GDAFPBPJKPG;

	private Text LDIMAGLOLCN;

	private GFInputField KPPENHEIPJL;

	private Text BIGBFHADIKG;

	private RectTransform HCLKAEMHKOC;

	private RectTransform MKEPBHEAOCE;

	private RectTransform CELCJNLKPAD;

	private Button MDOKDHOMPNJ;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		KPPENHEIPJL = EBPOFLJGDIC.GMBACJEEACH<GFInputField>("mGFInputField_Btn_InputField");
		BIGBFHADIKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Placeholder");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
		MKEPBHEAOCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnCancel");
		CELCJNLKPAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnConfirm");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}

	[CompilerGenerated]
	private void FPABMLAFMEE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void HOLNGGADBOO(GameObject PJIBLJBPEAO)
	{
		if (!OALOOBLNCEH)
		{
			return;
		}
		int lPICDBNGGNO = 100;
		if (KBEBLHEANKM.BGFCEOICANL(LDIMAGLOLCN.text, lPICDBNGGNO))
		{
			PDOCNHDPILG.LMNJKPJOPIG(260602);
		}
		else if (KKDOFHADEIG && (LDIMAGLOLCN.text == null || LDIMAGLOLCN.text == string.Empty))
		{
			PDOCNHDPILG.LMNJKPJOPIG(260601);
		}
		else if (OAGOCGIFFLP != 0 && OAGOCGIFFLP < 5)
		{
			if (KKDOFHADEIG)
			{
				Singleton<OCBCFICHHNP>.Instance.OLHNHGJHOAL(JDOAEINPJFL, OAGOCGIFFLP + 1, LDIMAGLOLCN.text);
			}
			else
			{
				Singleton<OCBCFICHHNP>.Instance.OLHNHGJHOAL(JDOAEINPJFL, OAGOCGIFFLP + 1, BIGBFHADIKG.text);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = HOLNGGADBOO;
		Singleton<MessageSystemEx>.Instance.AddListener(42000u, OCPANEDLPCK);
		if (FCMKJABEDAA == string.Empty)
		{
			AJKKAJPOGEP dataById = LKPKEOCIFAI.ANJPJMEAAKK.GetDataById(JDOAEINPJFL);
			if (dataById.BJHIGAPDGBP.Count > 0)
			{
				int index = new System.Random().Next(0, dataById.BJHIGAPDGBP.Count);
				JGPBLKIEMNA dataById2 = LKPKEOCIFAI.ABACNEOJFEO.GetDataById(dataById.BJHIGAPDGBP[index]);
				if (dataById2 != null)
				{
					BIGBFHADIKG.text = dataById2.NEBJKHLAPOI.EFBNCCHMFCE;
				}
				else
				{
					LoggerHelper.Error($"cake bless miss {dataById.BJHIGAPDGBP[index]} cfg");
				}
			}
		}
		else
		{
			BIGBFHADIKG.text = FCMKJABEDAA;
		}
		KPPENHEIPJL.interactable = OALOOBLNCEH;
		HNPDKPBBNJF.BOCNBCKMHOI(HCLKAEMHKOC, OALOOBLNCEH);
		HNPDKPBBNJF.BOCNBCKMHOI(MKEPBHEAOCE, OALOOBLNCEH);
		HNPDKPBBNJF.BOCNBCKMHOI(CELCJNLKPAD, OALOOBLNCEH);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(42000u, OCPANEDLPCK);
		if (HCHHNJLOAPC)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				CAKAKIFAGDA?.Invoke();
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (KPPENHEIPJL.isFocused)
		{
			KKDOFHADEIG = true;
			BIGBFHADIKG.text = string.Empty;
		}
	}

	[CompilerGenerated]
	private void AHPOOMKINEL()
	{
		CAKAKIFAGDA?.Invoke();
	}

	[CompilerGenerated]
	private void BFCALFDIPGG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void OCPANEDLPCK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HCHHNJLOAPC = true;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAnniversaryGlobal1stWelfareDialog);
	}

	public GCIEDIMNECM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			EGPKPOGKHLC eGPKPOGKHLC = BLBAOLKJKLI.CEGOMBCLFEM as EGPKPOGKHLC;
			FCMKJABEDAA = eGPKPOGKHLC.FCMKJABEDAA;
			JDOAEINPJFL = eGPKPOGKHLC.JDOAEINPJFL;
			OAGOCGIFFLP = eGPKPOGKHLC.OAGOCGIFFLP;
			OALOOBLNCEH = eGPKPOGKHLC.OALOOBLNCEH;
			CAKAKIFAGDA = eGPKPOGKHLC.CAKAKIFAGDA;
		}
	}

	[CompilerGenerated]
	private void NPONELLBBMF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
