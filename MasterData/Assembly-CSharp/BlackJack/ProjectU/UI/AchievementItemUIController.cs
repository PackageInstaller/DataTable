using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AchievementItemUIController : UIControllerBase, IBattleResultProcess
{
	public enum EState
	{
		Normal,
		Complete,
		Completing
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./AchNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_attachItemRoot;

	[AutoBind("./BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buffBtn;

	[AutoBind("./BuffGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_buffIcon;

	private List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	private ConfigDataBattleAchievementInfo m_config;

	private bool m_needPlayCompleting;

	public Action<ConfigDataBattleAchievementInfo, GameObject> ActionOnBufClick;

	private const float m_processTime = 0.5f;

	public BattleResultProcessSequence sequecne { get; set; }

	public Action<IBattleResultProcess> actionOnEnd { get; set; }

	public bool canStart
	{
		get
		{
			return m_needPlayCompleting;
		}
		set
		{
			m_needPlayCompleting = value;
		}
	}

	public bool isStart { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(m_attachItemRoot.transform, true, false);
		m_itemCtrlList.Add(item);
		m_buffBtn.OnClick.AddListener(OnBufClick);
	}

	public void UpdateView(ConfigDataBattleAchievementInfo _1, bool _1, bool _1 = false)
	{
		m_buffBtn.gameObject.SetActiveSafely(_1: false);
		m_attachItemRoot.SetActiveSafely(_1: false);
		m_config = _1;
		m_nameText.text = ConfigDataUtils._0024MGb(_1.NameStrKey);
		m_descText.text = ConfigDataUtils._0024MGb(_1.DescStrKey);
		if (_1)
		{
			m_buffBtn.gameObject.SetActiveSafely(_1: true);
			int newHardAssistId = _1.NewHardAssistId;
			ConfigDataAbysslChallengeAchieveAssistInfo configDataAbysslChallengeAchieveAssistInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeAchieveAssistInfo(newHardAssistId);
			if (configDataAbysslChallengeAchieveAssistInfo != null)
			{
				m_buffIcon.sprite = AssetUtility.GetSprite(configDataAbysslChallengeAchieveAssistInfo.Icon);
			}
		}
		else
		{
			m_attachItemRoot.SetActiveSafely(_1: true);
			UpdateDropItemsView(_1);
		}
	}

	public void SetState(EState _1, bool _1 = false)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1), _1);
	}

	public void BeforeStartProcess()
	{
	}

	public void StartProcess()
	{
		isStart = true;
		if (m_needPlayCompleting)
		{
			SetState(EState.Completing);
			Singleton<TimerManager>.Instance.Start(0.5f, End);
		}
	}

	public void SkipProcess()
	{
	}

	private void UpdateDropItemsView(bool _1 = false)
	{
		UIUtility.RefreshItemCtrlListByDropGroup(m_itemCtrlList, m_config.Reward, _1);
	}

	protected void End()
	{
		isStart = false;
		if (actionOnEnd != null)
		{
			actionOnEnd(this);
		}
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Complete => "Complete", 
			EState.Normal => "Normal", 
			EState.Completing => "CompleteAni", 
			_ => string.Empty, 
		};
	}

	private void OnBufClick()
	{
		if (ActionOnBufClick != null)
		{
			ActionOnBufClick(m_config, m_buffBtn.gameObject);
		}
	}
}
