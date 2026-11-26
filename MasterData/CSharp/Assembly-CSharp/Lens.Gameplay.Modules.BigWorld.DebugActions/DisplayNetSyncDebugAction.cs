using Gameplay.Modules.Service.BigWorld;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayNetSyncDebugAction : BattleDebugAction
{
	private AliveEntity hero;

	public DisplayNetSyncDebugAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayNetSyncDebugAction";
		DisplayName = "显示网络同步信息";
		ShortCut = KeyCode.F6;
		SubShortCut = KeyCode.LeftAlt;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.GetTextProvider();
		extraPanelProvider.SetTitle("网络同步信息");
	}

	private void SetActive(bool active)
	{
		if (active)
		{
			NetSyncDebugRecord.ClearStats();
		}
		NetSyncDebugRecord.OpenNetSyncDebug = active;
	}

	private void Update(float dt)
	{
		BuildText();
	}

	private void BuildText()
	{
		string text = "<color=#" + ColorUtility.ToHtmlStringRGB(Color.blue) + "> true </color>";
		string text2 = "<color=#" + ColorUtility.ToHtmlStringRGB(Color.red) + "> false </color>";
		string text3 = "无控制单位";
		string text4 = "-";
		string text5 = "-";
		if (hero == null || !hero.IsValid())
		{
			hero = EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.controllingEntity?.GetEntity<AliveEntity>();
		}
		if (hero != null && hero.IsValid())
		{
			text3 = $"uid:{hero.data.entityId} uuid:{hero.data.UUID} playerId:{DataUtil.GetUuid2PlayerId(hero.data.UUID)}";
			text4 = $"<color=#{ColorUtility.ToHtmlStringRGB(Color.cyan)}>{hero.data.GetPosition()} </color>";
			text5 = $"{hero.data.playerNetworkState}";
		}
		float time = Time.time;
		string arg = ((NetSyncDebugRecord.LastAttributeMsgTime < 0f) ? "-" : $"{time - NetSyncDebugRecord.LastAttributeMsgTime:F2}s前");
		string arg2 = ((NetSyncDebugRecord.LastFsmMsgTime < 0f) ? "-" : $"{time - NetSyncDebugRecord.LastFsmMsgTime:F2}s前");
		string text6 = $"当前帧: {Time.frameCount}" + "\n" + $"在线模式: {AzurWorld.Instance.OnlineMode} 多人在线: {(AzurWorld.Instance.IsMulitPlayerOnlineMode ? text : text2)}" + "\n主控单位: " + text3 + "\n坐标: " + text4 + "\n网络状态: " + text5 + "\n" + $"属性同步消息数: <color=#{ColorUtility.ToHtmlStringRGB(Color.blue)}>{NetSyncDebugRecord.AttributeMsgCount} </color>" + "\n" + $"属性上次消息: {arg} uuid:{NetSyncDebugRecord.LastAttributeMsgUuid}" + "\n" + $"Fsm同步消息数: <color=#{ColorUtility.ToHtmlStringRGB(Color.blue)}>{NetSyncDebugRecord.FsmMsgCount} </color>" + "\n" + $"Fsm上次消息: {arg2} uuid:{NetSyncDebugRecord.LastFsmMsgUuid}";
		extraPanelProvider.SetText(BeautifyText(Color.yellow, text6));
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<color=#" + text2 + ">" + text + "</color>";
	}
}
