using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public class RuntimeCharacterTimelineTestInputManager : MonoBehaviour
{
	[CompilerGenerated]
	private static RuntimeCharacterTimelineTestInputManager DHBKPJJECND__BackingField;

	private const float IPEEOLCJGMB = 0.1f;

	private const float GAACAOLOFIG = 10f;

	[CompilerGenerated]
	private bool JMIACBOANLN__BackingField;

	[CompilerGenerated]
	private Vector2 DMCNEKNHJDN__BackingField;

	[CompilerGenerated]
	private Vector2 FDACMJPCLFP__BackingField;

	[CompilerGenerated]
	private float PNAPEFHCDFH__BackingField;

	[CompilerGenerated]
	private bool EMMPAKLLBCF__BackingField;

	[CompilerGenerated]
	private float FJBALLKFJJC__BackingField;

	[CompilerGenerated]
	private float IHHPBPEBCHD__BackingField;

	[CompilerGenerated]
	private bool IOMHMDLMGKJ__BackingField;

	[CompilerGenerated]
	private Vector2 CGKPLEJCEIB__BackingField;

	[CompilerGenerated]
	private bool JPHMNDMIMEF__BackingField;

	[CompilerGenerated]
	private bool DCBEBKMFFGH__BackingField;

	[CompilerGenerated]
	private bool OLNODJBKMDC__BackingField;

	private RuntimeCharacterTimelineTestTouchControls DENHODJFJEP;

	private bool OBHLODGAPAL;

	private bool MHEAAHIEFEK;

	public static RuntimeCharacterTimelineTestInputManager IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public bool GCBMJAOPNKP
	{
		[CompilerGenerated]
		get
		{
			return JMIACBOANLN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JMIACBOANLN__BackingField = value;
		}
	}

	public Vector2 FEEJPOONKEC
	{
		[CompilerGenerated]
		get
		{
			return DMCNEKNHJDN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DMCNEKNHJDN__BackingField = value;
		}
	}

	public Vector2 OAAJJKFPAJA
	{
		[CompilerGenerated]
		get
		{
			return FDACMJPCLFP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FDACMJPCLFP__BackingField = value;
		}
	}

	public float MKAOHNMNKNB
	{
		[CompilerGenerated]
		get
		{
			return PNAPEFHCDFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PNAPEFHCDFH__BackingField = value;
		}
	}

	public bool FGDIBKMDHNC
	{
		[CompilerGenerated]
		get
		{
			return EMMPAKLLBCF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EMMPAKLLBCF__BackingField = value;
		}
	}

	public float ILPLGLMEJMK
	{
		[CompilerGenerated]
		get
		{
			return FJBALLKFJJC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FJBALLKFJJC__BackingField = value;
		}
	}

	public float HFBCNNHMJPF
	{
		[CompilerGenerated]
		get
		{
			return IHHPBPEBCHD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IHHPBPEBCHD__BackingField = value;
		}
	}

	public bool POHFGGMNJJI
	{
		[CompilerGenerated]
		get
		{
			return IOMHMDLMGKJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IOMHMDLMGKJ__BackingField = value;
		}
	}

	public Vector2 ABKDEKFECPD
	{
		[CompilerGenerated]
		get
		{
			return CGKPLEJCEIB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CGKPLEJCEIB__BackingField = value;
		}
	}

	public bool BHNGFOKMCNL
	{
		[CompilerGenerated]
		get
		{
			return JPHMNDMIMEF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JPHMNDMIMEF__BackingField = value;
		}
	}

	public bool GMKILIBLLHF
	{
		[CompilerGenerated]
		get
		{
			return DCBEBKMFFGH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DCBEBKMFFGH__BackingField = value;
		}
	}

	public bool ILBOLDKOONP
	{
		[CompilerGenerated]
		get
		{
			return OLNODJBKMDC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLNODJBKMDC__BackingField = value;
		}
	}

	private void KPHJDCHOFPA()
	{
		if (!(DENHODJFJEP == null))
		{
			Object.Destroy(DENHODJFJEP.gameObject);
			DENHODJFJEP = null;
		}
	}

	private void KELOLNFNLPJ()
	{
		JIFJGADKLOJ();
		if (GCBMJAOPNKP)
		{
			FEEJPOONKEC = ((DENHODJFJEP != null) ? DENHODJFJEP.FEEJPOONKEC : Vector2.zero);
			OAAJJKFPAJA = ((DENHODJFJEP != null) ? (DENHODJFJEP.GNDFFAFILJP() * 0.1f) : Vector2.zero);
			MKAOHNMNKNB = ((DENHODJFJEP != null) ? DENHODJFJEP.MKAOHNMNKNB : 0f);
			FGDIBKMDHNC = DENHODJFJEP != null && DENHODJFJEP.FGDIBKMDHNC;
			ILPLGLMEJMK = 0f;
			HFBCNNHMJPF = 0f;
			ILBOLDKOONP = false;
			return;
		}
		RuntimeCharacterTimelineTestUIManager runtimeCharacterTimelineTestUIManager = RuntimeCharacterTimelineTestUIManager.IMEHFOJFKKB;
		ILBOLDKOONP = Input.GetMouseButton(1);
		OAAJJKFPAJA = (ILBOLDKOONP ? new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) : Vector2.zero);
		bool num = runtimeCharacterTimelineTestUIManager != null && runtimeCharacterTimelineTestUIManager.CMAKIJAEHBE;
		Vector2 zero = Vector2.zero;
		float num2 = 0f;
		if (!num)
		{
			if (Input.GetKey(KeyCode.W))
			{
				zero.y++;
			}
			if (Input.GetKey(KeyCode.S))
			{
				zero.y--;
			}
			if (Input.GetKey(KeyCode.D))
			{
				zero.x++;
			}
			if (Input.GetKey(KeyCode.A))
			{
				zero.x--;
			}
			if (Input.GetKey(KeyCode.E))
			{
				num2++;
			}
			if (Input.GetKey(KeyCode.Q))
			{
				num2--;
			}
		}
		FEEJPOONKEC = zero;
		MKAOHNMNKNB = num2;
		FGDIBKMDHNC = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
		HFBCNNHMJPF = (Input.GetKey(KeyCode.Equals) ? 1f : 0f) + (Input.GetKey(KeyCode.Minus) ? (-1f) : 0f);
		ILPLGLMEJMK = 0f;
		if (runtimeCharacterTimelineTestUIManager == null || !runtimeCharacterTimelineTestUIManager.MIJIPBGMMOP(ABKDEKFECPD))
		{
			float axis = Input.GetAxis("Mouse ScrollWheel");
			if (Mathf.Abs(axis) > 0.0001f)
			{
				ILPLGLMEJMK = axis * 10f;
			}
		}
	}

	private void Update()
	{
		IEGNFDCEOOO();
		if (GCBMJAOPNKP && DENHODJFJEP == null)
		{
			FOLLEODFLLK();
		}
		KELOLNFNLPJ();
	}

	public void PHLDHOCJFFL(bool KBOGMOEDEGL)
	{
		NKCOHGCINME(KBOGMOEDEGL);
	}

	private static bool NDFMKBHFECJ()
	{
		GameRoot gameRoot = GameRoot.Instance;
		if (gameRoot != null)
		{
			return gameRoot.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile;
		}
		return false;
	}

	private void IEGNFDCEOOO()
	{
		bool flag = NDFMKBHFECJ();
		if (OBHLODGAPAL && flag == MHEAAHIEFEK)
		{
			return;
		}
		OBHLODGAPAL = true;
		MHEAAHIEFEK = flag;
		if (NKCOHGCINME(flag))
		{
			RuntimeCharacterTimelineTestUIManager runtimeCharacterTimelineTestUIManager = RuntimeCharacterTimelineTestUIManager.IMEHFOJFKKB;
			if (runtimeCharacterTimelineTestUIManager != null)
			{
				runtimeCharacterTimelineTestUIManager.CKKEDGJOEAF();
			}
		}
	}

	public void NKNEIOMHCII()
	{
		IEGNFDCEOOO();
		GameRoot gameRoot = GameRoot.Instance;
		LoggerHelper.Info($"[TestInput] setup touchMode={GCBMJAOPNKP} " + "adapterPlatform=" + ((gameRoot != null) ? gameRoot.AdapterPlatform.ToString() : "null"));
	}

	private bool NKCOHGCINME(bool KBOGMOEDEGL)
	{
		if (GCBMJAOPNKP == KBOGMOEDEGL)
		{
			return false;
		}
		GCBMJAOPNKP = KBOGMOEDEGL;
		if (GCBMJAOPNKP)
		{
			FOLLEODFLLK();
		}
		else
		{
			KPHJDCHOFPA();
		}
		return true;
	}

	private void OnDestroy()
	{
		if (IMEHFOJFKKB == this)
		{
			IMEHFOJFKKB = null;
		}
	}

	private void Awake()
	{
		IMEHFOJFKKB = this;
	}

	private void FOLLEODFLLK()
	{
		if (!(DENHODJFJEP != null))
		{
			RuntimeCharacterTimelineTestUIManager runtimeCharacterTimelineTestUIManager = RuntimeCharacterTimelineTestUIManager.IMEHFOJFKKB;
			if (runtimeCharacterTimelineTestUIManager == null || runtimeCharacterTimelineTestUIManager.PGIHJCOCDNN == null)
			{
				LoggerHelper.Error("[TestInput] UI 还没起来，触屏控件建不了（下一帧再试）");
				return;
			}
			DENHODJFJEP = RuntimeCharacterTimelineTestTouchControls.LCDPGLOIAGK(runtimeCharacterTimelineTestUIManager.PGIHJCOCDNN);
			LoggerHelper.Info("[TestInput] 触屏控件已生成");
		}
	}

	private void JIFJGADKLOJ()
	{
		bool flag = POHFGGMNJJI;
		bool flag2 = Input.GetMouseButton(0);
		Vector2 iMBDBDFDNLH = Input.mousePosition;
		int touchCount = Input.touchCount;
		if (touchCount > 0)
		{
			RuntimeCharacterTimelineTestUIManager runtimeCharacterTimelineTestUIManager = RuntimeCharacterTimelineTestUIManager.IMEHFOJFKKB;
			flag2 = false;
			for (int i = 0; i < touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled && (!(runtimeCharacterTimelineTestUIManager != null) || !runtimeCharacterTimelineTestUIManager.MIJIPBGMMOP(touch.position)))
				{
					flag2 = true;
					iMBDBDFDNLH = touch.position;
					break;
				}
			}
		}
		POHFGGMNJJI = flag2;
		ABKDEKFECPD = iMBDBDFDNLH;
		BHNGFOKMCNL = flag2 && !flag;
		GMKILIBLLHF = !flag2 & flag;
	}

	public RuntimeCharacterTimelineTestInputManager()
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
