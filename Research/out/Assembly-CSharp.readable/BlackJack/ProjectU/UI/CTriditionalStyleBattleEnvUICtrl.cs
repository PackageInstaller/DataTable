using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleBattleEnvUICtrl : UIControllerBase
{
	[AutoBind("./FetterDesc", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Fetter", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_fetterBtn;

	[AutoBind("./FetterDesc/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButton;

	[AutoBind("./FetterDesc/FetterGroup/Item1", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_fetterBtn.onClick.AddListener(OnOpenClick);
		m_closeButton.onClick.AddListener(OnCloseClick);
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: true);
	}

	public void UpdateView()
	{
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = GameStaticVar.gamePlayer._0024emD();
		if (!configDataCTriditionalStyleEntryInfo.IsExtMode())
		{
			return;
		}
		foreach (int initAssistId in configDataCTriditionalStyleEntryInfo.ExtInfo.InitAssistIds)
		{
			GameObjectUtility.CloneGameObject(m_itemPrefab, m_itemPrefab.transform.parent).AddPrefabController<CTStyleBattleEnvItemUICtrl>().UpdateInfo(initAssistId);
		}
	}

	private void OnOpenClick()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	private void OnCloseClick()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close");
	}
}
