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

public class HuanShouSaveUIController : UIControllerBase
{
	public List<HuanShouSaveItemUIController> m_itemCtrls = new List<HuanShouSaveItemUIController>();

	private List<SBSectHuanShouSnapshotInfo> m_snapshotInfos = new List<SBSectHuanShouSnapshotInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/BG/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/BG/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./Root/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_centerGroup;

	[AutoBind("./Root/CenterGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_item1;

	[AutoBind("./Root/CenterGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_item2;

	[AutoBind("./Root/CenterGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_item3;

	[AutoBind("./Root/BottomGroup/BefallButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_befallButton;

	[AutoBind("./Root/BottomGroup/TextGroup/DateText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dateText;

	[AutoBind("./Root/BottomGroup/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dateGroup;

	public event Action<HuanShouSaveItemUIController> EventOnClick;

	public event Action<HuanShouSaveItemUIController> EventOnReplace;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(List<SBSectHuanShouSnapshotInfo> _1)
	{
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			HuanShouSaveItemUIController huanShouSaveItemUIController = m_itemCtrls.get_Item(i);
			SBSectHuanShouSnapshotInfo valueSafely = _1.GetValueSafely(i);
			huanShouSaveItemUIController.ShowItem(valueSafely, i);
		}
		m_befallButton.SetActiveSafely(HuanShouUtils.CanSave(out var _) && SBSectHomeUIUtil.IsInReward());
		ShowTimeStr();
	}

	private void ShowTimeStr()
	{
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = SBSectHomeUIUtil.GetCurSeasonConfig();
		if (SBSectHomeUIUtil.IsInReward() || SBSectHomeUIUtil.IsOnSeason())
		{
			m_dateText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_HuanShouTip8), curSeasonConfig.RewardStartDate.Year, curSeasonConfig.RewardStartDate.Month, curSeasonConfig.RewardStartDate.Day) + "-" + string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_HuanShouTip8), curSeasonConfig.RewardEndDate.Year, curSeasonConfig.RewardEndDate.Month, curSeasonConfig.RewardEndDate.Day);
		}
		else
		{
			m_dateText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HuanShouTip10);
		}
	}

	public List<KeyValuePair<int, int>> GetSlotIds()
	{
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		foreach (HuanShouSaveItemUIController itemCtrl in m_itemCtrls)
		{
			if (itemCtrl.m_info != null)
			{
				KeyValuePair<int, int> item = new KeyValuePair<int, int>(itemCtrl.Index, itemCtrl.m_info.CrystalPlateId);
				list.Add(item);
			}
		}
		return list;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		AddCtrl(m_item1.gameObject);
		AddCtrl(m_item2.gameObject);
		AddCtrl(m_item3.gameObject);
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectHuanShouSave);
		});
	}

	private void AddCtrl(GameObject _1)
	{
		HuanShouSaveItemUIController huanShouSaveItemUIController = GameObjectUtility.AddControllerToGameObject<HuanShouSaveItemUIController>(_1);
		huanShouSaveItemUIController.EventOnClick += CtrlOnEventOnClick;
		huanShouSaveItemUIController.EventOnReplace += CtrlOnEventOnReplace;
		m_itemCtrls.Add(huanShouSaveItemUIController);
	}

	private void CtrlOnEventOnClick(HuanShouSaveItemUIController _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(_1);
		}
	}

	private void CtrlOnEventOnReplace(HuanShouSaveItemUIController _1)
	{
		if (EventOnReplace != null)
		{
			EventOnReplace(_1);
		}
	}
}
