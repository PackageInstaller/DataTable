using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using EZ_Pooling;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateMapItemUIController : UIControllerBase
{
	public Action<DelegateMapItemUIController> actionOnMapItemClick;

	private DelegateDistrictInfo m_districtInfo;

	private GameObject m_nameObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_mainBtn;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_typeStateCtrl;

	[AutoBind("./Root/RelationGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_repNameText;

	[AutoBind("./Root/RelationGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_repBgImage;

	[AutoBind("./Root/NameGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_nameRoot;

	[AutoBind("./Root/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bgImage;

	[AutoBind("./Root/ReputationGroup/ReputationValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_curPrestigeText;

	[AutoBind("./Root/ReputationGroup/ReputationDenominatorText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_maxPrestigeText;

	[AutoBind("./Root/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_redMarkObj;

	[AutoBind("./Root/Assist", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_assistObj;

	[AutoBind("./Root/Daily", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dailyObj;

	[AutoBind("./Root/MaskGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_maskNumText;

	[AutoBind("./Root/MaskGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_maskNameText;

	public DelegateDistrictInfo districtInfo => m_districtInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainBtn.onClick.AddListener(OnClicked);
	}

	public void UpdateView(DelegateDistrictInfo _1)
	{
		m_districtInfo = _1;
		m_bgImage.sprite = AssetUtility.GetSprite(_1.configInfo.IconPath);
		if (m_nameObj != null)
		{
			EZ_PoolManager.Despawn(m_nameObj.transform);
		}
		m_nameObj = GetNameObject(_1.configInfo.NamePath);
		SetMainStateCtrlNameObj();
		if (_1.isLocked)
		{
			m_mainStateCtrl.SetToUIStateExtra("Gray", true);
			m_typeStateCtrl.SetToUIStateExtra("NoPres");
			string[] array = _1.configInfo.Desc.Split('|');
			m_maskNumText.text = ((array.Length != 0) ? array[0] : string.Empty);
			m_maskNameText.text = ((array.Length > 1) ? array[1] : string.Empty);
			m_assistObj.SetActiveSafely(_1: false);
			m_dailyObj.SetActiveSafely(_1: false);
			m_redMarkObj.SetActiveSafely(_1: false);
			return;
		}
		m_mainStateCtrl.SetToUIStateExtra("Normal", true);
		int prestigeValue = _1.prestigeValue;
		int num = ((_1.prestigeInfo != null) ? _1.prestigeInfo.MaxValue : 0);
		m_curPrestigeText.text = prestigeValue.ToString();
		m_maxPrestigeText.text = num.ToString();
		if (_1.prestigeInfo != null)
		{
			m_repNameText.enabled = true;
			m_repBgImage.enabled = true;
			m_repNameText.text = _1.prestigeInfo.Name;
			float r = (float)_1.prestigeInfo.ColorR / 255f;
			float g = (float)_1.prestigeInfo.ColorG / 255f;
			float b = (float)_1.prestigeInfo.ColorB / 255f;
			Color color = new Color(r, g, b);
			m_repNameText.color = color;
			m_repBgImage.color = color;
		}
		else
		{
			m_repNameText.enabled = false;
			m_repBgImage.enabled = false;
		}
		CommonUIStateController typeStateCtrl = m_typeStateCtrl;
		string text;
		if (_1.HasLimitTime)
		{
			text = "LimitTime";
		}
		else
		{
			text = (_1.hasPrestige ? "Normal" : "NoPres");
		}
		typeStateCtrl.SetToUIStateExtra(text);
		GetMissionState(out var _2, out var _3);
		m_assistObj.SetActiveSafely(_2);
		m_dailyObj.SetActiveSafely(_3);
		RefreshRedPointState();
	}

	private GameObject GetNameObject(string _1)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
		if (asset != null)
		{
			Transform transform = EZ_PoolManager.Spawn(asset.transform, m_nameRoot.transform);
			if (transform != null)
			{
				return transform.gameObject;
			}
		}
		return null;
	}

	private void SetMainStateCtrlNameObj()
	{
		Text[] array = ((m_nameObj != null) ? m_nameObj.GetComponentsInChildren<Text>(includeInactive: true) : null);
		for (int i = 0; i < m_mainStateCtrl.UIStateColorSetList.Count; i++)
		{
			ColorSetDesc colorSetDesc = m_mainStateCtrl.UIStateColorSetList.get_Item(i);
			for (int j = 0; j < colorSetDesc.UIStateColorDescList.Count; j++)
			{
				UIStateColorDesc uIStateColorDesc = colorSetDesc.UIStateColorDescList.get_Item(j);
				if (array != null && j < array.Length)
				{
					uIStateColorDesc.ChangeColorGo = array[j].gameObject;
					uIStateColorDesc.ChangeColorTextList.Clear();
					uIStateColorDesc.ChangeColorTextList.Add(array[j]);
				}
				else
				{
					uIStateColorDesc.ChangeColorGo = null;
					uIStateColorDesc.ChangeColorTextList.Clear();
				}
			}
		}
	}

	private void OnClicked()
	{
		if (actionOnMapItemClick != null)
		{
			actionOnMapItemClick(this);
		}
	}

	public void RefreshRedPointState()
	{
		bool flag = NeedShowRedMark();
		m_redMarkObj.SetActiveSafely(flag);
	}

	private bool NeedShowRedMark()
	{
		if (districtInfo.isLocked)
		{
			return false;
		}
		foreach (ConfigDataDelegateMissionInfo mission in districtInfo.missionList)
		{
			int iD = mission.ID;
			if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MountainRiverMission, iD, false) && GameStaticVar.gamePlayer._0024nKD(iD, out var _) && GameStaticVar.gamePlayer._0024GKD(iD) == null && GameStaticVar.gamePlayer._0024qKD(iD) == null && (!GameStaticVar.gamePlayer._0024JKD(iD) || !mission.IsDisposable) && GameStaticVar.gamePlayer._0024KKD(iD) && GameStaticVar.gamePlayer._0024lUd(GameFunctionType.GameFunctionType_DelegateMission, (int)districtInfo.type, iD))
			{
				return true;
			}
		}
		return false;
	}

	private void GetMissionState(out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		foreach (ConfigDataDelegateMissionInfo mission in districtInfo.missionList)
		{
			bool flag = DelegateUIUtility.IsMissionAssist(mission);
			bool flag2 = DelegateUIUtility.IsMissionDaily(mission);
			if (GameStaticVar.gamePlayer._0024nKD(mission.ID, out var _))
			{
				if (flag)
				{
					_1 = true;
				}
				else if (flag2)
				{
					_1 = true;
				}
				if (_1 & _1)
				{
					break;
				}
			}
		}
	}
}
