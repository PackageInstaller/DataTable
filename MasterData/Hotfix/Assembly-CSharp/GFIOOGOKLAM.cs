using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class GFIOOGOKLAM : CCHFMCOLAPB
{
	[CompilerGenerated]
	private APKDFHKGHHC.MJJODNNGDNI PCOJDIOKNKI__BackingField;

	internal APKDFHKGHHC.MJJODNNGDNI HMELHDLLHPE
	{
		[CompilerGenerated]
		get
		{
			return PCOJDIOKNKI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PCOJDIOKNKI__BackingField = value;
		}
	}

	public override void DGFCIHCNDKP(NOIBENINIII IEELGIJIDAL)
	{
		HMELHDLLHPE = null;
		if (IEELGIJIDAL.NPNJFEFMCEN == null)
		{
			return;
		}
		if (BLFOEJILJML.PAPJDGEPNMB == 6)
		{
			JHKKLBHNJEL jHKKLBHNJEL = new JHKKLBHNJEL();
			jHKKLBHNJEL.MCECGOJNAPA = (uint)INPCDELNIBI(0);
			jHKKLBHNJEL.PLOJGEPEHHL = INPCDELNIBI(1);
			jHKKLBHNJEL.LOHJAGBDEKK = FOGGPDJOKBP;
			if (FFBLMHBPLKP())
			{
				jHKKLBHNJEL.GJIOAGGGBPM = 1f + FOGGPDJOKBP.EMNDFIBKDBE(KPNIDJECOML.BuffTimeBoostRatio);
			}
			switch (BDOOJGEFBCC)
			{
			case FNAHDLGOLEJ.Skill:
			case FNAHDLGOLEJ.Buff:
				jHKKLBHNJEL.DIFODMKJDCG = KKIBAKJBOII.Skill;
				break;
			case FNAHDLGOLEJ.Area:
				jHKKLBHNJEL.DIFODMKJDCG = KKIBAKJBOII.Area;
				break;
			case FNAHDLGOLEJ.Gun:
			case FNAHDLGOLEJ.Melee:
				jHKKLBHNJEL.DIFODMKJDCG = KKIBAKJBOII.Weapon;
				break;
			}
			if (BJMDHBMDEPI != null && BJMDHBMDEPI.TryGetValue(8, out var value))
			{
				jHKKLBHNJEL.PMFHNCIIDAG = (uint)value;
			}
			jHKKLBHNJEL.GADJKCPBAOA = new JMIOBPHMOIF(FOGGPDJOKBP);
			jHKKLBHNJEL.BNNBFGFAFLE = PCJLFBOLODG(jHKKLBHNJEL.MCECGOJNAPA);
			IEELGIJIDAL.NPNJFEFMCEN.MGENFCLAJHM(jHKKLBHNJEL, out var IIPAADMMDJH);
			HMELHDLLHPE = IIPAADMMDJH;
		}
		else if (BLFOEJILJML.PAPJDGEPNMB == 7)
		{
			uint oMJOCAAJNGL = 0u;
			if ((BDOOJGEFBCC == FNAHDLGOLEJ.Skill || BDOOJGEFBCC == FNAHDLGOLEJ.Buff) && BJMDHBMDEPI != null && BJMDHBMDEPI.TryGetValue(8, out var value2))
			{
				oMJOCAAJNGL = (uint)value2;
			}
			if (INPCDELNIBI(0) == 2)
			{
				IEELGIJIDAL.NPNJFEFMCEN.HOIKHNLECJP((uint)INPCDELNIBI(1), INPCDELNIBI(2), oMJOCAAJNGL, FOGGPDJOKBP);
			}
			else
			{
				IEELGIJIDAL.NPNJFEFMCEN.LLKMDLBHLIO((uint)INPCDELNIBI(1), INPCDELNIBI(2), oMJOCAAJNGL, FOGGPDJOKBP);
			}
		}
	}

	public GFIOOGOKLAM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	private List<BKLKBBMDOEK> PCJLFBOLODG(uint JDIOPLGDMBD)
	{
		List<BKLKBBMDOEK> list = BNNBFGFAFLE?.ConvertAll((BKLKBBMDOEK record) => record.Clone()) ?? new List<BKLKBBMDOEK>();
		if (list.Count == 0)
		{
			list.Add(new BKLKBBMDOEK
			{
				DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity,
				PMFHNCIIDAG = (FOGGPDJOKBP?.EJNJEKKMDMC ?? 0)
			});
		}
		list.Add(new BKLKBBMDOEK
		{
			DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceBuff,
			PMFHNCIIDAG = JDIOPLGDMBD
		});
		return list;
	}

	private bool FFBLMHBPLKP()
	{
		if (BDOOJGEFBCC != FNAHDLGOLEJ.Skill || FOGGPDJOKBP == null || FOGGPDJOKBP != MFNJDMDKFLP || BNNBFGFAFLE == null || BNNBFGFAFLE.Count != 2)
		{
			return false;
		}
		BKLKBBMDOEK bKLKBBMDOEK = BNNBFGFAFLE.get_Item(0);
		BKLKBBMDOEK bKLKBBMDOEK2 = BNNBFGFAFLE.get_Item(1);
		if (bKLKBBMDOEK.DIFODMKJDCG != BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity || bKLKBBMDOEK.PMFHNCIIDAG != FOGGPDJOKBP.EJNJEKKMDMC || bKLKBBMDOEK2.DIFODMKJDCG != BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceSkill)
		{
			return false;
		}
		AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(bKLKBBMDOEK2.PMFHNCIIDAG);
		if (dataById != null)
		{
			return dataById.PAPJDGEPNMB == 1;
		}
		return false;
	}
}
