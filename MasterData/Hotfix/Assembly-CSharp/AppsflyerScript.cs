using System.Collections.Generic;
using LogEngine;
using UnityEngine;

public class AppsflyerScript : MonoBehaviour
{
	private static AppsflyerScript NMKNKDEBKBP;

	private static BPDMDHFJILB KJFCKNFELGM;

	public string DEV_KEY = "6jbAJhpRQTPEjfaAHjwqTF";

	public string APP_ID = "exiliumpc";

	public bool IS_SANDBOX;

	public List<string> SHARING_FILTER;

	public void Start()
	{
		KJFCKNFELGM = new BPDMDHFJILB(DEV_KEY, APP_ID, this, IS_SANDBOX);
		KJFCKNFELGM.Start();
	}

	private void Update()
	{
	}

	public static void Start(GameObject gameObject)
	{
		NMKNKDEBKBP = gameObject.AddComponent<AppsflyerScript>();
		NMKNKDEBKBP.Start();
	}

	public static void LogEvent(string eventName, Dictionary<string, object> eventCustomParameters)
	{
		if (eventName == "purchase")
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("af_currency", eventCustomParameters.get_Item("currency"));
			if (!double.TryParse(eventCustomParameters.get_Item("amount").ToString(), out var result))
			{
				LoggerHelper.Error(string.Format("Invalid af_revenue:{0} for uid:{1}", eventCustomParameters.get_Item("amount"), eventCustomParameters.get_Item("uid")));
			}
			dictionary.Add("af_revenue", result);
			KJFCKNFELGM.FFHOIDNKHCD(eventName, dictionary, eventCustomParameters);
		}
		else
		{
			KJFCKNFELGM.FFHOIDNKHCD(eventName, null, eventCustomParameters);
		}
	}

	public static void Stop()
	{
		KJFCKNFELGM.OFCHJEBIIKP();
	}
}
