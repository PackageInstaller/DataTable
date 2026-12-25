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

	public void Init(int p1, Action p2, Action p3)
	{
		m_id = p1;
		m_actionOnLevelUpEnd = p2;
		m_actionOnLevelDownEnd = p3;
	}

	public void PlayLevelUp()
	{
		m_mainStateCtrl.SetToUIStateExtra("Gain", p2: false, p3: true, (bool p1) =>
		{
			NotifyLevelUpEnd();
		});
	}

	public void PlayLevelDown()
	{
		m_mainStateCtrl.SetToUIStateExtra("Lost", p2: false, p3: true, (bool p1) =>
		{
			NotifyLevelDownEnd();
		});
	}

	public void SetShowState(bool p1, bool p2)
	{
		m_bgObj.SetActiveSafely(p1);
		m_levelUpFx.SetActiveSafely(p2: false);
		m_loseFx.SetActiveSafely(p2: false);
		if (p1)
		{
			m_starImg.color = new Color(m_starImg.color.r, m_starImg.color.g, m_starImg.color.b, 1f);
			m_starImg.SetActiveSafely(p2);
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
