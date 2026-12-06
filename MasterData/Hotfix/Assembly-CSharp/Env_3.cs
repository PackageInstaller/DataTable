using CommonFrameWork;
using UnityEngine;

public class Env_3 : Env_Manager
{
	public Rigidbody2D rig;

	public override void Update()
	{
		base.Update();
		FAKKDEIPMGI();
		AEFBLOOHDLJ();
	}

	public override void Awake()
	{
		base.Awake();
	}

	private void FAKKDEIPMGI()
	{
		if ((MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player._colUp && _colUp_other) || (MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player._colDown && _colDown_other))
		{
			MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.ICNEAHCIBDP();
		}
	}

	private void AEFBLOOHDLJ()
	{
		rig.gravityScale = ((!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse) ? Mathf.Abs(rig.gravityScale) : (Mathf.Abs(rig.gravityScale) * -1f));
	}
}
