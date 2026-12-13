using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanMapStoryItemUIController : YunShanMapItemUIController
{
	private bool m_isTimeLock;

	private float m_clockTimer;

	private int m_standId;

	[AutoBind("./ChestButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_processRoot;

	[AutoBind("./ChestButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_processText;

	[AutoBind("./ChestButton/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_processBar;

	[AutoBind("./ChestButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardButton;

	[AutoBind("./ChestButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardStateCtrl;

	[AutoBind("./CountdownTimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	public bool IsNewUnlock { get; private set; }

	public event Action<int> EventOnRewardButtonClick;

	public override void Init(YunShanBigMapAreaPointParam _1)
	{
		base.Init(_1);
		EventOnRewardButtonClick = null;
		if (m_rewardButton != null)
		{
			m_rewardButton.OnClick.AddListener(OnRewardButtonClick);
		}
		RedPointComponent component = gameObject.GetComponent<RedPointComponent>();
		if (component != null)
		{
			component.mDynamicParams = new List<string> { m_areaId.ToString() };
			component._0024Fpb();
		}
	}

	public override void UpdateItem(int _1)
	{
		base.UpdateItem(_1);
		m_standId = _1;
		m_isTimeLock = false;
		m_clockTimer = 0.001f;
		int curActivityEntryId = YunShanBigMapUIUtil.GetCurActivityEntryId();
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_areaId);
		if (configDataYunShanAreaInfo == null)
		{
			return;
		}
		m_timeText.SetActiveSafely(_1: false);
		IsNewUnlock = YunShanBigMapUIUtil.IsAreaNewUnlock(YunShanBigMapUIUtil.GetCurActivityEntryId(), m_areaId);
		if (IsNewUnlock)
		{
			m_stateCtrl.SetToUIStateExtra("NewLocation");
		}
		bool flag = GameStaticVar.gamePlayer._0024OFe(m_areaId);
		DateTime dateTime = YunShanBigMapUIUtil.GetActivityInfo()._0024RIe().AddDays(configDataYunShanAreaInfo.DelayDays);
		dateTime = GameStaticVar.gamePlayer._0024DID(dateTime);
		m_isTimeLock = dateTime > GameStaticVar.playerContext.GetCurrServerTime();
		if (!flag && m_isTimeLock)
		{
			m_timeText.SetActiveSafely(_1: true);
			m_timeText.text = UIUtility.TimeSpanToString(dateTime - GameStaticVar.playerContext.GetCurrServerTime());
		}
		m_processRoot.SetActiveSafely(_1: false);
		bool flag2 = configDataYunShanAreaInfo.GetEventInProgress().Any();
		if ((flag & flag2) && YunShanBigMapUIUtil.IsAreaAllMainEventPass(m_areaId))
		{
			m_processRoot.SetActiveSafely(_1: true);
			int num = 0;
			int num2 = 0;
			foreach (int item in configDataYunShanAreaInfo.GetEventInProgress())
			{
				if (ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(item) != null)
				{
					num++;
					if (GameStaticVar.gamePlayer._0024DFD(curActivityEntryId, item))
					{
						num2++;
					}
				}
			}
			m_processText.text = $"{num2}/{num}";
			m_processBar.fillAmount = (float)num2 * 1f / (float)num;
			bool flag3 = GameStaticVar.gamePlayer._0024pFe(m_areaId, out var _2);
			CommonUIStateController rewardStateCtrl = m_rewardStateCtrl;
			string text;
			if (flag3)
			{
				text = "CanGet";
			}
			else
			{
				text = ((_2 == 12896) ? "Got" : "Normal");
			}
			rewardStateCtrl.SetToUIStateExtra(text);
		}
		RedPointComponent component = gameObject.GetComponent<RedPointComponent>();
		if (component != null)
		{
			Singleton<RedPointSystem>.Instance._0024ppb(component.msTreeNodeName, IsNewUnlock ? 1 : 0);
		}
	}

	private void Update()
	{
		if (m_isTimeLock)
		{
			m_clockTimer += Time.deltaTime;
			if (m_clockTimer > 0.5f)
			{
				m_clockTimer = 0.001f;
				UpdateItem(m_standId);
			}
		}
	}

	private void OnRewardButtonClick()
	{
		if (EventOnRewardButtonClick != null)
		{
			EventOnRewardButtonClick(m_areaId);
		}
	}
}
