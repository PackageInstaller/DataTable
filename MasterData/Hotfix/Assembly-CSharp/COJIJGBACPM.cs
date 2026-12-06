using UnityEngine;

public class COJIJGBACPM : AGDCGIMANAJ
{
	private float IGCPDOJFNDH = 0.5f;

	private bool JEPOLPPIBLC;

	private LoungeFreeCameraControllerNew OKCIGDAPKMO
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xF5*/;
		}
	}

	public float PNODFDIBHNO()
	{
		float result = 0f;
		if (!LoungeCameraPreObj.isUIClick)
		{
			result = (0f - LoungeCameraPreObj.nowRotateInputDir.y) * OKCIGDAPKMO.rotateAroundSpeed;
		}
		return result;
	}

	public float LBEOFIJIMBJ()
	{
		return IGCPDOJFNDH;
	}

	public float MINCLJCLIPH()
	{
		/*Error: stloc 48 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public float LNDGENLOFGA()
	{
		float result = 0f;
		if (LoungeCameraPreObj.OJECCFFNNOD(NLNIOFKGBOH.isRight))
		{
			result = OKCIGDAPKMO.moveUnit * LoungeCameraPreObj.nowMoveInputDir.x;
			OKCIGDAPKMO.FNBHCJEFJDB();
		}
		return result;
	}

	public float BCAJPIGNLPL()
	{
		float result = 0f;
		if (LoungeCameraPreObj.OJECCFFNNOD(NLNIOFKGBOH.isBack))
		{
			result = OKCIGDAPKMO.moveUnit * LoungeCameraPreObj.nowMoveInputDir.y;
			OKCIGDAPKMO.FNBHCJEFJDB();
		}
		return result;
	}

	public bool NEPIHLOOLLE()
	{
		bool result = JEPOLPPIBLC;
		JEPOLPPIBLC = false;
		if (LoungeCameraPreObj.nowFovInputFlag != 0)
		{
			float fovZoomSpeed = LoungeHelper.OKCIGDAPKMO.CameraPreObj.FovZoomSpeed;
			float value = IGCPDOJFNDH - (float)LoungeCameraPreObj.nowFovInputFlag * fovZoomSpeed * Time.deltaTime;
			IGCPDOJFNDH = Mathf.Clamp(value, 0f, 1f);
			result = true;
		}
		return result;
	}

	public float GBFGMIBDJAF()
	{
		float result = 0f;
		if (LoungeCameraPreObj.OJECCFFNNOD(NLNIOFKGBOH.isForward))
		{
			result = OKCIGDAPKMO.moveUnit * LoungeCameraPreObj.nowMoveInputDir.y;
			OKCIGDAPKMO.FNBHCJEFJDB();
		}
		return result;
	}

	public void HPGNIEBJBLM(int CFINCANEPGB)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Unknown opcode: 0xC9*/;
	}

	public float PCFKBPBFPBO()
	{
		float result = 0f;
		if (LoungeCameraPreObj.OJECCFFNNOD(NLNIOFKGBOH.isTop))
		{
			result = OKCIGDAPKMO.moveUnit;
			OKCIGDAPKMO.FNBHCJEFJDB();
		}
		else if (LoungeCameraPreObj.OJECCFFNNOD(NLNIOFKGBOH.isBottom))
		{
			result = 0f - OKCIGDAPKMO.moveUnit;
			OKCIGDAPKMO.FNBHCJEFJDB();
		}
		return result;
	}

	public float FIMILJAFEAB()
	{
		float result = 0f;
		if (LoungeCameraPreObj.OJECCFFNNOD(NLNIOFKGBOH.isLeft))
		{
			result = OKCIGDAPKMO.moveUnit * LoungeCameraPreObj.nowMoveInputDir.x;
			OKCIGDAPKMO.FNBHCJEFJDB();
		}
		return result;
	}

	public int DFDGPMJIONH()
	{
		//IL_0005: Invalid comparison between Unknown and F4
		if ((float)/*Error near IL_0007: Stack underflow*/ > 0.000102369304f)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Invalid branch target*/;
	}

	public float MCIBAOCDKBO()
	{
		float result = 0f;
		if (!LoungeCameraPreObj.isUIClick)
		{
			result = LoungeCameraPreObj.nowRotateInputDir.x * OKCIGDAPKMO.rotateAroundSpeed;
		}
		return result;
	}

	public void OBLPDHOENEK(float OHIONKIABCO)
	{
		OHIONKIABCO = Mathf.Clamp(OHIONKIABCO, 0f, 1f);
		if (Mathf.Abs(IGCPDOJFNDH - OHIONKIABCO) > Mathf.Epsilon)
		{
			IGCPDOJFNDH = OHIONKIABCO;
			JEPOLPPIBLC = true;
		}
	}
}
