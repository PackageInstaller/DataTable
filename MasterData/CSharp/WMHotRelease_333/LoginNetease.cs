using System.Collections.Generic;
using UnityEngine;

public class LoginNetease : LoginBase
{
	private static bool _uploadSucceed;

	public static void UploadNHPCollectData()
	{
		if (_uploadSucceed)
		{
			return;
		}
		string value = NetSecProtect.ioctl(RequestCmdID.Cmd_GetCollectData, string.Empty);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("collectData", (object)value);
		RpcClient.inst.Rpc("main.logic_player.on_recvCollectData", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.get_Item("uploadSuccess").ToString() == "1")
			{
				_uploadSucceed = true;
			}
		}, (string err) =>
		{
			Debug.LogError("Upload NHP collect data error: " + err);
		});
	}
}
