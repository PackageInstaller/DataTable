using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageWorldMapLvDifficultyChange")]
public class PageWorldMapLvDifficultyChange : Page
{
	private const string ON_TAB_FROM = "onMapLvChange_TabFrom";

	private const string ON_TAB_TO = "onMapLvChange_TabTo";

	private const string ON_ROW_ENEMY = "onMapLvChangeRow_Enemy";

	private const string ON_ROW_POTENTIAL = "onMapLvChangeRow_Potential";

	private const string ON_ROW_FACTOR = "onMapLvChangeRow_Factor";

	private const string ON_ROW_ECOLOGY = "onMapLvChangeRow_Ecology";

	private const string ON_CLICK_CLOSE = "onClick_Close";

	private const string ON_CLICK_COMMON_CLOSE = "onClick_commonClose";

	private MapLvTabGroupItem m_tabFrom;

	private MapLvTabGroupItem m_tabTo;

	private ModuleMapLvCompareRow m_rowEnemy;

	private ModuleMapLvCompareRow m_rowPotential;

	private ModuleMapLvCompareRow m_rowFactor;

	private ModuleMapLvCompareRow m_rowEcology;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private LButtonBinderWrap<UnityAction> onClick_commonClose;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabFrom = AddTabPreview("onMapLvChange_TabFrom");
		m_tabTo = AddTabPreview("onMapLvChange_TabTo");
		m_rowEnemy = AddCompareRow("onMapLvChangeRow_Enemy");
		m_rowPotential = AddCompareRow("onMapLvChangeRow_Potential");
		m_rowFactor = AddCompareRow("onMapLvChangeRow_Factor");
		m_rowEcology = AddCompareRow("onMapLvChangeRow_Ecology");
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_Close", bind);
		onClick_commonClose = new LButtonBinderWrap<UnityAction>("onClick_commonClose", bind);
	}

	private MapLvTabGroupItem AddTabPreview(string bindingKey)
	{
		GameObject gameObject = bind.Get<UIBinding>(bindingKey)?.gameObject;
		if (gameObject == null)
		{
			return null;
		}
		return AddModuleMulti<MapLvTabGroupItem, GameObject>(this, gameObject);
	}

	private ModuleMapLvCompareRow AddCompareRow(string bindingKey)
	{
		GameObject gameObject = bind.Get<UIBinding>(bindingKey)?.gameObject;
		if (gameObject == null)
		{
			return null;
		}
		return AddModuleMulti<ModuleMapLvCompareRow, GameObject>(this, gameObject);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		RemoveCompareRow("onMapLvChangeRow_Enemy");
		RemoveCompareRow("onMapLvChangeRow_Potential");
		RemoveCompareRow("onMapLvChangeRow_Factor");
		RemoveCompareRow("onMapLvChangeRow_Ecology");
		RemoveModuleMulti<MapLvTabGroupItem>(bind.Get<UIBinding>("onMapLvChange_TabFrom")?.gameObject);
		RemoveModuleMulti<MapLvTabGroupItem>(bind.Get<UIBinding>("onMapLvChange_TabTo")?.gameObject);
	}

	private void RemoveCompareRow(string bindingKey)
	{
		GameObject gameObject = bind.Get<UIBinding>(bindingKey)?.gameObject;
		if (gameObject != null)
		{
			RemoveModuleMulti<ModuleMapLvCompareRow>(gameObject);
		}
	}

	private void ApplyViewData(in WorldMapLvDifficultyChangePopUtil.ViewData data)
	{
		if (data.FromTabPreview != null)
		{
			m_tabFrom?.InitData(data.FromTabPreview);
			m_tabFrom?.SetForceSelected(selected: true);
		}
		if (data.ToTabPreview != null)
		{
			m_tabTo?.InitData(data.ToTabPreview);
			m_tabTo?.SetForceSelected(selected: true);
		}
		m_rowEnemy?.SetData(in data.Enemy);
		m_rowPotential?.SetData(in data.Potential);
		m_rowFactor?.SetData(in data.Factor);
		m_rowEcology?.SetData(in data.Ecology);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is WorldMapLvDifficultyChangeUIOptions worldMapLvDifficultyChangeUIOptions && WorldMapLvDifficultyChangePopUtil.TryBuild(worldMapLvDifficultyChangeUIOptions.mapId, worldMapLvDifficultyChangeUIOptions.fromDifficultLv, worldMapLvDifficultyChangeUIOptions.toDifficultLv, out var view))
		{
			ApplyViewData(in view);
		}
	}

	public override void Created()
	{
		m_onClickClose.Add = OnClickClose;
		onClick_commonClose.Add = OnClickClose;
	}

	public override void OnClose()
	{
		m_onClickClose.Remove = OnClickClose;
		onClick_commonClose.Remove = OnClickClose;
		base.OnClose();
	}

	private void OnClickClose()
	{
		UIManager.Close("PageWorldMapLvDifficultyChange");
	}
}
