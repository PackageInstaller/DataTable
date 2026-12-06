using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI._3DModel.FacilityBarrack.FacilityBarrackModelInteract;
using UnityEngine;

public class BarrackHelper : MonoBehaviour
{
	[CompilerGenerated]
	private static BarrackCameraManager KCOCKPLENJH__BackingField;

	[CompilerGenerated]
	private static BarrackTimelineManager LHNNLILHGNK__BackingField;

	[CompilerGenerated]
	private static FacilityBarrackModelInteractManager EDAEKLDEMHA__BackingField;

	[CompilerGenerated]
	private static KPAPOJAFCEN DEGFIBCCMMB__BackingField;

	[CompilerGenerated]
	private static PLDJEJPNAMB KDOOIEODHEK__BackingField;

	[CompilerGenerated]
	private static BarrackTransparentObjManager EMKFEHHEIFM__BackingField;

	[CompilerGenerated]
	private static BarrackHelper DHBKPJJECND__BackingField;

	public static BarrackCameraManager JPLAOKPLEJF
	{
		[CompilerGenerated]
		get
		{
			return KCOCKPLENJH__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KCOCKPLENJH__BackingField = value;
		}
	}

	public static BarrackTimelineManager NKMDEEJLBJH
	{
		[CompilerGenerated]
		get
		{
			return LHNNLILHGNK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LHNNLILHGNK__BackingField = value;
		}
	}

	public static FacilityBarrackModelInteractManager JPDJAOLLJPE
	{
		[CompilerGenerated]
		get
		{
			return EDAEKLDEMHA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EDAEKLDEMHA__BackingField = value;
		}
	}

	public static KPAPOJAFCEN JNODPEICECO
	{
		[CompilerGenerated]
		get
		{
			return DEGFIBCCMMB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DEGFIBCCMMB__BackingField = value;
		}
	}

	public static PLDJEJPNAMB GMOEDEAPDJM
	{
		[CompilerGenerated]
		get
		{
			return KDOOIEODHEK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KDOOIEODHEK__BackingField = value;
		}
	}

	public static BarrackTransparentObjManager IMGMOKJAGLF
	{
		[CompilerGenerated]
		get
		{
			return EMKFEHHEIFM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EMKFEHHEIFM__BackingField = value;
		}
	}

	public static BarrackHelper IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public static bool ODMHHGPNDJD
	{
		get
		{
			if (GMOEDEAPDJM == null)
			{
				return false;
			}
			return GMOEDEAPDJM.NFPCBJLKFBL;
		}
	}

	public BarrackHelper()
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

	public virtual void Awake()
	{
		JPLAOKPLEJF = DCIFEIOGPOC<BarrackCameraManager>();
		NKMDEEJLBJH = DCIFEIOGPOC<BarrackTimelineManager>();
		JPDJAOLLJPE = DCIFEIOGPOC<FacilityBarrackModelInteractManager>();
		IMGMOKJAGLF = DCIFEIOGPOC<BarrackTransparentObjManager>();
		JNODPEICECO = Singleton<KPAPOJAFCEN>.Instance;
		GMOEDEAPDJM = Singleton<FBMILMFLJFI>.Instance.MLNJEAJPHAM();
		JNODPEICECO.LPGHBBNLIFA();
		IMEHFOJFKKB = this;
	}

	private void OnDestroy()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xF2*/;
	}

	public void GCOIBHGFMOC()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xF2*/;
	}

	protected T DCIFEIOGPOC<T>() where T : BarrackManagerBase
	{
		T val = new GameObject(typeof(T).Name).AddComponent<T>();
		val.transform.SetParent(transform);
		return val;
	}
}
