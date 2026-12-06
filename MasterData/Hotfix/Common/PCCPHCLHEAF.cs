using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

[Obsolete]
public class PCCPHCLHEAF
{
	[CompilerGenerated]
	private FDCHPMPNOCK FOCMGDICGHH__BackingField;

	public Dictionary<uint, Func<object[], object>> DAEILEJCKBJ = new Dictionary<uint, Func<object[], object>>();

	public Dictionary<uint, string> HBONDAIABJL = new Dictionary<uint, string>();

	[CompilerGenerated]
	private MMAGDKMKLKC KMFKOIFHLNC__BackingField;

	public FDCHPMPNOCK CBIAKIPKELF
	{
		[CompilerGenerated]
		get
		{
			return FOCMGDICGHH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FOCMGDICGHH__BackingField = value;
		}
	}

	public MMAGDKMKLKC JGBNNKNEGOJ
	{
		[CompilerGenerated]
		get
		{
			return KMFKOIFHLNC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KMFKOIFHLNC__BackingField = value;
		}
	}

	public PCCPHCLHEAF(FDCHPMPNOCK FOAEOJLEJPE)
	{
		CBIAKIPKELF = FOAEOJLEJPE;
		if (FOAEOJLEJPE.OIBBBJCAJJP != 0)
		{
			JGBNNKNEGOJ = LKPKEOCIFAI.HBOIENIDKDF.GetDataById(CBIAKIPKELF.OIBBBJCAJJP);
		}
	}
}
