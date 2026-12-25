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

	public void Init(Transform p1, Transform p2)
	{
		m_titleTrans = p1;
		m_contentTrans = p2;
	}

	public void UpdateItem(int p1, ConfigDataFaBaoLevelInfo p2)
	{
		m_levelInfo = p2;
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p2.FaBaoId);
		ConfigDataFaBaoChallengeFabaoLevelInfo configDataFaBaoChallengeFabaoLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeFabaoLevelInfo(configDataFaBaoInfo.GetLevelInfo(p2.Level).ID);
		if (p2 != null && GameStaticVar.gamePlayer != null)
		{
			int num = GameStaticVar.gamePlayer._0024vTD(p1)?.FaBaoLevel ?? 1;
			CommonUIStateController component = m_titleTrans.GetComponent<CommonUIStateController>();
			string p3;
			if (num == p2.Level)
			{
				p3 = "Select";
			}
			else
			{
				p3 = ((num < p2.Level) ? "Lock" : "Normal");
			}
			component.SetToUIStateExtra(p3);
			Text component2 = m_contentTrans.Find("ViewPort/Content/DescGroup/DescText").GetComponent<Text>();
			Text component3 = m_contentTrans.Find("ViewPort/Content/DescGroup/DescText2").GetComponent<Text>();
			Text component4 = m_titleTrans.Find("DescText_lock").GetComponent<Text>();
			component2.text = ConfigDataUtils._0024Shb(configDataFaBaoChallengeFabaoLevelInfo.EffectDescStrKey);
			component3.text = ConfigDataUtils._0024Shb(configDataFaBaoChallengeFabaoLevelInfo.RecoveDescStrKey);
			component4.text = ConfigDataUtils._0024Shb(configDataFaBaoChallengeFabaoLevelInfo.UnlockDescStrKey);
		}
	}

	public void UpdateSelect(int p1)
	{
		m_contentTrans.SetActiveSafely(m_levelInfo != null && m_levelInfo.Level == p1);
	}
}
