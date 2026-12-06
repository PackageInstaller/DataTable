using UnityEngine;
using UnityEngine.UI;

namespace WXB;

[ExecuteInEditMode]
public class OutlineDraw : EffectDrawObjec, ICanvasElement
{
	private BMMGGFBGDNK PCCOADKMDPB;

	private float KAJDJECDIJM;

	private float NEOOPPGEANC;

	public override LHMINFJNPFI PAPJDGEPNMB
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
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

	public void GraphicUpdateComplete()
	{
	}

	public void LayoutComplete()
	{
	}

	public override void FPIHNPKDHGP(Material DJJEAPHOLIM)
	{
		base.FPIHNPKDHGP(DJJEAPHOLIM);
		AJCPPGBMDJO.SetAsLastSibling();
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

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		PCCOADKMDPB = null;
	}

	public void Rebuild(CanvasUpdate DHCOOKIDKMA)
	{
		if (PCCOADKMDPB != null && DHCOOKIDKMA == CanvasUpdate.PreRender)
		{
			float kAJDJECDIJM = KAJDJECDIJM;
			VertexHelper vertexHelper = CKPHOEBPNLN.JJDLGHJLFBJ;
			vertexHelper.Clear();
			PCCOADKMDPB.MNCDGGGKNPH(kAJDJECDIJM, vertexHelper);
			Mesh mesh = SymbolText.OBDPHKMCGED;
			vertexHelper.FillMesh(mesh);
			JEOODHBBIFA.SetMesh(mesh);
		}
	}

	public override void GKBDMBHOAFP(float PHLIBECGKMO)
	{
		base.GKBDMBHOAFP(PHLIBECGKMO);
		if (KAJDJECDIJM >= NEOOPPGEANC || PCCOADKMDPB == null)
		{
			return;
		}
		float num = KAJDJECDIJM;
		for (int i = 0; i < PCCOADKMDPB.CMEGDKFJNDL.Count; i++)
		{
			BMMGGFBGDNK.HGCIOOMLKMD hGCIOOMLKMD = PCCOADKMDPB.CMEGDKFJNDL.get_Item(i);
			if (num >= hGCIOOMLKMD.FGCMPAFPBJP)
			{
				num -= hGCIOOMLKMD.FGCMPAFPBJP;
				continue;
			}
			float num2 = (hGCIOOMLKMD.FGCMPAFPBJP - num) / (float)hGCIOOMLKMD.PACCBFMJEAA;
			if (num2 >= PHLIBECGKMO)
			{
				KAJDJECDIJM += PHLIBECGKMO * (float)hGCIOOMLKMD.PACCBFMJEAA;
				break;
			}
			KAJDJECDIJM += (float)hGCIOOMLKMD.PACCBFMJEAA * num2;
			PHLIBECGKMO -= num2;
			num -= (float)hGCIOOMLKMD.PACCBFMJEAA * num2;
		}
		CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
	}

	public void CPAPCLOMCNF(MJMJMNBGDBI OHGNCLJIIIE, Vector2 MDANKFBCFDK, float FGCMPAFPBJP, float KLCPEBDGJAM, Color DEMILDDLMBN, Vector2 GOKNMDIDKNB, int GMLNMKJCLGK)
	{
		if (PCCOADKMDPB == null)
		{
			PCCOADKMDPB = new BMMGGFBGDNK();
			NEOOPPGEANC = 0f;
			KAJDJECDIJM = 0f;
		}
		NEOOPPGEANC += FGCMPAFPBJP;
		PCCOADKMDPB.CMEGDKFJNDL.Add(new BMMGGFBGDNK.HGCIOOMLKMD
		{
			GFHFCBKAKOG = MDANKFBCFDK,
			FGCMPAFPBJP = FGCMPAFPBJP,
			KLCPEBDGJAM = KLCPEBDGJAM,
			DEMILDDLMBN = DEMILDDLMBN,
			GOKNMDIDKNB = GOKNMDIDKNB,
			NMHIDLMLBHE = OHGNCLJIIIE,
			PACCBFMJEAA = GMLNMKJCLGK
		});
	}
}
