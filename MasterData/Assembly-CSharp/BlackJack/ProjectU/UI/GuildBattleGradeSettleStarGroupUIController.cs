using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleGradeSettleStarGroupUIController : UIControllerBase
{
	private int m_starCount;

	private int m_maxStarCount;

	private const string m_starUpStateName = "Up";

	private const string m_starDownStateName = "Down";

	public List<CommonUIStateController> m_starList = new List<CommonUIStateController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_starList.Clear();
		m_starList.AddRange(m_starRoot.GetComponentsInChildren<CommonUIStateController>());
	}

	public void UpdateStar(int p1, int p2, bool p3 = false)
	{
		m_starCount = p1;
		m_maxStarCount = p2;
		for (int i = 0; i < m_starList.Count; i++)
		{
			m_starList.get_Item(i).SetToUIStateExtra((i < p1) ? "Show" : "Close", p3);
			m_starList.get_Item(i).SetActiveSafely(i < p2);
		}
	}

	public List<UIProcess> GetStarChangeProcess(int p1, int p2 = 0, bool p3 = true)
	{
		p1 = Mathf.Min(m_maxStarCount, p1);
		p1 = Mathf.Max(0, p1);
		List<UIProcess> list = new List<UIProcess>();
		if (p1 > p2)
		{
			for (int i = p2; i < p1; i++)
			{
				list.Add(GetStarUIProcess(p3, m_starList.get_Item(i)));
			}
		}
		else if (p1 < p2)
		{
			for (int num = p2 - 1; num > p1 - 1; num--)
			{
				list.Add(GetStarUIProcess(p3, m_starList.get_Item(num)));
			}
		}
		return list;
	}

	private UIProcess GetStarUIProcess(bool p1, CommonUIStateController p2)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(p2, p1 ? "Up" : "Down"));
	}
}
