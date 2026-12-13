using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulFilterPanel_V2 : UIControllerBase
{
	public Action OnClose;

	public bool mbShow;

	private SoulFilterPlanFiltersUIController m_filterCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Panel/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Panel/Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Panel/Detail/ClearUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetBtn;

	[AutoBind("./Panel/Detail/ScrollRect/ViewPort/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_filterPanelTran;

	public bool IsInFilter => FilterPlanData.IsValid4Server();

	public string SortToggleName
	{
		get
		{
			ToggleEx onToggle = m_filterCtrl.GetOnToggle(SoulFilterPlanKey.SoulFilterPlanKey_Sort);
			if (null != onToggle)
			{
				Transform transform = onToggle.transform.Find("Text");
				if (null != transform)
				{
					return transform.GetComponent<Text>().text;
				}
			}
			return string.Empty;
		}
	}

	public SoulFilterPlanUIData FilterPlanData { get; private set; }

	public static SoulFilterPanel_V2 CreateCtrl(Transform _1, bool _1 = false)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_SoulFilterPanelV2Prefab), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		SoulFilterPanel_V2 soulFilterPanel_V = GameObjectUtility.AddControllerToGameObject<SoulFilterPanel_V2>(gameObject);
		soulFilterPanel_V.SetFilterPattern(_1);
		return soulFilterPanel_V;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmBtn.OnClick.AddListener(OnConfirm);
		m_resetBtn.OnClick.AddListener(OnReset);
		m_filterCtrl = GameObjectUtility.AddControllerToGameObject<SoulFilterPlanFiltersUIController>(m_filterPanelTran.gameObject);
		m_filterCtrl.OnFilterChange = null;
	}

	private void SetFilterPattern(bool _1)
	{
		List<SoulFilterPlanKey> list = new List<SoulFilterPlanKey>
		{
			SoulFilterPlanKey.SoulFilterPlanKey_Sort,
			SoulFilterPlanKey.SoulFilterPlanKey_Part,
			SoulFilterPlanKey.SoulFilterPlanKey_Rarity,
			SoulFilterPlanKey.SoulFilterPlanKey_Lock,
			SoulFilterPlanKey.SoulFilterPlanKey_Discard,
			SoulFilterPlanKey.SoulFilterPlanKey_MarkLabel,
			SoulFilterPlanKey.SoulFilterPlanKey_Mark,
			SoulFilterPlanKey.SoulFilterPlanKey_Equip,
			SoulFilterPlanKey.SoulFilterPlanKey_FixSoulProp,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyAtt,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagAtt,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDmg,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagDmg,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyIgnore,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagIgnore,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDmgSub,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagDmgSub,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDef,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagDef,
			SoulFilterPlanKey.SoulFilterPlanKey_PropHp,
			SoulFilterPlanKey.SoulFilterPlanKey_PropCrRate,
			SoulFilterPlanKey.SoulFilterPlanKey_PropCrResist,
			SoulFilterPlanKey.SoulFilterPlanKey_PropFBDmg,
			SoulFilterPlanKey.SoulFilterPlanKey_PropCount
		};
		if (_1)
		{
			list.Remove(SoulFilterPlanKey.SoulFilterPlanKey_Sort);
			list.Remove(SoulFilterPlanKey.SoulFilterPlanKey_Part);
			list.Remove(SoulFilterPlanKey.SoulFilterPlanKey_Rarity);
			list.Remove(SoulFilterPlanKey.SoulFilterPlanKey_Lock);
			list.Remove(SoulFilterPlanKey.SoulFilterPlanKey_Discard);
			list.Remove(SoulFilterPlanKey.SoulFilterPlanKey_MarkLabel);
			list.Remove(SoulFilterPlanKey.SoulFilterPlanKey_Mark);
			list.Remove(SoulFilterPlanKey.SoulFilterPlanKey_Equip);
			list.Remove(SoulFilterPlanKey.SoulFilterPlanKey_FixSoulProp);
		}
		FilterPlanData = new SoulFilterPlanUIData(list);
	}

	public void Show()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		m_filterCtrl.UpdateView(FilterPlanData);
		mbShow = true;
	}

	public void Close(bool _1)
	{
		m_stateCtrl.SetToUIStateExtra("Close", _1);
		mbShow = false;
	}

	public void OnConfirm()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
		mbShow = false;
		if (OnClose != null)
		{
			OnClose();
		}
	}

	public void OnReset()
	{
		FilterPlanData.ResetFilterValues();
		m_filterCtrl.UpdateView(FilterPlanData);
	}

	public void SetFilterData(Dictionary<uint, byte> _1)
	{
		FilterPlanData.SetFilterValues(_1);
	}
}
