using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using ProjectU.LogicComp.DataStruct;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulItemListFilterController : UIControllerBase
{
	public enum ShowType
	{
		Detail,
		Simple
	}

	public Action<bool> OnClose;

	public Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>> OnWatch;

	public bool mbShow;

	public bool mbDirty;

	public bool IsShowAll;

	public bool IsItemCount0Clickable;

	public bool IsShowSuhunGroup;

	private List<ConfigDataSoulSuitInfo> m_soulSuitLst = new List<ConfigDataSoulSuitInfo>();

	private readonly HashSet<int> m_selectedIdSet = new HashSet<int>();

	private readonly HashSet<int> m_confirmedSelectedIdSet = new HashSet<int>();

	private UIItemList<SoulFilterItemCtrl> m_itemList = new UIItemList<SoulFilterItemCtrl>();

	private UIItemList<SoulFilterItemSimpleCtrl> m_simpleItemList = new UIItemList<SoulFilterItemSimpleCtrl>();

	private Dictionary<int, ConfigDataSoulSuitInfo> m_mapInfo = new Dictionary<int, ConfigDataSoulSuitInfo>();

	private ShowType m_curShowType;

	private WeaponInfo m_wpInfo;

	private List<SoulItemInfo> m_totalItems = new List<SoulItemInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backBtn;

	[AutoBind("./Panel/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Panel/Detail/SureButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Panel/Detail/InfoScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_ScrollRc;

	[AutoBind("./Panel/Detail/InfoScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemRoot;

	[AutoBind("./Panel/Detail/InfoScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemPrefab;

	[AutoBind("./Panel/Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Panel/Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_cancelBtnStateCtrl;

	[AutoBind("./Panel/Detail/SimScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_simScrollView;

	[AutoBind("./Panel/Detail/SimScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Panel/Detail/SimScrollView/Viewport/Content/SoulItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_soulItem;

	[AutoBind("./Panel/Detail/SimpleOrDetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_simpleOrDetailButton;

	[AutoBind("./Panel/Detail/SimpleOrDetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_simpleOrDetailCtrl;

	public static SoulItemListFilterController CreateCtrl(Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_soulItemListFilterPrefab), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		SoulItemListFilterController soulItemListFilterController = GameObjectUtility.AddControllerToGameObject<SoulItemListFilterController>(gameObject);
		soulItemListFilterController.Init();
		return soulItemListFilterController;
	}

	public static bool IsMatchSoulName(SoulItemInfo _1, ConfigDataSoulSuitInfo _1)
	{
		if (_1 != null && _1.Config != null && _1 != null)
		{
			return _1.Config.SoulNameId == _1.ID;
		}
		return false;
	}

	public static int GetSoulNameCount(IEnumerable<SoulItemInfo> _1, ConfigDataSoulSuitInfo _1)
	{
		return _1?.Count((SoulItemInfo soulItemInfo) => IsMatchSoulName(soulItemInfo, _1)) ?? 0;
	}

	public void Show(WeaponInfo _1, List<SoulItemInfo> _1)
	{
		mbDirty = false;
		m_wpInfo = _1;
		m_totalItems = _1;
		m_soulSuitLst.Clear();
		m_soulSuitLst.AddRange(SoulUIUtil.SoulSuitFilterLst());
		m_soulSuitLst.Sort(ItemCompare);
		m_selectedIdSet.Clear();
		foreach (int item in m_confirmedSelectedIdSet)
		{
			m_selectedIdSet.Add(item);
		}
		m_stateCtrl.SetToUIStateExtra("Show");
		m_curShowType = (ShowType)LocalUserConfig.Instance.Data.SoulSelectType;
		ChgShowType(m_curShowType);
		mbShow = true;
	}

	public void Show(WeaponInfo _1, List<SoulItemInfo> _1, List<int> _1 = null)
	{
		m_confirmedSelectedIdSet.Clear();
		if (_1 != null)
		{
			m_confirmedSelectedIdSet.AddRange(_1);
		}
		Show(_1, _1);
	}

	public void Init()
	{
		m_curShowType = (ShowType)LocalUserConfig.Instance.Data.SoulSelectType;
	}

	private void SaveShowType()
	{
		LocalUserConfig.Instance.Data.SoulSelectType = (int)m_curShowType;
		LocalUserConfig.Instance.Save();
	}

	private void ShowDetailList()
	{
		m_ScrollRc.SetActiveSafely(_1: true);
		m_itemList.ClearItem();
		m_mapInfo.Clear();
		foreach (ConfigDataSoulSuitInfo item in m_soulSuitLst)
		{
			SoulFilterItemCtrl soulFilterItemCtrl = m_itemList.CreateItem();
			soulFilterItemCtrl.Cfg = item;
			soulFilterItemCtrl.onsel = SelectCfg;
			soulFilterItemCtrl.onWatch = OnWatchButtonClick;
			soulFilterItemCtrl.IsCount0Clickable = IsItemCount0Clickable;
		}
		SetContent(m_wpInfo, m_totalItems);
	}

	public int ItemCompare(ConfigDataSoulSuitInfo _1, ConfigDataSoulSuitInfo _1)
	{
		int soulItemState = (int)SoulUIUtil.GetSoulItemState(m_wpInfo, _1);
		int soulItemState2 = (int)SoulUIUtil.GetSoulItemState(m_wpInfo, _1);
		int num = (CheckIsSelected(_1.ID) ? 1 : 0);
		int num2 = (CheckIsSelected(_1.ID) ? 1 : 0);
		int num3 = _1.SortPriority - _1.SortPriority;
		int num4 = soulItemState2 - soulItemState;
		int num5 = num2 - num;
		if (num5 != 0)
		{
			return num5;
		}
		if (num4 != 0)
		{
			return num4;
		}
		if (num3 != 0)
		{
			return num3;
		}
		return _1.ID - _1.ID;
	}

	public void RefreshContent(List<SoulItemInfo> _1 = null)
	{
		if (!mbShow)
		{
			return;
		}
		if (_1 != null)
		{
			m_totalItems = _1;
		}
		if (m_curShowType == ShowType.Detail)
		{
			foreach (SoulFilterItemCtrl item in m_itemList.m_ItemList)
			{
				item.Show(m_wpInfo, item.Cfg, m_totalItems);
				item.Select(CheckIsSelected(item.Cfg.ID), CheckCurrentIsSelected(item.Cfg.ID));
				if (item.m_iCount == 0 && !IsShowAll)
				{
					item.SetActiveSafely(_1: false);
				}
				else
				{
					if (IsShowSuhunGroup)
					{
						item.ShowSuhunReplaceMaterial();
					}
					item.SetActiveSafely(_1: true);
				}
			}
			return;
		}
		foreach (SoulFilterItemSimpleCtrl item2 in m_simpleItemList.m_ItemList)
		{
			item2.Show(m_wpInfo, item2.Cfg, m_totalItems);
			item2.Select(CheckIsSelected(item2.Cfg.ID), CheckCurrentIsSelected(item2.Cfg.ID));
			item2.SetActiveSafely(item2.m_iCount > 0 || IsShowAll);
		}
	}

	private void SetContent(WeaponInfo _1, List<SoulItemInfo> _1)
	{
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		int num4 = -1;
		foreach (SoulFilterItemCtrl item in m_itemList.m_ItemList)
		{
			item.Show(_1, item.Cfg, _1);
			item.Select(CheckIsSelected(item.Cfg.ID), CheckCurrentIsSelected(item.Cfg.ID));
			if (item.m_iCount == 0 && !IsShowAll)
			{
				item.SetActiveSafely(_1: false);
				continue;
			}
			if (IsShowSuhunGroup)
			{
				item.ShowSuhunReplaceMaterial();
			}
			item.SetActiveSafely(_1: true);
			if (num4 < 0 && CheckIsSelected(item.Cfg.ID))
			{
				num4 = num3;
				num = num2;
			}
			num2 += item.Height;
			num3++;
		}
		num2 -= m_ScrollRc.viewport.GetComponent<RectTransform>().rect.height;
		float value = 1f - num / num2;
		value = Mathf.Clamp01(value);
		DOTween.To(() => m_ScrollRc.verticalNormalizedPosition, (float verticalNormalizedPosition) =>
		{
			m_ScrollRc.verticalNormalizedPosition = verticalNormalizedPosition;
		}, value, 0.1f);
	}

	private void ShowSimpleList()
	{
		m_simScrollView.SetActiveSafely(_1: true);
		m_simpleItemList.ClearItem();
		foreach (ConfigDataSoulSuitInfo item in m_soulSuitLst)
		{
			SoulFilterItemSimpleCtrl soulFilterItemSimpleCtrl = m_simpleItemList.CreateItem();
			soulFilterItemSimpleCtrl.Cfg = item;
			soulFilterItemSimpleCtrl.onsel = SelectCfg;
			soulFilterItemSimpleCtrl.IsCount0Clickable = IsItemCount0Clickable;
		}
		foreach (SoulFilterItemSimpleCtrl item2 in m_simpleItemList.m_ItemList)
		{
			item2.Show(m_wpInfo, item2.Cfg, m_totalItems);
			item2.Select(CheckIsSelected(item2.Cfg.ID), CheckCurrentIsSelected(item2.Cfg.ID));
			item2.SetActiveSafely(item2.m_iCount > 0 || IsShowAll);
		}
	}

	public void SelectCfg(ConfigDataSoulSuitInfo _1)
	{
		if (m_selectedIdSet.Contains(_1.ID))
		{
			m_selectedIdSet.Remove(_1.ID);
		}
		else
		{
			m_selectedIdSet.Add(_1.ID);
		}
		mbDirty = true;
		UpdateSelections();
	}

	private void OnWatchButtonClick(ConfigDataSoulSuitInfo _1)
	{
		if (OnWatch != null)
		{
			OnWatch(_1, m_totalItems);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemList.Create(m_ItemRoot, m_ItemRoot.transform, m_ItemPrefab, 15);
		m_simpleItemList.Create(m_content, m_content.transform, m_soulItem.gameObject, 15);
		m_closeBtn.OnClick.AddListener(() =>
		{
			Close(_1: false);
		});
		m_backBtn.AddClickListener(() =>
		{
			Close(_1: false);
		});
		m_confirmBtn.AddClickListener(ConfirmAndClose);
		m_cancelBtn.OnClick.AddListener(OnCancel);
		m_simpleOrDetailButton.AddClickListener(OnSimpleOrDetailCb);
	}

	private void UpdateBtnState()
	{
		m_cancelBtnStateCtrl.SetToUIStateExtra(CheckCurrentIsEmpty() ? "Grey" : "Normal");
		m_simpleOrDetailCtrl.SetToUIStateExtra((m_curShowType == ShowType.Detail) ? "Detail" : "Simple");
	}

	private void UpdateSelections()
	{
		foreach (SoulFilterItemCtrl item in m_itemList.m_ItemList)
		{
			item.Select(CheckIsSelected(item.Cfg.ID), CheckCurrentIsSelected(item.Cfg.ID));
		}
		foreach (SoulFilterItemSimpleCtrl item2 in m_simpleItemList.m_ItemList)
		{
			item2.Select(CheckIsSelected(item2.Cfg.ID), CheckCurrentIsSelected(item2.Cfg.ID));
		}
		m_cancelBtnStateCtrl.SetToUIStateExtra(CheckCurrentIsEmpty() ? "Grey" : "Normal");
	}

	public void Close(bool _1)
	{
		m_stateCtrl.SetToUIStateExtra("Close", _1);
		if (OnClose != null && !_1)
		{
			OnClose(obj: false);
		}
		mbShow = false;
	}

	public void ConfirmAndClose()
	{
		if (mbDirty)
		{
			m_confirmedSelectedIdSet.Clear();
			foreach (int item in m_selectedIdSet)
			{
				m_confirmedSelectedIdSet.Add(item);
			}
		}
		m_stateCtrl.SetToUIStateExtra("Close");
		if (OnClose != null)
		{
			OnClose(mbDirty);
		}
		mbShow = false;
	}

	public void OnCancel()
	{
		if (!CheckCurrentIsEmpty())
		{
			ClearSelections();
			mbDirty = true;
			UpdateSelections();
			ConfirmAndClose();
		}
	}

	private void OnSimpleOrDetailCb()
	{
		ShowType showType = ((m_curShowType == ShowType.Detail) ? ShowType.Simple : ShowType.Detail);
		ChgShowType(showType);
	}

	private void ChgShowType(ShowType _1)
	{
		m_curShowType = _1;
		SaveShowType();
		m_ScrollRc.SetActiveSafely(_1: false);
		m_simScrollView.SetActiveSafely(_1: false);
		if (m_curShowType == ShowType.Detail)
		{
			ShowDetailList();
		}
		else
		{
			ShowSimpleList();
		}
		UpdateBtnState();
	}

	private bool CheckCurrentIsEmpty()
	{
		return m_selectedIdSet.Count == 0;
	}

	private bool CheckCurrentIsSelected(int _1)
	{
		return m_selectedIdSet.Contains(_1);
	}

	public void ClearSelections()
	{
		m_confirmedSelectedIdSet.Clear();
		m_selectedIdSet.Clear();
	}

	public bool CheckIsSelected(int _1)
	{
		return m_confirmedSelectedIdSet.Contains(_1);
	}

	public IEnumerable<int> GetSelectIds()
	{
		return m_confirmedSelectedIdSet;
	}

	public void SetSelectIds(IEnumerable<int> _1)
	{
		m_confirmedSelectedIdSet.Clear();
		if (_1 != null)
		{
			m_confirmedSelectedIdSet.AddRange(_1);
		}
	}

	public string GetShowNameString()
	{
		if (m_confirmedSelectedIdSet.Count > 1)
		{
			return ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulStoneMultipleChoose);
		}
		if (m_confirmedSelectedIdSet.Count == 1)
		{
			foreach (int item in m_confirmedSelectedIdSet)
			{
				ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(item);
				if (configDataSoulSuitInfo != null)
				{
					return configDataSoulSuitInfo.Name;
				}
			}
		}
		return "";
	}

	public bool IsSelectionEmpty()
	{
		return m_confirmedSelectedIdSet.Count == 0;
	}
}
