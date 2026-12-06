using System.Runtime.CompilerServices;
using Cinemachine;
using DarkSpace;
using DynamicWorld;
using FogOfWarRenderer;
using GraphSettings;
using UnityEngine;

public class EGHLONDCKKO : PFBMJGNNMAN
{
	[CompilerGenerated]
	private DzFadeEffectConfig DEPBGMKLCNN__BackingField;

	public DzFadeEffectConfig MKJLCIPJOJB
	{
		[CompilerGenerated]
		get
		{
			return DEPBGMKLCNN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DEPBGMKLCNN__BackingField = value;
		}
	}

	public unsafe void DAFOBJKFBJG(bool IMBDBDFDNLH)
	{
		//IL_0002: Expected F8, but got I4
		*(double*)(nint)/*Error near IL_0002: Stack underflow*/ = 6.0;
		/*Error near IL_0002: Invalid calli metadata token*/;
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		DMAIBPDOCDD.KHNJGALMAJD?.NJLOFFMNKMH(GOFMHFCEKDM.SLG);
	}

	private DzFadeEffectConfig GNHBKEBAIKL()
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/EffectConfig/DzFadeEffectConfig.asset";
		return DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<DzFadeEffectConfig>(lJOKKHADJFE);
	}

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		DMAIBPDOCDD.KHNJGALMAJD?.NJLOFFMNKMH(GOFMHFCEKDM.DarkZone);
	}

	public void LLDIPIGKIMB(bool IMBDBDFDNLH)
	{
		if (FOWRenderer.IMEHFOJFKKB != null)
		{
			FOWRenderer.IMEHFOJFKKB.renderMiniMapFogOfWar = IMBDBDFDNLH;
		}
	}

	public bool OMENMOBFAGC()
	{
		if (FOWRenderer.IMEHFOJFKKB != null)
		{
			return FOWRenderer.IMEHFOJFKKB.GKAAKCPLECA;
		}
		return false;
	}

	public void BKEDNEKOCBJ(float KBAGFBEEOLP)
	{
		FOWRenderer fOWRenderer = DarkGameRoot.Ins.PostEffectRoot.AddComponent<FOWRenderer>();
		fOWRenderer.terrainSize = new Vector2(KBAGFBEEOLP, KBAGFBEEOLP);
		fOWRenderer.unitsPerPoint = 1f;
		fOWRenderer.terrainOriginPos = Vector2.zero;
		fOWRenderer.maskTexSize = new Vector2Int(50, 50);
		fOWRenderer.miniMapTexSize = new Vector2Int(100, 100);
		fOWRenderer.fullMapTexSize = new Vector2Int(256, 256);
	}

	public override void NICOKPIEMHN()
	{
		if (DynamicWorldPostEffectManager.IMEHFOJFKKB != null)
		{
			DynamicWorldPostEffectManager.IMEHFOJFKKB.GCOIBHGFMOC();
		}
	}

	public void MEPDEAMHDIB(bool IMBDBDFDNLH)
	{
		if (FOWRenderer.IMEHFOJFKKB != null)
		{
			FOWRenderer.IMEHFOJFKKB.renderSceneFogOfWar = IMBDBDFDNLH;
		}
	}

	public void FCDHDBACGBD()
	{
		MKJLCIPJOJB = GNHBKEBAIKL();
	}

	public override void GHPCAEGMIMN()
	{
		DarkGameRoot.Ins.PostEffectRoot.AddComponent<DynamicWorldPostEffectManager>();
		GameObject gameObject = NKKIJGDCLGA.NKAPEHMHMDB.gameObject;
		gameObject.AddComponent<CameraProfileData>();
		gameObject.AddComponent<CinemachineBrain>();
		gameObject.transform.position = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.NNIKPDKALCI;
	}

	public EGHLONDCKKO()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((short[])/*Error near IL_0004: Stack underflow*/)[0 - /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void FLEEKHBILKG()
	{
		DMAIBPDOCDD.KHNJGALMAJD.NJLOFFMNKMH(GOFMHFCEKDM.DarkZone);
		FCDHDBACGBD();
	}
}
