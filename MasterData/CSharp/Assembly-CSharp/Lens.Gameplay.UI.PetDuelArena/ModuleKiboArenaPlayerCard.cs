using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuelArena;

public class ModuleKiboArenaPlayerCard : UIModule
{
	private const string ALIVE = "Alive";

	private const string DEAD = "Dead";

	private GameObjectBinderWrapBool m_alive;

	private GameObjectBinderWrapBool m_dead;

	public int Index;

	private Animator _animator;

	public override void BindComponent()
	{
		base.BindComponent();
		m_alive = new GameObjectBinderWrapBool("Alive", bind);
		m_dead = new GameObjectBinderWrapBool("Dead", bind);
	}

	public override void Created()
	{
		_animator = gameObject.GetComponent<Animator>();
		_animator?.SetBool("Show", value: true);
	}

	public void Init(int index = 0)
	{
		Index = index;
	}

	public void SetData(bool isAlive)
	{
		m_alive.Value = isAlive;
		m_dead.Value = !isAlive;
	}

	public void SetShow(bool isShow, bool Immediate = false)
	{
		_animator?.SetBool("Show", isShow);
		if (Immediate)
		{
			_animator?.Update(0f);
			_animator?.Update(1f);
		}
	}

	public void SetDead(bool isDead, bool Immediate = false)
	{
		_animator?.SetBool("Dead", isDead);
		if (Immediate)
		{
			_animator?.Update(0f);
			_animator?.Update(1f);
		}
	}
}
