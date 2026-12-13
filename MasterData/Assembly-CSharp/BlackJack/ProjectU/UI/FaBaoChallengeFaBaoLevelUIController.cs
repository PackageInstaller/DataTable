using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeFaBaoLevelUIController
{
	private ConfigDataFaBaoLevelInfo m_levelInfo;

	public Transform m_titleTrans { get; private set; }

	public Transform m_contentTrans { get; private set; }

	public void Init(Transform _1, Transform _1)
	{
		m_titleTrans = _1;
		m_contentTrans = _1;
	}

	public void UpdateItem(int _1, ConfigDataFaBaoLevelInfo _1)
	{
		m_levelInfo = _1;
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1.FaBaoId);
		ConfigDataFaBaoChallengeFabaoLevelInfo configDataFaBaoChallengeFabaoLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeFabaoLevelInfo(configDataFaBaoInfo.GetLevelInfo(_1.Level).ID);
		if (_1 != null && GameStaticVar.gamePlayer != null)
		{
			int num = GameStaticVar.gamePlayer._0024dND(_1)?.FaBaoLevel ?? 1;
			CommonUIStateController component = m_titleTrans.GetComponent<CommonUIStateController>();
			string text;
			if (num == _1.Level)
			{
				text = "Select";
			}
			else
			{
				text = ((num < _1.Level) ? "Lock" : "Normal");
			}
			component.SetToUIStateExtra(text);
			Text component2 = m_contentTrans.Find("ViewPort/Content/DescGroup/DescText").GetComponent<Text>();
			Text component3 = m_contentTrans.Find("ViewPort/Content/DescGroup/DescText2").GetComponent<Text>();
			Text component4 = m_titleTrans.Find("DescText_lock").GetComponent<Text>();
			component2.text = ConfigDataUtils._0024kGb(configDataFaBaoChallengeFabaoLevelInfo.EffectDescStrKey);
			component3.text = ConfigDataUtils._0024kGb(configDataFaBaoChallengeFabaoLevelInfo.RecoveDescStrKey);
			component4.text = ConfigDataUtils._0024kGb(configDataFaBaoChallengeFabaoLevelInfo.UnlockDescStrKey);
		}
	}

	public void UpdateSelect(int _1)
	{
		m_contentTrans.SetActiveSafely(m_levelInfo != null && m_levelInfo.Level == _1);
	}
}
