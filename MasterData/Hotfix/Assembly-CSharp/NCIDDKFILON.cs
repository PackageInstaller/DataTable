using UnityEngine;

internal class NCIDDKFILON
{
	public static void LLJCCDPDDFB(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, out Vector2 PLDNADKNAIA)
	{
		PLDNADKNAIA.x = ((ACCGGGPIHAM.x > FMDHHEJLPML.x) ? ACCGGGPIHAM.x : FMDHHEJLPML.x);
		PLDNADKNAIA.y = ((ACCGGGPIHAM.y > FMDHHEJLPML.y) ? ACCGGGPIHAM.y : FMDHHEJLPML.y);
	}

	public static Vector3 PEPPLLMKABM(Vector3 ACCGGGPIHAM)
	{
		return new Vector3(ACCGGGPIHAM.x, 0f, ACCGGGPIHAM.z);
	}

	public static void LLEAIFDJMNN(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, out Vector2 PLDNADKNAIA)
	{
		PLDNADKNAIA.x = ((ACCGGGPIHAM.x < FMDHHEJLPML.x) ? ACCGGGPIHAM.x : FMDHHEJLPML.x);
		PLDNADKNAIA.y = ((ACCGGGPIHAM.y < FMDHHEJLPML.y) ? ACCGGGPIHAM.y : FMDHHEJLPML.y);
	}

	public static Vector3 KBACPJLPIFC(Vector2 ACCGGGPIHAM)
	{
		return new Vector3(ACCGGGPIHAM.x, 0f, ACCGGGPIHAM.y);
	}

	public static Vector2 FHIHKGKIGPO(Vector3 ACCGGGPIHAM)
	{
		return new Vector2(ACCGGGPIHAM.x, ACCGGGPIHAM.z);
	}

	public NCIDDKFILON()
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

	public static Vector2 LLJCCDPDDFB(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML)
	{
		ACCGGGPIHAM.x = ((ACCGGGPIHAM.x > FMDHHEJLPML.x) ? ACCGGGPIHAM.x : FMDHHEJLPML.x);
		ACCGGGPIHAM.y = ((ACCGGGPIHAM.y > FMDHHEJLPML.y) ? ACCGGGPIHAM.y : FMDHHEJLPML.y);
		return ACCGGGPIHAM;
	}

	public static Vector2 LLEAIFDJMNN(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML)
	{
		ACCGGGPIHAM.x = ((ACCGGGPIHAM.x < FMDHHEJLPML.x) ? ACCGGGPIHAM.x : FMDHHEJLPML.x);
		ACCGGGPIHAM.y = ((ACCGGGPIHAM.y < FMDHHEJLPML.y) ? ACCGGGPIHAM.y : FMDHHEJLPML.y);
		return ACCGGGPIHAM;
	}
}
