using System;
using System.Collections.Generic;
using System.Text;

public class NeteaseValideInfo
{
	private static NeteaseValideInfo _inst;

	public string aid;

	public string sdkuid;

	public string username;

	public string access_token;

	public string expires_in;

	public string refresh_token;

	public Dictionary<string, object> realname_msg;

	public Dictionary<string, object> aas_msg;

	public Dictionary<string, object> message;

	public string sdkAccountId;

	public string realnameIdHash = string.Empty;

	public bool isAdult;

	public bool isWhiteAccount;

	public static NeteaseValideInfo inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new NeteaseValideInfo();
			}
			return _inst;
		}
	}

	public NeteaseValideInfo(string loginJson, Dictionary<string, object> realname_msg, Dictionary<string, object> aas_msg, string sdkAccountId, string message)
	{
		string json = Encoding.UTF8.GetString(Convert.FromBase64String(loginJson));
		string json2 = Encoding.UTF8.GetString(Convert.FromBase64String(message));
		Dictionary<string, object> dictionary = WMJson.Deserialize(json) as Dictionary<string, object>;
		Dictionary<string, object> dictionary2 = WMJson.Deserialize(json2) as Dictionary<string, object>;
		aid = dictionary.get_Item("aid").ToString();
		sdkuid = dictionary.get_Item("sdkuid").ToString();
		username = dictionary.get_Item("username").ToString();
		access_token = dictionary.get_Item("access_token").ToString();
		expires_in = dictionary.get_Item("expires_in").ToString();
		refresh_token = dictionary.get_Item("refresh_token").ToString();
		this.realname_msg = realname_msg;
		this.aas_msg = aas_msg;
		this.sdkAccountId = sdkAccountId;
		this.message = dictionary2;
		realnameIdHash = realname_msg.get_Item("id_hash").ToString();
		isAdult = realname_msg.get_Item("age_range_v2").ToString() == "4";
	}

	public NeteaseValideInfo()
	{
	}

	public static void Refresh(string loginJson, Dictionary<string, object> realname_msg, Dictionary<string, object> aas_msg, string sdkAccountId, string message)
	{
		_inst = new NeteaseValideInfo(loginJson, realname_msg, aas_msg, sdkAccountId, message);
	}
}
