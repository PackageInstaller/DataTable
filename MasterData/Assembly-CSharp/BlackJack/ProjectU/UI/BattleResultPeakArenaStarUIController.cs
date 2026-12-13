using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultPeakArenaStarUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bgObj;

	[AutoBind("./StarImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_starImg;

	[AutoBind("./StarImage/LevelUpFx", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_levelUpFx;

	[AutoBind("./StarImage/LoseFx", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_loseFx;

	private int m_id;

	private Action m_actionOnLevelUpEnd;

	private Action m_actionOnLevelDownEnd;

	public void Init(int _1, Action _1, Action _1)
	{
		m_id = _1;
		m_actionOnLevelUpEnd = _1;
		m_actionOnLevelDownEnd = _1;
	}

	public void PlayLevelUp()
	{
		m_mainStateCtrl.SetToUIStateExtra("Gain", _1: false, _1: true, delegate
		{
			NotifyLevelUpEnd();
		});
	}

	public void PlayLevelDown()
	{
		m_mainStateCtrl.SetToUIStateExtra("Lost", _1: false, _1: true, delegate
		{
			NotifyLevelDownEnd();
		});
	}

	public void SetShowState(bool _1, bool _1)
	{
		m_bgObj.SetActiveSafely(_1);
		m_levelUpFx.SetActiveSafely(_1: false);
		m_loseFx.SetActiveSafely(_1: false);
		if (_1)
		{
			m_starImg.color = new Color(m_starImg.color.r, m_starImg.color.g, m_starImg.color.b, 1f);
			m_starImg.SetActiveSafely(_1);
		}
	}

	private void NotifyLevelUpEnd()
	{
		if (m_actionOnLevelUpEnd != null)
		{
			m_actionOnLevelUpEnd();
		}
	}

	private void NotifyLevelDownEnd()
	{
		if (m_actionOnLevelDownEnd != null)
		{
			m_actionOnLevelDownEnd();
		}
	}
}
