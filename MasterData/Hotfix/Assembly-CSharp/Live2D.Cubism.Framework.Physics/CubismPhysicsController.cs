using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Physics;

[EPLJMNPEHFI]
public class CubismPhysicsController : MonoBehaviour, KKAGGKILCDO
{
	[SerializeField]
	private CubismPhysicsRig _rig;

	[CompilerGenerated]
	private CubismParameter[] IGMMCFMKNFP__BackingField;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	private CubismPhysicsRig GGEBJAFFHJC
	{
		get
		{
			return _rig;
		}
		set
		{
			_rig = value;
		}
	}

	public CubismParameter[] BJMDHBMDEPI
	{
		[CompilerGenerated]
		get
		{
			return IGMMCFMKNFP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGMMCFMKNFP__BackingField = value;
		}
	}

	[HideInInspector]
	public bool PFPLDNCNEGB
	{
		[CompilerGenerated]
		get
		{
			return PCIOIJKAEAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCIOIJKAEAN__BackingField = value;
		}
	}

	public int FHLFFMNNOAP => GLLHDGPCJGC.PLEONDDJDCK;

	public bool CHNIADMGAJM
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public CubismPhysicsController()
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

	public void Awake()
	{
		if (GGEBJAFFHJC != null)
		{
			GGEBJAFFHJC.Controller = this;
			for (int i = 0; i < GGEBJAFFHJC.SubRigs.Length; i++)
			{
				GGEBJAFFHJC.SubRigs[i].Rig = GGEBJAFFHJC;
			}
			BJMDHBMDEPI = this.EJMBEPBDDBH().BJMDHBMDEPI;
			GGEBJAFFHJC.NPDMGKJOMDO();
		}
	}

	public void IFEOEGOLKAI()
	{
		float pHLIBECGKMO = Time.deltaTime;
		if (NJNAFFIGIMA.GCLNMJGOJLL)
		{
			pHLIBECGKMO = Time.fixedDeltaTime;
		}
		GGEBJAFFHJC.NNANHFAGKBI(pHLIBECGKMO);
	}

	private void LateUpdate()
	{
		if (!PFPLDNCNEGB)
		{
			IFEOEGOLKAI();
		}
	}

	public void NPDMGKJOMDO(CubismPhysicsRig EEHIEJOBAEC)
	{
		GGEBJAFFHJC = EEHIEJOBAEC;
		Awake();
	}

	public void Start()
	{
		PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
	}
}
