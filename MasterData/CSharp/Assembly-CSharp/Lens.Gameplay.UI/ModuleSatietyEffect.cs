using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleSatietyEffect : UIModule
{
	protected const string BTN_CLOSE = "btn_close";

	protected const string RECT_SELF = "rect_self";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected const string LIST_HINT = "list_hint";

	protected LList m_listHint;

	private RectTransform m_rectSelf;

	private TableComponent<CellMountSnackSatietyEffect> m_heroCellList;

	private List<CellSatietyEffectData> m_effectDataList = new List<CellSatietyEffectData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listHint = bind.GetComponent<LList>("list_hint");
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
	}

	public override void Created()
	{
		m_heroCellList = AddComponent<TableComponent<CellMountSnackSatietyEffect>>();
		m_btnClose.Add = _OnCloseBtnClick;
		m_rectSelf = bind.Get<RectTransform>("rect_self");
		LList listHint = m_listHint;
		listHint.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listHint.onAddHandler, new Action<GameObject, int, bool>(_OnListHintAddCell));
		float currentMountCurrentSatiety = AzurWorld.mountMgr.GetCurrentMountCurrentSatiety();
		float num = AzurWorld.mountMgr.GetRideMountId();
		for (int i = 0; i < 3; i++)
		{
			CellSatietyEffectData cellSatietyEffectData = ClassManager.Get<CellSatietyEffectData>();
			cellSatietyEffectData.CellId = i + 1;
			cellSatietyEffectData.IsPetSatiety = true;
			cellSatietyEffectData.Satiety = currentMountCurrentSatiety;
			cellSatietyEffectData.HasSelect = num != 0f || MountUtil.IsRidingLocalMount();
			m_effectDataList.Add(cellSatietyEffectData);
		}
	}

	public override void OnClose()
	{
		m_btnClose.Remove = _OnCloseBtnClick;
		LList listHint = m_listHint;
		listHint.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listHint.onAddHandler, new Action<GameObject, int, bool>(_OnListHintAddCell));
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		m_listHint.totalCount = 3;
		m_listHint.ReloadData();
	}

	private void _OnCloseBtnClick()
	{
		SetActive(isActive: false).Forget();
	}

	private void _OnListHintAddCell(GameObject go, int index, bool isAnim)
	{
		CellMountSnackSatietyEffect cellMountSnackSatietyEffect = m_heroCellList.Spawn(go, index);
		if (cellMountSnackSatietyEffect != null && index >= 0 && index < m_effectDataList.Count)
		{
			cellMountSnackSatietyEffect.SetData(m_effectDataList.get_Item(index));
		}
	}
}
