using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class RecruitTeamPanelFilterItem : AUIItemView
{
	public UITextMeshPro txtLabel;

	private UIToggle _toggle;

	private int modeId;

	protected override void OnClose()
	{
		_toggle.onValueChanged.RemoveListener(OnButtonClickChangeMode);
		_toggle = null;
	}

	public void SetMode(int id)
	{
		modeId = id;
		if (TryGetComponent<UIToggle>(out _toggle))
		{
			_toggle.isOn = ModelFacade4Lobby.GetModel<ModelRecruitTeam>().GetFilterInstance().CurrentMode.Contains(modeId);
			_toggle.onValueChanged.RemoveListener(OnButtonClickChangeMode);
			_toggle.onValueChanged.AddListener(OnButtonClickChangeMode);
		}
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(modeId);
		if (gameModeLobby != null && gameModeLobby.GameModeName.HasValue)
		{
			txtLabel.SetText((ulong)gameModeLobby.GameModeName.Value);
		}
	}

	private void OnButtonClickChangeMode(bool select)
	{
		ModelFacade4Lobby.GetModel<ModelRecruitTeam>().ChangeSearchRecruitTeamType(modeId, select);
	}
}
