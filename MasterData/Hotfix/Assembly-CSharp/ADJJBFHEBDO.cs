using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using LitJson;
using LogEngine;
using Playstation.SDKBridge;
using UnityEngine;
using UnityEngine.Networking;

public class ADJJBFHEBDO : COHNDGLKMON
{
	private UnityWebRequest BCMMOKAMMFN;

	private List<ulong> ADCHFIKJIDB = new List<ulong>();

	private List<ulong> AKDNKBAOPEK;

	private float BKAHDCCPEHL;

	public Action EMOKKBAOCPE;

	private string MIJLAAJKEMP => PlaystationSDKBridge.IMEHFOJFKKB.RestAPI_psn_me_blocked_url;

	public override void CDDIIKKOFHM()
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(PlaystationSDKBridge.IMEHFOJFKKB.EJPBACMEIHH))
		{
			Debug.LogError("token is Null ,Acquire Failed");
			FGGGJKONIEL = HONHLOHHEBI.Failed;
			return;
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(MIJLAAJKEMP))
		{
			Debug.LogError("baseUrl is Null ,Acquire Failed");
			FGGGJKONIEL = HONHLOHHEBI.Failed;
			return;
		}
		JsonData jsonData = new JsonData();
		jsonData.set_Item("uids", JsonMapper.ToObject(JsonMapper.ToJson(AKDNKBAOPEK)));
		BCMMOKAMMFN = new UnityWebRequest(MIJLAAJKEMP, "POST");
		byte[] bytes = Encoding.UTF8.GetBytes(jsonData.ToJson());
		BCMMOKAMMFN.uploadHandler = new UploadHandlerRaw(bytes);
		BCMMOKAMMFN.SetRequestHeader("Authorization", PlaystationSDKBridge.IMEHFOJFKKB.EJPBACMEIHH);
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
			LoggerHelper.Error(CPFMCEPFHMC.error);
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
						if (jsonData2.get_Item("blocked") != null)
						{
							foreach (object item2 in (IEnumerable)jsonData2.get_Item("blocked"))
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
			Debug.LogError("Parser Error: " + ex2);
		}
		BCMMOKAMMFN = null;
		if (!flag)
		{
			BAHKNEBAFDF();
			LoggerHelper.Error("Parser Error: " + CPFMCEPFHMC.error);
		}
		else
		{
			KPJMJDBIFAE();
		}
		FGGGJKONIEL = (flag ? HONHLOHHEBI.Success : HONHLOHHEBI.Failed);
	}

	public static ADJJBFHEBDO PIFPLKNKNLG(List<ulong> FMMAPFLDJAD, Action EMOKKBAOCPE)
	{
		return new ADJJBFHEBDO
		{
			AKDNKBAOPEK = FMMAPFLDJAD,
			EMOKKBAOCPE = EMOKKBAOCPE
		};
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

	private void BAHKNEBAFDF()
	{
	}

	private void KPJMJDBIFAE()
	{
		PlaystationSDKBridge.IMEHFOJFKKB.CLKKPNODEHC(ADCHFIKJIDB, AKDNKBAOPEK);
		EMOKKBAOCPE?.Invoke();
	}
}
