#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using cfg.client;

namespace CSnap.Client;

public class BattleTextTipsDragonPanelController : APanelController
{
	private MonoBattleTextTipsDragonPanelController monoData;

	protected override void OnOpen()
	{
		BroadCastTraceData broadCastTraceData = (BroadCastTraceData)Data;
		if (broadCastTraceData.Equals(null))
		{
			return;
		}
		TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(broadCastTraceData.tipsConfigId);
		if (tipsConfig != null)
		{
			if (broadCastTraceData.userData == null || broadCastTraceData.userData.Length == 0)
			{
				monoData.txtTitle.SetTBText(tipsConfig.Content);
			}
			else
			{
				monoData.txtTitle.SetText((ulong)tipsConfig.Content.Value, broadCastTraceData.userData);
			}
			if (tipsConfig.Icon != 0)
			{
				UIUtils.SetImageAsync(tipsConfig.Icon, monoData.imgIcon);
			}
			monoData.imgIcon.gameObject.SetActive(tipsConfig.Icon != 0);
			monoData.grpDragonIcon.gameObject.SetActive(tipsConfig.Icon != 0);
		}
		else
		{
			Log.Error($"[ModeBroadCast] TipsConfig Error : {broadCastTraceData.tipsConfigId}");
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
			monoData = GetComponent<MonoBattleTextTipsDragonPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
