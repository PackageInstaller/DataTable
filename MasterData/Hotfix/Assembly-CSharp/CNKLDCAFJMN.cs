using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using UnityEngine;

public class CNKLDCAFJMN : CCHFMCOLAPB
{
	[CompilerGenerated]
	private List<Vector3> KOMPBDOMPIK__BackingField;

	[CompilerGenerated]
	private float PPMOMLKLGLB__BackingField;

	public List<Vector3> LNINDIMKMJM
	{
		[CompilerGenerated]
		get
		{
			return KOMPBDOMPIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KOMPBDOMPIK__BackingField = value;
		}
	}

	public float DEHLOPDKBHF
	{
		[CompilerGenerated]
		get
		{
			return PPMOMLKLGLB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PPMOMLKLGLB__BackingField = value;
		}
	}

	public float JENMMJFKBCO => (float)INPCDELNIBI(0) / 100f;

	public Vector2 ADFJIOPPCGK
	{
		get
		{
			if (BJMDHBMDEPI != null && BJMDHBMDEPI.TryGetValue(4, out var value) && BJMDHBMDEPI.TryGetValue(6, out var value2))
			{
				return new Vector2((float)value / 1000f, (float)value2 / 1000f);
			}
			return Vector2.zero;
		}
	}

	public void JEMOFFGIFJH(Vector3 OEKBDIEELED, Vector3 OLHANCIAGNA)
	{
		Vector3 vector = OLHANCIAGNA - OEKBDIEELED;
		vector.y = 0f;
		JEMOFFGIFJH(vector.x, vector.z);
	}

	public CNKLDCAFJMN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	public override void DGFCIHCNDKP(NOIBENINIII IEELGIJIDAL)
	{
	}

	public string MMMNKBAEIDC()
	{
		if (BLFOEJILJML == null)
		{
			return null;
		}
		if (BLFOEJILJML.OHONBAIHFMB.Count == 0)
		{
			return "HitFly" + 50;
		}
		return "HitFly" + INPCDELNIBI(0);
	}

	public override void EFOFNHDAKPN(NOIBENINIII IEELGIJIDAL)
	{
		LNINDIMKMJM?.Clear();
		DEHLOPDKBHF = 0f;
		if (IEELGIJIDAL == null || (IEELGIJIDAL.EOOGFICNNAN != GAOIAFMJJNA.UnitCharacter && IEELGIJIDAL.EOOGFICNNAN != GAOIAFMJJNA.EnemyEntity) || !((!(IEELGIJIDAL.HPMHAMDGPII?.JMPFMEIHELG?.HMJGALHBBFB("IsRoll"))) ?? true))
		{
			return;
		}
		DarKovKnockBackConfig runtime = DarKovKnockBackConfig.Runtime;
		if (!(runtime == null))
		{
			int mGGLMBMIOLE = IEELGIJIDAL.MFIOGNJJLCB.JOKJKBCBJAG(5032);
			float num = NOPECNBKLGJ.IMEHFOJFKKB.PBJEAHELJMG(mGGLMBMIOLE);
			if (num != 0f)
			{
				KnockBackEntry knockBackEntry = runtime.DAJJEPPNPBD(MMMNKBAEIDC());
				float iNHCJODJGIC = knockBackEntry?.KnockDistance ?? runtime.KnockDistance;
				float kKLLNAOJDIL = knockBackEntry?.Radius ?? runtime.Radius;
				float num2 = knockBackEntry?.ApexHeight ?? runtime.ApexHeight;
				float jBHNHOAFPLP = knockBackEntry?.FallGravityScale ?? runtime.FallGravityScale;
				float iKPKONPILKN = NOPECNBKLGJ.IMEHFOJFKKB.IKPKONPILKN;
				Vector3 aFFJNJELMFM = BPAJMFIAKAN.LPIDMICMOHP(ADFJIOPPCGK, iNHCJODJGIC, kKLLNAOJDIL, num, num2, iKPKONPILKN, jBHNHOAFPLP);
				float eKEIONNENCJ = num2 * runtime.ReentryApexScale;
				List<Vector3> LJOKKHADJFE = LNINDIMKMJM;
				ENCAHCDECGJ.IDMCIINJPIP(IEELGIJIDAL.COAJIAIFHLN.NNIKPDKALCI, aFFJNJELMFM, iKPKONPILKN, jBHNHOAFPLP, eKEIONNENCJ, NOPECNBKLGJ.IMEHFOJFKKB.NGCGKBEBLIJ, ref LJOKKHADJFE, out var MKNNCIDECBJ);
				LNINDIMKMJM = LJOKKHADJFE;
				DEHLOPDKBHF = MKNNCIDECBJ;
			}
		}
	}

	public void JEMOFFGIFJH(float MDLJCPCEJCM, float DMDHHKAKIGL)
	{
		ODAMGPMCGJD(FLKLDBNECAC.X, (int)(MDLJCPCEJCM * 1000f));
		ODAMGPMCGJD(FLKLDBNECAC.Z, (int)(DMDHHKAKIGL * 1000f));
	}

	public static CNKLDCAFJMN CPHAJOBJLKL(Vector2 BJJDHHDBIEE)
	{
		CNKLDCAFJMN cNKLDCAFJMN = new CNKLDCAFJMN();
		cNKLDCAFJMN.NLCEOGLCJCH = GDNJENJKMKP.KnockUp;
		cNKLDCAFJMN.JEMOFFGIFJH(BJJDHHDBIEE.x, BJJDHHDBIEE.y);
		return cNKLDCAFJMN;
	}
}
