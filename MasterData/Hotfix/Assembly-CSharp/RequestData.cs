using System;
using System.Collections.Generic;

[Serializable]
internal class RequestData
{
	public string timestamp;

	public string device_os_version;

	public string device_model;

	public string app_version;

	public DeviceIDs[] device_ids;

	public string request_id;

	public bool limit_ad_tracking;

	public string customer_user_id;

	public List<string> sharing_filter;

	public string event_name;

	public Dictionary<string, object> event_parameters;

	public Dictionary<string, object> event_custom_parameters;

	public RequestData()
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
