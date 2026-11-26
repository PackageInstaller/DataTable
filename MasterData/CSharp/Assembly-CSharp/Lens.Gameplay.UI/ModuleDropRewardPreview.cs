using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleDropRewardPreview : UIModule
{
	private const string ON_CLICK = "ON_CLICK";

	private LButtonBinderWrap<UnityAction> m_onClick;

	private const string LIST_REWARD_PREVIEW = "list_rewardPreview";

	private LList m_listRewardPreview;

	private const int MAX_PREVIEW_REWARD_NUM = 3;

	private TableComponent<CellRewardView> m_rewardPrevewiTable;

	private List<RangeRewardData> m_rewardPreviewList;

	private Action m_onClickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listRewardPreview = bind.GetComponent<LList>("list_rewardPreview");
		m_onClick = new LButtonBinderWrap<UnityAction>("ON_CLICK", bind);
	}

	public override void Created()
	{
		m_rewardPrevewiTable = AddComponent<TableComponent<CellRewardView>>();
		m_onClick.Add = _OnClickRewardPreview;
		LList listRewardPreview = m_listRewardPreview;
		listRewardPreview.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listRewardPreview.onAddHandler, new Action<GameObject, int, bool>(_OnTableRewardPreviewAddCell));
	}

	public override void OnClose()
	{
		m_onClick.Remove = _OnClickRewardPreview;
		LList listRewardPreview = m_listRewardPreview;
		listRewardPreview.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listRewardPreview.onAddHandler, new Action<GameObject, int, bool>(_OnTableRewardPreviewAddCell));
		base.OnClose();
	}

	public void SetClickCallback(Action onClickCallback)
	{
		m_onClickCallback = onClickCallback;
	}

	public void Refresh(List<RangeRewardData> rewardPreviewList)
	{
		m_rewardPreviewList = rewardPreviewList;
		m_listRewardPreview.totalCount = math.min(3, m_rewardPreviewList.Count);
		m_listRewardPreview.ReloadData(isReload: true);
	}

	private void _OnTableRewardPreviewAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_rewardPreviewList.Count && index < 3)
		{
			CellRewardView cellRewardView = m_rewardPrevewiTable.Spawn(go, index);
			RangeRewardData rangeRewardData = m_rewardPreviewList.get_Item(index);
			cellRewardView.Refresh(rangeRewardData.itemType, rangeRewardData.itemId);
		}
	}

	private void _OnClickRewardPreview()
	{
		m_onClickCallback?.Invoke();
	}
}
