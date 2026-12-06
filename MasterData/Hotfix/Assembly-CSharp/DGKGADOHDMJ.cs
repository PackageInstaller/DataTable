using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class DGKGADOHDMJ : DBHPGPJOHAO
{
	private fixV3 MICLJJNHJEA = fixV3.zero;

	private fixV3 HIBJHKBGELE = fixV3.zero;

	[CompilerGenerated]
	private int KHNAEGBIDAE__BackingField;

	private BOGLKKHBNEL IJDDNKAHFCI;

	[CompilerGenerated]
	private LIBKHDKBKHE AAHHPPEKCJF__BackingField;

	private Dictionary<HPLLCNELKBJ, List<uint>> GLDGLGAHGKL;

	public readonly LKCFAGKIFLK DKMBOOGOOGI;

	[CompilerGenerated]
	private KCBFBENBHFM.CBIDPAJAEFK.GOPOKHJDGOK FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private KCBFBENBHFM.CBIDPAJAEFK.PNBKLFIKNBK COHHNAFGIAC__BackingField;

	[CompilerGenerated]
	private uint DPNEAPCKHBD__BackingField;

	private bool HCOPJINCIIK;

	public int DNFLJBBMKBJ
	{
		[CompilerGenerated]
		get
		{
			return KHNAEGBIDAE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KHNAEGBIDAE__BackingField = value;
		}
	}

	public LIBKHDKBKHE OFDHGCNOHGB
	{
		[CompilerGenerated]
		get
		{
			return AAHHPPEKCJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AAHHPPEKCJF__BackingField = value;
		}
	}

	public KCBFBENBHFM.CBIDPAJAEFK.GOPOKHJDGOK BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public KCBFBENBHFM.CBIDPAJAEFK.PNBKLFIKNBK JDPAIHJNFMI
	{
		[CompilerGenerated]
		get
		{
			return COHHNAFGIAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			COHHNAFGIAC__BackingField = value;
		}
	}

	public uint GOCMJDDJPGB
	{
		[CompilerGenerated]
		get
		{
			return DPNEAPCKHBD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DPNEAPCKHBD__BackingField = value;
		}
	}

	public void COLDJCAAFOG(KCBFBENBHFM HLJEIFPNEHO)
	{
		BFNMHCFDELN = HLJEIFPNEHO.BFNMHCFDELN;
		if (JDPAIHJNFMI != HLJEIFPNEHO.JDPAIHJNFMI)
		{
			JDPAIHJNFMI = HLJEIFPNEHO.JDPAIHJNFMI;
			MEIGKFFGNAO.OMBHIODILMJ.KPOBJBNKLJP(DNFLJBBMKBJ, (int)HLJEIFPNEHO.JDPAIHJNFMI);
		}
	}

	public bool GOJEBGBGHFL()
	{
		return BFNMHCFDELN == KCBFBENBHFM.CBIDPAJAEFK.GOPOKHJDGOK.BattleEnd;
	}

	public bool IKPDBDCPDKE()
	{
		if (HCOPJINCIIK)
		{
			return JDPAIHJNFMI == KCBFBENBHFM.CBIDPAJAEFK.PNBKLFIKNBK.EnterState;
		}
		return false;
	}

	public void AFPFFJBFNPA(GameObject PEGPLBMCIFG)
	{
		DKMBOOGOOGI.NIJCKENBIHJ();
		DKMBOOGOOGI.AFPFFJBFNPA(PEGPLBMCIFG);
	}

	public void NPILHIBIGDM(ref Dictionary<uint, int> NGJNEPCFBAB)
	{
		if (NGJNEPCFBAB == null)
		{
			LoggerHelper.Error("传入的 Dictionary is  null");
			return;
		}
		fix64 mDLJCPCEJCM = HIBJHKBGELE.x;
		while (fix64.GJFPPBMKEJA(mDLJCPCEJCM, fix64.LIPKFHHPDOF(fix64.PFGINIDOEPH(HIBJHKBGELE.x, MICLJJNHJEA.x), OEOECJDKKGM.LCHIKOHPDMJ)))
		{
			fix64 mDLJCPCEJCM2 = HIBJHKBGELE.z;
			while (fix64.GJFPPBMKEJA(mDLJCPCEJCM2, fix64.LIPKFHHPDOF(fix64.PFGINIDOEPH(HIBJHKBGELE.z, MICLJJNHJEA.z), OEOECJDKKGM.LCHIKOHPDMJ)))
			{
				uint key = OEOECJDKKGM.OOMJHFMKNCA(OEOECJDKKGM.KLOPCBPOFEP(new fixV3(fix64.PFGINIDOEPH(mDLJCPCEJCM, OEOECJDKKGM.LCHIKOHPDMJ), fix64.MEKONCAOKFG(0), fix64.PFGINIDOEPH(mDLJCPCEJCM2, OEOECJDKKGM.LCHIKOHPDMJ)).DABFGEAIMIC()));
				if (!NGJNEPCFBAB.ContainsKey(key))
				{
					NGJNEPCFBAB.Add(key, DNFLJBBMKBJ);
				}
				mDLJCPCEJCM2 = fix64.PFGINIDOEPH(mDLJCPCEJCM2, fix64.MEKONCAOKFG(1.8f));
			}
			mDLJCPCEJCM = fix64.PFGINIDOEPH(mDLJCPCEJCM, fix64.MEKONCAOKFG(1.8f));
		}
	}

	public fixV3 BKFONFKGBBN()
	{
		return fixV3.PFGINIDOEPH(HIBJHKBGELE, fixV3.NHLIFFEIEPA(MICLJJNHJEA, fix64.MEKONCAOKFG(2)));
	}

	public void BGEOHDGJPOC()
	{
	}

	private void JEHGJKJAPJO(DGKGADOHDMJ GLIIBAEAADG)
	{
		if (GLIIBAEAADG.OFDHGCNOHGB == LIBKHDKBKHE.PoisonGasRoom)
		{
			string oICLNGFHCKK = "Effect_sum/scene_darkzone/dz_roomeff_01";
			GameObject original = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>(Singleton<JIHMNDGPNMF>.Instance.OHFJKEBCGLE(oICLNGFHCKK));
			Vector3 position = fixV3.PFGINIDOEPH(GLIIBAEAADG.HIBJHKBGELE, fixV3.EPKDOJLJKKD(GLIIBAEAADG.MICLJJNHJEA, fix64.MEKONCAOKFG(0.5))).DABFGEAIMIC();
			Object.Instantiate(original, position, Quaternion.identity, DarkGameRoot.Ins.OtherRoot.transform).transform.localScale = new Vector3((GLIIBAEAADG.IPECNGCHNGO - GLIIBAEAADG.AONBOMAEOHM) / 4, 1f, (GLIIBAEAADG.FEJKEEJAKIO - GLIIBAEAADG.NPGHDHCADLC) / 4);
		}
	}

	public void KHPFIOEFFEP(HPLLCNELKBJ CDIPFANGEPI, uint LNONGJJNHFK)
	{
	}

	public DGKGADOHDMJ(byte CGDMCHAFOBM, BOGLKKHBNEL IJDDNKAHFCI)
	{
		DNFLJBBMKBJ = CGDMCHAFOBM;
		this.IJDDNKAHFCI = IJDDNKAHFCI;
		HIBJHKBGELE.x = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(IJDDNKAHFCI.LECFINBNEIO.x), IPDOOONLBFL.PLPKEGNMGJD);
		HIBJHKBGELE.z = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(IJDDNKAHFCI.LECFINBNEIO.z), IPDOOONLBFL.PLPKEGNMGJD);
		MICLJJNHJEA.x = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(IJDDNKAHFCI.EGJKHBMFPOB.x), IPDOOONLBFL.PLPKEGNMGJD);
		MICLJJNHJEA.z = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(IJDDNKAHFCI.EGJKHBMFPOB.z), IPDOOONLBFL.PLPKEGNMGJD);
		AONBOMAEOHM = IJDDNKAHFCI.DHAIGHNJOLD.x;
		NPGHDHCADLC = IJDDNKAHFCI.DHAIGHNJOLD.y;
		IPECNGCHNGO = AONBOMAEOHM + IJDDNKAHFCI.LGJGMGCLAGN.x;
		FEJKEEJAKIO = NPGHDHCADLC + IJDDNKAHFCI.LGJGMGCLAGN.y;
		OFDHGCNOHGB = (LIBKHDKBKHE)IJDDNKAHFCI.CNDJMIHIFJM;
		GOCMJDDJPGB = IJDDNKAHFCI.LIKNCLBEKAD;
		MAJNEOBAKIG dataById = LKPKEOCIFAI.NGFMDLJCDCK.GetDataById(IJDDNKAHFCI.CNDJMIHIFJM, ignoreEmpty: true);
		if (dataById != null)
		{
			HCOPJINCIIK = dataById.EAHGOMDHCEI;
		}
		DKMBOOGOOGI = new LKCFAGKIFLK(DNFLJBBMKBJ);
		JEHGJKJAPJO(this);
	}

	public override bool FADDPAHOPEG(ushort MDLJCPCEJCM, ushort DMDHHKAKIGL)
	{
		Vector3 vector = OEOECJDKKGM.JBMGCHNFEPO(new Vector3((int)MDLJCPCEJCM, 0f, (int)DMDHHKAKIGL));
		float num = fix64.PFGINIDOEPH(OEOECJDKKGM.LCHIKOHPDMJ, HIBJHKBGELE.x).AEGDKGKFIEC();
		float num2 = fix64.PFGINIDOEPH(OEOECJDKKGM.LCHIKOHPDMJ, HIBJHKBGELE.z).AEGDKGKFIEC();
		if (vector.x - num >= 0f && vector.z - num2 >= 0f)
		{
			if (fix64.EMJMCILLGIE(fix64.LIPKFHHPDOF(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(num), MICLJJNHJEA.x), fix64.MEKONCAOKFG(vector.x)), fix64.MEKONCAOKFG(0)))
			{
				return fix64.EMJMCILLGIE(fix64.LIPKFHHPDOF(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(num2), MICLJJNHJEA.z), fix64.MEKONCAOKFG(vector.z)), fix64.MEKONCAOKFG(0));
			}
			return false;
		}
		return false;
	}

	public fixV3 PGCMAAPABCK()
	{
		return MICLJJNHJEA;
	}

	public bool LMKOJEPELBK<T>(HPLLCNELKBJ CDIPFANGEPI, ref List<T> NMADCNHILHG)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
