#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class BattleAssistKillTipsPanelController : APanelController
{
	private MonoBattleAssistKillTipsPanelController monoData;

	public string broadcast_fadeIn;

	protected override void OnOpen()
	{
		BroadCastTraceData broadCastTraceData = (BroadCastTraceData)Data;
		if (broadCastTraceData.Equals(null))
		{
			Log.Error("Open BattleAssistKillTipsPanelController BroadCastTraceData==null");
			return;
		}
		if (monoData.txtInfo.text != null)
		{
			ulong num = (ulong)broadCastTraceData.tbTipConfig.Content.Value;
			if (broadCastTraceData.userData == null || broadCastTraceData.userData.Length == 0)
			{
				monoData.txtInfo.SetText(num);
			}
			else
			{
				monoData.txtInfo.SetText(num, broadCastTraceData.userData);
			}
		}
		if (!string.IsNullOrEmpty(broadCastTraceData.tbTipConfig.Fadeinsfx))
		{
			AudioManager.Instance.PostVFXEvent(broadCastTraceData.tbTipConfig.Fadeinsfx);
		}
		if ((bool)monoData.aniPlay.get_Item(broadcast_fadeIn))
		{
			monoData.aniPlay.get_Item(broadcast_fadeIn).time = 0f;
			monoData.aniPlay.Play(broadcast_fadeIn);
		}
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleAssistKillTipsPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
