using System.Collections.Generic;
using UnityEngine;

public class PHLCGEBCAOO : AGDCGIMANAJ
{
	public enum EFEBOOIIHJK
	{
		Default,
		Single,
		Double
	}

	private int LKAEBNKMCMO = int.MinValue;

	private List<Touch> KOCKNBKGIAA = new List<Touch>();

	private float AOONBHGJLAP = 0.1f;

	private float DLBBPJFMCMA = 0.1f;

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

	public bool IMGHOGNMLDA()
	{
		if (KOCKNBKGIAA.Count <= 1)
		{
			return false;
		}
		Touch touch = KOCKNBKGIAA.get_Item(0);
		Touch touch2 = KOCKNBKGIAA.get_Item(1);
		if (touch.phase == TouchPhase.Moved && touch2.phase == TouchPhase.Moved)
		{
			if (touch.deltaPosition.x < 0f && touch2.deltaPosition.x < 0f && Mathf.Abs(touch.deltaPosition.x) > Mathf.Abs(touch.deltaPosition.y))
			{
				return Mathf.Abs(touch2.deltaPosition.x) > Mathf.Abs(touch2.deltaPosition.y);
			}
			return false;
		}
		return false;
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

	public void HPGNIEBJBLM(int CFINCANEPGB)
	{
		LKAEBNKMCMO = CFINCANEPGB;
	}

	public float LBEOFIJIMBJ()
	{
		return IGCPDOJFNDH;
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

	public bool DHCGEAIEBHI()
	{
		if (KOCKNBKGIAA.Count <= 1)
		{
			return false;
		}
		Touch touch = KOCKNBKGIAA.get_Item(0);
		Touch touch2 = KOCKNBKGIAA.get_Item(1);
		if (touch.phase == TouchPhase.Moved && touch2.phase == TouchPhase.Moved)
		{
			if (touch.deltaPosition.x > 0f && touch2.deltaPosition.x > 0f && Mathf.Abs(touch.deltaPosition.x) > Mathf.Abs(touch.deltaPosition.y))
			{
				return Mathf.Abs(touch2.deltaPosition.x) > Mathf.Abs(touch2.deltaPosition.y);
			}
			return false;
		}
		return false;
	}

	public bool LGEHNEENAGM()
	{
		if (KOCKNBKGIAA.Count <= 1)
		{
			return false;
		}
		Touch touch = KOCKNBKGIAA.get_Item(0);
		Touch touch2 = KOCKNBKGIAA.get_Item(1);
		if (touch.phase == TouchPhase.Moved && touch2.phase == TouchPhase.Moved)
		{
			return Vector2.Dot(touch.deltaPosition, touch2.deltaPosition) < 0.01f;
		}
		return false;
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

	public float PNODFDIBHNO()
	{
		float result = 0f;
		if (HGJNALLEINE() == EFEBOOIIHJK.Single && !LoungeCameraPreObj.isUIClick)
		{
			result = (0f - KOCKNBKGIAA.get_Item(0).deltaPosition.y) * DLBBPJFMCMA * OKCIGDAPKMO.rotateAroundSpeed;
		}
		return result;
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
		else if (HGJNALLEINE() == EFEBOOIIHJK.Double && IONKCBNKGKD())
		{
			result = ((!(KOCKNBKGIAA.get_Item(0).deltaPosition.y > 0f)) ? (0f - OKCIGDAPKMO.moveUnit) : OKCIGDAPKMO.moveUnit);
			OKCIGDAPKMO.NHAHIPPLBPN();
		}
		return result;
	}

	public bool NEPIHLOOLLE()
	{
		bool result = JEPOLPPIBLC;
		JEPOLPPIBLC = false;
		if (HGJNALLEINE() == EFEBOOIIHJK.Double && LGEHNEENAGM())
		{
			Touch touch = KOCKNBKGIAA.get_Item(0);
			Touch touch2 = KOCKNBKGIAA.get_Item(1);
			Vector2 vector = touch.position - touch2.position;
			Vector2 vector2 = vector + touch.deltaPosition - touch2.deltaPosition;
			float magnitude = vector.magnitude;
			float num = (0f - (vector2.magnitude - magnitude)) / LoungeHelper.OKCIGDAPKMO.CameraPreObj.FovZoomSpeedParam;
			float value = IGCPDOJFNDH + num;
			IGCPDOJFNDH = Mathf.Clamp(value, 0f, 1f);
			result = true;
		}
		return result;
	}

	public float LNDGENLOFGA()
	{
		float result = 0f;
		if (HGJNALLEINE() == EFEBOOIIHJK.Double && DHCGEAIEBHI())
		{
			result = OKCIGDAPKMO.moveUnit;
			OKCIGDAPKMO.NHAHIPPLBPN();
		}
		else if (LoungeCameraPreObj.OJECCFFNNOD(NLNIOFKGBOH.isRight))
		{
			result = OKCIGDAPKMO.moveUnit * LoungeCameraPreObj.nowMoveInputDir.x;
			OKCIGDAPKMO.FNBHCJEFJDB();
		}
		return result;
	}

	public float MCIBAOCDKBO()
	{
		float result = 0f;
		if (HGJNALLEINE() == EFEBOOIIHJK.Single && !LoungeCameraPreObj.isUIClick)
		{
			result = KOCKNBKGIAA.get_Item(0).deltaPosition.x * AOONBHGJLAP * OKCIGDAPKMO.rotateAroundSpeed;
		}
		return result;
	}

	public EFEBOOIIHJK HGJNALLEINE()
	{
		KOCKNBKGIAA.Clear();
		for (int i = 0; i < GFInput.touchCount; i++)
		{
			Touch touch = GFInput.GetTouch(i);
			if (touch.phase == TouchPhase.Moved && touch.fingerId != LKAEBNKMCMO)
			{
				KOCKNBKGIAA.Add(touch);
			}
		}
		return KOCKNBKGIAA.Count switch
		{
			1 => EFEBOOIIHJK.Single, 
			2 => EFEBOOIIHJK.Double, 
			_ => EFEBOOIIHJK.Default, 
		};
	}

	public float FIMILJAFEAB()
	{
		float result = 0f;
		if (HGJNALLEINE() == EFEBOOIIHJK.Double && IMGHOGNMLDA())
		{
			result = 0f - OKCIGDAPKMO.moveUnit;
			OKCIGDAPKMO.NHAHIPPLBPN();
		}
		else if (LoungeCameraPreObj.OJECCFFNNOD(NLNIOFKGBOH.isLeft))
		{
			result = OKCIGDAPKMO.moveUnit * LoungeCameraPreObj.nowMoveInputDir.x;
			OKCIGDAPKMO.FNBHCJEFJDB();
		}
		return result;
	}

	public bool IONKCBNKGKD()
	{
		if (KOCKNBKGIAA.Count <= 1)
		{
			return false;
		}
		Touch touch = KOCKNBKGIAA.get_Item(0);
		Touch touch2 = KOCKNBKGIAA.get_Item(1);
		if (touch.phase == TouchPhase.Moved && touch2.phase == TouchPhase.Moved)
		{
			if (Mathf.Abs(touch.deltaPosition.x) < Mathf.Abs(touch.deltaPosition.y))
			{
				return Mathf.Abs(touch2.deltaPosition.x) < Mathf.Abs(touch2.deltaPosition.y);
			}
			return false;
		}
		return false;
	}

	public int DFDGPMJIONH()
	{
		if (HGJNALLEINE() != EFEBOOIIHJK.Single || LoungeCameraPreObj.isUIClick)
		{
			return 0;
		}
		return 1;
	}
}
