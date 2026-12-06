using System;
using System.Collections.Generic;
using GF2.FixedMath;
using UnityEngine;
using UnityEngine.Serialization;

public class DebugDzGridTools : DzMonoDebugBase<DebugDzGridTools>
{
	[SerializeField]
	[Range(0f, 40f)]
	private uint checkDistance = 5u;

	[SerializeField]
	private float updateInterVal = 0.2f;

	public bool openDrawLineMode;

	public bool showGridText;

	public bool showGrassTest = true;

	[FormerlySerializedAs("gridMode")]
	[SerializeField]
	public JAMBKKAKDNP gridDebugTestMode = JAMBKKAKDNP.SimpleBigGridMode;

	private float MEKBCNDEDFP = -1f;

	private bool MAIMINDFNBD;

	private Dictionary<uint, NCNLJOAEJGK> CLPPCDNAEKI = new Dictionary<uint, NCNLJOAEJGK>();

	private Dictionary<uint, NCNLJOAEJGK> HIIPBOHCHGN = new Dictionary<uint, NCNLJOAEJGK>();

	private Dictionary<uint, BLLPPACJLHH> JCLHNNBIMJF = new Dictionary<uint, BLLPPACJLHH>();

	private HashSet<uint> AGPNPKDFHPA = new HashSet<uint>();

	private bool PPLDKEFEBOF = true;

	public FKFODCPMANO DzGridLineTools = new FKFODCPMANO();

	public PBHDBEPKOME DzAttackLine = new PBHDBEPKOME();

	public GAAAPFAGADJ DzLockAimingLine = new GAAAPFAGADJ();

	[SerializeField]
	private bool IsAutoSelect;

	private void OPMJLGDAIKH(NCNLJOAEJGK NDANKCNOFPL)
	{
		uint key = OEOECJDKKGM.OOMJHFMKNCA(NDANKCNOFPL.HMAFMFPMMAA, NDANKCNOFPL.PDJKLHDPGMC);
		BLLPPACJLHH value = null;
		if (!JCLHNNBIMJF.TryGetValue(key, out value))
		{
			value = new BLLPPACJLHH();
			JCLHNNBIMJF.Add(key, value);
		}
		value.GHIJLOBDMGE(NDANKCNOFPL, this);
	}

	private void LateUpdate()
	{
		if (!GJGPDDAFGEK.JKLDDACAEPH() || DzMonoDebugBase<DebugDzGridTools>.NEHNHKGKEHF != this)
		{
			return;
		}
		if (PPLDKEFEBOF != showGrassTest)
		{
			PPLDKEFEBOF = showGrassTest;
			DMAIBPDOCDD.BCGHGKINAJC.NDIIMENPJHD(showGrassTest);
		}
		JOKHDAFNHIE();
		if (!MAIMINDFNBD || Time.realtimeSinceStartup - MEKBCNDEDFP < 0f)
		{
			return;
		}
		MEKBCNDEDFP = Time.timeSinceLevelLoad + updateInterVal;
		BDMBBEEBBJP bDMBBEEBBJP = BADMHDJFNBB.NJDAHKKCOKB?.AGKLHECLKBL;
		if (bDMBBEEBBJP == null)
		{
			return;
		}
		JPFPHPAMBKA jPFPHPAMBKA = DMAIBPDOCDD.JOFCDBFLMNO?.NLFNBAOCONH;
		if (jPFPHPAMBKA == null)
		{
			return;
		}
		fixV3 fixV4 = bDMBBEEBBJP.COAJIAIFHLN.DGABPKALEIJ;
		int num = fixV4.x.MOKLNBFLMFP();
		uint num2 = (uint)fixV4.z.MOKLNBFLMFP();
		uint num3 = checkDistance;
		long num4 = Math.Max(num - num3, 0L);
		long num5 = Math.Max((int)num2 - num3, 0L);
		long num6 = Math.Max(num + num3, 0L);
		long num7 = Math.Max((int)num2 + num3, 0L);
		Dictionary<uint, NCNLJOAEJGK> hIIPBOHCHGN = HIIPBOHCHGN;
		Dictionary<uint, NCNLJOAEJGK> cLPPCDNAEKI = CLPPCDNAEKI;
		CLPPCDNAEKI = hIIPBOHCHGN;
		HIIPBOHCHGN = cLPPCDNAEKI;
		for (long num8 = num4; num8 <= num6; num8++)
		{
			for (long num9 = num5; num9 <= num7; num9++)
			{
				uint num10 = OEOECJDKKGM.OOMJHFMKNCA((ushort)num8, (ushort)num9);
				NCNLJOAEJGK nCNLJOAEJGK = jPFPHPAMBKA.EFNOKNLJFLE(num10);
				if (nCNLJOAEJGK != null)
				{
					CLPPCDNAEKI.Add(num10, nCNLJOAEJGK);
					HIIPBOHCHGN.Remove(num10);
					if (!AGPNPKDFHPA.Contains(num10))
					{
						OPMJLGDAIKH(nCNLJOAEJGK);
						AGPNPKDFHPA.Add(num10);
					}
				}
			}
		}
		foreach (KeyValuePair<uint, NCNLJOAEJGK> item in HIIPBOHCHGN)
		{
			NCNLJOAEJGK value = item.Value;
			if (AGPNPKDFHPA.Remove(item.Key))
			{
				BEBODJKCCIO(value);
			}
		}
		HIIPBOHCHGN.Clear();
	}

