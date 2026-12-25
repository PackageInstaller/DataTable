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
			return projectUPlayerContext.GamePlayer._0024xZD(ActivityInstanceId);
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
		m_stateCtrl.SetToUIStateExtra("GetAni", p2: false, p3: true, (bool p1) =>
		{
			UpdateUIState();
		});
	}

	public void SetInfo(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		ItemMissionInfo = p2;
		if (p1 != null && p2 != null)
		{
			ActivityInstanceId = p1._0024Eke();
			UpdateUIState();
		}
	}

	public void SetSelect(bool p1)
	{
		m_selectImage.SetActiveSafely(p1);
	}

	private void UpdateUIState()
	{
		bool flag = OperateActivityUIUtil.CanMissionGetReward(ActivityInfo, ItemMissionInfo);
		string p;
		if (OperateActivityUIUtil.GetMissionStatus(ActivityInfo, ItemMissionInfo) == OperationalActivityMissionStatus.GetReward)
		{
			p = "Got";
		}
		else
		{
			p = (flag ? "CanGet" : "Normal");
		}
		if (!m_stateCtrl.CheckCurrentUIStatePlaying("GetAni"))
		{
			m_stateCtrl.SetToUIStateExtra(p);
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
