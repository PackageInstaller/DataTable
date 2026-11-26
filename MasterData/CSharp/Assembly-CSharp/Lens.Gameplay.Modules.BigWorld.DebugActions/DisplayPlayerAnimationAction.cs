using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayPlayerAnimationAction : BattleDebugAction
{
	public DisplayPlayerAnimationAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayPlayerAnimationAction";
		DisplayName = "显示动画帧数";
		ShortCut = KeyCode.F1;
		SubShortCut = KeyCode.LeftControl;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.GetTextProvider();
		extraPanelProvider.SetTitle("动画信息");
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
		AliveEntity aliveEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.controllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			extraPanelProvider.SetText("无控制单位");
			return;
		}
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator playableAnimator = aliveEntity.model.Get<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator>();
		if (!(playableAnimator == null))
		{
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentStateInfo = playableAnimator.runtimeAnimatorController.GetCurrentStateInfo(0);
			double num = (double)currentStateInfo.length * currentStateInfo.normalizedTime;
			int num2 = Mathf.RoundToInt((float)num / (1f / 60f));
			string text = "动画名:" + currentStateInfo.name + "\n" + $"总帧数:{Mathf.RoundToInt(currentStateInfo.length / (1f / 60f))}" + "\n当前帧数:" + ((float)num / (1f / 60f)).ToString("F2") + " \n" + $"当前帧数取整:{num2} " + "\n" + $"当前技能帧数:{aliveEntity.data.skillSyncInfo.curFrame} " + "\n当前deltaTime:" + Time.deltaTime.ToString("F2") + " \n动画时间:" + num.ToString("F2") + " \n动画单位时间:" + currentStateInfo.normalizedTime.ToString("F2") + " ";
			extraPanelProvider.SetText(BeautifyText(Color.yellow, text));
		}
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<size=32><color=#" + text2 + ">" + text + "</color></size>";
	}
}
