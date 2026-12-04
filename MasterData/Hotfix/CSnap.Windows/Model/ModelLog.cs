using CSnap.Client;
using Google.Protobuf;
using ProtoCsmsg;
using UnityEngine;

namespace Model;

public class ModelLog : ModelBase
{
	private bool m_upLoading;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_NotifyUpdateClientLog), UpdateClientLog);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_NotifyUpdateClientLog), UpdateClientLog);
	}

	protected override void OnReset()
	{
		m_upLoading = false;
	}

	private async void UpdateClientLog(IMessage iMsg)
	{
		if (!m_upLoading)
		{
			SC_NotifyUpdateClientLog sC_NotifyUpdateClientLog = (SC_NotifyUpdateClientLog)iMsg;
			Debug.Log("[UpdateClientLog] Url:" + sC_NotifyUpdateClientLog.Url + " Token:" + sC_NotifyUpdateClientLog.Token);
			m_upLoading = true;
			string text = await LogUploader.UploadAllLogFiles(sC_NotifyUpdateClientLog.Url, sC_NotifyUpdateClientLog.Token);
			m_upLoading = false;
			Debug.Log("[UpdateClientLog] Succuss:" + text + " ");
		}
	}
}
