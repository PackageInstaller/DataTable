using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public sealed class NCEHPKFNJII : KAALAFONPCC
{
	[CompilerGenerated]
	private MMOPEINCAAO.INAEELMAPPM PDEMNBCIHOJ__BackingField;

	public uint KEAADGMADJC
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public MMOPEINCAAO.INAEELMAPPM MMCIMBBDCPD
	{
		[CompilerGenerated]
		get
		{
			return PDEMNBCIHOJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDEMNBCIHOJ__BackingField = value;
		}
	}

	public NCEHPKFNJII(uint GLMHFKJLMDP, MMOPEINCAAO.INAEELMAPPM JKDLNFGCMHA)
		: base(GLMHFKJLMDP)
	{
		List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(GLMHFKJLMDP);
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(list.get_Item(0));
		if (eOICOPLMKAL != null)
		{
			LCGJGHODNLB = eOICOPLMKAL.BOHJCMEPBHO;
		}
		else
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(list.get_Item(0));
			LCGJGHODNLB = dataById.LOOJIMMPAKK;
		}
		MMCIMBBDCPD = JKDLNFGCMHA;
	}
}
