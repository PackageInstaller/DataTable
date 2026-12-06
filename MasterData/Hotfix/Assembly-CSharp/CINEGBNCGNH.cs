using System;
using System.Runtime.CompilerServices;
using CustomLive2d;
using UnityEngine;
using UnityEngine.Rendering;

public class CINEGBNCGNH
{
	[CompilerGenerated]
	private MaterialPropertyBlock OFNGAOOLNGB__BackingField;

	[CompilerGenerated]
	private CustomLive2dRender DAPODLLNDEN__BackingField;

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

	private CustomLive2dRender EFENONDNNCK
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

	internal void KNBGDEAFGPH(CommandBuffer EJAPKFKLGAL)
	{
		Texture2D value = EFENONDNNCK.LIOBPLBCILC;
		Mesh mesh = EFENONDNNCK.CKLOPAMBPEE;
		DFCEOLBMKIN.SetTexture("_MainTex", value);
		EJAPKFKLGAL.DrawMesh(mesh, Matrix4x4.identity, BCFGGAKHJKF ? LHBAJPMJNND : PBDBCKGMOGM, 0, 0, DFCEOLBMKIN);
	}

	public CINEGBNCGNH()
	{
		DFCEOLBMKIN = new MaterialPropertyBlock();
		PBDBCKGMOGM = global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().EDPHPKPNMKK;
		LHBAJPMJNND = global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().FMLIMIIDNLP;
		if (PBDBCKGMOGM == null)
		{
			Console.WriteLine(value: false);
		}
		if (LHBAJPMJNND == null)
		{
			Console.WriteLine(value: false);
		}
	}

	internal CINEGBNCGNH ECJJLNGFKAL(BLGNPFKCDEM IMBDBDFDNLH)
	{
		DFCEOLBMKIN.SetVector("cubism_MaskTile", BLGNPFKCDEM.MEKONCAOKFG(IMBDBDFDNLH));
		return this;
	}

	internal CINEGBNCGNH FPKMHKKHJNA(CustomLive2dRender IMBDBDFDNLH)
	{
		EFENONDNNCK = IMBDBDFDNLH;
		BCFGGAKHJKF = !EFENONDNNCK.gameObject.GetComponent<CustomLive2dDrawable>().IsDoubleSided;
		return this;
	}

	internal CINEGBNCGNH OIKDFAGJAFA(HFLHONHCIPM IMBDBDFDNLH)
	{
		DFCEOLBMKIN.SetVector("cubism_MaskTransform", HFLHONHCIPM.MEKONCAOKFG(IMBDBDFDNLH));
		return this;
	}
}
