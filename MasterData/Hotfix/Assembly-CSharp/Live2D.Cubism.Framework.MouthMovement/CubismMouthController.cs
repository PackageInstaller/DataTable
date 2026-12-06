using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.MouthMovement;

public sealed class CubismMouthController : MonoBehaviour, KKAGGKILCDO, MFIGAOFMPGC
{
	[SerializeField]
	public BCECNHDJHND BlendMode = BCECNHDJHND.Multiply;

	[Range(0f, 1f)]
	[SerializeField]
	public float MouthOpening = 1f;

	[CompilerGenerated]
	private CubismParameter[] JEDHELAJPGE__BackingField;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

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

	public int FHLFFMNNOAP => GLLHDGPCJGC.ILGKHKIIBEM;

	public bool CHNIADMGAJM
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public int MNNDECMOKMC => FHLFFMNNOAP;

	public void OAGPFHBGKLJ()
	{
	}

	public void IFEOEGOLKAI()
	{
		if (enabled && CCCPPFGIOOE != null)
		{
			if (MouthOpening > 1E-07f && MouthOpening < 0.9999999f)
			{
				Debug.Log(" MouseController mouseOpening  " + MouthOpening + " Name: " + gameObject.name);
			}
			CCCPPFGIOOE.IFBDOENIFKO(BlendMode, MouthOpening);
		}
	}

	private void LateUpdate()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB() && !PFPLDNCNEGB)
		{
			IFEOEGOLKAI();
		}
	}

	public void EADLCGFOODK()
	{
		if (enabled && CCCPPFGIOOE != null)
		{
			CCCPPFGIOOE.IFBDOENIFKO(BlendMode, MouthOpening);
		}
	}

	private void Start()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB())
		{
			OOBMAFNFHCM();
		}
	}

	public void BPHKHLIPFPP()
	{
		if (enabled && CCCPPFGIOOE == null)
		{
			OOBMAFNFHCM();
		}
	}

	public void OOBMAFNFHCM()
	{
		CubismModel cubismModel = this.EJMBEPBDDBH();
		if (!(cubismModel == null))
		{
			Component[] oCFPBMHKNFO = cubismModel.BJMDHBMDEPI;
			CubismMouthParameter[] array = oCFPBMHKNFO.EFAPEMFCKID<CubismMouthParameter>();
			CCCPPFGIOOE = new CubismParameter[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				CCCPPFGIOOE[i] = array[i].GetComponent<CubismParameter>();
			}
			PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
		}
	}
}
