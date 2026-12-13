using System;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidLeftTimeUIController : MonoBehaviour
{
	private Text m_leftTimeText;

	private int m_leftSec;

	private void Awake()
	{
		m_leftTimeText = GetComponent<Text>();
	}

	private void Update()
	{
		TimeSpan timeSpan = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024RtD() - GameStaticVar.playerContext.GetCurrServerTime();
		int num = (int)timeSpan.TotalSeconds;
		if (m_leftSec != num)
		{
			m_leftTimeText.text = UIUtility.TimeSpanToString4(timeSpan, "", _1: true);
			m_leftSec = num;
		}
	}
}
