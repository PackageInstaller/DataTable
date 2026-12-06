using System.Runtime.CompilerServices;
using Animancer;
using GF.DarKov;
using UnityEngine;

public class DJAOPEJKEAC : NNPGLAJLNAD, LNCHMBEDHHA
{
	public const float EDENKGHMCDA = 720f;

	private string AFFCIKNJAID;

	private Vector2 EJLFLCCDKDI;

	[CompilerGenerated]
	private AnimancerState JHPIJGDFFKB__BackingField;

	public string FLBFKNJAJHJ => "Move";

	public override CGNOBJICPKD OHECJJNOFJH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	internal AnimancerState OEOKDJBPJEO
	{
		[CompilerGenerated]
		get
		{
			return JHPIJGDFFKB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JHPIJGDFFKB__BackingField = value;
		}
	}

	private void PKPEKLJLKFD()
	{
		string text = LPENBEMNPEP();
		if (AFFCIKNJAID != text)
		{
			AFFCIKNJAID = text;
			PADJHECFOCO(text, 0, 0.1f, null, JKNJPNHNFMA.JOHAFKBDFPB.OACGCJKMEEC);
		}
		CJINIBIHACP(EJLFLCCDKDI.x, EJLFLCCDKDI.y);
	}

	private void JMFMLIJJEDL(float PHLIBECGKMO, Vector3 LKFEFFKOMKH)
	{
		float eCLGOKCBJHI = 0f;
		float pIDJNEHNCGP = 0f;
		if (LKFEFFKOMKH.sqrMagnitude > 0.0001f && JKNJPNHNFMA.EOOGFICNNAN == GAOIAFMJJNA.UnitCharacter && JKNJPNHNFMA.JOHAFKBDFPB.EFLDMKLOFGB() == KPNIDJECOML.AimWalkSpeed)
		{
			AnimancerClipsConfig animancerClipsConfig = JKNJPNHNFMA.DIMLPEDMIBI.KEKHHLLMHOM?.LCDCAKOGPLK;
			eCLGOKCBJHI = animancerClipsConfig?.AimMoveFacingResponseTime ?? 0f;
			pIDJNEHNCGP = animancerClipsConfig?.AimMoveFacingSmallAngle ?? 0f;
		}
		if (JKNJPNHNFMA.OONPPDDLLNL.IECENPJEKAE(720f, PHLIBECGKMO, eCLGOKCBJHI, pIDJNEHNCGP))
		{
			Quaternion rotation = JKNJPNHNFMA.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).GKNDENADGJN;
			JKNJPNHNFMA.DIMLPEDMIBI.FMFKPIGFEJD.rotation = rotation;
			Vector3 vector = Quaternion.Inverse(rotation) * LKFEFFKOMKH;
			Vector2 eJLFLCCDKDI = ((vector.sqrMagnitude > 0.0001f) ? new Vector2(vector.x, vector.z).normalized : Vector2.zero);
			if (OOMBBKHOAPC.LGNIBPGAFJL() && JKNJPNHNFMA.EOOGFICNNAN == GAOIAFMJJNA.UnitCharacter && eJLFLCCDKDI.sqrMagnitude <= 0.0001f)
			{
				eJLFLCCDKDI = EJLFLCCDKDI;
			}
			EJLFLCCDKDI = eJLFLCCDKDI;
			PKPEKLJLKFD();
		}
	}

	private void AKNOIMEDLKK(float PHLIBECGKMO)
	{
		Vector2 vector = JMPFMEIHELG.CCLNPLIBHLP("MoveDirectionKey");
		Vector3 vector2 = new Vector3(vector.x, 0f, vector.y);
		FLMPPNAKELO(vector2);
		if (JKNJPNHNFMA.JOHAFKBDFPB.MEOHLEBPPMC(MBKAAMJMAKE.Gaze) || JKNJPNHNFMA.JOHAFKBDFPB.LBIIOCDFILL())
		{
			OFPAFGJCCPE(PHLIBECGKMO, vector2);
		}
		else
		{
			JMFMLIJJEDL(PHLIBECGKMO, vector2);
		}
		JMPFMEIHELG.NDAOGGFFPGD("MoveBlendDirKey", EJLFLCCDKDI);
		BOCLKFPEKMF(JKNJPNHNFMA.JOHAFKBDFPB.OACGCJKMEEC);
	}

	protected override void AKACFDCEELM(bool FNMMBOGECDA)
	{
		OEOKDJBPJEO = null;
		JKNJPNHNFMA.JOHAFKBDFPB.DDFFPKBKAHM(KPNIDJECOML.WalkSpeed);
		base.AKACFDCEELM(FNMMBOGECDA);
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		AKNOIMEDLKK(PHLIBECGKMO);
	}

	protected override void HEDCNIKFCDC()
	{
		JKNJPNHNFMA.JOHAFKBDFPB.HHMAJHLPDKB(KPNIDJECOML.WalkSpeed);
		JMPFMEIHELG.JLMFMPLFJFL("FormState", 1);
		string text = LPENBEMNPEP();
		if (JKNJPNHNFMA.DIMLPEDMIBI?.NNGDJJABHDA?.IMDILDAHFMA(0) == text)
		{
			AFFCIKNJAID = text;
			EJLFLCCDKDI = new Vector2(0f, 1f);
		}
		else
		{
			PADJHECFOCO(text, 0, 0.25f, null, JKNJPNHNFMA.JOHAFKBDFPB.OACGCJKMEEC);
			AFFCIKNJAID = text;
			EJLFLCCDKDI = Vector2.zero;
		}
		AKNOIMEDLKK(0f);
	}

	public DJAOPEJKEAC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	public string LPENBEMNPEP()
	{
		if (JMPFMEIHELG.HMJGALHBBFB("IsHalfSkill"))
		{
			string text = JKNJPNHNFMA.GPOLBJDHLIF?.MDIOGOBFKAN;
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		switch (JKNJPNHNFMA.JOHAFKBDFPB.EFLDMKLOFGB())
		{
		case KPNIDJECOML.AimWalkSpeed:
			return "SlowlyWalk";
		case KPNIDJECOML.HipFireMoveSpeed:
			if (JKNJPNHNFMA.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity)
			{
				return "SlowlyWalk";
			}
			return "HipWalk";
		default:
			if (JMPFMEIHELG.HMJGALHBBFB("Reload") && JKNJPNHNFMA.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity)
			{
				return "SlowlyWalk";
			}
			return "NormalWalk";
		}
	}

	private void OFPAFGJCCPE(float PHLIBECGKMO, Vector3 LKFEFFKOMKH)
	{
		EJLFLCCDKDI = new Vector2(0f, 1f);
		Vector3 iEELGIJIDAL = Vector3.Slerp(JKNJPNHNFMA.DIMLPEDMIBI.FMFKPIGFEJD.forward, LKFEFFKOMKH, 0.2f);
		BBEJMPOANJA(iEELGIJIDAL);
		PKPEKLJLKFD();
	}
}
