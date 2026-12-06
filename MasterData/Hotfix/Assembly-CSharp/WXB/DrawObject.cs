using System.Runtime.CompilerServices;
using UnityEngine;

namespace WXB;

[RequireComponent(typeof(RectTransform))]
[ExecuteInEditMode]
[RequireComponent(typeof(CanvasRenderer))]
public class DrawObject : MonoBehaviour, DAAJIIMIKPN
{
	[CompilerGenerated]
	private RectTransform FJJFLCGMNPF__BackingField;

	[CompilerGenerated]
	private long PJJOHKPAOLP__BackingField;

	[CompilerGenerated]
	private CanvasRenderer ICFFGBHDBMG__BackingField;

	private Material BGIMEOIEOCB;

	private Texture PLBOPFCCHDN;

	public RectTransform AJCPPGBMDJO
	{
		[CompilerGenerated]
		get
		{
			return FJJFLCGMNPF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FJJFLCGMNPF__BackingField = value;
		}
	}

	public virtual LHMINFJNPFI PAPJDGEPNMB
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public virtual long JJHIEGJDPCP
	{
		[CompilerGenerated]
		get
		{
			return PJJOHKPAOLP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PJJOHKPAOLP__BackingField = value;
		}
	}

	public CanvasRenderer JEOODHBBIFA
	{
		[CompilerGenerated]
		get
		{
			return ICFFGBHDBMG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ICFFGBHDBMG__BackingField = value;
		}
	}

	public Material LDOHCJGIJIK
	{
		get
		{
			return BGIMEOIEOCB;
		}
		set
		{
			BGIMEOIEOCB = value;
		}
	}

	public Texture AOADCNPBNJH
	{
		get
		{
			return PLBOPFCCHDN;
		}
		set
		{
			PLBOPFCCHDN = value;
		}
	}

	public void CLCJHIAAIOG(Rect JDNGIDONNBB, bool PFLKAJKPOMF)
	{
		if (PFLKAJKPOMF)
		{
			JEOODHBBIFA.EnableRectClipping(JDNGIDONNBB);
		}
		else
		{
			JEOODHBBIFA.DisableRectClipping();
		}
	}

	public void FMDELILNLAE(Mesh MALABJEAKIP)
	{
		JEOODHBBIFA.SetMesh(MALABJEAKIP);
	}

	public virtual void FPIHNPKDHGP(Material DJJEAPHOLIM)
	{
		JEOODHBBIFA.materialCount = 1;
		JEOODHBBIFA.SetMaterial(DJJEAPHOLIM, 0);
		JEOODHBBIFA.SetTexture(PLBOPFCCHDN);
	}

	protected void Awake()
	{
		JEOODHBBIFA = GetComponent<CanvasRenderer>();
		AJCPPGBMDJO = GetComponent<RectTransform>();
		LPGHBBNLIFA();
	}

	protected void Start()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0007: stloc 3 (out-of-bounds)*/;
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_0008: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public void GEGMMJHKJMP()
	{
		CKPHOEBPNLN.BGEOHDGJPOC(gameObject);
	}

	public DrawObject()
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

	protected virtual void LPGHBBNLIFA()
	{
	}

	public void FAGHHFMMNLH()
	{
		enabled = true;
		LDAPGFBOLKG(Vector2.zero);
	}

	protected virtual void OnDisable()
	{
		if (!(JEOODHBBIFA == null))
		{
			JEOODHBBIFA.Clear();
		}
	}

	protected void OnEnable()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0007: stloc 3 (out-of-bounds)*/;
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_0008: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	protected void LDAPGFBOLKG(Vector2 MKEMAJFGGCH)
	{
		CKPHOEBPNLN.LDAPGFBOLKG(AJCPPGBMDJO, MKEMAJFGGCH);
	}

	protected virtual void OnTransformParentChanged()
	{
		if (isActiveAndEnabled)
		{
			LDAPGFBOLKG(Vector2.zero);
		}
	}

	public virtual void GCOIBHGFMOC()
	{
		BGIMEOIEOCB = null;
		PLBOPFCCHDN = null;
		JJHIEGJDPCP = 0L;
		if (JEOODHBBIFA != null)
		{
			JEOODHBBIFA.Clear();
		}
	}

	public virtual void GKBDMBHOAFP(float PHLIBECGKMO)
	{
	}
}
