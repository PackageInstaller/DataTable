using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class OMEHGPONIBP
{
	public struct OGHAAHJBHMN
	{
		public long OKLKJLAPMGP;

		public float FJGEBJEBPJG;

		public string HPJHGCMDJAB;

		public string BJLHMOBMAMJ;

		public string AOKHNOKFMIC;
	}

	public const int OIONPMGFGGK = 512;

	private readonly OGHAAHJBHMN[] BPFIAEGFEME = new OGHAAHJBHMN[512];

	private int PBHPJDHCBAE;

	private int NKECONKLHPB;

	private int PKCLNNIHEEM;

	[CompilerGenerated]
	private readonly uint PODCBBBFBJM__BackingField;

	[CompilerGenerated]
	private readonly string KEFOJIKJLEB__BackingField;

	[CompilerGenerated]
	private string PACEKJCKKJH__BackingField;

	[CompilerGenerated]
	private long CBCJFFGBPEA__BackingField;

	public uint EEKPIJAHOFK
	{
		[CompilerGenerated]
		get
		{
			return PODCBBBFBJM__BackingField;
		}
	}

	public string FOAOBKCPCCJ
	{
		[CompilerGenerated]
		get
		{
			return KEFOJIKJLEB__BackingField;
		}
	}

	public string DCAOLGHABMO
	{
		[CompilerGenerated]
		get
		{
			return PACEKJCKKJH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PACEKJCKKJH__BackingField = value;
		}
	}

	public long OANNOLPFGFF
	{
		[CompilerGenerated]
		get
		{
			return CBCJFFGBPEA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CBCJFFGBPEA__BackingField = value;
		}
	}

	public int PLOJGEPEHHL => NKECONKLHPB;

	public int NJLDLDKFIFG => PKCLNNIHEEM;

	public OMEHGPONIBP(uint FJLPDJOIEAI, string EGEJNCMLFMN)
	{
		PODCBBBFBJM__BackingField = FJLPDJOIEAI;
		KEFOJIKJLEB__BackingField = EGEJNCMLFMN;
	}

	public void NNPNENIHHOD(string MOCNOCHBIGD)
	{
		DCAOLGHABMO = MOCNOCHBIGD;
	}

	public void LDLOOKIHCMO(long MPDPCLPCCKI, float LMPKNNDBFFF, string KAAFGNGLFGL, string GLGNFCLLIKL, string MJCKAFAFJCH)
	{
		int num = (PBHPJDHCBAE + NKECONKLHPB) % 512;
		if (NKECONKLHPB == 512)
		{
			PBHPJDHCBAE = (PBHPJDHCBAE + 1) % 512;
			PKCLNNIHEEM++;
		}
		else
		{
			NKECONKLHPB++;
		}
		BPFIAEGFEME[num] = new OGHAAHJBHMN
		{
			OKLKJLAPMGP = MPDPCLPCCKI,
			FJGEBJEBPJG = LMPKNNDBFFF,
			HPJHGCMDJAB = KAAFGNGLFGL,
			BJLHMOBMAMJ = GLGNFCLLIKL,
			AOKHNOKFMIC = MJCKAFAFJCH
		};
	}

	public void LAHNGHFCINH(List<OGHAAHJBHMN> PIDKCNDGKEF)
	{
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			PIDKCNDGKEF.Add(BPFIAEGFEME[(PBHPJDHCBAE + i) % 512]);
		}
	}
}
