using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework;

public sealed class CubismEyeBlinkController : MonoBehaviour, KKAGGKILCDO, MFIGAOFMPGC
{
	[SerializeField]
	public BCECNHDJHND BlendMode = BCECNHDJHND.Multiply;

	[SerializeField]
	[Range(0f, 1f)]
	public float EyeOpening = 1f;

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

	public int FHLFFMNNOAP => GLLHDGPCJGC.LIKNBGIJGDJ;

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
		if (CCCPPFGIOOE == null)
		{
			OOBMAFNFHCM();
		}
	}

	private void Start()
	{
		OOBMAFNFHCM();
	}

	private void LateUpdate()
	{
		if (!PFPLDNCNEGB)
		{
			IFEOEGOLKAI();
		}
	}

	public void EADLCGFOODK()
	{
		if (!enabled || CCCPPFGIOOE == null)
		{
			return;
		}
		if (BlendMode == BCECNHDJHND.Multiply)
		{
			CubismParameter[] array = CCCPPFGIOOE;
			foreach (CubismParameter cubismParameter in array)
			{
				if (cubismParameter.Value == 0f)
				{
					cubismParameter.Value = 0.0001f;
				}
			}
		}
		CCCPPFGIOOE.IFBDOENIFKO(BlendMode, EyeOpening);
	}

	public void IFEOEGOLKAI()
	{
		if (enabled && CCCPPFGIOOE != null)
		{
			CCCPPFGIOOE.IFBDOENIFKO(BlendMode, EyeOpening);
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
			CubismEyeBlinkParameter[] array = oCFPBMHKNFO.EFAPEMFCKID<CubismEyeBlinkParameter>();
			CCCPPFGIOOE = new CubismParameter[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				CCCPPFGIOOE[i] = array[i].GetComponent<CubismParameter>();
			}
			PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
		}
	}
}
