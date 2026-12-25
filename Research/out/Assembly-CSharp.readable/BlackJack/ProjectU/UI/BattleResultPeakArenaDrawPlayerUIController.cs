using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultPeakArenaDrawPlayerUIController : UIControllerBase
{
	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImage;

	[AutoBind("./WinOrLose", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_winOrLose;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	private PeakArenaDrawPlayerInfo m_playerInfo;

	private LerpNumText m_damageText;

	private float m_waitTime;

	private float m_lerpTime;

	private float m_curTime;

	private bool m_isWaiting;

	public void UpdateView(PeakArenaDrawPlayerInfo p1, LerpNumText p2, CommonUIStateController p3)
	{
		if (p1 != null)
		{
			m_playerInfo = p1;
			m_winOrLose.SetToUIStateExtra(p1.isWin ? "Win" : "Lose");
			p3.SetToUIStateExtra(p1.isWin ? "Red" : "Yellow");
			m_nameText.text = p1.name;
			m_levelText.text = p1.level.ToString();
			m_charImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(p1.headIcon, p1.battleShowIcon));
			m_damageText = p2;
			m_damageText.Ready(0);
			TweenScale component = m_damageText.GetComponent<TweenScale>();
			if (component != null)
			{
				m_waitTime = component.delay;
				m_lerpTime = component.duration;
			}
		}
	}

	public void Play()
	{
		m_isWaiting = true;
		m_curTime = 0f;
	}

	private void Update()
	{
		if (m_isWaiting)
		{
			m_curTime += Time.deltaTime;
			if (m_curTime > m_waitTime)
			{
				m_isWaiting = false;
				m_damageText.Play(m_playerInfo.damage, m_lerpTime);
			}
		}
	}
}