	private void ANHGMPDDNID()
	{
		MAIMINDFNBD = true;
		DzGridLineTools.DBCEDAALKHO = CPJBEGADIPP;
		DzAttackLine.DBCEDAALKHO = CPJBEGADIPP;
		DzLockAimingLine.DBCEDAALKHO = CPJBEGADIPP;
	}

	public static void NJBLGIODJNA(BDMBBEEBBJP LHNLBNABPBD)
	{
		_ = null == DzMonoDebugBase<DebugDzGridTools>.NEHNHKGKEHF;
	}

	public void ANNJIIBNGBM(int FABHKIENPEK, int FLEKCGFLJIA)
	{
		if (gridDebugTestMode == JAMBKKAKDNP.DynamicDzUnitOccupy)
		{
			uint key = OEOECJDKKGM.OOMJHFMKNCA((ushort)FABHKIENPEK, (ushort)FLEKCGFLJIA);
			if (JCLHNNBIMJF.TryGetValue(key, out var value))
			{
				value.ANNJIIBNGBM();
			}
		}
	}

	private void KMCKAHGBOFN()
	{
		DzGridLineTools.CPGPNMCLCGB();
		CPJBEGADIPP();
	}

	private void JOKHDAFNHIE()
	{
		if (openDrawLineMode && (bool)NKKIJGDCLGA.NKAPEHMHMDB && Input.GetMouseButtonDown(0))
		{
			(uint, uint) tuple = DKJAJHIHMBN.MMINALFGACL(DKJAJHIHMBN.EAEEEFPBOPO(Input.mousePosition.x, Input.mousePosition.y, Camera.main) * IPDOOONLBFL.HHFMPOOCNNB.MOKLNBFLMFP());
			DzGridLineTools.FMGBEOFMIDM((int)tuple.Item1, (int)tuple.Item2);
		}
	}

	private void CPJBEGADIPP()
	{
		if (JCLHNNBIMJF == null || JCLHNNBIMJF.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, BLLPPACJLHH> item in JCLHNNBIMJF)
		{
			item.Value.ANNJIIBNGBM();
		}
	}

	private void CPGPNMCLCGB()
	{
		MAIMINDFNBD = false;
		if (JCLHNNBIMJF != null)
		{
			foreach (KeyValuePair<uint, BLLPPACJLHH> item in JCLHNNBIMJF)
			{
				item.Value.IOEIALOFLKH();
			}
		}
		CLPPCDNAEKI.Clear();
		JCLHNNBIMJF.Clear();
		HIIPBOHCHGN.Clear();
		AGPNPKDFHPA.Clear();
	}

	public override string NFOHNMBCPAM()
	{
		return "暗区格子工具";
	}

	public void BIFGLCEBMGM()
	{
		OAFCDALCGPN("1#AddGmMapFlag@1");
		OAFCDALCGPN("1#AddGmMapFlag@2");
		OAFCDALCGPN("1#AddGmMapFlag@3");
	}

	private void BEBODJKCCIO(NCNLJOAEJGK NDANKCNOFPL)
	{
		uint key = OEOECJDKKGM.OOMJHFMKNCA(NDANKCNOFPL.HMAFMFPMMAA, NDANKCNOFPL.PDJKLHDPGMC);
		BLLPPACJLHH value = null;
		if (JCLHNNBIMJF.TryGetValue(key, out value))
		{
			value.IOEIALOFLKH();
		}
	}
}
