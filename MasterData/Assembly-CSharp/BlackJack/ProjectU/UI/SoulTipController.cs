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

	public bool ShowState(WeaponInfo _1, int _1, SoulItemInfo _1, bool _1, IStaticActor _1)
	{
		CareerType item = _1._0024eFC();
		if (!_1.Config.Careers.Contains(item))
		{
			m_uiStateCtrl.SetToUIStateExtra("Jin");
		}
		else
		{
			List<SoulItemInfo> list = (from keyValuePair in _1._0024gMd()
				select keyValuePair.Value).ToList();
			if (SoulUIUtil.IsActiveSoulSuit(list, _1))
			{
				m_uiStateCtrl.SetToUIStateExtra("Tong");
			}
			else
			{
				bool flag = false;
				if (!_1 && list.get_Item(_1) == null)
				{
					ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1.CharacterId);
					if (configDataCharacterBaseInfo != null)
					{
						flag = configDataCharacterBaseInfo.RecommendSoulSuitGroupIds.Contains(_1.Config.SuitGroupId);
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
		m_btnGetWay.SetActiveSafely(_1: false);
		return false;
	}

	public bool ShowState(List<SoulItemInfo> _1, SoulItemInfo _1, bool _1)
	{
		_ = GameManager.Instance.PlayerContext;
		if (SoulUIUtil.IsActiveSoulSuit(_1, _1))
		{
			m_uiStateCtrl.SetToUIStateExtra("Tong");
		}
		else
		{
			m_uiStateCtrl.SetToUIStateExtra("NoThing");
		}
		m_btnGetWay.onClick.RemoveAllListeners();
		m_btnGetWay.SetActiveSafely(_1: false);
		return false;
	}

	public void ShowGetWay()
	{
		m_uiStateCtrl.SetToUIStateExtra("NoThing");
		m_btnGetWay.SetActiveSafely(_1: true);
	}

	public void ShowEmpty()
	{
		m_uiStateCtrl.SetToUIStateExtra("NoThing");
		m_btnGetWay.SetActiveSafely(_1: false);
	}

	public void ShowNew()
	{
		m_uiStateCtrl.SetToUIStateExtra("New");
		m_btnGetWay.SetActiveSafely(_1: false);
	}
}
