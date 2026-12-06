using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace WXB;

[ExecuteInEditMode]
public class ISpriteDraw : EffectDrawObjec, ICanvasElement
{
	private List<IFLMDLMAIIO> JPCDKDEOKMG = new List<IFLMDLMAIIO>();

	private bool KCICHNHNIBB;

	private bool BAJANGADKEA;

	public override LHMINFJNPFI PAPJDGEPNMB => LHMINFJNPFI.ISprite;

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

	public override void GKBDMBHOAFP(float PHLIBECGKMO)
	{
		base.GKBDMBHOAFP(PHLIBECGKMO);
		if (LCGJFDMPDGC())
		{
			CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
		}
	}

	private void MOFPHGPGKND()
	{
		foreach (IFLMDLMAIIO item in JPCDKDEOKMG)
		{
			item.IFECOKPIPNB.EGFHCKOEIMD();
		}
		JPCDKDEOKMG.Clear();
	}

	public void Rebuild(CanvasUpdate DHCOOKIDKMA)
	{
		if (DHCOOKIDKMA != CanvasUpdate.PreRender)
		{
			return;
		}
		BAJANGADKEA = false;
		if (JPCDKDEOKMG == null || JPCDKDEOKMG.Count == 0)
		{
			return;
		}
		VertexHelper vertexHelper = CKPHOEBPNLN.JJDLGHJLFBJ;
		vertexHelper.Clear();
		Sprite sprite = null;
		for (int i = 0; i < JPCDKDEOKMG.Count; i++)
		{
			IFLMDLMAIIO iFLMDLMAIIO;
			sprite = (iFLMDLMAIIO = JPCDKDEOKMG.get_Item(i)).IFECOKPIPNB.GMBACJEEACH();
			if (sprite == null)
			{
				iFLMDLMAIIO.PIKMELFJMGI = false;
				BAJANGADKEA = true;
			}
			else
			{
				iFLMDLMAIIO.PIKMELFJMGI = true;
				Vector4 outerUV = DataUtility.GetOuterUV(sprite);
				iFLMDLMAIIO.CFMCIMDBIND(vertexHelper, outerUV);
			}
		}
		if (!(sprite == null))
		{
			Mesh mesh = SymbolText.OBDPHKMCGED;
			vertexHelper.FillMesh(mesh);
			JEOODHBBIFA.SetMesh(mesh);
			JEOODHBBIFA.SetTexture(sprite.texture);
		}
	}

	private bool LCGJFDMPDGC()
	{
		if (KCICHNHNIBB)
		{
			KCICHNHNIBB = false;
			return true;
		}
		if (!BAJANGADKEA)
		{
			return false;
		}
		for (int i = 0; i < JPCDKDEOKMG.Count; i++)
		{
			IFLMDLMAIIO iFLMDLMAIIO = JPCDKDEOKMG.get_Item(i);
			if (!iFLMDLMAIIO.PIKMELFJMGI && !(iFLMDLMAIIO.IFECOKPIPNB.GMBACJEEACH() == null))
			{
				return true;
			}
		}
		return false;
	}

	private void OnDestroy()
	{
		MOFPHGPGKND();
	}

	public void LDLOOKIHCMO(HFMKEFCNACE IFECOKPIPNB, Vector2 GFHFCBKAKOG, float FGCMPAFPBJP, float KLCPEBDGJAM, Color DEMILDDLMBN)
	{
		IFECOKPIPNB.DDKJHBAGJNB();
		JPCDKDEOKMG.Add(new IFLMDLMAIIO
		{
			IFECOKPIPNB = IFECOKPIPNB,
			GFHFCBKAKOG = GFHFCBKAKOG,
			DEMILDDLMBN = DEMILDDLMBN,
			FGCMPAFPBJP = FGCMPAFPBJP,
			KLCPEBDGJAM = KLCPEBDGJAM
		});
		KCICHNHNIBB = true;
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

	public void LayoutComplete()
	{
	}

	public void GraphicUpdateComplete()
	{
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		MOFPHGPGKND();
	}
}
