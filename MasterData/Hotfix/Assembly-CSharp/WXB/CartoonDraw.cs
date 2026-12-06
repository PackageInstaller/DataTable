using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace WXB;

[ExecuteInEditMode]
public class CartoonDraw : EffectDrawObjec, ICanvasElement
{
	[CompilerGenerated]
	private Cartoon OMFODNNIBPD__BackingField;

	private int PMKGCFCADPO = -1;

	private float LKJJLMFBMFP;

	private List<DAIKOABFMKG> JPCDKDEOKMG = new List<DAIKOABFMKG>();

	private bool HBJBMCCCJFP;

	public override LHMINFJNPFI PAPJDGEPNMB
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public Cartoon LMFONGIMFON
	{
		[CompilerGenerated]
		get
		{
			return OMFODNNIBPD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OMFODNNIBPD__BackingField = value;
		}
	}

	public bool FGMLFAAAKPB
	{
		get
		{
			return HFOENGHCOMO(0);
		}
		set
		{
			OLLKGLEHOLM<DKMECHGPJBH>(0, value);
		}
	}

	public bool GIEAIEKBBDE
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = -115;
			/*Error near IL_0004: stloc 0 (out-of-bounds)*/;
			if ((int)/*Error near IL_0006: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		}
		set
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0009: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public void LayoutComplete()
	{
	}

	public void LDLOOKIHCMO(Vector2 GFHFCBKAKOG, float FGCMPAFPBJP, float KLCPEBDGJAM, Color DEMILDDLMBN)
	{
		DAIKOABFMKG dAIKOABFMKG = global::JCEKMGPHHEN<DAIKOABFMKG>.GMBACJEEACH();
		dAIKOABFMKG.GFHFCBKAKOG = GFHFCBKAKOG;
		dAIKOABFMKG.DEMILDDLMBN = DEMILDDLMBN;
		dAIKOABFMKG.FGCMPAFPBJP = FGCMPAFPBJP;
		dAIKOABFMKG.KLCPEBDGJAM = KLCPEBDGJAM;
		JPCDKDEOKMG.Add(dAIKOABFMKG);
	}

	public void Rebuild(CanvasUpdate DHCOOKIDKMA)
	{
		if (DHCOOKIDKMA != CanvasUpdate.PreRender || JPCDKDEOKMG == null)
		{
			return;
		}
		if (PMKGCFCADPO < 0)
		{
			PMKGCFCADPO = 0;
		}
		Sprite sprite = LMFONGIMFON.frames[PMKGCFCADPO].IFECOKPIPNB.GMBACJEEACH();
		if (sprite == null)
		{
			HBJBMCCCJFP = true;
			return;
		}
		HBJBMCCCJFP = false;
		Vector4 outerUV = DataUtility.GetOuterUV(sprite);
		VertexHelper vertexHelper = CKPHOEBPNLN.JJDLGHJLFBJ;
		vertexHelper.Clear();
		for (int i = 0; i < JPCDKDEOKMG.Count; i++)
		{
			JPCDKDEOKMG.get_Item(i).CFMCIMDBIND(vertexHelper, outerUV);
		}
		Mesh mesh = SymbolText.OBDPHKMCGED;
		vertexHelper.FillMesh(mesh);
		JEOODHBBIFA.SetMesh(mesh);
		JEOODHBBIFA.SetTexture(sprite.texture);
	}

	public override void GKBDMBHOAFP(float PHLIBECGKMO)
	{
		base.GKBDMBHOAFP(PHLIBECGKMO);
		int pMKGCFCADPO = PMKGCFCADPO;
		HKALPCLIECL(PHLIBECGKMO);
		if (pMKGCFCADPO != PMKGCFCADPO || (HBJBMCCCJFP && LMFONGIMFON.frames[pMKGCFCADPO].IFECOKPIPNB.GMBACJEEACH() != null))
		{
			CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		global::JCEKMGPHHEN<DAIKOABFMKG>.NBFPIDFMGGD(JPCDKDEOKMG);
		PMKGCFCADPO = -1;
	}

	private void HKALPCLIECL(float PHLIBECGKMO)
	{
		if (PMKGCFCADPO < 0)
		{
			PMKGCFCADPO = 0;
		}
		LKJJLMFBMFP += Mathf.Min(1f, PHLIBECGKMO);
		Cartoon.CEMOLCPFEEO[] frames = LMFONGIMFON.frames;
		Cartoon.CEMOLCPFEEO cEMOLCPFEEO = frames[PMKGCFCADPO];
		while (LKJJLMFBMFP >= cEMOLCPFEEO.LDFDKFBCNIF)
		{
			LKJJLMFBMFP -= cEMOLCPFEEO.LDFDKFBCNIF;
			if (++PMKGCFCADPO >= LMFONGIMFON.frames.Length)
			{
				PMKGCFCADPO = 0;
			}
			cEMOLCPFEEO = frames[PMKGCFCADPO];
		}
	}

	public bool IsDestroyed()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void GraphicUpdateComplete()
	{
	}
}
