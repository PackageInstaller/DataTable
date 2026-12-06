using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using LitJson;
using LogEngine;
using Playstation.SDKBridge;
using UnityEngine;
using UnityEngine.Networking;

public class MOOOHEDHPHB : COHNDGLKMON
{
	private UnityWebRequest BCMMOKAMMFN;

	private List<ulong> ADCHFIKJIDB = new List<ulong>();

	private float BKAHDCCPEHL;

	public Action EMOKKBAOCPE;

	private string MIJLAAJKEMP => PlaystationSDKBridge.IMEHFOJFKKB.RestAPI_psn_me_blocks_url;

	private void MNKIMOEHOJN(UnityWebRequest CPFMCEPFHMC)
	{
		if (!CPFMCEPFHMC.isDone)
		{
			return;
		}
		if (CPFMCEPFHMC.error != null)
		{
			Debug.LogError("RequestMyBlackListWork Failed - " + CPFMCEPFHMC.error);
			LoggerHelper.Error("[" + MIJLAAJKEMP + "]" + CPFMCEPFHMC.error);
			BCMMOKAMMFN = null;
			BAHKNEBAFDF();
			FGGGJKONIEL = HONHLOHHEBI.Failed;
			return;
		}
		bool flag = false;
		try
		{
			JsonData jsonData = JsonMapper.ToObject(BCMMOKAMMFN.downloadHandler.text);
			if (jsonData != null)
			{
				JsonData jsonData2 = jsonData.get_Item("data");
				if (jsonData2 != null)
				{
					flag = true;
					try
					{
						if (jsonData2.get_Item("list") != null)
						{
							foreach (object item2 in (IEnumerable)jsonData2.get_Item("list"))
							{
								ulong item = ulong.Parse(item2.ToString());
								ADCHFIKJIDB.Add(item);
							}
						}
					}
					catch (Exception ex)
					{
						Debug.LogError("Parser Error: " + ex.ToString());
					}
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError("Parser Error: " + ex2.ToString());
		}
		BCMMOKAMMFN = null;
		if (!flag)
		{
			LoggerHelper.Error("Parser Error:" + CPFMCEPFHMC.error);
			BAHKNEBAFDF();
		}
		else
		{
			KPJMJDBIFAE();
		}
		FGGGJKONIEL = (flag ? HONHLOHHEBI.Success : HONHLOHHEBI.Failed);
	}

	private void KPJMJDBIFAE()
	{
		PlaystationSDKBridge.IMEHFOJFKKB.PIBNBIBAALI(ADCHFIKJIDB);
		EMOKKBAOCPE?.Invoke();
	}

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

	public static MOOOHEDHPHB PIFPLKNKNLG(Action EMOKKBAOCPE)
	{
		return new MOOOHEDHPHB
		{
			EMOKKBAOCPE = EMOKKBAOCPE
		};
	}

	private void BAHKNEBAFDF()
	{
	}

	public override void CDDIIKKOFHM()
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(PlaystationSDKBridge.IMEHFOJFKKB.EJPBACMEIHH))
		{
			Debug.LogError("token为Null ,请求失败");
			FGGGJKONIEL = HONHLOHHEBI.Failed;
			return;
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(MIJLAAJKEMP))
		{
			Debug.LogError("baseUrl为Null ,请求失败");
			FGGGJKONIEL = HONHLOHHEBI.Failed;
			return;
		}
		JsonData jsonData = new JsonData();
		BCMMOKAMMFN = new UnityWebRequest(MIJLAAJKEMP, "POST");
		byte[] bytes = Encoding.UTF8.GetBytes(jsonData.ToJson());
		BCMMOKAMMFN.uploadHandler = new UploadHandlerRaw(bytes);
		BCMMOKAMMFN.SetRequestHeader("Content-Type", "application/json");
		BCMMOKAMMFN.SetRequestHeader("Authorization", PlaystationSDKBridge.IMEHFOJFKKB.EJPBACMEIHH);
		BCMMOKAMMFN.downloadHandler = new DownloadHandlerBuffer();
		BCMMOKAMMFN.SendWebRequest();
		BKAHDCCPEHL = Time.time;
		FGGGJKONIEL = HONHLOHHEBI.Working;
	}
}
