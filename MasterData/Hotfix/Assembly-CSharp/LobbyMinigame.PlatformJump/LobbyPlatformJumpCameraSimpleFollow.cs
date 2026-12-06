using UnityEngine;

namespace LobbyMinigame.PlatformJump;

public class LobbyPlatformJumpCameraSimpleFollow : MonoBehaviour
{
	public Transform player;

	private void Start()
	{
	}

	private void Update()
	{
		if (player.position.y > transform.position.y)
		{
			transform.Translate(new Vector3(0f, player.localPosition.y - transform.position.y, 0f));
		}
	}

	public LobbyPlatformJumpCameraSimpleFollow()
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
}
