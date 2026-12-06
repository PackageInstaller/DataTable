using System;
using System.IO;
using UnityEngine;

public sealed class GBBMEHOMKHL : LKIMADEPCBK
{
	private static readonly string DFGNDJNHEBD;

	private static readonly int BOEPCJEJPGJ;

	private static readonly AndroidJavaObject LGMPMCHJNCB;

	private static readonly IntPtr ADDHIGEPIFF;

	private static readonly jvalue[] OPNMLOKBIGP;

	private readonly AndroidJavaObject GFFALHNLAIH;

	private readonly IntPtr DOPDDOIENCJ;

	protected internal override long BMPKMJAHGJB
	{
		get
		{
			throw new Exception("Get position is not supported in AndroidFileSystemStream.");
		}
		set
		{
			FJHOBBDJDBP(value, SeekOrigin.Begin);
		}
	}

	protected internal override long LFBGOBBCKDE => CGGGMJKMBHO();

	private int CJEPBHMKBJI(int JKGKBGCPPDN, out byte[] PLDNADKNAIA)
	{
		IntPtr intPtr = AndroidJNI.NewByteArray(JKGKBGCPPDN);
		int num = 0;
		int num2 = JKGKBGCPPDN;
		while (num2 > 0)
		{
			OPNMLOKBIGP[0] = new jvalue
			{
				l = intPtr
			};
			OPNMLOKBIGP[1] = new jvalue
			{
				i = num
			};
			OPNMLOKBIGP[2] = new jvalue
			{
				i = num2
			};
			int num3 = AndroidJNI.CallIntMethod(DOPDDOIENCJ, ADDHIGEPIFF, OPNMLOKBIGP);
			if (num3 <= 0)
			{
				break;
			}
			num += num3;
			num2 -= num3;
		}
		PLDNADKNAIA = AndroidJNI.FromByteArray(intPtr);
		AndroidJNI.DeleteLocalRef(intPtr);
		return num;
	}

	private int CJEPBHMKBJI()
	{
		return GFFALHNLAIH.Call<int>("read", Array.Empty<object>());
	}

	protected internal override int DIIELFEDCEA(byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		byte[] PLDNADKNAIA = null;
		int num = CJEPBHMKBJI(JKGKBGCPPDN, out PLDNADKNAIA);
		Array.Copy(PLDNADKNAIA, 0, EJAPKFKLGAL, INLLLLLKLDA, num);
		return num;
	}

	protected internal override void MLLJGOONJAF()
	{
		throw new Exception("Flush is not supported in AndroidFileSystemStream.");
	}

	private long GNBMBAHPFMD(long MKEMAJFGGCH)
	{
		return GFFALHNLAIH.Call<long>("skip", new object[1] { MKEMAJFGGCH });
	}

	private AndroidJavaObject BBNGCMMABIK(string OICLNGFHCKK)
	{
		return LGMPMCHJNCB.Call<AndroidJavaObject>("open", new object[1] { OICLNGFHCKK });
	}

	protected internal override void CLNKDGHHHDO(byte IMBDBDFDNLH)
	{
		throw new Exception("WriteByte is not supported in AndroidFileSystemStream.");
	}

	private int CGGGMJKMBHO()
	{
		return GFFALHNLAIH.Call<int>("available", Array.Empty<object>());
	}

	protected internal override void ENGADFKMDHK()
	{
		GHMEMLOHDDF();
		GFFALHNLAIH.Dispose();
	}

	protected internal override void NJDFOMMNMDG(long JKGKBGCPPDN)
	{
		throw new Exception("SetLength is not supported in AndroidFileSystemStream.");
	}

	protected internal override int LNKDGOMIAMC()
	{
		return CJEPBHMKBJI();
	}

	public GBBMEHOMKHL(string LAIGGDHAOMK, EGBIDPMOOIH KFAPJKBMCHH, bool NDDDAAMFJBO)
	{
		if (string.IsNullOrEmpty(LAIGGDHAOMK))
		{
			throw new Exception("Full path is invalid.");
		}
		if (KFAPJKBMCHH != EGBIDPMOOIH.Read)
		{
			throw new Exception($"'{KFAPJKBMCHH}' is not supported in AndroidFileSystemStream.");
		}
		if (NDDDAAMFJBO)
		{
			throw new Exception("Create new is not supported in AndroidFileSystemStream.");
		}
		int num = LAIGGDHAOMK.LastIndexOf(DFGNDJNHEBD, StringComparison.Ordinal);
		if (num < 0)
		{
			throw new Exception("Can not find split flag in full path.");
		}
		string oICLNGFHCKK = LAIGGDHAOMK.Substring(num + BOEPCJEJPGJ);
		GFFALHNLAIH = BBNGCMMABIK(oICLNGFHCKK);
		if (GFFALHNLAIH == null)
		{
			throw new Exception($"Open file '{LAIGGDHAOMK}' from Android asset manager failure.");
		}
		DOPDDOIENCJ = GFFALHNLAIH.GetRawObject();
	}

	private void GHMEMLOHDDF()
	{
		GFFALHNLAIH.Call("close");
	}

	protected internal override void FJHOBBDJDBP(long MKEMAJFGGCH, SeekOrigin FPCBBCBABEO)
	{
		switch (FPCBBCBABEO)
		{
		case SeekOrigin.End:
			FJHOBBDJDBP(LFBGOBBCKDE + MKEMAJFGGCH, SeekOrigin.Begin);
			return;
		case SeekOrigin.Begin:
			CBFICBEFGHH();
			break;
		}
		while (MKEMAJFGGCH > 0)
		{
			long num = GNBMBAHPFMD(MKEMAJFGGCH);
			if (num < 0)
			{
				break;
			}
			MKEMAJFGGCH -= num;
		}
	}

	static GBBMEHOMKHL()
	{
		DFGNDJNHEBD = "!/assets/";
		BOEPCJEJPGJ = DFGNDJNHEBD.Length;
		LGMPMCHJNCB = null;
		ADDHIGEPIFF = IntPtr.Zero;
		OPNMLOKBIGP = null;
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer") ?? throw new Exception("Unity player is invalid.");
		AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity") ?? throw new Exception("Current activity is invalid.");
		LGMPMCHJNCB = androidJavaObject.Call<AndroidJavaObject>("getAssets", Array.Empty<object>()) ?? throw new Exception("Asset manager is invalid.");
		IntPtr intPtr = AndroidJNI.FindClass("java/io/InputStream");
		ADDHIGEPIFF = AndroidJNIHelper.GetMethodID(intPtr, "read", "([BII)I");
		OPNMLOKBIGP = new jvalue[3];
		AndroidJNI.DeleteLocalRef(intPtr);
		androidJavaObject.Dispose();
		androidJavaClass.Dispose();
	}

	protected internal override void KKOFLOEDLCF(byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		throw new Exception("Write is not supported in AndroidFileSystemStream.");
	}

	private void CBFICBEFGHH()
	{
		GFFALHNLAIH.Call("reset");
	}
}
