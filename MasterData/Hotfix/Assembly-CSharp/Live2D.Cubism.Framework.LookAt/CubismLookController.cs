using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.LookAt;

public sealed class CubismLookController : MonoBehaviour, KKAGGKILCDO
{
	[SerializeField]
	public BCECNHDJHND BlendMode = BCECNHDJHND.Additive;

	[HideInInspector]
	[SerializeField]
	private Object _target;

	private FNFIAEBBMDK AMEMKHBNLFJ;

	public Transform Center;

	public float Damping = 0.15f;

	[CompilerGenerated]
	private CubismLookParameter[] HBHGAGKIGFE__BackingField;

	[CompilerGenerated]
	private CubismParameter[] JEDHELAJPGE__BackingField;

	[CompilerGenerated]
	private Vector3 OIJJMABIMBG__BackingField;

	[CompilerGenerated]
	private Vector3 AMGGDAGBAPI__BackingField;

	private Vector3 IDBCFPDCLBF;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	public Object KKGEHCPMFDC
	{
		get
		{
			return _target;
		}
		set
		{
			_target = value.JAGOHOALAKM<FNFIAEBBMDK>();
		}
	}

	private FNFIAEBBMDK IIMGGMCFGGM
	{
		get
		{
			if (AMEMKHBNLFJ == null)
			{
				AMEMKHBNLFJ = KKGEHCPMFDC.NMHHGLIINFJ<FNFIAEBBMDK>();
			}
			return AMEMKHBNLFJ;
		}
	}

	private CubismLookParameter[] LBGJIAPKMDE
	{
		[CompilerGenerated]
		get
		{
			return HBHGAGKIGFE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HBHGAGKIGFE__BackingField = value;
		}
	}

	private CubismParameter[] CCCPPFGIOOE
	{
		[CompilerGenerated]
		get
		{
			return JEDHELAJPGE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JEDHELAJPGE__BackingField = value;
		}
	}

	private Vector3 NJAAKPKBECJ
	{
		[CompilerGenerated]
		get
		{
			return OIJJMABIMBG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OIJJMABIMBG__BackingField = value;
		}
	}

	private Vector3 OOPMDNOOEIB
	{
		[CompilerGenerated]
		get
		{
			return AMGGDAGBAPI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AMGGDAGBAPI__BackingField = value;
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

	public int FHLFFMNNOAP => GLLHDGPCJGC.KPAAPGKJIPM;

	public bool CHNIADMGAJM
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private void LateUpdate()
	{
		if (!PFPLDNCNEGB)
		{
			IFEOEGOLKAI();
		}
	}

	public void IFEOEGOLKAI()
	{
		if (!enabled || CCCPPFGIOOE == null)
		{
			return;
		}
		FNFIAEBBMDK fNFIAEBBMDK = IIMGGMCFGGM;
		if (fNFIAEBBMDK != null && fNFIAEBBMDK.JMPMDLNJKKJ())
		{
			Vector3 vector = NJAAKPKBECJ;
			OOPMDNOOEIB = transform.InverseTransformPoint(fNFIAEBBMDK.DIGBPALPCIE()) - Center.localPosition;
			if (vector != OOPMDNOOEIB)
			{
				vector = Vector3.SmoothDamp(vector, OOPMDNOOEIB, ref IDBCFPDCLBF, Damping);
			}
			for (int i = 0; i < CCCPPFGIOOE.Length; i++)
			{
				CCCPPFGIOOE[i].IFBDOENIFKO(BlendMode, LBGJIAPKMDE[i].MIDKEMCMNKA(vector));
			}
			NJAAKPKBECJ = vector;
		}
	}

	public void OOBMAFNFHCM()
	{
		CubismModel cubismModel = this.EJMBEPBDDBH();
		Component[] oCFPBMHKNFO = cubismModel.BJMDHBMDEPI;
		LBGJIAPKMDE = oCFPBMHKNFO.EFAPEMFCKID<CubismLookParameter>();
		CCCPPFGIOOE = new CubismParameter[LBGJIAPKMDE.Length];
		for (int i = 0; i < LBGJIAPKMDE.Length; i++)
		{
			CCCPPFGIOOE[i] = LBGJIAPKMDE[i].GetComponent<CubismParameter>();
		}
		PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
	}

	private void Start()
	{
		if (Center == null)
		{
			Center = transform;
		}
		OOBMAFNFHCM();
	}
}
