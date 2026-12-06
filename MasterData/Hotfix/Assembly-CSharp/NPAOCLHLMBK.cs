using System;
using System.Text;
using LitJson;
using Playstation.SDKBridge;
using UnityEngine;
using UnityEngine.Networking;

public class NPAOCLHLMBK : COHNDGLKMON
{
	private string NDMKJFDAHFH;

	private UnityWebRequest BCMMOKAMMFN;

	private float BKAHDCCPEHL;

	private string MIJLAAJKEMP => PlaystationSDKBridge.IMEHFOJFKKB.RestAPI_psn_code_refresh_url;

	public override HONHLOHHEBI DGFCIHCNDKP()
	{
		if (BCMMOKAMMFN != null)
		{
			MNKIMOEHOJN(BCMMOKAMMFN);
			_ = FGGGJKONIEL;
			_ = 2;
		}
		return FGGGJKONIEL;
	}

	private void BAHKNEBAFDF()
	{
	}

	public static NPAOCLHLMBK PIFPLKNKNLG(string OOBKKGPNJOK)
	{
		return new NPAOCLHLMBK
		{
			NDMKJFDAHFH = OOBKKGPNJOK
		};
	}

	public override void CDDIIKKOFHM()
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(PlaystationSDKBridge.IMEHFOJFKKB.GHNLJHIPANG))
		{
			Debug.LogError("authCode为Null ,请求失败");
			FGGGJKONIEL = HONHLOHHEBI.Failed;
			return;
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(MIJLAAJKEMP))
		{
			Debug.LogError("baseUrl为Null ,请求失败");
			FGGGJKONIEL = HONHLOHHEBI.Failed;
			return;
		}
		if (PlaystationSDKBridge.IMEHFOJFKKB.BHPCJKCBDKD == PlaystationSDKBridge.IMEHFOJFKKB.GHNLJHIPANG)
		{
			FGGGJKONIEL = HONHLOHHEBI.Success;
			return;
		}
		JsonData jsonData = new JsonData();
		jsonData.set_Item("third_user_id", (JsonData)NDMKJFDAHFH);
		jsonData.set_Item("authorization_code", (JsonData)PlaystationSDKBridge.IMEHFOJFKKB.GHNLJHIPANG);
		BCMMOKAMMFN = new UnityWebRequest(MIJLAAJKEMP, "POST");
		byte[] bytes = Encoding.UTF8.GetBytes(jsonData.ToJson());
		BCMMOKAMMFN.uploadHandler = new UploadHandlerRaw(bytes);
		BCMMOKAMMFN.SetRequestHeader("Content-Type", "application/json");
		BCMMOKAMMFN.downloadHandler = new DownloadHandlerBuffer();
		BCMMOKAMMFN.SendWebRequest();
		BKAHDCCPEHL = Time.time;
		FGGGJKONIEL = HONHLOHHEBI.Working;
	}

	private void MNKIMOEHOJN(UnityWebRequest CPFMCEPFHMC)
	{
		if (!CPFMCEPFHMC.isDone)
		{
			return;
		}
		if (CPFMCEPFHMC.error != null)
		{
			Debug.LogError("Failed : " + CPFMCEPFHMC.error);
			BCMMOKAMMFN = null;
			BAHKNEBAFDF();
			FGGGJKONIEL = HONHLOHHEBI.Failed;
			return;
		}
		try
		{
			JsonData jsonData = JsonMapper.ToObject(BCMMOKAMMFN.downloadHandler.text);
			if (jsonData != null)
			{
				try
				{
					if (jsonData.get_Item("code").Int != 0)
					{
						Debug.LogError("Failed: ");
						BCMMOKAMMFN = null;
						FGGGJKONIEL = HONHLOHHEBI.Failed;
						PlaystationSDKBridge.IMEHFOJFKKB.PKCNHIIPMFK(PlaystationSDKBridge.IMEHFOJFKKB.GHNLJHIPANG);
						return;
					}
					Debug.LogError("Suc: ");
				}
				catch (Exception ex)
				{
					Debug.LogError("Parser Error: " + ex.ToString() + jsonData.ToString() + BCMMOKAMMFN?.downloadHandler.text);
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError("Parser Error: " + ex2.ToString() + BCMMOKAMMFN?.downloadHandler.text);
		}
		BCMMOKAMMFN = null;
		PlaystationSDKBridge.IMEHFOJFKKB.PKCNHIIPMFK(PlaystationSDKBridge.IMEHFOJFKKB.GHNLJHIPANG);
		FGGGJKONIEL = HONHLOHHEBI.Success;
	}

	public NPAOCLHLMBK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
