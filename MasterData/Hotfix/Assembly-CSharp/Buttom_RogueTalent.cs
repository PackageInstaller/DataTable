using App.GameLogic.Controller;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.UI;
using UnityEngine;

public class Buttom_RogueTalent : MonoBehaviour
{
	public UIController controller;

	public UI2DSprite sprite_icon;

	private int _curStatus;

	private bool _selected;

	private int _id;

	public int ID => _id;

	public bool Selected => _selected;

	public void Refresh(int talentId, int selectedId)
	{
		_id = talentId;
		Ctrl_RogueTalent ctrl_RogueTalent = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_RogueTalent>();
		_curStatus = ctrl_RogueTalent.GetTalentStatus(talentId);
		GameData_RogueTalent talentData = ctrl_RogueTalent.GetTalentData(talentId);
		sprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().RogueTalent.GetSprite(talentData.pic);
		RefreshSelect(selectedId);
	}

	public void RefreshSelect(int selectedId)
	{
		_selected = selectedId == _id;
		RefreshController();
	}

	public void RefreshStatus()
	{
		Ctrl_RogueTalent ctrl_RogueTalent = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_RogueTalent>();
		_curStatus = ctrl_RogueTalent.GetTalentStatus(_id);
		RefreshController();
	}

	private void RefreshController()
	{
		int num = _curStatus;
		if (Selected)
		{
			num += controller.controllers.Length / 2;
		}
		controller.Switch(num);
	}

	public void CB_OnClick()
	{
		if (!Selected)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueEvent_TalentSelectChanged>()?.Invoke(ID);
		}
	}
}
