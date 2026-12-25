using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomSettingsMapItemCtrl : UIControllerBase
{
	private bool m_selectState;

	public int m_battleSceneId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mapNameText;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selectBtn;

	public event Action<int> EventOnMapSelectBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_selectBtn.onClick.AddListener(OnMapSelectBtnClick);
	}

	public void UpdateItem(int p1, bool p2)
	{
		m_battleSceneId = p1;
		m_selectState = p2;
		ConfigDataPVPLobbyBattleSceneInfo configDataPVPLobbyBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleSceneInfo(m_battleSceneId);
		m_mapNameText.SetTextSafely(configDataPVPLobbyBattleSceneInfo.MapName);
		m_mapImage.sprite = AssetUtility.GetSprite(configDataPVPLobbyBattleSceneInfo.MapImage);
		SetSelectState(m_selectState);
	}

	public void SetSelectState(bool p1)
	{
		m_selectState = p1;
		m_stateCtrl.SetToUIStateExtra(m_selectState ? "Selected" : "Normal");
	}

	private void OnMapSelectBtnClick()
	{
		if (EventOnMapSelectBtnClick != null)
		{
			EventOnMapSelectBtnClick(m_battleSceneId);
		}
	}
}
