using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public abstract class BattleResultProcessUIController : UIControllerBase, IBattleResultProcess
{
	private bool m_isStart;

	public BattleResultProcessSequence sequecne { get; set; }

	public Action<IBattleResultProcess> actionOnEnd { get; set; }

	public virtual bool canStart => true;

	public bool isStart => m_isStart;

	public bool isLast
	{
		get
		{
			if (sequecne != null)
			{
				return sequecne.CheckLast(this);
			}
			return true;
		}
	}

	public void StartProcess()
	{
		m_isStart = true;
		OnStartProcess();
	}

	public void SkipProcess()
	{
		OnSkipProcess();
	}

	public void BeforeStartProcess()
	{
		OnBeforeStartProcess();
	}

	protected abstract void OnStartProcess();

	protected virtual void OnSkipProcess()
	{
	}

	protected virtual void OnBeforeStartProcess()
	{
	}

	protected void End()
	{
		if (m_isStart)
		{
			m_isStart = false;
			if (actionOnEnd != null)
			{
				actionOnEnd(this);
			}
		}
	}
}
