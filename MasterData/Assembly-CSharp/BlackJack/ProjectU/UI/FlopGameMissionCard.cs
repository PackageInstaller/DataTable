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

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[FlopGameMissionCard] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameMissionCard] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[FlopGameMissionCard] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[FlopGameMissionCard] {p1}");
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

	public void Inflate(int p1)
	{
		MissionConfigId = p1;
		InflateInternal();
	}

	private void InflateInternal()
	{
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(MissionConfigId);
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = PlayerContext.GamePlayer._0024oyD(MissionConfigId);
		SetTitle(ConfigDataUtils._0024Shb(configDataMissionInfo.TitleStrKey));
		SetDescription(ConfigDataUtils._0024Shb(configDataMissionInfo.DescStrKey));
		int num = configDataMissionInfo._0024zJb(0);
		int num2 = 0;
		GetRewardState getRewardButtonState;
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			getRewardButtonState = ((!iLBGamePlayerProcessingMissionBase._0024ije()) ? GetRewardState.DisableGet : GetRewardState.EnableGet);
			num2 = iLBGamePlayerProcessingMissionBase._0024Ije();
		}
		else if (PlayerContext.GamePlayer._0024tyD(MissionConfigId))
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
		int p = PlayerContext.GamePlayer._0024UYD(MissionConfigId);
		FillRewardItems(p);
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
		if (!p1)
		{
			MissionConfigId = -1;
			SetGetRewardButtonClickListener(null);
		}
	}

	public void SetTitle(string p1)
	{
		m_txtTitle.SetTextSafely(p1);
	}

	public void SetDescription(string p1)
	{
		m_txtDesc.SetTextSafely(p1);
	}

	public void SetProgressBar(float p1)
	{
		m_imgProcessBar.SetFillAmountSafely(Mathf.Clamp01(p1));
	}

	public void SetProgressNumber(int p1, int p2)
	{
		m_txtProgressNumber.supportRichText = true;
		SetProgressNumber($"<size=40><color=#F19149>{p1}</color></size>/{p2}");
	}

	public void SetProgressNumber(string p1)
	{
		m_txtProgressNumber.SetTextSafely(p1);
	}

	public void SetGetRewardButtonClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnGetReward", p1);
	}

	public void SetGetRewardButtonState(GetRewardState p1)
	{
		switch (p1)
		{
		case GetRewardState.DisableGet:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Grey");
			m_btnGetRewardStateCtrl.SetActiveSafely(p2: true);
			m_alreadyGotReward.SetActiveSafely(p2: false);
			break;
		case GetRewardState.EnableGet:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Normal");
			m_btnGetRewardStateCtrl.SetActiveSafely(p2: true);
			m_alreadyGotReward.SetActiveSafely(p2: false);
			break;
		case GetRewardState.AlreadyGot:
			m_btnGetRewardStateCtrl.SetToUIStateExtra("Grey");
			m_btnGetRewardStateCtrl.SetActiveSafely(p2: false);
			m_alreadyGotReward.SetActiveSafely(p2: true);
			break;
		}
	}

	public void FillRewardItems(int p1)
	{
		List<BagItem> p2 = null;
		if (p1 != 0)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out p2);
		}
		int num = p2?.Count ?? 0;
		for (int i = 0; i < num && i < m_rewardItemDummyPoints.Count; i++)
		{
			BagItem bagItem = p2.get_Item(i);
			bool flag = !m_rewardItems.IsIndexValid(i);
			RectTransform rectTransform = m_rewardItemDummyPoints.get_Item(i);
			CommonItemIconUIController commonItemIconUIController;
			if (flag)
			{
				commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(rectTransform, bagItem, p3: true, p4: true);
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
