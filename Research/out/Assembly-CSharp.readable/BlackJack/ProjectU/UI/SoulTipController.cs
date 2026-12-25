using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.UI;

public class SoulTipController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./GainWay", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGetWay;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public bool ShowState(WeaponInfo p1, int p2, SoulItemInfo p3, bool p4, IStaticActor p5)
	{
		CareerType item = p5._0024ZgC();
		if (!p3.Config.Careers.Contains(item))
		{
			m_uiStateCtrl.SetToUIStateExtra("Jin");
		}
		else
		{
			List<SoulItemInfo> list = (from keyValuePair in p5._0024iNd()
				select keyValuePair.Value).ToList();
			if (SoulUIUtil.IsActiveSoulSuit(list, p3))
			{
				m_uiStateCtrl.SetToUIStateExtra("Tong");
			}
			else
			{
				bool flag = false;
				if (!p4 && list.get_Item(p2) == null)
				{
					ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1.CharacterId);
					if (configDataCharacterBaseInfo != null)
					{
						flag = configDataCharacterBaseInfo.RecommendSoulSuitGroupIds.Contains(p3.Config.SuitGroupId);
					}
				}
				if (flag)
				{
					m_uiStateCtrl.SetToUIStateExtra("Jian");
				}
				else
				{
					m_uiStateCtrl.SetToUIStateExtra("NoThing");
				}
			}
		}
		m_btnGetWay.onClick.RemoveAllListeners();
		m_btnGetWay.SetActiveSafely(p2: false);
		return false;
	}

	public bool ShowState(List<SoulItemInfo> p1, SoulItemInfo p2, bool p3)
	{
		_ = GameManager.Instance.PlayerContext;
		if (SoulUIUtil.IsActiveSoulSuit(p1, p2))
		{
			m_uiStateCtrl.SetToUIStateExtra("Tong");
		}
		else
		{
			m_uiStateCtrl.SetToUIStateExtra("NoThing");
		}
		m_btnGetWay.onClick.RemoveAllListeners();
		m_btnGetWay.SetActiveSafely(p2: false);
		return false;
	}

	public void ShowGetWay()
	{
		m_uiStateCtrl.SetToUIStateExtra("NoThing");
		m_btnGetWay.SetActiveSafely(p2: true);
	}

	public void ShowEmpty()
	{
		m_uiStateCtrl.SetToUIStateExtra("NoThing");
		m_btnGetWay.SetActiveSafely(p2: false);
	}

	public void ShowNew()
	{
		m_uiStateCtrl.SetToUIStateExtra("New");
		m_btnGetWay.SetActiveSafely(p2: false);
	}
}
