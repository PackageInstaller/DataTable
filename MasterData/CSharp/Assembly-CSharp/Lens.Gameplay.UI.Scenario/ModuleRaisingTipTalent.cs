using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleRaisingTipTalent : UIModule
{
	protected const string LIST_TALENTS = "list_talents";

	protected LListBinderModuleWrap<CellRaisingTipText> m_listTalents;

	protected const string STATUS_CONTENT = "status_content";

	protected const string STATUS_LAYOUT_SCROLL = "status_layout_scroll";

	protected const string STATUS_SCROLL_SIZE_FITTER = "status_scrollSizeFitter";

	protected const string STATUS_LAYOUT_VIEW = "status_layout_view";

	protected const string STATUS_LAYOUT_SIZE_FITTER = "status_layout_sizeFitter";

	protected RectTransform m_statusContent;

	protected VerticalLayoutGroup m_statusLayoutScroll;

	protected ContentSizeFitter m_statusScrollSizeFitter;

	protected VerticalLayoutGroup m_statusLayoutView;

	protected ContentSizeFitter m_statusLayoutSizeFitter;

	private List<int> listBuffs;

	public override void BindComponent()
	{
		base.BindComponent();
		m_statusContent = bind.GetComponent<RectTransform>("status_content");
		m_statusLayoutScroll = bind.GetComponent<VerticalLayoutGroup>("status_layout_scroll");
		m_statusScrollSizeFitter = bind.GetComponent<ContentSizeFitter>("status_scrollSizeFitter");
		m_statusLayoutView = bind.GetComponent<VerticalLayoutGroup>("status_layout_view");
		m_statusLayoutSizeFitter = bind.GetComponent<ContentSizeFitter>("status_layout_sizeFitter");
		m_listTalents = new LListBinderModuleWrap<CellRaisingTipText>("list_talents", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTalents.Dispose();
	}

	public override void Created()
	{
		m_listTalents.SetOnAddAction(ListHandle_Status);
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		ShowStatusTip();
	}

	public void ShowStatusTip()
	{
		listBuffs = ListPool<int>.Get();
		List<int> statusBuffList = AzurWorld.scenarioManager.RuntimeData.statusBuffList;
		if (statusBuffList == null || statusBuffList.Count == 0)
		{
			return;
		}
		string text = ((options is ModuleRaisingTipTalentParams moduleRaisingTipTalentParams) ? moduleRaisingTipTalentParams.showType : string.Empty);
		for (int i = 0; i < statusBuffList.Count; i++)
		{
			TDGameEventsCulStatus data = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(statusBuffList.get_Item(i));
			if (data != null && (text == "all" || data.showtype == "all" || data.showtype == text))
			{
				listBuffs.Add(statusBuffList.get_Item(i));
			}
		}
		m_listTalents.Count = listBuffs.Count;
		ListPool<int>.Release(listBuffs);
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
		OnStatusListCpt();
	}

	private void ListHandle_Status(GameObject go, int index, bool arg2, CellRaisingTipText cell)
	{
		List<int> list = listBuffs;
		if (index < 0 || index >= list.Count)
		{
			return;
		}
		TDGameEventsCulStatus data = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(list.get_Item(index));
		if (!(data == null))
		{
			string text = data.statusDesc.value;
			if (text.Contains("{0}") && AzurWorld.scenarioManager.RuntimeData.TryGetGrowUpStatus(list.get_Item(index), out var growUpStatus))
			{
				int effectDisplayAmount = AzurWorld.scenarioManager.EffectExcuter.GetEffectDisplayAmount(data.effect.get_Item(0), growUpStatus.curCount);
				text = ZString.Format(text, effectDisplayAmount);
			}
			cell.Init(string.Format("【" + data.statusName.value + "】"), text);
		}
	}

	private void OnStatusListCpt()
	{
		float num = (AppConfigManager.IsMobilePlatformForUI ? 500f : 470f);
		if (m_statusContent.rect.height < num)
		{
			if (m_statusLayoutSizeFitter != null)
			{
				m_statusLayoutSizeFitter.enabled = false;
			}
			if (m_statusScrollSizeFitter != null)
			{
				m_statusScrollSizeFitter.enabled = true;
			}
			if (m_statusLayoutScroll != null)
			{
				m_statusLayoutScroll.enabled = true;
			}
			if (m_statusLayoutView != null)
			{
				m_statusLayoutView.enabled = true;
			}
		}
		else
		{
			(gameObject.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
			if (m_statusLayoutSizeFitter != null)
			{
				m_statusLayoutSizeFitter.enabled = true;
			}
			if (m_statusScrollSizeFitter != null)
			{
				m_statusScrollSizeFitter.enabled = false;
			}
			if (m_statusLayoutScroll != null)
			{
				m_statusLayoutScroll.enabled = false;
			}
			if (m_statusLayoutView != null)
			{
				m_statusLayoutView.enabled = false;
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_statusContent);
	}
}
