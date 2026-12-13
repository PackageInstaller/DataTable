using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidDialogSelectionUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemGroup;

	public Action<int> actionOnClicked;

	private CaveRaidDialogSelectionItemUIController m_itemCtrl;

	private int m_id;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnBtnClicked);
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<CaveRaidDialogSelectionItemUIController>(m_itemGroup);
	}

	public void UpdateView(int _1, MountainDialogInfo _1, ItemInfo _1)
	{
		m_id = _1;
		if (_1 == null)
		{
			m_text.text = string.Empty;
			m_itemCtrl.SetActiveSafely(_1: false);
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		m_text.text = ((configDataItemInfo != null) ? ConfigDataUtils._0024kGb(configDataItemInfo.ItemDescStrKey) : string.Empty);
		m_itemCtrl.SetActiveSafely(_1: true);
		m_itemCtrl.UpdateView(_1.ItemId);
	}

	private void OnBtnClicked()
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(m_id);
		}
	}
}
