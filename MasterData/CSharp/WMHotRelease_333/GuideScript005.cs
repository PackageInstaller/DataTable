using UnityEngine;

public class GuideScript005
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
		RectTransform component = BattleUI.inst.gameObject.FindChild("FieldUIAnchor/TopRight/Panel/AutoBattle").GetComponent<RectTransform>();
		_guideManager.AddClickMask(component, GuideFinish, Vector2.zero, new Vector2(10f, 0f), useFullScreen: true);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key2080"), new Vector2(0f, 0f), new Vector2(0f, -32f), 2, _guideManager.ClickBtnResponseArea);
		BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
	}

	private void GuideFinish()
	{
		_guideManager.Clear();
		_guideManager.GuideFinish();
	}
}
