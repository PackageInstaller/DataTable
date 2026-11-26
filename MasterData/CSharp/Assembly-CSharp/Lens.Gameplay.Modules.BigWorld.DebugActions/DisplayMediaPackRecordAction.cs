using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayMediaPackRecordAction : BattleDebugAction
{
	public DisplayMediaPackRecordAction()
	{
		OnActiveUpdate = Update;
		extraPanelProvider = VisualizeDebugManager.GetTextProvider();
		extraPanelProvider.SetTitle("特效音效信息");
	}

	private void SetActive(bool active)
	{
	}

	private void Update(float dt)
	{
		BuildText();
	}

	private void BuildText()
	{
		if (EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.controllingEntity?.GetEntity<AliveEntity>() == null)
		{
			extraPanelProvider.SetText("无控制单位");
			return;
		}
		VisualizeDebugManager.DebugMediaRecord currentMediaRecord = VisualizeDebugManager.GetCurrentMediaRecord();
		if (!string.IsNullOrEmpty(currentMediaRecord.mediaPack) && !string.IsNullOrEmpty(currentMediaRecord.effectName))
		{
			string text = "特效名:" + currentMediaRecord.effectName + "\n对应音效:" + currentMediaRecord.mediaPack + "\n技能ID:" + currentMediaRecord.skillId + "\n";
			extraPanelProvider.SetText(BeautifyText(Color.yellow, text));
		}
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<size=32><color=#" + text2 + ">" + text + "</color></size>";
	}
}
