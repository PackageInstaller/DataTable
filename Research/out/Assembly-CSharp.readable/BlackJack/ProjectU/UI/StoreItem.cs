using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class StoreItem<D> : UIControllerBase
{
	public D m_data;

	public int m_iClickCount;

	public float m_fClicktimer;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public virtual void FillItem(D p1)
	{
		m_data = p1;
		m_iClickCount = 0;
	}

	public void OnClick()
	{
		if (m_fClicktimer > 0f)
		{
			m_iClickCount++;
		}
		else
		{
			m_iClickCount = 0;
		}
		m_fClicktimer = 0.2f;
	}

	private void Update()
	{
		if (m_fClicktimer > 0f)
		{
			m_fClicktimer -= Time.unscaledDeltaTime;
		}
	}
}
