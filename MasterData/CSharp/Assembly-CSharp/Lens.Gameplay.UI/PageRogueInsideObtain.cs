using Azur.Gameplay;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageRogueInsideObtain")]
public class PageRogueInsideObtain : Page, IEscSystem, IUISystem
{
	protected class Const
	{
		public const string rect_moduleRogueObtain = "rect_moduleRogueObtain";

		public const string btn_bgOnClick = "btn_bgOnClick";

		public const string GO_LOSE = "go_lose";
	}

	private ModuleRogueInsideObtain m_ModuleRogueInsideObtain;

	private PageRogueInsideGetItems rogueItems;

	private LButton btn_Onclick;

	private GameObject m_bgClose;

	private bool m_isClick;

	public override void Created()
	{
		m_ModuleRogueInsideObtain = AddModule<ModuleRogueInsideObtain, GameObject>(this, bind.GetComponent<RectTransform>("rect_moduleRogueObtain").gameObject);
		btn_Onclick = bind.GetComponent<LButton>("btn_bgOnClick");
		m_bgClose = bind.GetComponent<RectTransform>("go_lose").gameObject;
	}

	public override void OnPreOpen()
	{
		RefreshPage();
		btn_Onclick.onClick.AddListener(OnClick_Btn);
	}

	public override void OnClose()
	{
		base.OnClose();
		btn_Onclick.onClick.RemoveListener(OnClick_Btn);
		OnCloseCallback();
	}

	private void OnClick_Btn()
	{
		if (!m_isClick)
		{
			m_isClick = true;
			if (rogueItems.is_EventRunning)
			{
				int eventId = AzurWorld.rogueMgr.rogueRuntimeData.dialogueEvent.eventId;
				AzurWorld.rogueMgr.netReq.ReqLikeEventTriggerNext(eventId, (int error, object data) =>
				{
				});
			}
			AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RefreshPopupWindow);
		}
	}

	public void RefreshPage()
	{
		if (m_ModuleRogueInsideObtain != null)
		{
			rogueItems = options as PageRogueInsideGetItems;
			if (rogueItems != null)
			{
				m_bgClose.SetActive(!rogueItems.is_Add);
				m_ModuleRogueInsideObtain.InitModule(rogueItems);
			}
			m_isClick = false;
		}
	}

	public void OnEsc()
	{
	}
}
