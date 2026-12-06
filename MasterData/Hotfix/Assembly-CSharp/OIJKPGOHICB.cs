using DarKov.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OIJKPGOHICB : AKKFPAFPIJA
{
	public Crosshair KLLLIFJCMPN;

	private Button DALIBLHMIPH;

	private PCKeyComponent ANMELCDJGFE;

	private Text NLIDLIMMBCM;

	private Canvas NCJNIAKGDKG;

	private RectTransform FGKEAFILBFH;

	private Camera LFPBBJOOEPD;

	private RectTransform AMHOCHIADOL;

	public void JGADKJFLAGN()
	{
		if (!LBKIEKEGODH.KAKGOBDGHCI())
		{
			DALIBLHMIPH?.transform.parent.gameObject.SetActive(value: true);
		}
	}

	public void BNMIMODLHDJ()
	{
		if (KLLLIFJCMPN != null)
		{
			KLLLIFJCMPN.gameObject.SetActive(value: false);
		}
	}

	public void LFDCKBFICOB()
	{
		if (DALIBLHMIPH == null)
		{
			return;
		}
		Button dALIBLHMIPH = DALIBLHMIPH;
		if ((object)dALIBLHMIPH == null || !dALIBLHMIPH.transform.parent.gameObject.activeSelf)
		{
			return;
		}
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
		LFPBBJOOEPD = NCJNIAKGDKG.worldCamera;
		if (LFPBBJOOEPD == null)
		{
			LFPBBJOOEPD = camera;
		}
		if (!(null == LFPBBJOOEPD) && !(null == camera))
		{
			Vector3 vector = camera.WorldToScreenPoint(PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.NNIKPDKALCI) + new Vector3(0f, -80f, 0f);
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(FGKEAFILBFH, vector, LFPBBJOOEPD, out var worldPoint))
			{
				DALIBLHMIPH.transform.parent.parent.position = worldPoint;
			}
			else
			{
				DALIBLHMIPH.transform.parent.parent.position = vector;
			}
		}
	}

	public Vector2 FOFGPEDCCAJ()
	{
		if (Mouse.current != null)
		{
			return Mouse.current.position.ReadValue();
		}
		return Input.mousePosition;
	}

	public void BHIAAMIBENL()
	{
		DALIBLHMIPH?.transform.parent.gameObject.SetActive(value: false);
	}

	public void FJCKNDEFDKB()
	{
		if (KLLLIFJCMPN != null)
		{
			bool activeSelf = KLLLIFJCMPN.gameObject.activeSelf;
			KLLLIFJCMPN.gameObject.SetActive(value: true);
			if (!activeSelf && KLLLIFJCMPN.animator != null)
			{
				KLLLIFJCMPN.animator.Update(0f);
			}
		}
	}

	public void PKCIKMMAODB(Vector2 HBNPAMGDNCB)
	{
		if (!(KLLLIFJCMPN != null) || !KLLLIFJCMPN.gameObject.activeSelf)
		{
			return;
		}
		LFPBBJOOEPD = NCJNIAKGDKG.worldCamera;
		if (LFPBBJOOEPD == null)
		{
			LFPBBJOOEPD = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
		}
		if (!(null == LFPBBJOOEPD))
		{
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(FGKEAFILBFH, HBNPAMGDNCB, LFPBBJOOEPD, out var worldPoint))
			{
				KLLLIFJCMPN.transform.position = worldPoint;
			}
			else
			{
				KLLLIFJCMPN.transform.position = HBNPAMGDNCB;
			}
		}
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		if (JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_Aim", out var LFMBGFBHEBI))
		{
			LuaBindingNew component = LFMBGFBHEBI.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Crosshair>("mTrans_Aim", out KLLLIFJCMPN);
			NCJNIAKGDKG = KLLLIFJCMPN.GetComponentInParent<Canvas>();
			FGKEAFILBFH = ((NCJNIAKGDKG != null) ? NCJNIAKGDKG.GetComponent<RectTransform>() : null);
			component.DEEGNNPPAOH<RectTransform>("mTrans_BulletRoot", out AMHOCHIADOL);
		}
		if (JFECKPKINIC.DEEGNNPPAOH<PCKeyComponent>("mPCKey", out ANMELCDJGFE, GFNKLLBLKLK: false))
		{
			ANMELCDJGFE.GPJCOMGOKNB().GetComponentInChildren<Text>().text = "X";
		}
		if (JFECKPKINIC.DEEGNNPPAOH<Text>("mText_InputKey", out NLIDLIMMBCM, GFNKLLBLKLK: false))
		{
			NLIDLIMMBCM.text = HOMJKCMHFCE.OEFJKLGKDEC(2003004);
		}
		JFECKPKINIC.DEEGNNPPAOH<Button>("mBtn_Cancel", out DALIBLHMIPH);
		DALIBLHMIPH?.transform.parent.gameObject.SetActive(value: false);
	}

	public unsafe OIJKPGOHICB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void EDKJDOLBAFO(bool ECACABAAFDJ)
	{
		AMHOCHIADOL?.KJKHOEOBEPE(ECACABAAFDJ);
	}
}
