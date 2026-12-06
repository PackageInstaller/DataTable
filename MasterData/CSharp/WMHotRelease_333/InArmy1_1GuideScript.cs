using UnityEngine;

public class InArmy1_1GuideScript
{
	private GuideScriptManager _guideManager;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
	}

	private void OnBattleBegin(int id, IParam param)
	{
		RectTransform component = BattleUI.inst.gameObject.FindChild("FieldUIAnchor/TopLeft/SwitchCamera").GetComponent<RectTransform>();
		_guideManager.AddClickMask(component, GuideFinish, Vector2.zero, Vector2.zero);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1321"), new Vector2(600f, 60f), new Vector2(0f, -32f), 2, _guideManager.ClickBtnResponseArea);
		BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
	}

	private void GuideFinish()
	{
		_guideManager.Clear();
		_guideManager.GuideFinish();
	}
}
