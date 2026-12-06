using UnityEngine;

namespace GF.DarKov.ECS;

public class DarKovSkillWarningTask : GKAIIDMNPMN
{
	private NBADJKHKOBL.MLPNBJLECIC PGNNJJGJLAH;

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (PGNNJJGJLAH != null)
		{
			float num = BNLGLMGGLOG - JNFCCBKEFEE;
			if (!(num <= 0f))
			{
				float dEFOAMHMDLH = (NBIFPAEECFE - JNFCCBKEFEE) / num;
				PGNNJJGJLAH.EFNODPDPDBH(dEFOAMHMDLH);
			}
		}
	}

	protected override void GHNPBJBDBLI()
	{
		ALANFFHNIAF();
	}

	protected override void MHEEICBDOEE()
	{
		ALANFFHNIAF();
	}

	private void ALANFFHNIAF()
	{
		if (PGNNJJGJLAH != null)
		{
			HPEIKBOCHAI.MFNJDMDKFLP.DIMLPEDMIBI?.GNJAEJBHCEL?.NLOPPIKPEAA(PGNNJJGJLAH);
			PGNNJJGJLAH = null;
		}
	}

	protected override void MGLMFCAKBCJ(string[] DMLAAAJAFLL)
	{
	}

	protected override void HEDCNIKFCDC()
	{
		if (HPEIKBOCHAI.MFNJDMDKFLP.DIMLPEDMIBI?.GNJAEJBHCEL == null || !NLFNBOJHDLP(out var EEPGILDJNCD))
		{
			return;
		}
		uint[] array = EEPGILDJNCD.JBIAGHLMJBH();
		if (array != null)
		{
			string iPHKEPIABKB;
			switch (EEPGILDJNCD.FJCBFOMKDEH)
			{
			default:
				return;
			case JJHIGFGHGMP.Sphere:
			case JJHIGFGHGMP.Cylinder:
				iPHKEPIABKB = LKPKEOCIFAI.PBKDJDIEMAG.KLMNGMNFPOA;
				break;
			case JJHIGFGHGMP.Cube:
				iPHKEPIABKB = LKPKEOCIFAI.PBKDJDIEMAG.FLCCPDCDLBL;
				break;
			case JJHIGFGHGMP.Sector:
				iPHKEPIABKB = LKPKEOCIFAI.PBKDJDIEMAG.IFJBPBBCINF;
				break;
			case JJHIGFGHGMP.Pyramid:
				return;
			}
			PGNNJJGJLAH = HPEIKBOCHAI.MFNJDMDKFLP.DIMLPEDMIBI?.GNJAEJBHCEL.EANIDNFOHMA(iPHKEPIABKB);
			if (PGNNJJGJLAH != null)
			{
				PGNNJJGJLAH.DNBBCHIDMBF(EEPGILDJNCD.FJCBFOMKDEH, array);
				Vector3 position = EEPGILDJNCD.ECFDAMBKJJE.DABFGEAIMIC();
				position = HPEIKBOCHAI.MFNJDMDKFLP.DIMLPEDMIBI.PECNJHLPLBO.transform.TransformPoint(position);
				PGNNJJGJLAH.IKFEKJOELCN(position);
				float num = BNLGLMGGLOG - JNFCCBKEFEE;
				PGNNJJGJLAH.BOCLKFPEKMF(1f / num);
			}
		}
	}

	protected override void LCJPHCHEHGO()
	{
		ALANFFHNIAF();
	}
}
