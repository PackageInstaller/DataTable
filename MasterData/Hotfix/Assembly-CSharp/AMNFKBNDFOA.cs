using System.Runtime.CompilerServices;

public class AMNFKBNDFOA
{
	[CompilerGenerated]
	private readonly CDLBIKAAHKP ONMIBHLGKEH__BackingField;

	[CompilerGenerated]
	private readonly string EKPGEMGLEFD__BackingField;

	[CompilerGenerated]
	private readonly uint NJDJMPBCACC__BackingField;

	private MIPGMOJKKFA.GJLHJGOCJNJ EABKAOABJKM;

	[CompilerGenerated]
	private bool IMPFGAHJJAK__BackingField = true;

	[CompilerGenerated]
	private bool CMLLLEBFMND__BackingField;

	public CDLBIKAAHKP HPJHGCMDJAB
	{
		[CompilerGenerated]
		get
		{
			return ONMIBHLGKEH__BackingField;
		}
	}

	public string GOLAOIABNFD
	{
		[CompilerGenerated]
		get
		{
			return EKPGEMGLEFD__BackingField;
		}
	}

	public uint PMFIIBECCNN
	{
		[CompilerGenerated]
		get
		{
			return NJDJMPBCACC__BackingField;
		}
	}

	public MIPGMOJKKFA.GJLHJGOCJNJ JMMIOGKNOAD
	{
		get
		{
			return EABKAOABJKM;
		}
		set
		{
			EABKAOABJKM = value;
		}
	}

	public bool IKIPLOOJEAF
	{
		[CompilerGenerated]
		get
		{
			return IMPFGAHJJAK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IMPFGAHJJAK__BackingField = value;
		}
	}

	public bool FPEFBOPOHJM
	{
		[CompilerGenerated]
		get
		{
			return CMLLLEBFMND__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CMLLLEBFMND__BackingField = value;
		}
	}

	public int BJHIGAPDGBP => JMMIOGKNOAD?.IHCHOJFOAAJ ?? 0;

	public static AMNFKBNDFOA CMBOBBAAMAE(MIPGMOJKKFA.GJLHJGOCJNJ DMLAAAJAFLL, bool JNDKFFBEPID = false, bool NGADOECMJMP = true)
	{
		return new AMNFKBNDFOA(CDLBIKAAHKP.Setting, null, 0u, DMLAAAJAFLL)
		{
			FPEFBOPOHJM = JNDKFFBEPID,
			IKIPLOOJEAF = NGADOECMJMP
		};
	}

	private AMNFKBNDFOA(CDLBIKAAHKP KAAFGNGLFGL, string FGEANDDHBBM, uint JFBGEILBIMD, MIPGMOJKKFA.GJLHJGOCJNJ EABKAOABJKM)
	{
		ONMIBHLGKEH__BackingField = KAAFGNGLFGL;
		EKPGEMGLEFD__BackingField = FGEANDDHBBM;
		NJDJMPBCACC__BackingField = JFBGEILBIMD;
		JMMIOGKNOAD = EABKAOABJKM;
	}

	public static AMNFKBNDFOA LFCAACDEBMK(string FGEANDDHBBM, uint JFBGEILBIMD = 0u)
	{
		return new AMNFKBNDFOA(CDLBIKAAHKP.Title, FGEANDDHBBM, JFBGEILBIMD, null);
	}
}
