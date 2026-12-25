using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouHangUpResourceItemUIController : UIControllerBase
{
	private bool m_isLock;

	private bool m_isMax;

	private int m_resourcePointId;

	private float m_nextRefreshCount;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imageRoot;

	[AutoBind("./IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iconStateCtrl;

	[AutoBind("./GetTimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nextTimeText;

	[AutoBind("./GetTimeGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxTimeText;

	[AutoBind("./FullTimeGroup/FullTimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftTimeText;

	[AutoBind("./LockGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockTipText;

	[AutoBind("./TextButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./FullGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button2;

	[AutoBind("./TextButtonGroup/JinDuImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_processImage;

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		m_button2.onClick.RemoveListener(OnButtonClick);
		m_button2.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int p1)
	{
		m_resourcePointId = p1;
		m_isLock = !GameStaticVar.gamePlayer._0024fEe(m_resourcePointId);
		m_isMax = GameStaticVar.gamePlayer._0024mBD(m_resourcePointId);
		bool flag = GameStaticVar.gamePlayer._0024mee(m_resourcePointId) > 0;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p2;
		if (m_isLock)
		{
			p2 = "Lock";
		}
		else if (m_isMax)
		{
			p2 = "Full";
		}
		else
		{
			p2 = (flag ? "Get" : "Load");
		}
		stateCtrl.SetToUIStateExtra(p2);
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(p1);
		if (m_isLock)
		{
			ConfigDataSBSectReputationInfo configDataSBSectReputationInfo = SBSectHomeUIUtil.LevelToReputationCnf(configDataSBSectHuanShouResourcePointInfo.UnlockSectLevel);
			m_lockTipText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_HuanShouResourcePointLockTip), configDataSBSectReputationInfo.Name + "·" + configDataSBSectReputationInfo.LevelName);
			return;
		}
		UpdateTime();
		TimeSpan timeSpan = new TimeSpan(0, 0, configDataSBSectHuanShouResourcePointInfo.MaxStoreAmount * ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SBSectHuanShouResourceProduceSeconds));
		m_maxTimeText.text = $"{timeSpan.Hours + timeSpan.Days * 24:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		if (m_iconStateCtrl != null)
		{
			float num = 100f * (float)GameStaticVar.gamePlayer._0024mee(m_resourcePointId) / (float)configDataSBSectHuanShouResourcePointInfo.MaxStoreAmount;
			CommonUIStateController iconStateCtrl = m_iconStateCtrl;
			string p3;
			if (num >= 75f)
			{
				p3 = "100";
			}
			else if (num >= 50f)
			{
				p3 = "75";
			}
			else if (num >= 25f)
			{
				p3 = "50";
			}
			else
			{
				p3 = ((num > 0.0001f) ? "25" : "0");
			}
			iconStateCtrl.SetToUIStateExtra(p3);
		}
	}

	public void OnTick()
	{
		m_nextRefreshCount -= Time.deltaTime;
		if (m_nextRefreshCount < 0.01f)
		{
			m_nextRefreshCount = 1f;
			UpdateTime();
			if ((m_isLock && GameStaticVar.gamePlayer._0024fEe(m_resourcePointId)) || (!m_isMax && GameStaticVar.gamePlayer._0024mBD(m_resourcePointId)))
			{
				UpdateItem(m_resourcePointId);
			}
		}
	}

	private void UpdateTime()
	{
		int num = GameStaticVar.gamePlayer._0024LBD(m_resourcePointId);
		if (m_nextTimeText.gameObject.activeSelf)
		{
			TimeSpan timeSpan = new TimeSpan(0, 0, num);
			m_nextTimeText.text = $"{timeSpan.Hours + timeSpan.Days * 24:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}
		if (m_leftTimeText.gameObject.activeSelf)
		{
			ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(m_resourcePointId);
			int num2 = GameStaticVar.gamePlayer._0024mee(m_resourcePointId);
			int seconds = num + Mathf.Max(0, configDataSBSectHuanShouResourcePointInfo.MaxStoreAmount - 1 - num2) * ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SBSectHuanShouResourceProduceSeconds);
			TimeSpan timeSpan2 = new TimeSpan(0, 0, seconds);
			m_leftTimeText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_HuanShouResourcePointMaxTip), timeSpan2.Hours + timeSpan2.Days * 24, timeSpan2.Minutes, timeSpan2.Seconds);
			m_processImage.fillAmount = 1f * (float)num2 / (float)configDataSBSectHuanShouResourcePointInfo.MaxStoreAmount;
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_resourcePointId);
		}
	}
}
