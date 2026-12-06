using System.Runtime.CompilerServices;
using CommonFrameWork;
using Framework.Utils;
using UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;
using UnityEngine;

public class LoungeHelper : MonoBehaviour
{
	[CompilerGenerated]
	private static LoungeFreeCameraControllerNew GGPLFEAKIHC__BackingField;

	[CompilerGenerated]
	private static LoungeTransparentObjManager EMKFEHHEIFM__BackingField;

	[CompilerGenerated]
	private static FacilityLoungeModelInteractManager EDAEKLDEMHA__BackingField;

	[CompilerGenerated]
	private static DitherSetting CFLKOEFLBDM__BackingField;

	[CompilerGenerated]
	private static LoungeTimelineTransition DPLDPAOHCAG__BackingField;

	[CompilerGenerated]
	private static IMKEPHDNLPG DEGFIBCCMMB__BackingField;

	[CompilerGenerated]
	private static EFBEJOEMLPE KDOOIEODHEK__BackingField;

	[CompilerGenerated]
	private static LoungeHelper DHBKPJJECND__BackingField;

	public static LoungeFreeCameraControllerNew OKCIGDAPKMO
	{
		[CompilerGenerated]
		get
		{
			return GGPLFEAKIHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGPLFEAKIHC__BackingField = value;
		}
	}

	public static LoungeTransparentObjManager IMGMOKJAGLF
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

	public static FacilityLoungeModelInteractManager JPDJAOLLJPE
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

	public static DitherSetting IEKDAMDCGIC
	{
		[CompilerGenerated]
		get
		{
			return CFLKOEFLBDM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CFLKOEFLBDM__BackingField = value;
		}
	}

	public static LoungeTimelineTransition KJACOMLENAM
	{
		[CompilerGenerated]
		get
		{
			return DPLDPAOHCAG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DPLDPAOHCAG__BackingField = value;
		}
	}

	public static IMKEPHDNLPG JNODPEICECO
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

	public static EFBEJOEMLPE GMOEDEAPDJM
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

	public static LoungeHelper IMEHFOJFKKB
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

	public static bool EIIHILKAKMG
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

	private T DCIFEIOGPOC<T>() where T : MonoBehaviour
	{
		T val = new GameObject(typeof(T).Name).AddComponent<T>();
		val.transform.SetParent(transform);
		return val;
	}

	public static void MPLBKIPOCNF()
	{
		if (KJACOMLENAM != null)
		{
			KJACOMLENAM.BDFHPABDAFO();
		}
	}

	public LoungeHelper()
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

	public static void ILNFNOGCAIG(bool DOPNDNCHIAB)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static bool IMGGHMOPCIE()
	{
		return OKCIGDAPKMO != null;
	}

	private void Awake()
	{
		OKCIGDAPKMO = DCIFEIOGPOC<LoungeFreeCameraControllerNew>();
		IMGMOKJAGLF = DCIFEIOGPOC<LoungeTransparentObjManager>();
		JPDJAOLLJPE = DCIFEIOGPOC<FacilityLoungeModelInteractManager>();
		IEKDAMDCGIC = JPDJAOLLJPE.GGIKAPJFCNL<DitherSetting>();
		KJACOMLENAM = DCIFEIOGPOC<LoungeTimelineTransition>();
		JNODPEICECO = Singleton<IMKEPHDNLPG>.Instance;
		GMOEDEAPDJM = Singleton<FBMILMFLJFI>.Instance.PMGKAGLNBOP();
		IMEHFOJFKKB = this;
	}
}
