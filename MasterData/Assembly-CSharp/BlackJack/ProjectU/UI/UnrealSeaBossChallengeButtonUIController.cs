using System;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnrealSeaBossChallengeButtonUIController : UIControllerBase
{
	private int m_bossChallengeEntryId;

	private DateTime? m_openTime;

	private float m_timeCounter;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./LockText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockText;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public event Action EventOnBossChallengeButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		SetButtonClickListener("m_button", OnButtonClick);
		EventOnBossChallengeButtonClick = null;
	}

	public void UpdateButton(int _1)
	{
		m_bossChallengeEntryId = _1;
		m_timeCounter = 1f;
		m_openTime = null;
		ConfigDataBossChallengeEntryInfo configDataBossChallengeEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(_1);
		if (configDataBossChallengeEntryInfo == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		bool flag = XianJianChallengeUtils.GetEntryId() == _1;
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime dateTime = DateTime.Parse(configDataBossChallengeEntryInfo.StartTimeStr);
		m_openTime = dateTime;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (flag)
		{
			text = "Normal";
		}
		else
		{
			text = ((currServerTime < dateTime) ? "Lock" : "Pass");
		}
		stateCtrl.SetToUIStateExtra(text);
		SetTimeText();
		int dayOfYear = currServerTime.DayOfYear;
		GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BossChallengeBattle, 0, out var _2);
		m_redPointObj.SetActiveSafely(flag && _2 != dayOfYear);
	}

	private void SetTimeText()
	{
		if (m_openTime.HasValue)
		{
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			DateTime value = currServerTime;
			DateTime? openTime = m_openTime;
			if (value < openTime)
			{
				TimeSpan timeSpan = m_openTime.Value - currServerTime;
				StringBuilder stringBuilder = new StringBuilder();
				if (timeSpan.Days > 0)
				{
					stringBuilder.Append(timeSpan.Days.ToString());
					stringBuilder.Append(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Time_Day));
				}
				else if (timeSpan.Hours > 0)
				{
					stringBuilder.Append(timeSpan.Hours.ToString());
					stringBuilder.Append(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Time_Hour2));
				}
				else if (timeSpan.Minutes > 0)
				{
					stringBuilder.Append(timeSpan.Minutes.ToString());
					stringBuilder.Append(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Time_Minute));
				}
				else
				{
					stringBuilder.Append("1");
					stringBuilder.Append(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Time_Minute));
				}
				stringBuilder.AppendFormat(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ChasmTimeUnlock), string.Empty);
				m_unlockText.text = stringBuilder.ToString();
				m_unlockText.SetActiveSafely(_1: true);
			}
			else
			{
				m_unlockText.SetActiveSafely(_1: false);
			}
		}
		else
		{
			m_unlockText.SetActiveSafely(_1: false);
		}
	}

	private void Update()
	{
		if (!m_openTime.HasValue)
		{
			return;
		}
		m_timeCounter -= Time.deltaTime;
		if (m_timeCounter < 0f)
		{
			m_timeCounter = 1f;
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			DateTime? openTime = m_openTime;
			if (currServerTime < openTime)
			{
				SetTimeText();
			}
			else
			{
				UpdateButton(m_bossChallengeEntryId);
			}
		}
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (EventOnBossChallengeButtonClick != null)
		{
			EventOnBossChallengeButtonClick();
		}
	}
}
