using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_ACEUploadData : Proto_Base
{
	private delegate void delegateCreateForm(string channelID, string dataType, string dataCont);

	public string DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/acesdk/upload" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_ACEUploadData()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string channelID, string dataType, string dataCont)
	{
		_form = new WWWForm();
		AddValue("os", "1");
		AddValue("worldID", "0");
		AddValue("channelID", channelID);
		AddValue("dataType", dataType);
		AddValue("dataCont", dataCont);
	}
}
