using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectReputationLevelUpUIController : UIControllerBase
{
	private GameObjectPoolIns m_unlockPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/ItemGroup/LevelUpGroup/LevelItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_level1Parent;

	[AutoBind("./Detail/ItemGroup/LevelUpGroup/LevelItemGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_level2Parent;

	[AutoBind("./Detail/ItemGroup/UnlockGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_unlockParent;

	[AutoBind("./Detail/ItemGroup/UnlockGroup/Unlock1", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_unlockItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_unlockPool = new GameObjectPoolIns();
		m_unlockPool.Setup(m_unlockItem.gameObject, m_unlockParent.gameObject);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanelInfo(int _1)
	{
		SBSectHomeUIUtil.GetReputationInfo(out var _2, out var _, out var _);
		SBSectHomeUIUtil.UpdateReputationIconInfo(m_level1Parent, _1);
		SBSectHomeUIUtil.UpdateReputationIconInfo(m_level2Parent, _2);
		List<ConfigDataSBSectReputationInfo> list = new List<ConfigDataSBSectReputationInfo>();
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = SBSectHomeUIUtil.GetCurSeasonConfig();
		if (curSeasonConfig != null)
		{
			ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(curSeasonConfig.ID);
			if (sBSectReputationSeasonInfo != null && sBSectReputationSeasonInfo.ReputationLevelInfoMap != null)
			{
				foreach (KeyValuePair<int, ConfigDataSBSectReputationInfo> item in sBSectReputationSeasonInfo.ReputationLevelInfoMap)
				{
					if (item.Value.Level > _1 && item.Value.Level <= _2 && item.Value.UnlockFunction.Count > 0)
					{
						list.Add(item.Value);
					}
				}
			}
		}
		list.Sort((ConfigDataSBSectReputationInfo configDataSBSectReputationInfo, ConfigDataSBSectReputationInfo configDataSBSectReputationInfo2) => configDataSBSectReputationInfo.Level - configDataSBSectReputationInfo2.Level);
		m_unlockPool.Deactive();
		for (int num = 0; num < list.Count; num++)
		{
			m_unlockPool.Allocate(out var _).transform.Find("TextUnlock").GetComponent<Text>().text = ConfigDataUtils._0024kGb(list.get_Item(num).UnlockDescStrKey);
		}
		m_unlockParent.SetActiveSafely(list.Count > 0);
	}
}
