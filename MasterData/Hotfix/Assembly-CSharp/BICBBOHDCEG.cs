using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Framework.Runtime;

public class BICBBOHDCEG
{
	private Dictionary<string, OBOJLHAINBO> PFKMEOOAHCM = new Dictionary<string, OBOJLHAINBO>();

	private Queue<OBOJLHAINBO> GJBMALIMPME = new Queue<OBOJLHAINBO>();

	protected JBMGDGGGIDD ALHHMHBGPNG;

	protected JBMGDGGGIDD NBAPBMEJFKP;

	protected string PAONPEBKCLO;

	protected string HKJABDNMBNG;

	protected readonly byte[] FDABHAKCBBL = new byte[32];

	protected FileSystemComponent BEFOIJEOCPB;

	protected DDDLCOPCDDI JMJAHCFHCCI;

	[CompilerGenerated]
	private string JONHLGCHCKA__BackingField;

	public string EJJHLOPMGLG
	{
		[CompilerGenerated]
		get
		{
			return JONHLGCHCKA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JONHLGCHCKA__BackingField = value;
		}
	}

	public void ADLDIBAGEKP(DDDLCOPCDDI PNJCKEPIINO)
	{
		JMJAHCFHCCI = PNJCKEPIINO;
		FAHJILPELEE();
	}

	public virtual void GMCLLBHDDGA()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0019: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		case 2:
			/*Error: Invalid branch target*/;
		case 3:
			/*Error: Invalid branch target*/;
		}
	}

	public void FBPLJHHBNAL(string LOFOELMBDBM, OBOJLHAINBO ABPEFOGDPBE)
	{
		if (NPMDFNJIGBI(ABPEFOGDPBE))
		{
			PFKMEOOAHCM.Add(LOFOELMBDBM, ABPEFOGDPBE);
		}
	}

	public virtual void LPGHBBNLIFA(FileSystemComponent DJHPIELCLFK, string CLGOIOEBBPA)
	{
		BEFOIJEOCPB = DJHPIELCLFK;
		HKJABDNMBNG = CLGOIOEBBPA;
		string text = Path.Combine(HKJABDNMBNG, PAONPEBKCLO);
		string path = $"builtin_{ClientConfig.ClientVersion.Client}_{ResUtils.CEILOCIKAFC}_{PAONPEBKCLO}";
		string text2 = Path.Combine(HKJABDNMBNG, path);
		if (File.Exists(text2))
		{
			DLFPGCDMLNA(ref NBAPBMEJFKP, text2);
		}
		if (File.Exists(text))
		{
			DLFPGCDMLNA(ref ALHHMHBGPNG, text);
		}
	}

	protected virtual bool HKCFPMJIDCH(OBOJLHAINBO ABPEFOGDPBE)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void KKLOBPJDPKO()
	{
		GJBMALIMPME.Clear();
		foreach (KeyValuePair<string, OBOJLHAINBO> item in PFKMEOOAHCM)
		{
			if (!HKCFPMJIDCH(item.Value))
			{
				GJBMALIMPME.Enqueue(item.Value);
			}
		}
	}

	protected virtual bool KCMGPANNOKO(string OICLNGFHCKK)
	{
		if (NBAPBMEJFKP == null)
		{
			return false;
		}
		if (!NBAPBMEJFKP.CJDLCFCCHMN(OICLNGFHCKK))
		{
			return false;
		}
		return true;
	}

	protected void PGLAIPHJMIG(ref JBMGDGGGIDD KLNHMEDOAFO)
	{
		if (KLNHMEDOAFO == null || BEFOIJEOCPB == null)
		{
			return;
		}
		lock (BEFOIJEOCPB)
		{
			try
			{
				BEFOIJEOCPB.EHELIGCLBBL(KLNHMEDOAFO, JPBKGJINIHD: false);
				KLNHMEDOAFO = null;
			}
			catch (Exception)
			{
			}
		}
	}

	protected virtual bool KEKPPHJECED(string EEGDMEMKDAB, string OICLNGFHCKK)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected void DLFPGCDMLNA(ref JBMGDGGGIDD KLNHMEDOAFO, string LJOKKHADJFE)
	{
		if (BEFOIJEOCPB == null)
		{
			return;
		}
		lock (BEFOIJEOCPB)
		{
			try
			{
				KLNHMEDOAFO = BEFOIJEOCPB?.CHNGNFIBBGG(LJOKKHADJFE, EGBIDPMOOIH.ReadWrite);
			}
			catch (Exception)
			{
			}
		}
	}

	protected virtual bool NPMDFNJIGBI(OBOJLHAINBO ABPEFOGDPBE)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public Queue<OBOJLHAINBO> IIECBIBAEFF()
	{
		return GJBMALIMPME;
	}

	public virtual void GCOIBHGFMOC()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0019: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		case 2:
			/*Error: Invalid branch target*/;
		case 3:
			/*Error: Invalid branch target*/;
		}
	}

	protected virtual void FAHJILPELEE()
	{
	}
}
