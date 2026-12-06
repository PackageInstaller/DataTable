using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class ALJIKAHIJIO : BPDMJCEPANF
{
	[CompilerGenerated]
	private uint JCBNAMLEPNC__BackingField;

	[CompilerGenerated]
	private object DBDGBIGEOIM__BackingField;

	[CompilerGenerated]
	private object BPDNCHOKBHI__BackingField;

	private Action<ALJIKAHIJIO> MBHAFIFIHMN;

	public uint CNENGNCGGEA
	{
		[CompilerGenerated]
		get
		{
			return JCBNAMLEPNC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCBNAMLEPNC__BackingField = value;
		}
	}

	public object PGLIFEADPLM
	{
		[CompilerGenerated]
		get
		{
			return DBDGBIGEOIM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DBDGBIGEOIM__BackingField = value;
		}
	}

	public object NGKDJOAJPGD
	{
		[CompilerGenerated]
		get
		{
			return BPDNCHOKBHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BPDNCHOKBHI__BackingField = value;
		}
	}

	public void KBLCJDNEPII(uint CNENGNCGGEA, object PGLIFEADPLM, object NGKDJOAJPGD, Action<ALJIKAHIJIO> LEIGMIBJIPM)
	{
		this.CNENGNCGGEA = CNENGNCGGEA;
		this.PGLIFEADPLM = PGLIFEADPLM;
		this.NGKDJOAJPGD = NGKDJOAJPGD;
		MBHAFIFIHMN = LEIGMIBJIPM;
	}

	protected override void GMCLLBHDDGA(bool DMABCFMOFHP)
	{
		CNENGNCGGEA = 0u;
		PGLIFEADPLM = null;
		NGKDJOAJPGD = null;
		MBHAFIFIHMN?.Invoke(this);
		MBHAFIFIHMN = null;
	}

	protected override void HPEMFOAJBLD()
	{
		try
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(CNENGNCGGEA, this);
		}
		catch
		{
			ICGIBJMKKJL.HCACLDKOOCC($"Dz Guide Error... EventID:{CNENGNCGGEA}");
		}
	}

	public ALJIKAHIJIO()
	{
	}

	public ALJIKAHIJIO(uint CNENGNCGGEA, object KLEKEKBHFIK, object FCMKJABEDAA)
	{
		this.CNENGNCGGEA = CNENGNCGGEA;
		PGLIFEADPLM = KLEKEKBHFIK;
		NGKDJOAJPGD = FCMKJABEDAA;
	}
}
