using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine.UI;

namespace CSnap.Client;

public class ResultInfoBDCardItem : AUIItemView
{
	private MonoResultInfoBDCardItem monoData;

	private BuildDeckCardIconItem item;

	private Button m_btn;

	private int m_roleId;

	private int m_cardId;

	private bool m_showTips;

	protected override void OnInit()
	{
		monoData = GetComponent<MonoResultInfoBDCardItem>();
		item = monoData.BuildDeckCardIconItem.GetComponent<BuildDeckCardIconItem>();
		m_btn = gameObject.GetComponent<Button>();
		m_btn.onClick.AddListener(OnClickBtn);
		UIUtils.SetActive(monoData.goSelect, flag: false);
	}

	public virtual void ShowItemView(int roleId, int bdId, bool showTips = true)
	{
		UIUtils.SetActive(gameObject, flag: true);
		m_roleId = roleId;
		m_cardId = bdId;
		if (bdId == 0)
		{
			SetEmpty();
			return;
		}
		UIUtils.SetActive(monoData.goNone, flag: false);
		UIUtils.SetActive(monoData.BuildDeckCardIconItem.gameObject, flag: true);
		item.ShowItemView(bdId);
		m_showTips = showTips;
	}

	private void SetEmpty()
	{
		UIUtils.SetActive(monoData.goNone, flag: true);
		UIUtils.SetActive(monoData.BuildDeckCardIconItem.gameObject, flag: false);
	}

	private void OnClickBtn()
	{
		if (m_showTips)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("AttributeDetailsCommonPanelController");
			Signals.Get<BDDataInfoSignal>().Dispatch(m_roleId, m_cardId);
		}
	}
}
