using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RiftBookItemUIController : UIControllerBase
{
	private int m_bookId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggleEx;

	[AutoBind("./YongBinButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yongBingButton;

	public event Action<int> EventOnToggleChange;

	public void Init(int _1, Action<int> _1)
	{
		m_bookId = _1;
		EventOnToggleChange = null;
		EventOnToggleChange += _1;
		m_toggleEx.onValueChanged.AddListener(OnToggleChange);
		ToggleEx toggleEx = m_toggleEx;
		toggleEx.OnClickBefore = (Func<bool>)Delegate.Combine(toggleEx.OnClickBefore, new Func<bool>(OnToggleClickBefore));
		if (m_yongBingButton != null)
		{
			GameObjectUtility.AddControllerToGameObject<RiftYongBingButtonUIController>(m_yongBingButton.gameObject).UpdateItemByBookId(m_bookId, new Vector2(0.3f, -1.3f));
		}
	}

	public void SetOn(int _1)
	{
		m_toggleEx.isOn = _1 == m_bookId;
	}

	private void OnToggleChange(bool _1)
	{
		if (_1 && EventOnToggleChange != null)
		{
			EventOnToggleChange(m_bookId);
		}
	}

	private bool OnToggleClickBefore()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(m_bookId);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataRiftBookInfo == null)
		{
			return false;
		}
		int  = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024yrD(configDataRiftBookInfo.Chapters.get_Item(0), out );
		if (!flag)
		{
			UnLockHintUITask.StartByRiftChapter(configDataRiftBookInfo.Chapters.get_Item(0));
		}
		return flag;
	}
}
