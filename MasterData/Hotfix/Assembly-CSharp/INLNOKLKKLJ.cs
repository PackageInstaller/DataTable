using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.EventSystems;

public class INLNOKLKKLJ : PNIJFNJEHDI
{
	private Vector2 EBGCIKGJNEJ = Vector2.zero;

	private Vector2 CMHNBBFFCJL = Vector2.zero;

	private bool OBKFOGHAPGM;

	private bool DOKEKLJKHLN;

	private bool LPNDDLGEJNO;

	private int? IIDIDELLMBE;

	private Vector2 PCKNHHPNOKN;

	private Vector2 HGEBABLKMLD;

	private float? FBMIOJEMOJA;

	private float HOCACFMIEBD;

	private float ICCDANNLOJD;

	private float EMCBPCBELIF;

	private bool HMDFFCKFKBL = true;

	private bool MKEOBDANGEA = true;

	private Vector2 APOFOJPBCFG = Vector2.zero;

	private Vector2 EGLCNHBPMAK = Vector2.zero;

	private float FKCLJANFPIK;

	public const float NOIEJJOFMJJ = 20f;

	private bool DOFLMKHJAKF;

	private bool FEJCMFFBMEK;

	private bool BEPDNOPOKIK = true;

	private bool EAFIMMKMJIB = true;

	private bool PLPPAJDBMED;

	private bool FFGGLJOGLGG;

	private int OCLPIIIEGGB;

	private int AIPGCLIFPJH;

	private int BIMPKDJPBLH;

	private float PGAHCLLCMAD = 10f;

	private float NDCOGDJHNFH = 60f;

	private float LLPBIFEIJDC = 45f;

	private float DHIOFANJLME;

	[CompilerGenerated]
	private KHLNNDIIKFC BGOAPBNNMHB__BackingField;

	public bool IAAIFELDLCM => DOKEKLJKHLN;

	public KHLNNDIIKFC DPNAMPEBAKL
	{
		[CompilerGenerated]
		get
		{
			return BGOAPBNNMHB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BGOAPBNNMHB__BackingField = value;
		}
	}

