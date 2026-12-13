using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeForceCompleteUIController : UIControllerBase
{
	private int m_lastPoint;

	private int m_upgradeAddPoint;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/PropertyInfo/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyParent;

	[AutoBind("./Detail/TopGroup/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_forceParent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(int _1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor?._0024Yhd();
		CharacterInnerForceInfo characterInnerForceInfo = staticActor?._0024yhd();
		m_upgradeAddPoint = 0;
		m_lastPoint = 0;
		if (innerForceRefinedInfo == null || characterInnerForceInfo == null)
		{
			return;
		}
		List<CommonPropertyInfo> list = new List<CommonPropertyInfo>();
		foreach (InnerForceRefinedUnitInfo unitInfo in innerForceRefinedInfo.UnitInfos)
		{
			if (unitInfo == null || unitInfo.Config == null || !unitInfo.IsLight)
			{
				continue;
			}
			foreach (CommonPropertyInfo property in unitInfo.Config.Properties)
			{
				bool flag = false;
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i).Id == property.Id)
					{
						list.get_Item(i).Value += property.Value;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(new CommonPropertyInfo
					{
						Id = property.Id,
						Value = property.Value
					});
				}
			}
			if (unitInfo.Config.InnerForcePoint > 0)
			{
				m_upgradeAddPoint += unitInfo.Config.InnerForcePoint;
			}
		}
		if (!innerForceRefinedInfo._0024cjb())
		{
			m_upgradeAddPoint = characterInnerForceInfo.Point - innerForceRefinedInfo.PointSnap;
			foreach (CommonPropertyInfo item in list)
			{
				if (innerForceRefinedInfo.TotalPropertiesSnap.ContainsKey(item.Id))
				{
					item.Value = characterInnerForceInfo.TotalProperties.get_Item(item.Id) - innerForceRefinedInfo.TotalPropertiesSnap.get_Item(item.Id);
				}
			}
		}
		CharacterUtil.ShowPropertyGroup(m_propertyParent.gameObject, list, _1: true);
		m_lastPoint = characterInnerForceInfo.Point - m_upgradeAddPoint;
		int childCount = m_forceParent.childCount;
		for (int j = 0; j < m_lastPoint && j < childCount; j++)
		{
			m_forceParent.GetChild(childCount - j - 1).GetComponent<CommonUIStateController>().SetToUIStateExtra("Activate", true);
		}
		for (int k = m_lastPoint; k < childCount; k++)
		{
			m_forceParent.GetChild(childCount - k - 1).GetComponent<CommonUIStateController>().SetToUIStateExtra("Inactivate", true);
		}
	}

	public void UpdateView(int _1, List<CommonPropertyInfo> _1, int _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = InnerFakeStaticActorHelper.GetStaticActor(_1)._0024yhd();
		List<CommonPropertyInfo> list = new List<CommonPropertyInfo>();
		m_lastPoint = _1;
		m_upgradeAddPoint = characterInnerForceInfo.Point - _1;
		if (_1 != null && _1.Count > 0)
		{
			foreach (CommonPropertyInfo item in _1)
			{
				if (characterInnerForceInfo.TotalProperties.ContainsKey(item.Id))
				{
					list.Add(new CommonPropertyInfo(item.Id, characterInnerForceInfo.TotalProperties.get_Item(item.Id) - item.Value));
				}
			}
		}
		else
		{
			list.AddRange(characterInnerForceInfo.TotalProperties.Select((KeyValuePair<PropertiesId, int> keyValuePair) => new CommonPropertyInfo(keyValuePair.Key, keyValuePair.Value)));
		}
		CharacterUtil.ShowPropertyGroup(m_propertyParent.gameObject, list, _1: true);
		int childCount = m_forceParent.childCount;
		for (int num = 0; num < m_lastPoint && num < childCount; num++)
		{
			m_forceParent.GetChild(childCount - num - 1).GetComponent<CommonUIStateController>().SetToUIStateExtra("Activate", true);
		}
		for (int num2 = m_lastPoint; num2 < childCount; num2++)
		{
			m_forceParent.GetChild(childCount - num2 - 1).GetComponent<CommonUIStateController>().SetToUIStateExtra("Inactivate", true);
		}
	}

	public UIProcess CreatePointProcess()
	{
		if (m_upgradeAddPoint < 1)
		{
			return null;
		}
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		int childCount = m_forceParent.childCount;
		for (int i = m_lastPoint; i < childCount && i < m_lastPoint + m_upgradeAddPoint; i++)
		{
			list.Add(new UIPlayingEffectInfo(m_forceParent.GetChild(childCount - i - 1).GetComponent<CommonUIStateController>(), "Activate", false, true));
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, list.ToArray());
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
