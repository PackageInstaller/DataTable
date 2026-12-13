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

	public void UpdateStar(int _1, int _1, bool _1 = false)
	{
		m_starCount = _1;
		m_maxStarCount = _1;
		for (int i = 0; i < m_starList.Count; i++)
		{
			m_starList.get_Item(i).SetToUIStateExtra((i < _1) ? "Show" : "Close", _1);
			m_starList.get_Item(i).SetActiveSafely(i < _1);
		}
	}

	public List<UIProcess> GetStarChangeProcess(int _1, int _1 = 0, bool _1 = true)
	{
		_1 = Mathf.Min(m_maxStarCount, _1);
		_1 = Mathf.Max(0, _1);
		List<UIProcess> list = new List<UIProcess>();
		if (_1 > _1)
		{
			for (int i = _1; i < _1; i++)
			{
				list.Add(GetStarUIProcess(_1, m_starList.get_Item(i)));
			}
		}
		else if (_1 < _1)
		{
			for (int num = _1 - 1; num > _1 - 1; num--)
			{
				list.Add(GetStarUIProcess(_1, m_starList.get_Item(num)));
			}
		}
		return list;
	}

	private UIProcess GetStarUIProcess(bool _1, CommonUIStateController _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(_1, _1 ? "Up" : "Down"));
	}
}
