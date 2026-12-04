using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine.UI;

namespace CSnap.Client;

public class CardItemView : AUIItemView
{
	private MonoCardItem monoData;

	private Button m_btn;

	private int m_cardId;

	private bool m_showTips;

	protected override void OnInit()
	{
		monoData = GetComponent<MonoCardItem>();
		m_btn = gameObject.GetComponent<Button>();
		m_btn.onClick.AddListener(OnClickBtn);
	}

	public virtual void ShowItemView(int id, bool showTips = true)
	{
		UIUtils.SetActive(gameObject, flag: true);
		m_cardId = id;
		if (id == 0)
		{
			UIUtils.SetActive(monoData.content.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.content.gameObject, flag: true);
		SetDefaultGoActive();
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbPassiveSkillGroup.Get(id).SkillGroupIconID, monoData.imgcardicon);
		m_showTips = showTips;
	}

	private void SetDefaultGoActive()
	{
		UIUtils.SetActive(monoData.imglockbg.gameObject, flag: false);
		UIUtils.SetActive(monoData.imglight.gameObject, flag: false);
	}

	private void OnClickBtn()
	{
		if (m_showTips)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("AttributeDetailsCommonPanelController");
			Signals.Get<BDDataInfoSignal>().Dispatch(0, m_cardId);
		}
	}
}
