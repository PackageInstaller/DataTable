using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OPATItemSevenDayUIController : MonoBehaviour
{
	protected const string m_getAniStateName = "GetAni";

	public Action<ActivityParam> m_onPanelItemClickCb;

	public ButtonEx m_button;

	public Transform m_selectImage;

	public CommonUIStateController m_stateCtrl;

	public ActivityParam ItemMissionInfo { get; private set; }

	public ulong ActivityInstanceId { get; private set; }

	public ILBOperationalActivityBase ActivityInfo
	{
		get
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return null;
			}
			return projectUPlayerContext.GamePlayer._0024DTD(ActivityInstanceId);
		}
	}

	private void Awake()
	{
		m_button = GetComponent<ButtonEx>();
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_selectImage = transform.Find("SelectImage");
		m_button.onClick.AddListener(OnGetBtnClick);
	}

	public void PlayGetAni()
	{
		m_stateCtrl.SetToUIStateExtra("GetAni", _1: false, _1: true, delegate
		{
			UpdateUIState();
		});
	}

	public void SetInfo(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		ItemMissionInfo = _1;
		if (_1 != null && _1 != null)
		{
			ActivityInstanceId = _1._0024DCe();
			UpdateUIState();
		}
	}

	public void SetSelect(bool _1)
	{
		m_selectImage.SetActiveSafely(_1);
	}

	private void UpdateUIState()
	{
		bool flag = OperateActivityUIUtil.CanMissionGetReward(ActivityInfo, ItemMissionInfo);
		string text;
		if (OperateActivityUIUtil.GetMissionStatus(ActivityInfo, ItemMissionInfo) == OperationalActivityMissionStatus.GetReward)
		{
			text = "Got";
		}
		else
		{
			text = (flag ? "CanGet" : "Normal");
		}
		if (!m_stateCtrl.CheckCurrentUIStatePlaying("GetAni"))
		{
			m_stateCtrl.SetToUIStateExtra(text);
		}
	}

	private void OnGetBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ItemMissionInfo);
		}
	}
}
