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

	public void UpdateView(int p1, MountainDialogInfo p2, ItemInfo p3)
	{
		m_id = p1;
		if (p3 == null)
		{
			m_text.text = string.Empty;
			m_itemCtrl.SetActiveSafely(p2: false);
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3.ItemId);
		m_text.text = ((configDataItemInfo != null) ? ConfigDataUtils._0024Shb(configDataItemInfo.ItemDescStrKey) : string.Empty);
		m_itemCtrl.SetActiveSafely(p2: true);
		m_itemCtrl.UpdateView(p3.ItemId);
	}

	private void OnBtnClicked()
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(m_id);
		}
	}
}
