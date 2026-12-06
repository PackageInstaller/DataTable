using CommonFrameWork;
using UnityEngine;

public class BMLHMGEHBKG : HLNGJJOJJAG, ODOMBFEBKBN
{
	public BMLHMGEHBKG()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void Update(PlayerComponents FOKCCMBPPMC)
	{
		if (FOKCCMBPPMC.leftUpLimit != null && FOKCCMBPPMC.transform.position.x < FOKCCMBPPMC.leftUpLimit.position.x)
		{
			FOKCCMBPPMC.transform.position = new Vector3(FOKCCMBPPMC.leftUpLimit.position.x, FOKCCMBPPMC.transform.position.y);
		}
		if (FOKCCMBPPMC.leftUpLimit != null && FOKCCMBPPMC.transform.position.y > FOKCCMBPPMC.leftUpLimit.position.y)
		{
			FOKCCMBPPMC.transform.position = new Vector3(FOKCCMBPPMC.transform.position.x, FOKCCMBPPMC.leftUpLimit.position.y);
		}
		if (FOKCCMBPPMC.leftDownLimit != null && FOKCCMBPPMC.transform.position.y < FOKCCMBPPMC.leftDownLimit.position.y)
		{
			FOKCCMBPPMC.transform.position = new Vector3(FOKCCMBPPMC.transform.position.x, FOKCCMBPPMC.leftDownLimit.position.y);
		}
		if (FOKCCMBPPMC.rightUpLimit != null && FOKCCMBPPMC.transform.position.x > FOKCCMBPPMC.rightUpLimit.position.x)
		{
			FOKCCMBPPMC.transform.position = new Vector3(FOKCCMBPPMC.rightUpLimit.position.x, FOKCCMBPPMC.transform.position.y);
		}
	}

	public void HPKAAMFOCCB(PlayerComponents FOKCCMBPPMC)
	{
		if (Singleton<IAEHKHOJJGL>.Instance.IIIDFOGAPEP())
		{
			FOKCCMBPPMC.playerRigidbody.velocity = Vector2.zero;
			return;
		}
		FOKCCMBPPMC.playerRigidbody.AddForce(FOKCCMBPPMC.playerInput * FOKCCMBPPMC.acceleration, ForceMode2D.Impulse);
		if (FOKCCMBPPMC.playerInput != Vector2.zero)
		{
			if (Mathf.Abs(FOKCCMBPPMC.playerRigidbody.velocity.magnitude) > FOKCCMBPPMC.targetSpeed * FOKCCMBPPMC.moveLimit)
			{
				FOKCCMBPPMC.playerRigidbody.velocity = FOKCCMBPPMC.playerRigidbody.velocity.normalized * FOKCCMBPPMC.targetSpeed * FOKCCMBPPMC.moveLimit;
			}
		}
		else
		{
			FOKCCMBPPMC.playerRigidbody.velocity = Vector2.zero;
		}
	}

	private void FFKDEEPABID(PlayerComponents FOKCCMBPPMC)
	{
		if (FOKCCMBPPMC.playerRigidbody.velocity != Vector2.zero)
		{
			FOKCCMBPPMC.playerRigidbody.velocity = Vector2.Lerp(FOKCCMBPPMC.playerRigidbody.velocity, Vector2.zero, FOKCCMBPPMC.linearDrag * Time.fixedDeltaTime);
		}
	}
}
