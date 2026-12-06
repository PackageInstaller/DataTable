using System;
using System.IO;
using System.Runtime.CompilerServices;

public sealed class IMJBBLKLMKI : IDisposable
{
	[CompilerGenerated]
	private string LGJHBPBEEMH__BackingField;

	private StreamWriter MGPPBLECAEN;

	public string HJMCMGEMJGJ
	{
		[CompilerGenerated]
		get
		{
			return LGJHBPBEEMH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LGJHBPBEEMH__BackingField = value;
		}
	}

	private static string CNLMEOAJDHB => $"-------------------------- {DateTime.Now} --------------------------\n";

	private static string IIBCKMFOGGA
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: stloc 2 (out-of-bounds)*/;
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Unknown opcode: 0xF0*/;
		}
	}

	private static string NPFIMMGKEMM
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: stloc 2 (out-of-bounds)*/;
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Unknown opcode: 0xF0*/;
		}
	}

	public void CMHFCBLMKEL(string FCMKJABEDAA)
	{
		KKOFLOEDLCF(CNLMEOAJDHB);
		KKOFLOEDLCF(FCMKJABEDAA);
	}

	private void KKOFLOEDLCF(string FCMKJABEDAA)
	{
		if (MGPPBLECAEN != null && MGPPBLECAEN.BaseStream.CanWrite)
		{
			MGPPBLECAEN.WriteLine(FCMKJABEDAA);
		}
	}

	public IMJBBLKLMKI(string FBIHLBMACFJ)
	{
		try
		{
			HJMCMGEMJGJ = FBIHLBMACFJ;
			if (!Directory.Exists(HJMCMGEMJGJ))
			{
				Directory.CreateDirectory(HJMCMGEMJGJ);
			}
			string text = "Log_" + IIBCKMFOGGA + ".txt";
			FileStream stream = new FileStream(HJMCMGEMJGJ + "/" + text, FileMode.OpenOrCreate);
			MGPPBLECAEN = new StreamWriter(stream);
			KKOFLOEDLCF(string.Concat("*********************************************************\nSystem Start at ", DateTime.Now, "\n*********************************************************\n"));
		}
		catch (Exception)
		{
		}
	}

	public void Dispose()
	{
		if (MGPPBLECAEN != null)
		{
			KKOFLOEDLCF(string.Concat("*********************************************************\nSystem Shutdown at ", DateTime.Now, "\n*********************************************************\n"));
			MGPPBLECAEN.Close();
			MGPPBLECAEN = null;
		}
	}
}