	private void FGKIPNJEHOB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		float num = (float)DKMPBDOFJNA.PGLIFEADPLM;
		EMCBPCBELIF += num;
	}

	public float DJHIBAJHJDH()
	{
		return FKCLJANFPIK;
	}

	public void CKHJMCOHGNI(bool NMBFAHLNFFF)
	{
		HMDFFCKFKBL = NMBFAHLNFFF;
		if (!NMBFAHLNFFF)
		{
			BFOOBICBMLF();
			EGLCNHBPMAK = Vector2.zero;
			FKCLJANFPIK = 0f;
			AIBFHBDGLHM();
			FBMIOJEMOJA = null;
			HOCACFMIEBD = 0f;
			LKPCBKFPDBO();
		}
	}

	public void GEKHIFHGFFC(bool NMBFAHLNFFF)
	{
		PLPPAJDBMED = NMBFAHLNFFF;
	}

	public void GJMJHADOJFE(bool KBMCMMKGLBK)
	{
		LPNDDLGEJNO = KBMCMMKGLBK;
		if (KBMCMMKGLBK)
		{
			PCKNHHPNOKN = Vector2.zero;
			HGEBABLKMLD = Vector2.zero;
		}
	}

	private void LKPCBKFPDBO()
	{
		CMHNBBFFCJL = Vector2.zero;
		EMCBPCBELIF = 0f;
	}

	private void BHPDNFLBJBD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (OBKFOGHAPGM)
		{
			PointerEventData pointerEventData = (PointerEventData)DKMPBDOFJNA.PGLIFEADPLM;
			if (IIDIDELLMBE == pointerEventData.pointerId)
			{
				IIDIDELLMBE = null;
				DOKEKLJKHLN = false;
			}
		}
	}

	public Vector2 BIPBCMLLBHP()
	{
		return APOFOJPBCFG;
	}

	public void HPJAGKHKHCJ()
	{
		if (!DOFLMKHJAKF)
		{
			DOFLMKHJAKF = true;
			AEEAJGOBHMC((0f - FKCLJANFPIK) * 20f / (NDCOGDJHNFH - PGAHCLLCMAD));
		}
	}

	private void NEEKKPBLMBB(Vector2 MAFGBGEHLBJ, float BEAEJNNAGIA)
	{
		if (!HMDFFCKFKBL || !MKEOBDANGEA || MAFGBGEHLBJ == Vector2.zero || BEAEJNNAGIA <= 0f)
		{
			BFOOBICBMLF();
			return;
		}
		EBGCIKGJNEJ = MAFGBGEHLBJ;
		ICCDANNLOJD = BEAEJNNAGIA;
	}

	public void LLLMLHBPLLA(bool JMIBAFKJDJF)
	{
		Cursor.lockState = ((!JMIBAFKJDJF) ? CursorLockMode.Locked : CursorLockMode.None);
		Cursor.visible = JMIBAFKJDJF;
	}

	public void ANIEJNELGBK(bool NMBFAHLNFFF)
	{
		OBKFOGHAPGM = NMBFAHLNFFF;
		LPNDDLGEJNO = false;
		AIBFHBDGLHM();
		FBMIOJEMOJA = null;
		HOCACFMIEBD = 0f;
		LKPCBKFPDBO();
		EGLCNHBPMAK = Vector2.zero;
		FKCLJANFPIK = 0f;
	}

	public void KEMFOPGPKEL(float LNCKHOIOCCK)
	{
		OFNANIEBPCD((LNCKHOIOCCK - PGAHCLLCMAD) / (NDCOGDJHNFH - PGAHCLLCMAD));
	}

	public bool ELKFIDNACMK(out float NLEPJEHDPIN)
	{
		NLEPJEHDPIN = FBMIOJEMOJA ?? 1f;
		bool result = FBMIOJEMOJA.HasValue && OBKFOGHAPGM && HMDFFCKFKBL && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene && DPNAMPEBAKL.FENLMHJFDPP(EBALAKAHFCL.CameraZoom);
		FBMIOJEMOJA = null;
		return result;
	}

	public void BJBMHPDPNIE(Vector2 NECKPKCEBJM, float JKGKBGCPPDN)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0005: Stack underflow*/- /*Error near IL_0005: Stack underflow*/;
			/*Error near IL_0005: Unknown opcode: 0xE6*/;
		}
	}

	public void AIBFHBDGLHM()
	{
		DOKEKLJKHLN = false;
		IIDIDELLMBE = null;
		PCKNHHPNOKN = Vector2.zero;
		HGEBABLKMLD = Vector2.zero;
	}

	private void LHFLOICNKFM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (OBKFOGHAPGM)
		{
			PointerEventData pointerEventData = (PointerEventData)DKMPBDOFJNA.PGLIFEADPLM;
			if (pointerEventData.button == PointerEventData.InputButton.Left)
			{
				AIBFHBDGLHM();
				DOKEKLJKHLN = true;
				IIDIDELLMBE = pointerEventData.pointerId;
			}
		}
	}

	private void CLGIGBJFFBF(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public int ACECHEODHCJ()
	{
		return OCLPIIIEGGB;
	}

	public Vector2 MFKOFCNDPLL()
	{
		return EGLCNHBPMAK;
	}

	public void LHCPFPLEDLO(bool NMBFAHLNFFF)
	{
		EAFIMMKMJIB = NMBFAHLNFFF;
	}

	private void ACOCHEALFNP()
	{
		if (MKEOBDANGEA)
		{
			APOFOJPBCFG = LOGMFIKEFJD();
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.FKEMMBDLNLJ)
		{
			EGLCNHBPMAK = Vector2.zero;
		}
		else
		{
			LobbyCameraConfig lobbyCameraConfig = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LODBPGKBPMN;
			int num = (((object)lobbyCameraConfig == null || !lobbyCameraConfig.isMirror) ? 1 : (-1));
			float num2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LODBPGKBPMN?.mobileTouchRate ?? 1f;
			EGLCNHBPMAK = CMHNBBFFCJL * num2 * num;
		}
		FKCLJANFPIK = EMCBPCBELIF / (float)Mathf.Max(1, Mathf.Min(Screen.width, Screen.height));
		FEJCMFFBMEK = APOFOJPBCFG != Vector2.zero && ICCDANNLOJD > 0.5f;
	}

	public void OFNANIEBPCD(float IMBDBDFDNLH)
	{
		DHIOFANJLME = Mathf.Clamp(IMBDBDFDNLH, 0f, 1f);
		DOFLMKHJAKF = true;
	}

	public void CLJAJIFEIAH(bool NMBFAHLNFFF)
	{
		MKEOBDANGEA = NMBFAHLNFFF;
		if (!NMBFAHLNFFF)
		{
			BFOOBICBMLF();
		}
	}

	private void OGLFGHBFOLK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Vector2 vector = (Vector2)DKMPBDOFJNA.PGLIFEADPLM;
		CMHNBBFFCJL += vector;
		if (DOKEKLJKHLN && AJENBIECKOB())
		{
			PCKNHHPNOKN += vector;
		}
	}

	public void AEEAJGOBHMC(float IMBDBDFDNLH)
	{
		DHIOFANJLME += IMBDBDFDNLH;
		DHIOFANJLME = Mathf.Clamp(DHIOFANJLME, 0f, 1f);
	}

	public bool AJENBIECKOB()
	{
		if (OBKFOGHAPGM && !LPNDDLGEJNO && HMDFFCKFKBL && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene && GFInput.touchCount < 2 && (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr == null || !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.FKEMMBDLNLJ))
		{
			return DPNAMPEBAKL.FENLMHJFDPP(EBALAKAHFCL.CameraRotate);
		}
		return false;
	}

	public Vector2 LOGMFIKEFJD()
	{
		return EBGCIKGJNEJ;
	}

	public override void DBACAELENFL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.ForceReleaseMoveKey, CLGIGBJFFBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnTouchPadPointerDown, LHFLOICNKFM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnTouchPadPointerUp, BHPDNFLBJBD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnTouchPadDrag, OGLFGHBFOLK);
		ANIEJNELGBK(NMBFAHLNFFF: false);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnTouchPadPinch, FGKIPNJEHOB);
		LLLMLHBPLLA(JMIBAFKJDJF: true);
		BFOOBICBMLF();
		LKPCBKFPDBO();
		APOFOJPBCFG = Vector2.zero;
		EGLCNHBPMAK = Vector2.zero;
		FKCLJANFPIK = 0f;
		FEJCMFFBMEK = false;
		BEPDNOPOKIK = true;
		FFGGLJOGLGG = false;
		DPNAMPEBAKL?.NIJCKENBIHJ();
	}

	public void MEHLCIPMCIJ(bool JJGCJDLBELD, bool PHMPAFCIINF)
	{
		if (JJGCJDLBELD)
		{
			AIPGCLIFPJH = (PHMPAFCIINF ? 1 : 0);
		}
		else
		{
			BIMPKDJPBLH = (PHMPAFCIINF ? (-1) : 0);
		}
		OCLPIIIEGGB = AIPGCLIFPJH + BIMPKDJPBLH;
	}

	public void HIJOCCOCBAH(CursorLockMode GJPDFMNJLAA)
	{
		Cursor.lockState = GJPDFMNJLAA;
	}

	public float IOBLBOFCFPG()
	{
		return DHIOFANJLME;
	}

	public override void HIMGLOBHPPI()
	{
		DOFLMKHJAKF = false;
		if (!HMDFFCKFKBL || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			EGLCNHBPMAK = Vector2.zero;
			FKCLJANFPIK = 0f;
			AIBFHBDGLHM();
			FBMIOJEMOJA = null;
			HOCACFMIEBD = 0f;
			LKPCBKFPDBO();
			return;
		}
		if (PLPPAJDBMED)
		{
			FFGGLJOGLGG = Input.GetKey(KeyCode.LeftAlt);
		}
		else
		{
			FFGGLJOGLGG = true;
		}
		LLLMLHBPLLA(FFGGLJOGLGG);
		BLOFNJCCJHM();
		if (OBKFOGHAPGM)
		{
			if (!AJENBIECKOB())
			{
				AIBFHBDGLHM();
			}
			HGEBABLKMLD = PCKNHHPNOKN;
			PCKNHHPNOKN = Vector2.zero;
			EGLCNHBPMAK = Vector2.zero;
			APOFOJPBCFG = Vector2.zero;
		}
		if (Vector2.SqrMagnitude(APOFOJPBCFG) > 0f && !DPNAMPEBAKL.FENLMHJFDPP(EBALAKAHFCL.Move))
		{
			APOFOJPBCFG = Vector2.zero;
		}
		if (Vector2.SqrMagnitude(EGLCNHBPMAK) > 0f && !DPNAMPEBAKL.FENLMHJFDPP(EBALAKAHFCL.CameraRotate))
		{
			EGLCNHBPMAK = Vector2.zero;
		}
		if (FKCLJANFPIK != 0f && !DPNAMPEBAKL.FENLMHJFDPP(EBALAKAHFCL.CameraZoom))
		{
			FKCLJANFPIK = 0f;
		}
		if (OBKFOGHAPGM)
		{
			HOCACFMIEBD = FKCLJANFPIK;
		}
		LKPCBKFPDBO();
	}

	private void BFOOBICBMLF()
	{
		EBGCIKGJNEJ = Vector2.zero;
		ICCDANNLOJD = 0f;
		APOFOJPBCFG = Vector2.zero;
		FEJCMFFBMEK = false;
	}

	public bool FBPLIFJOFOG()
	{
		return FEJCMFFBMEK;
	}

	public float NKAPAOGACHC()
	{
		float result = ((OBKFOGHAPGM && HMDFFCKFKBL && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene && DPNAMPEBAKL.FENLMHJFDPP(EBALAKAHFCL.CameraZoom)) ? HOCACFMIEBD : 0f);
		HOCACFMIEBD = 0f;
		return result;
	}

	public void IGCOHBGMPGB(float NLEPJEHDPIN)
	{
		if (OBKFOGHAPGM && HMDFFCKFKBL)
		{
			FBMIOJEMOJA = NLEPJEHDPIN;
		}
	}

	public Vector2 GGKJCMKFKHD()
	{
		Vector2 result = (AJENBIECKOB() ? HGEBABLKMLD : Vector2.zero);
		HGEBABLKMLD = Vector2.zero;
		return result;
	}

	public float IMACDNEBFIL()
	{
		return Mathf.Lerp(PGAHCLLCMAD, NDCOGDJHNFH, DHIOFANJLME);
	}

	private void BLOFNJCCJHM()
	{
		if (MKEOBDANGEA)
		{
			APOFOJPBCFG.x = GFInput.GetAxisRaw("Horizontal");
			APOFOJPBCFG.y = GFInput.GetAxisRaw("Vertical");
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.FKEMMBDLNLJ)
		{
			EGLCNHBPMAK = Vector2.zero;
		}
		else if (FFGGLJOGLGG)
		{
			EGLCNHBPMAK = CMHNBBFFCJL * (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LODBPGKBPMN?.mobileTouchRate ?? 1f);
		}
		else
		{
			EGLCNHBPMAK.x = Input.GetAxis("Mouse X");
			EGLCNHBPMAK.y = Input.GetAxis("Mouse Y");
		}
		FKCLJANFPIK = (AEHEKFDGHAJ.EEFLMMGLLHL ? Input.GetAxis("Mouse ScrollWheel") : 0f);
		if (BEPDNOPOKIK)
		{
			FEJCMFFBMEK = true;
		}
		if (EAFIMMKMJIB && Input.GetKeyDown(KeyCode.LeftControl))
		{
			BEPDNOPOKIK = !BEPDNOPOKIK;
			FEJCMFFBMEK = BEPDNOPOKIK;
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.WalkStateChangedEvent, BEPDNOPOKIK, null);
		}
	}

	public void AABKBDMJANA(Vector2 NECKPKCEBJM, float JKGKBGCPPDN)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public bool KFKDLHCAANF()
	{
		return HMDFFCKFKBL;
	}

	public void BODJKGJNCML(Vector2 NECKPKCEBJM, float JKGKBGCPPDN)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0005: Stack underflow*/- /*Error near IL_0005: Stack underflow*/;
			/*Error near IL_0005: Unknown opcode: 0xE6*/;
		}
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.ForceReleaseMoveKey, CLGIGBJFFBF);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnTouchPadPointerDown, LHFLOICNKFM);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnTouchPadPointerUp, BHPDNFLBJBD);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnTouchPadDrag, OGLFGHBFOLK);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnTouchPadPinch, FGKIPNJEHOB);
		PLPPAJDBMED = true;
		DHIOFANJLME = (LLPBIFEIJDC - PGAHCLLCMAD) / (NDCOGDJHNFH - PGAHCLLCMAD);
		CKHJMCOHGNI(NMBFAHLNFFF: false);
		DPNAMPEBAKL = new KHLNNDIIKFC();
	}
}
