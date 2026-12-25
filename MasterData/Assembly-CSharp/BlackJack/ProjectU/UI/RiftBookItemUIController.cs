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

	public void Init(int p1, Action<int> p2)
	{
		m_bookId = p1;
		EventOnToggleChange = null;
		EventOnToggleChange += p2;
		m_toggleEx.onValueChanged.AddListener(OnToggleChange);
		ToggleEx toggleEx = m_toggleEx;
		toggleEx.OnClickBefore = (Func<bool>)Delegate.Combine(toggleEx.OnClickBefore, new Func<bool>(OnToggleClickBefore));
		if (m_yongBingButton != null)
		{
			GameObjectUtility.AddControllerToGameObject<RiftYongBingButtonUIController>(m_yongBingButton.gameObject).UpdateItemByBookId(m_bookId, new Vector2(0.3f, -1.3f));
		}
	}

	public void SetOn(int p1)
	{
		m_toggleEx.isOn = p1 == m_bookId;
	}

	private void OnToggleChange(bool p1)
	{
		if (p1 && EventOnToggleChange != null)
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
		int p = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024RXD(configDataRiftBookInfo.Chapters.get_Item(0), out p);
		if (!flag)
		{
			UnLockHintUITask.StartByRiftChapter(configDataRiftBookInfo.Chapters.get_Item(0));
		}
		return flag;
	}
}
