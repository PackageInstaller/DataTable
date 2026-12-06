using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using Live2D.Cubism.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed class HAMGIGFGFCN
{
	[CompilerGenerated]
	private MaterialPropertyBlock OFNGAOOLNGB__BackingField;

	[CompilerGenerated]
	private CubismRenderer DAPODLLNDEN__BackingField;

	[CompilerGenerated]
	private Material HIGHDJJIPLP__BackingField;

	[CompilerGenerated]
	private Material GAIOIDFFFAM__BackingField;

	[CompilerGenerated]
	private bool NGPKPPCPLEO__BackingField;

	private MaterialPropertyBlock DFCEOLBMKIN
	{
		[CompilerGenerated]
		get
		{
			return OFNGAOOLNGB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OFNGAOOLNGB__BackingField = value;
		}
	}

	private CubismRenderer EFENONDNNCK
	{
		[CompilerGenerated]
		get
		{
			return DAPODLLNDEN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DAPODLLNDEN__BackingField = value;
		}
	}

	private Material PBDBCKGMOGM
	{
		[CompilerGenerated]
		get
		{
			return HIGHDJJIPLP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HIGHDJJIPLP__BackingField = value;
		}
	}

	private Material LHBAJPMJNND
	{
		[CompilerGenerated]
		get
		{
			return GAIOIDFFFAM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GAIOIDFFFAM__BackingField = value;
		}
	}

	private bool BCFGGAKHJKF
	{
		[CompilerGenerated]
		get
		{
			return NGPKPPCPLEO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NGPKPPCPLEO__BackingField = value;
		}
	}

	internal Bounds IODJGIHKCEP => EFENONDNNCK.CKLOPAMBPEE.bounds;

	internal HAMGIGFGFCN ECJJLNGFKAL(CBKOCBNOIIN IMBDBDFDNLH)
	{
		DFCEOLBMKIN.SetVector("cubism_MaskTile", CBKOCBNOIIN.MEKONCAOKFG(IMBDBDFDNLH));
		return this;
	}

	internal HAMGIGFGFCN FPKMHKKHJNA(CubismRenderer IMBDBDFDNLH)
	{
		EFENONDNNCK = IMBDBDFDNLH;
		BCFGGAKHJKF = !EFENONDNNCK.gameObject.GetComponent<CubismDrawable>().NFIBKKDNIBK;
		return this;
	}

	internal HAMGIGFGFCN OIKDFAGJAFA(GDBFHOCGFDP IMBDBDFDNLH)
	{
		DFCEOLBMKIN.SetVector("cubism_MaskTransform", GDBFHOCGFDP.MEKONCAOKFG(IMBDBDFDNLH));
		return this;
	}

	public HAMGIGFGFCN()
	{
		DFCEOLBMKIN = new MaterialPropertyBlock();
		if (Application.isPlaying)
		{
			if (AdvEngineController.IMEHFOJFKKB == null)
			{
				PBDBCKGMOGM = IPNENNFONDO.OFEIFPEDEIF;
				LHBAJPMJNND = IPNENNFONDO.GAHBILPMNFJ;
			}
			else
			{
				PBDBCKGMOGM = AdvEngineController.IMEHFOJFKKB.EDPHPKPNMKK;
				LHBAJPMJNND = AdvEngineController.IMEHFOJFKKB.FMLIMIIDNLP;
			}
		}
		else
		{
			PBDBCKGMOGM = IPNENNFONDO.OFEIFPEDEIF;
			LHBAJPMJNND = IPNENNFONDO.GAHBILPMNFJ;
		}
	}

	internal void KNBGDEAFGPH(CommandBuffer EJAPKFKLGAL)
	{
		Texture2D value = EFENONDNNCK.LIOBPLBCILC;
		Mesh mesh = EFENONDNNCK.CKLOPAMBPEE;
		DFCEOLBMKIN.SetTexture("_MainTex", value);
		EJAPKFKLGAL.DrawMesh(mesh, Matrix4x4.identity, BCFGGAKHJKF ? LHBAJPMJNND : PBDBCKGMOGM, 0, 0, DFCEOLBMKIN);
	}
}
