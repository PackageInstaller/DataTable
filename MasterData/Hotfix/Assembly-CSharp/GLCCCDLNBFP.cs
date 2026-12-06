using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Framework.Runtime;

public class GLCCCDLNBFP
{
	private Dictionary<string, OBOJLHAINBO> PFKMEOOAHCM = new Dictionary<string, OBOJLHAINBO>();

	protected Queue<OBOJLHAINBO> GJBMALIMPME = new Queue<OBOJLHAINBO>();

	protected JBMGDGGGIDD ALHHMHBGPNG;

	protected string PAONPEBKCLO;

	protected string HKJABDNMBNG;

	protected readonly byte[] FDABHAKCBBL = new byte[32];

	protected FileSystemComponent BEFOIJEOCPB;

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

	protected virtual bool HKCFPMJIDCH(OBOJLHAINBO ABPEFOGDPBE)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public unsafe virtual void GMCLLBHDDGA()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(double*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xCD*/;
	}

	public unsafe virtual void GCOIBHGFMOC()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(double*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xCD*/;
	}

	protected virtual void CCJCMMIDCJH()
	{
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
		CCJCMMIDCJH();
	}

	public virtual void LPGHBBNLIFA(FileSystemComponent DJHPIELCLFK, string CLGOIOEBBPA)
	{
		BEFOIJEOCPB = DJHPIELCLFK;
		HKJABDNMBNG = CLGOIOEBBPA;
		string text = Path.Combine(HKJABDNMBNG, PAONPEBKCLO);
		if (File.Exists(text))
		{
			DLFPGCDMLNA(ref ALHHMHBGPNG, text);
		}
	}

	public Queue<OBOJLHAINBO> IIECBIBAEFF()
	{
		return GJBMALIMPME;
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

	public void FBPLJHHBNAL(string LOFOELMBDBM, OBOJLHAINBO ABPEFOGDPBE)
	{
		if (NPMDFNJIGBI(ABPEFOGDPBE))
		{
			PFKMEOOAHCM.Add(LOFOELMBDBM, ABPEFOGDPBE);
		}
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
}
