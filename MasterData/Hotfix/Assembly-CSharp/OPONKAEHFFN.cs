using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using LogEngine;
using MICASDK;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OPONKAEHFFN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint LNELHJPOFHG;

	private string BLHKFOPIGOA;

	private string PFOOEGKNJMC;

	private string BIENOHKDECA;

	private string IGCMLFPNIFG;

	private UnityWebRequest LEEKLEJNHGE;

	private bool LOALNFOHCMF;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void PHCJKNMHIAE(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			JBOGINFJEOO jBOGINFJEOO = new JBOGINFJEOO(BLHKFOPIGOA, PFOOEGKNJMC, BIENOHKDECA, IGCMLFPNIFG);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AddressMemoLog, null, jBOGINFJEOO);
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(395021));
		}
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			LBBPNMMOCBE lBBPNMMOCBE = (LBBPNMMOCBE)MMCIMBBDCPD.CEGOMBCLFEM;
			if (lBBPNMMOCBE != null)
			{
				LNELHJPOFHG = lBBPNMMOCBE.HADLJHNHFNC;
				BLHKFOPIGOA = lBBPNMMOCBE.MOLMKCBPIAH;
				PFOOEGKNJMC = lBBPNMMOCBE.MDAEDJPMDLN;
				BIENOHKDECA = lBBPNMMOCBE.KEKELANMDNA;
				IGCMLFPNIFG = lBBPNMMOCBE.NGKDJOAJPGD;
			}
			else
			{
				Debug.LogError("param == null in UIAnniversary1stSignInAddressConfirmDialog.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UIAnniversary1stSignInAddressConfirmDialog.OnInit()!");
		}
		PFOOEGKNJMC = ((PFOOEGKNJMC == "") ? HOMJKCMHFCE.OEFJKLGKDEC(395013) : PFOOEGKNJMC);
		BIENOHKDECA = ((BIENOHKDECA == "") ? HOMJKCMHFCE.OEFJKLGKDEC(395013) : BIENOHKDECA);
		JLANDIPLNBF.text = HOMJKCMHFCE.OEFJKLGKDEC(395009) + ":" + BLHKFOPIGOA + "\n" + HOMJKCMHFCE.OEFJKLGKDEC(395010) + ":" + PFOOEGKNJMC + "\n" + HOMJKCMHFCE.OEFJKLGKDEC(395011) + ":" + BIENOHKDECA + "\n" + HOMJKCMHFCE.OEFJKLGKDEC(395012) + ":" + IGCMLFPNIFG;
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ACMGMJDGJHH();
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ACMGMJDGJHH();
		};
		ButtonEventTriggerListener.GMBACJEEACH(HLBCLDBCECP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ACMGMJDGJHH();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EKLHLCICAGO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EIAODNICODJ();
		};
	}

	public OPONKAEHFFN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void DNLOLIPDEBL(GameObject PJIBLJBPEAO)
	{
		ACMGMJDGJHH();
	}

	[CompilerGenerated]
	private void ENKLEOJMHFK(GameObject PJIBLJBPEAO)
	{
		EIAODNICODJ();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void EIAODNICODJ()
	{
		if (LEEKLEJNHGE == null && !CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			string url = "https://gf2-h51stmsgb-api.sunborngame.com";
			Dictionary<string, string> value = new Dictionary<string, string>
			{
				["game_token"] = Singlet<PlatformLoginManager>.Instance.Token,
				["name"] = BLHKFOPIGOA,
				["phone"] = PFOOEGKNJMC,
				["addr"] = BIENOHKDECA,
				["content"] = IGCMLFPNIFG
			};
			JsonSerializerSettings settings = new JsonSerializerSettings();
			string text = JsonConvert.SerializeObject(value, Formatting.None, settings);
			LoggerHelper.Info("UIAnniversary1stSignInAddressConfirmDialog.OnClickBtnConfirm() json: " + text);
			LEEKLEJNHGE = new UnityWebRequest(url, "POST");
			byte[] bytes = new UTF8Encoding().GetBytes(text);
			LEEKLEJNHGE.uploadHandler = new UploadHandlerRaw(bytes);
			LEEKLEJNHGE.downloadHandler = new DownloadHandlerBuffer();
			LEEKLEJNHGE.SetRequestHeader("Content-Type", "application/json");
			LEEKLEJNHGE.SendWebRequest();
		}
	}

	[CompilerGenerated]
	private void KMAGLDPKINH(GameObject PJIBLJBPEAO)
	{
		ACMGMJDGJHH();
	}

	[CompilerGenerated]
	private void NPAENCKBFOE(GameObject PJIBLJBPEAO)
	{
		ACMGMJDGJHH();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (LEEKLEJNHGE == null || !LEEKLEJNHGE.isDone)
		{
			return;
		}
		long responseCode = LEEKLEJNHGE.responseCode;
		if (LEEKLEJNHGE.isNetworkError || LEEKLEJNHGE.isHttpError)
		{
			LoggerHelper.Info($"ResponseCode:{LEEKLEJNHGE.responseCode}, Error:{LEEKLEJNHGE.error}");
		}
		else if (responseCode == 200)
		{
			Singleton<OENPCAKBCGK>.Instance.BJHABBJHAKI(LNELHJPOFHG, (int CLPIBAHMDDP) =>
			{
				if (CLPIBAHMDDP == -1000001)
				{
					JBOGINFJEOO jBOGINFJEOO = new JBOGINFJEOO(BLHKFOPIGOA, PFOOEGKNJMC, BIENOHKDECA, IGCMLFPNIFG);
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AddressMemoLog, null, jBOGINFJEOO);
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(395021));
				}
			});
		}
		else
		{
			LoggerHelper.Info($"ResponseCode:{LEEKLEJNHGE.responseCode}, Error:{LEEKLEJNHGE.error}");
		}
		LEEKLEJNHGE.Dispose();
		LEEKLEJNHGE = null;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAnniversary1stSignInAddressDialog);
	}

	private void ACMGMJDGJHH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
