using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using Framework.Runtime;

public class DEPLDDGEGJN : GLCCCDLNBFP
{
	[CompilerGenerated]
	private List<string> AEPCGIDFGIM__BackingField;

	public List<string> CACBHFDOLCO
	{
		[CompilerGenerated]
		get
		{
			return AEPCGIDFGIM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AEPCGIDFGIM__BackingField = value;
		}
	}

	public DEPLDDGEGJN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override bool NPMDFNJIGBI(OBOJLHAINBO ABPEFOGDPBE)
	{
		if (CACBHFDOLCO != null)
		{
			string[] array = ABPEFOGDPBE.BPOBEPCMNIC.Split('/');
			if (array.Length == 2 && !CACBHFDOLCO.Contains(array[1]))
			{
				return false;
			}
		}
		if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".bundle", StringComparison.Ordinal))
		{
			return true;
		}
		if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".json", StringComparison.Ordinal))
		{
			return true;
		}
		if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".bin", StringComparison.Ordinal))
		{
			return true;
		}
		if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".hash", StringComparison.Ordinal))
		{
			return true;
		}
		if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".cfg", StringComparison.Ordinal))
		{
			return true;
		}
		return base.NPMDFNJIGBI(ABPEFOGDPBE);
	}

	protected override void CCJCMMIDCJH()
	{
		base.CCJCMMIDCJH();
	}

	protected override bool HKCFPMJIDCH(OBOJLHAINBO ABPEFOGDPBE)
	{
		if (ALHHMHBGPNG == null)
		{
			return false;
		}
		if (File.Exists(ABPEFOGDPBE.ILGALCAHIDL) && ALHHMHBGPNG.CJDLCFCCHMN(ABPEFOGDPBE.BPOBEPCMNIC))
		{
			ALHHMHBGPNG.HMDHHDCNIGE(ABPEFOGDPBE.BPOBEPCMNIC, FDABHAKCBBL);
			if (Encoding.ASCII.GetString(FDABHAKCBBL) == ABPEFOGDPBE.DHJJFJMHEAJ)
			{
				return true;
			}
		}
		return false;
	}

	public override void LPGHBBNLIFA(FileSystemComponent DJHPIELCLFK, string CLGOIOEBBPA)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("AssetBundleVersion"));
		PAONPEBKCLO = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
		base.LPGHBBNLIFA(DJHPIELCLFK, CLGOIOEBBPA);
	}
}
