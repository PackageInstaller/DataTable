using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public abstract class BattleGridBase
{
	protected Vector3 m_position;

	public virtual Vector3 Offset { get; protected set; }

	public int Rotation { get; set; }

	public virtual void Show()
	{
	}

	public virtual void Hide()
	{
	}

	public virtual void Dispose()
	{
		m_position = Vector3.zero;
	}
}
