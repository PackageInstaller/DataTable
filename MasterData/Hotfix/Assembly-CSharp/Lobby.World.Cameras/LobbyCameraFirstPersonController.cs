using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

namespace Lobby.World.Cameras;

public class LobbyCameraFirstPersonController : MonoSingleton<LobbyCameraFirstPersonController>
{
	public float moveSpeed = 3f;

	public LayerMask collisionMask;

	private float OFMMEMAMPGO;

	private float EEINDCGDJGF;

	private float KCNMKIBNGJG;

	private float KLAPDONLKIL;

	private CharacterController GNMGPDNMHGN;

	private Vector2 EGLCNHBPMAK;

	private Vector2 ICHIKBAMOCH;

	private Vector3 PALNGIABCAP = Vector3.zero;

	private RaycastHit HCAMKFEPJJI;

	private CinemachineVirtualCamera AEILFKFIJHP;

	private float CFCKCFOFMMN;

	private float MKHAKFEMIOC;

	private bool PHMPAFCIINF = true;

	private bool LEILCELFOAL;

	private bool EDDGKDCADOM;

	private float NDCLCCIILIO;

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
		transform.localEulerAngles = DOEHDCHMCKN;
		IFHHAKAMGGF();
	}

	private void Start()
	{
		GNMGPDNMHGN = transform.GetComponent<CharacterController>();
		AEILFKFIJHP = transform.GetComponent<CinemachineVirtualCamera>();
		collisionMask = LayerMask.NameToLayer("Everything");
	}

	public void FMMNBNNIBKL(bool LDBDNHNOCFN)
	{
		EDDGKDCADOM = LDBDNHNOCFN;
		if (EDDGKDCADOM)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.KEMFOPGPKEL(50f);
			KCNMKIBNGJG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.IMACDNEBFIL();
		}
	}

	public void KNJGCMGDFPK(bool LDBDNHNOCFN)
	{
		LEILCELFOAL = LDBDNHNOCFN;
		uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num);
		if (dataById != null)
		{
			if (dataById.FMNCLJGECCK.Count >= 3)
			{
				Vector3 position = new Vector3((float)dataById.FMNCLJGECCK[0], (float)dataById.FMNCLJGECCK[1], (float)dataById.FMNCLJGECCK[2]);
				NDCLCCIILIO = position.y;
				transform.position = position;
			}
			if (dataById.KCDMFODMNHC.Count >= 3)
			{
				Vector3 dOEHDCHMCKN = new Vector3((float)dataById.KCDMFODMNHC[0], (float)dataById.KCDMFODMNHC[1], (float)dataById.KCDMFODMNHC[2]);
				HKNKBGBICKL(dOEHDCHMCKN);
			}
		}
	}

	public void IFHHAKAMGGF()
	{
		OFMMEMAMPGO = 0f;
		EEINDCGDJGF = 0f;
		float y = GBAEPEIHKLE(MKHAKFEMIOC + OFMMEMAMPGO, float.MinValue, float.MaxValue);
		float x = GBAEPEIHKLE(CFCKCFOFMMN + EEINDCGDJGF, -90f, 90f);
		transform.rotation = Quaternion.Euler(x, y, 0f);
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

	private void Update()
	{
		ICHIKBAMOCH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.BIPBCMLLBHP();
		EGLCNHBPMAK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MFKOFCNDPLL();
		KLAPDONLKIL = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.ACECHEODHCJ();
		if (LEILCELFOAL)
		{
			KCNMKIBNGJG = 50f;
		}
		if (!LEILCELFOAL || EDDGKDCADOM)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.HPJAGKHKHCJ();
			KCNMKIBNGJG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.IMACDNEBFIL();
		}
		OFMMEMAMPGO += EGLCNHBPMAK.x;
		EEINDCGDJGF -= EGLCNHBPMAK.y;
		float y = GBAEPEIHKLE(MKHAKFEMIOC + OFMMEMAMPGO, float.MinValue, float.MaxValue);
		float x = GBAEPEIHKLE(CFCKCFOFMMN + EEINDCGDJGF, -90f, 90f);
		transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(x, y, 0f), Time.deltaTime * 10f);
		AEILFKFIJHP.m_Lens.FieldOfView = KCNMKIBNGJG;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.ONIPBNJBMNA(KCNMKIBNGJG);
		int num;
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.KLLCEPDFNLB)
		{
			num = (LEILCELFOAL ? 1 : 0);
			if (num == 0)
			{
				goto IL_0176;
			}
		}
		else
		{
			num = 1;
		}
		KLAPDONLKIL = 0f;
		goto IL_0176;
		IL_0176:
		PALNGIABCAP = transform.right * ICHIKBAMOCH.x + transform.forward * ICHIKBAMOCH.y;
		GNMGPDNMHGN.Move(PALNGIABCAP * moveSpeed * Time.deltaTime + Vector3.up * KLAPDONLKIL * moveSpeed * Time.deltaTime);
		if (num != 0)
		{
			transform.position = new Vector3(transform.position.x, NDCLCCIILIO, transform.position.z);
		}
		if (!PHMPAFCIINF && (EGLCNHBPMAK != Vector2.zero || KLAPDONLKIL != 0f || ICHIKBAMOCH != Vector2.zero))
		{
			PHMPAFCIINF = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnFPCameraStartMove, null, null);
		}
		else if (PHMPAFCIINF && EGLCNHBPMAK == Vector2.zero && KLAPDONLKIL == 0f && ICHIKBAMOCH == Vector2.zero)
		{
			PHMPAFCIINF = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnFPCameraEndMove, null, null);
		}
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
}
