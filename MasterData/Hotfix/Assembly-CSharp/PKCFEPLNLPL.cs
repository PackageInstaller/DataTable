using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class PKCFEPLNLPL : Singleton<PKCFEPLNLPL>
{
	public AAOGAKBJMDP HOHEIBLEKPC;

	public List<OIJFLKHENML> ACJPLJGKLPK;

	public RepeatedField<PGCEMCDNEJI> OJAKCAPLHAF = new RepeatedField<PGCEMCDNEJI>();

	public LADHFFOBIHB MAAHNFPPCKM;

	public MapField<uint, bool> LIEJIFELFGJ;

	public List<List<FPLKDAHIBFG>> JGCIBODKOGJ()
	{
		return new List<List<FPLKDAHIBFG>>();
	}

	public void HIEEPMPIBJD()
	{
		OJAKCAPLHAF.Clear();
		MAAHNFPPCKM = LADHFFOBIHB.None;
	}

	public List<FPLKDAHIBFG> NCMOHEIDGJC()
	{
		return new List<FPLKDAHIBFG>();
	}

	public void NOIHJCMJHLF(List<FPLKDAHIBFG> JPFCMHEDDEJ)
	{
		_ = from dzList in JPFCMHEDDEJ
			orderby dzList.LLHOLOLDGHL, dzList.LJIKGLFJAPD
			select dzList;
	}

	public bool OKHLGGJMNGP(uint JJHIEGJDPCP)
	{
		if (LIEJIFELFGJ == null)
		{
			return false;
		}
		if (LIEJIFELFGJ.ContainsKey(JJHIEGJDPCP) && LIEJIFELFGJ[JJHIEGJDPCP])
		{
			return true;
		}
		return false;
	}
}
