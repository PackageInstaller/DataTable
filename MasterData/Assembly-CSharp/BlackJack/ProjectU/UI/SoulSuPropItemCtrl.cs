using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulSuPropItemCtrl : UIControllerBase
{
	public Action<PropertiesId> EventOnLockPropBtnClick;

	private PropertiesId m_prop;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BgState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./LockState", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lockBtn;

	[AutoBind("./LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockState;

	protected override void OnBindFiledsCompleted()
	{
		m_lockBtn.onClick.AddListener(OnLockBtnClick);
	}

	private void OnLockBtnClick()
	{
		if (EventOnLockPropBtnClick != null)
		{
			EventOnLockPropBtnClick(m_prop);
		}
	}

	public void ShowView(PropertiesId _1, SoulMergeSuHunPanelData _1)
	{
		m_prop = _1;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.SoulTemplateId);
		if (configDataPropertiesInfo == null || configDataSoulStoneInfo == null)
		{
			return;
		}
		m_iconImage.sprite = AssetUtility.GetSprite(configDataPropertiesInfo.SmallIconImage);
		m_titleText.text = configDataPropertiesInfo.Name;
		int canLockPropCount = _1.GetCanLockPropCount();
		int num = int.MaxValue;
		int num2 = 0;
		m_numText.text = _1.GetPropNum(_1) + "/" + canLockPropCount;
		foreach (KeyValuePair<int, List<ConfigDataSoulRandomPropertyInfo>> item in configDataSoulStoneInfo.SubGroup2Info)
		{
			ConfigDataSoulRandomPropertyInfo configDataSoulRandomPropertyInfo = item.Value.Find((ConfigDataSoulRandomPropertyInfo configDataSoulRandomPropertyInfo2) => configDataSoulRandomPropertyInfo2.PropertyId == _1);
			if (configDataSoulRandomPropertyInfo == null)
			{
				continue;
			}
			foreach (ConfigDataSoulRandomPropertyInfo item2 in item.Value)
			{
				if (item2.Weight > 0)
				{
					num = Mathf.Min(item2.PropertyValue, num);
					num2 = Mathf.Max(item2.PropertyValue, num2);
				}
			}
		}
		m_valueText.text = $"+{CharacterUtil.GetPropertyValueById((int)_1, num)}～{CharacterUtil.GetPropertyValueById((int)_1, num2)}";
		m_stateCtrl.SetToUIStateExtra(_1.CanPropLock(_1) ? "Normal" : "Gray");
		m_bgState.SetToUIStateExtra((transform.GetSiblingIndex() % 2 == 1) ? "NoBg" : "HaveBg");
		m_lockState.SetToUIStateExtra(_1.IsPropLock(_1) ? "Lock" : "Unlock");
	}
}
