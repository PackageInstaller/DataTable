using Cinemachine;
using CommonFrameWork;
using UnityEngine;

namespace Lobby.World.Cameras;

public class LobbyCameraFocusController : MonoSingleton<LobbyCameraFocusController>
{
	public float fovMin = 25f;

	public float fovMax = 50f;

	public float pitchAbsValue = 10f;

	public float yawAbsValue = 20f;

	public float rotationSpeed = 50f;

	private float KIEAJKMNFEK = 1f;

	private float JPMMCLGAFAI = 1f;

	private float EOKGFGLOOKB = 1f;

	private float PCGHLDEEBJK;

	private float LPFBNAKPJOK;

	private float OFMMEMAMPGO;

	private float EEINDCGDJGF;

	private float KCNMKIBNGJG;

	private Vector2 EGLCNHBPMAK;

	private CinemachineVirtualCamera AEILFKFIJHP;

	private float CFCKCFOFMMN;

	private float MKHAKFEMIOC;

	public void HKNKBGBICKL(Vector3 DOEHDCHMCKN)
	{
		CFCKCFOFMMN = DOEHDCHMCKN.x;
		if (CFCKCFOFMMN > 90f)
		{
			CFCKCFOFMMN -= 360f;
		}
		else if (CFCKCFOFMMN < -90f)
		{
			CFCKCFOFMMN += 360f;
		}
		MKHAKFEMIOC = DOEHDCHMCKN.y;
		IFHHAKAMGGF();
	}

	public void MHBINBAAJID(bool KPGAKHIKMJC)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != -56)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void IFHHAKAMGGF()
	{
		OFMMEMAMPGO = 0f;
		EEINDCGDJGF = 0f;
	}

	private static float GBAEPEIHKLE(float CJDNMLAPIEA, float EOKNKDBBDNG, float GLJJAEEDIEG)
	{
		if (CJDNMLAPIEA < -360f)
		{
			CJDNMLAPIEA += 360f;
		}
		if (CJDNMLAPIEA > 360f)
		{
			CJDNMLAPIEA -= 360f;
		}
		return Mathf.Clamp(CJDNMLAPIEA, EOKNKDBBDNG, GLJJAEEDIEG);
	}

	public void JHNFEHAPJGF(Vector3 OPADFCOKLIM)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBE*/;
	}

	private void Update()
	{
		EGLCNHBPMAK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MFKOFCNDPLL();
		KCNMKIBNGJG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.DJHIBAJHJDH();
		OFMMEMAMPGO += EGLCNHBPMAK.x * rotationSpeed * KIEAJKMNFEK * LPFBNAKPJOK * Time.deltaTime;
		OFMMEMAMPGO = Mathf.Clamp(OFMMEMAMPGO, 0f - yawAbsValue, yawAbsValue);
		EEINDCGDJGF -= EGLCNHBPMAK.y * rotationSpeed * JPMMCLGAFAI * LPFBNAKPJOK * Time.deltaTime;
		EEINDCGDJGF = Mathf.Clamp(EEINDCGDJGF, 0f - pitchAbsValue, pitchAbsValue);
		float y = GBAEPEIHKLE(MKHAKFEMIOC + OFMMEMAMPGO, float.MinValue, float.MaxValue);
		float x = GBAEPEIHKLE(CFCKCFOFMMN + EEINDCGDJGF, -90f, 90f);
		transform.rotation = Quaternion.Euler(x, y, 0f);
		float fieldOfView = Mathf.Clamp(AEILFKFIJHP.m_Lens.FieldOfView - KCNMKIBNGJG * EOKGFGLOOKB, fovMin, fovMax);
		AEILFKFIJHP.m_Lens.FieldOfView = fieldOfView;
	}

	public void IMPHIKGPAIN(LobbyCameraConfig OHOBGIGFMNL)
	{
		if (!(OHOBGIGFMNL == null))
		{
			rotationSpeed = OHOBGIGFMNL.rotationSpeed;
			KIEAJKMNFEK = OHOBGIGFMNL.moveSensitivity;
			JPMMCLGAFAI = KIEAJKMNFEK * OHOBGIGFMNL.v2hSensitivity / 100f;
			PCGHLDEEBJK = OHOBGIGFMNL.initFov;
			fovMin = OHOBGIGFMNL.minFov;
			fovMax = OHOBGIGFMNL.maxFov;
			LPFBNAKPJOK = OHOBGIGFMNL.focusSensitivity;
			yawAbsValue = OHOBGIGFMNL.yawAbsoluteValue;
			pitchAbsValue = OHOBGIGFMNL.pitchAbsoluteValue;
			EOKGFGLOOKB = OHOBGIGFMNL.fovScrollSpeed;
			if (AEILFKFIJHP != null)
			{
				AEILFKFIJHP.m_Lens.FieldOfView = PCGHLDEEBJK;
			}
		}
	}

	private void Start()
	{
		AEILFKFIJHP = transform.GetComponent<CinemachineVirtualCamera>();
		AEILFKFIJHP.m_Lens.FieldOfView = PCGHLDEEBJK;
	}
}
