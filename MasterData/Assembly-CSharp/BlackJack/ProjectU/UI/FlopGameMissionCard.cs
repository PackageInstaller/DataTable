using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameMissionCard : UIControllerBase
{
	public enum GetRewardState
	{
		EnableGet,
		DisableGet,
		AlreadyGot
	}

	private List<RectTransform> m_rewardItemDummyPoints;

	private List<CommonItemIconUIController> m_rewardItems;

	public int MissionConfigId;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDesc;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_dummyPoint1;

	[AutoBind("./ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_dummyPoint2;

	[AutoBind("./ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_dummyPoint3;

	[AutoBind("./ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgProcessBar;

	[AutoBind("./ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtProgressNumber;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnGetRewardStateCtrl;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGetReward;

	[AutoBind("./GetImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_alreadyGotReward;

	public ProjectUPlayerContext PlayerContext
	{
		get
		{
			if (GameManager.Instance == null)
			{
				return null;
			}
			return GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[FlopGameMissionCard] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameMissionCard] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[FlopGameMissionCard] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[FlopGameMissionCard] {_1}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	public override void Clear()
	{
		base.Clear();
	}

	private void InitViews()
	{
		SetTitle(string.Empty);
		SetDescription(string.Empty);
		SetProgressNumber(string.Empty);
		SetProgressBar(0f);
		m_rewardItemDummyPoints = new List<RectTransform> { m_dummyPoint1, m_dummyPoint2, m_dummyPoint3 };
		m_rewardItems = new List<CommonItemIconUIController>();
		for (int i = 0; i < m_rewardItemDummyPoints.Count; i++)
		{
			RectTransform rectTransform = m_rewardItemDummyPoints.get_Item(i);
			int childCount = rectTransform.childCount;
			for (int j = 0; j < childCount; j++)
			{
				Transform child = rectTransform.GetChild(j);
				CommonItemIconUIController component = child.gameObject.GetComponent<CommonItemIconUIController>();
				if ((bool)component)
				{
					if (j == 0)
					{
						m_rewardItems.Add(component);
					}
					if ((bool)component.m_iconNumText)
					{
						component.SetItemCountStr(string.Empty);
					}
				}
				child.gameObject.SetActive(value: false);
			}
		}
	}

	public void Inflate(int _1)
	{
		MissionConfigId = _1;
		InflateInternal();
	}

	private void InflateInternal()
	{
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(MissionConfigId);
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = PlayerContext.GamePlayer._0024mxD(MissionConfigId);
		SetTitle(ConfigDataUtils._0024MGb(configDataMissionInfo.TitleStrKey));
		SetDescription(ConfigDataUtils._0024MGb(configDataMissionInfo.DescStrKey));
		int num = configDataMissionInfo._0024tjb(0);
		int num2 = 0;
		GetRewardState getRewardButtonState;
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			getRewardButtonState = ((!iLBGamePlayerProcessingMissionBase._0024tHe()) ? GetRewardState.DisableGet : GetRewardState.EnableGet);
			num2 = iLBGamePlayerProcessingMissionBase._0024THe();
		}
		else if (PlayerContext.GamePlayer._0024rxD(MissionConfigId))
		{
			getRewardButtonState = GetRewardState.AlreadyGot;
			num2 = num;
		}
		else
		{
			getRewardButtonState = GetRewardState.DisableGet;
		}
		SetGetRewardButtonState(getRewardButtonState);
		SetProgressBar((num > 0) ? (1f * (float)num2 / (float)num) : 1f);
		SetProgressNumber(num2, num);
		int num3 = PlayerContext.GamePlayer._0024SXD(MissionConfigId);
		FillRewardItems(num3);
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		if (!_1)
		{
			MissionConfigId = -1;
			SetGetRewardButtonClickListener(null);
		}
	}

	public void SetTitle(string _1)
	{
		m_txtTitle.SetTextSafely(_1);
	}

	public void SetDescription(string _1)
	{
		m_txtDesc.SetTextSafely(_1);
	}

	public void SetProgressBar(float _1)
	{
		m_imgProcessBar.SetFillAmountSafely(Mathf.Clamp01(_1));
	}

	public void SetProgressNumber(int _1, int _1)
	{
		m_txtProgressNumber.supportRichText = true;
		SetProgressNumber($"<size=40><color=#F19149>{_1}</color></size>/{_1}");
	}

	public void SetProgressNumber(string _1)
	{
		m_txtProgressNumber.SetTextSafely(_1);
	}

	public void SetGetRewardButtonClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnGetReward", _1);
	}

	public void SetGetRewardButtonState(GetRewardState _1)
	{
		switch (_1)
		{
		case GetRewardState.DisableGet:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Grey");
			m_btnGetRewardStateCtrl.SetActiveSafely(_1: true);
			m_alreadyGotReward.SetActiveSafely(_1: false);
			break;
		case GetRewardState.EnableGet:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Normal");
			m_btnGetRewardStateCtrl.SetActiveSafely(_1: true);
			m_alreadyGotReward.SetActiveSafely(_1: false);
			break;
		case GetRewardState.AlreadyGot:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Grey");
			m_btnGetRewardStateCtrl.SetActiveSafely(_1: false);
			m_alreadyGotReward.SetActiveSafely(_1: true);
			break;
		}
	}

	public void FillRewardItems(int _1)
	{
		List<BagItem> _2 = null;
		if (_1 != 0)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out _2);
		}
		int num = _2?.Count ?? 0;
		for (int i = 0; i < num && i < m_rewardItemDummyPoints.Count; i++)
		{
			BagItem bagItem = _2.get_Item(i);
			bool flag = !m_rewardItems.IsIndexValid(i);
			RectTransform rectTransform = m_rewardItemDummyPoints.get_Item(i);
			CommonItemIconUIController commonItemIconUIController;
			if (flag)
			{
				commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(rectTransform, bagItem, true, true);
				m_rewardItems.Add(commonItemIconUIController);
			}
			else
			{
				commonItemIconUIController = m_rewardItems.get_Item(i);
			}
			commonItemIconUIController.transform.SetParent(rectTransform, worldPositionStays: false);
			commonItemIconUIController.gameObject.SetActive(value: true);
			commonItemIconUIController.SetItemInfo(bagItem);
			if (!flag)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
		for (int j = num; j < m_rewardItems.Count; j++)
		{
			m_rewardItems.get_Item(j).gameObject.SetActive(value: false);
		}
	}
}
