using CommonFrameWork;
using Lobby.World;
using UnityEngine;

namespace Lobby.MiniGame.Butt;

public class PlatformCube : MonoBehaviour
{
	private Animator JODIKCJCEIP;

	public PlatformCube()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void GAEPBKLNMPC()
	{
		JODIKCJCEIP.SetTrigger("Right");
	}

	public void CIBKEHFNBMH()
	{
		JODIKCJCEIP.SetTrigger("Left");
	}

	private void Update()
	{
		if (JODIKCJCEIP != null)
		{
			JODIKCJCEIP.speed = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FFABEPFMOEI;
		}
	}

	private void Awake()
	{
		JODIKCJCEIP = GetComponent<Animator>();
	}
}
