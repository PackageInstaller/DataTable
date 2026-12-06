using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.HarmonicMotion;

public sealed class CubismHarmonicMotionController : MonoBehaviour, KKAGGKILCDO
{
	private const int MDDAONHNJCO = 1;

	[SerializeField]
	public BCECNHDJHND BlendMode = BCECNHDJHND.Additive;

	[SerializeField]
	public float[] ChannelTimescales;

	[CompilerGenerated]
	private CubismHarmonicMotionParameter[] HBHGAGKIGFE__BackingField;

	[CompilerGenerated]
	private CubismParameter[] JEDHELAJPGE__BackingField;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	private CubismHarmonicMotionParameter[] LBGJIAPKMDE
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

	public int FHLFFMNNOAP => GLLHDGPCJGC.JCACLOMPMAJ;

	public bool CHNIADMGAJM
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private void Reset()
	{
		ChannelTimescales = new float[1];
		for (int i = 0; i < 1; i++)
		{
			ChannelTimescales[i] = 1f;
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

	public void IFEOEGOLKAI()
	{
		if (enabled && LBGJIAPKMDE != null)
		{
			for (int i = 0; i < LBGJIAPKMDE.Length; i++)
			{
				LBGJIAPKMDE[i].PADJHECFOCO(ChannelTimescales);
				CCCPPFGIOOE[i].IFBDOENIFKO(BlendMode, LBGJIAPKMDE[i].NNANHFAGKBI());
			}
		}
	}

	public void OOBMAFNFHCM()
	{
		CubismModel cubismModel = this.EJMBEPBDDBH();
		Component[] oCFPBMHKNFO = cubismModel.BJMDHBMDEPI;
		LBGJIAPKMDE = oCFPBMHKNFO.EFAPEMFCKID<CubismHarmonicMotionParameter>();
		CCCPPFGIOOE = new CubismParameter[LBGJIAPKMDE.Length];
		for (int i = 0; i < LBGJIAPKMDE.Length; i++)
		{
			CCCPPFGIOOE[i] = LBGJIAPKMDE[i].GetComponent<CubismParameter>();
		}
		PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
	}
}
