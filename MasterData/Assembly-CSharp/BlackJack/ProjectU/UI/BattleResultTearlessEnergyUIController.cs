using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultTearlessEnergyUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./RoundNumText/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_preText;

	[AutoBind("./RoundNumText/NumText2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_curText;

	[AutoBind("./ProgressGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_progressBar;

	private bool m_canStart;

	private bool m_isLerping;

	private float m_targetLerp;

	private float m_startLerp;

	private float m_curTime;

	private const float m_lerpTime = 0.5f;

	public override bool canStart => m_canStart;

	protected override void OnStartProcess()
	{
		if ((double)Mathf.Abs(m_startLerp - m_targetLerp) > 0.0001)
		{
			m_isLerping = true;
		}
		if (!m_isLerping)
		{
			End();
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_canStart = true;
		int num = GameStaticVar.gamePlayer._0024fyd()?.MaxFatigueValue ?? 1;
		int preTearlessEnergy = _1.preTearlessEnergy;
		int a = _1.preTearlessEnergy - _1.tearlessEnergyCost;
		a = Mathf.Max(a, 0);
		preTearlessEnergy = Mathf.Max(preTearlessEnergy, 0);
		m_curText.text = a.ToString();
		m_preText.text = preTearlessEnergy.ToString();
		m_startLerp = (float)preTearlessEnergy / (float)num;
		m_targetLerp = (float)a / (float)num;
		m_progressBar.fillAmount = m_startLerp;
	}

	private void Update()
	{
		if (m_isLerping)
		{
			m_curTime += Time.deltaTime;
			if (m_curTime > 0.5f)
			{
				m_curTime = 0.5f;
				m_isLerping = false;
				End();
			}
			float t = m_curTime / 0.5f;
			m_progressBar.fillAmount = Mathf.Lerp(m_startLerp, m_targetLerp, t);
		}
	}
}
