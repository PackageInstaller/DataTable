using System;
using System.Collections.Generic;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AOTFramework;
using AOTFramework.FileSystem;
using Unity.Collections.LowLevel.Unsafe;

internal sealed class NFPNALGNEKF : JBMGDGGGIDD
{
	private struct BMFANIMAOEP : IEquatable<BMFANIMAOEP>
	{
		private long BPNGJFLNKEA;

		private long IOBJJHNEPDJ;

		private long ANGHINOEGPA;

		private long DHHGECAMLOL;

		private long NNAFONLJHHN;

		private long MJPBBOGAFHP;

		private long GBNAAKMLGPB;

		private long PMKOKMHLGJK;

		private long JNMLJAIJFOB;

		private long LMNOGADLDCB;

		private long CJFPOHMHFAI;

		private long CHCPCLPHGBB;

		private long NMMJNOEMICE;

		private long HGHNGICGEIH;

		private long CEKEIKKOGPG;

		private long HALKHDHIHME;

		private long LLIDJAFGLPI;

		private long JLFICDDONGA;

		private long IJFHEPOGBIP;

		private long AMEKHHDKBPG;

		private long CAEIJMMFEBP;

		private long HGENLFOALAD;

		private long MFMCNKBCBFD;

		private long ADCFONENOOM;

		private long ONIKDPAKABJ;

		private long IGBDODAKAEK;

		private long AABJHFHGNHP;

		private long GBBOCJIGLAI;

		private long FICKCMNLHNI;

		private long HPMCCLHNDNN;

		private long DKJPEEOBGIE;

		private long NBGECPBNKIB;

		private static readonly byte[] FKLAJLCAMGD = new byte[256];

		private unsafe byte LFBGOBBCKDE => *(byte*)BPNGJFLNKEA;

		public unsafe bool Equals(BMFANIMAOEP FAGMGGJEEDO)
		{
			fixed (BMFANIMAOEP* ptr = &this)
			{
				return UnsafeUtility.MemCmp(ptr, &FAGMGGJEEDO, *(byte*)ptr) == 0;
			}
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is BMFANIMAOEP fAGMGGJEEDO)
			{
				return Equals(fAGMGGJEEDO);
			}
			return false;
		}

		[SpecialName]
		public static bool DPCKPIFHMEG(BMFANIMAOEP MDANKFBCFDK, BMFANIMAOEP KOKKONFAHHP)
		{
			return MDANKFBCFDK.Equals(KOKKONFAHHP);
		}

		public unsafe static BMFANIMAOEP JAFOHIEOJMD(string EFBNCCHMFCE, byte[] NJPCKEPNGIE)
		{
			BMFANIMAOEP result = default;
			if (string.IsNullOrEmpty(EFBNCCHMFCE))
			{
				return result;
			}
			int bytes = Utility.Converter.GetBytes(EFBNCCHMFCE, FKLAJLCAMGD);
			if (bytes > 255)
			{
				throw new Exception($"String '{EFBNCCHMFCE}' is too long.");
			}
			Utility.Encryption.GetSelfXorBytes(FKLAJLCAMGD, NJPCKEPNGIE);
			fixed (byte* fKLAJLCAMGD = FKLAJLCAMGD)
			{
				*(byte*)(&result.BPNGJFLNKEA) = (byte)bytes;
				UnsafeUtility.MemCpy((byte*)(&result.BPNGJFLNKEA) + 1, fKLAJLCAMGD, bytes);
			}
			return result;
		}

		public unsafe string IEHPKLPNECJ(byte[] NJPCKEPNGIE)
		{
			if (LFBGOBBCKDE <= 0)
			{
				return null;
			}
			fixed (byte* fKLAJLCAMGD = FKLAJLCAMGD)
			{
				fixed (BMFANIMAOEP* source = &this)
				{
					UnsafeUtility.MemCpy(fKLAJLCAMGD, source, LFBGOBBCKDE + 1);
				}
			}
			Utility.Encryption.GetSelfXorBytes(FKLAJLCAMGD, 1, LFBGOBBCKDE, NJPCKEPNGIE);
			return Utility.Converter.GetString(FKLAJLCAMGD, 1, LFBGOBBCKDE);
		}

		public unsafe override int GetHashCode()
		{
			int num = 0;
			fixed (BMFANIMAOEP* ptr = &this)
			{
				for (int i = 0; i < *(byte*)ptr; i++)
				{
					num = (num * 397) ^ ((byte*)ptr)[i];
				}
			}
			return num;
		}

		[SpecialName]
		public static bool IBNIKKECHNI(BMFANIMAOEP MDANKFBCFDK, BMFANIMAOEP KOKKONFAHHP)
		{
			return !MDANKFBCFDK.Equals(KOKKONFAHHP);
		}
	}

	private static readonly int KDIBJDCHNKO = Marshal.SizeOf(typeof(HeaderData));

	private static readonly int KHNMAPOKOKL = Marshal.SizeOf(typeof(BlockData));

	private static readonly int MEPJHHHPCCA = Marshal.SizeOf(typeof(StringData));

	private readonly string LMIIHGIAILA;

	private unsafe BlockData* MEHPAIBLHNI;

	private Dictionary<BMFANIMAOEP, int> POGOMOLJOMN;

	private HeaderData DGBNFLNJAHM;

	private int BPNFDHNCADF;

	private int JJODNHKHBPB;

	private int FCCFCFBDJEP;

	private MemoryMappedFile KLEOACKPCFN;

	private MemoryMappedViewAccessor AJGLHONLBEP;

	private unsafe byte* CEAPOLOMDIP;

	private byte[] JBOJMDBBJKE = new byte[4096];

	public string LFHINKPFKOH => LMIIHGIAILA;

	public EGBIDPMOOIH DMNCEJPFOMK => EGBIDPMOOIH.Read;

	public int FNBGFAFBOHD => POGOMOLJOMN.Count;

	public int KAPLLDIHGPL => DGBNFLNJAHM.MaxFileCount;

	public unsafe int HMDHHDCNIGE(string LOFOELMBDBM, Stream MLJAAIOBKGA)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		if (MLJAAIOBKGA == null)
		{
			throw new Exception("Stream is invalid.");
		}
		if (!MLJAAIOBKGA.CanWrite)
		{
			throw new Exception("Stream is not writable.");
		}
		LOLGDHBNENP lOLGDHBNENP = LMPEJLGIGEJ(LOFOELMBDBM);
		if (!lOLGDHBNENP.AFFJPPPMDLD)
		{
			return 0;
		}
		int num = lOLGDHBNENP.LFBGOBBCKDE;
		if (num > 0)
		{
			byte* source = CEAPOLOMDIP + lOLGDHBNENP.ADFJIOPPCGK;
			int i = 0;
			fixed (byte* jBOJMDBBJKE = JBOJMDBBJKE)
			{
				int num2;
				for (; i < num; i += num2)
				{
					num2 = Math.Min(0, Math.Max(JBOJMDBBJKE.Length, num - i));
					UnsafeUtility.MemCpy(jBOJMDBBJKE, source, num2);
					MLJAAIOBKGA.Write(JBOJMDBBJKE, 0, num2);
				}
			}
			return i;
		}
		return 0;
	}

	public bool BCIONBEEPJC(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int INLLLLLKLDA)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public unsafe byte[] FIJEGAJMHOE(string LOFOELMBDBM, int MKEMAJFGGCH, int JKGKBGCPPDN)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		if (MKEMAJFGGCH < 0)
		{
			throw new Exception("Index is invalid.");
		}
		if (JKGKBGCPPDN < 0)
		{
			throw new Exception("Length is invalid.");
		}
		LOLGDHBNENP lOLGDHBNENP = LMPEJLGIGEJ(LOFOELMBDBM);
		if (!lOLGDHBNENP.AFFJPPPMDLD)
		{
			return null;
		}
		if (MKEMAJFGGCH > lOLGDHBNENP.LFBGOBBCKDE)
		{
			MKEMAJFGGCH = lOLGDHBNENP.LFBGOBBCKDE;
		}
		int num = lOLGDHBNENP.LFBGOBBCKDE - MKEMAJFGGCH;
		if (JKGKBGCPPDN > num)
		{
			JKGKBGCPPDN = num;
		}
		byte[] array = new byte[JKGKBGCPPDN];
		if (JKGKBGCPPDN > 0)
		{
			fixed (byte* destination = array)
			{
				UnsafeUtility.MemCpy(destination, CEAPOLOMDIP + lOLGDHBNENP.ADFJIOPPCGK + MKEMAJFGGCH, JKGKBGCPPDN);
			}
		}
		return array;
	}

	public bool CJDLCFCCHMN(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		return POGOMOLJOMN.ContainsKey(BMFANIMAOEP.JAFOHIEOJMD(LOFOELMBDBM, DGBNFLNJAHM.GetEncryptBytes()));
	}

	public unsafe void DOEAJJMPADO(List<LOLGDHBNENP> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			throw new Exception("Results is invalid.");
		}
		JNPKKNPHAOK.Clear();
		foreach (BMFANIMAOEP key in POGOMOLJOMN.Keys)
		{
			BlockData blockData = MEHPAIBLHNI[POGOMOLJOMN.get_Item(key)];
			JNPKKNPHAOK.Add(new LOLGDHBNENP(key.IEHPKLPNECJ(DGBNFLNJAHM.GetEncryptBytes()), HeaderData.GetClusterOffset(blockData.ClusterIndex), blockData.Length));
		}
	}

	public bool FMPBHEECDMI(string LOFOELMBDBM, string FBIHLBMACFJ)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public int HMDHHDCNIGE(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int INLLLLLKLDA)
	{
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		return HMDHHDCNIGE(LOFOELMBDBM, EJAPKFKLGAL, INLLLLLKLDA, EJAPKFKLGAL.Length - INLLLLLKLDA);
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		return FIJEGAJMHOE(LOFOELMBDBM, 0, EJAPKFKLGAL, INLLLLLKLDA, JKGKBGCPPDN);
	}

	private unsafe NFPNALGNEKF(string LAIGGDHAOMK)
	{
		if (string.IsNullOrEmpty(LAIGGDHAOMK))
		{
			throw new Exception("Full path is invalid.");
		}
		LMIIHGIAILA = LAIGGDHAOMK;
		if (LMIIHGIAILA.Length > 240)
		{
			LMIIHGIAILA = "\\\\?\\" + LMIIHGIAILA.Replace("\\\\?\\", "");
		}
		DGBNFLNJAHM = default;
		BPNFDHNCADF = 0;
		JJODNHKHBPB = 0;
		FCCFCFBDJEP = 0;
		KLEOACKPCFN = MemoryMappedFile.CreateFromFile(LMIIHGIAILA, FileMode.Open);
		AJGLHONLBEP = KLEOACKPCFN.CreateViewAccessor(0L, 0L);
		AJGLHONLBEP.SafeMemoryMappedViewHandle.AcquirePointer(ref CEAPOLOMDIP);
	}

	public byte[] FIJEGAJMHOE(string LOFOELMBDBM, int JKGKBGCPPDN)
	{
		return FIJEGAJMHOE(LOFOELMBDBM, 0, JKGKBGCPPDN);
	}

	public unsafe LOLGDHBNENP[] DOEAJJMPADO()
	{
		int num = 0;
		LOLGDHBNENP[] array = new LOLGDHBNENP[POGOMOLJOMN.Count];
		foreach (BMFANIMAOEP key in POGOMOLJOMN.Keys)
		{
			BlockData blockData = MEHPAIBLHNI[POGOMOLJOMN.get_Item(key)];
			array[num++] = new LOLGDHBNENP(key.IEHPKLPNECJ(DGBNFLNJAHM.GetEncryptBytes()), HeaderData.GetClusterOffset(blockData.ClusterIndex), blockData.Length);
		}
		return array;
	}

	public unsafe int FIJEGAJMHOE(string LOFOELMBDBM, int MKEMAJFGGCH, byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		if (MKEMAJFGGCH < 0)
		{
			throw new Exception("Index is invalid.");
		}
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		if (INLLLLLKLDA < 0 || JKGKBGCPPDN < 0 || INLLLLLKLDA + JKGKBGCPPDN > EJAPKFKLGAL.Length)
		{
			throw new Exception("Start index or length is invalid.");
		}
		LOLGDHBNENP lOLGDHBNENP = LMPEJLGIGEJ(LOFOELMBDBM);
		if (!lOLGDHBNENP.AFFJPPPMDLD)
		{
			return 0;
		}
		if (MKEMAJFGGCH > lOLGDHBNENP.LFBGOBBCKDE)
		{
			MKEMAJFGGCH = lOLGDHBNENP.LFBGOBBCKDE;
		}
		int num = lOLGDHBNENP.LFBGOBBCKDE - MKEMAJFGGCH;
		if (JKGKBGCPPDN > num)
		{
			JKGKBGCPPDN = num;
		}
		if (JKGKBGCPPDN > 0)
		{
			fixed (byte* ptr = EJAPKFKLGAL)
			{
				UnsafeUtility.MemCpy(ptr + INLLLLLKLDA, CEAPOLOMDIP + lOLGDHBNENP.ADFJIOPPCGK + MKEMAJFGGCH, JKGKBGCPPDN);
				return JKGKBGCPPDN;
			}
		}
		return 0;
	}

	public unsafe int HMDHHDCNIGE(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		if (INLLLLLKLDA < 0 || JKGKBGCPPDN < 0 || INLLLLLKLDA + JKGKBGCPPDN > EJAPKFKLGAL.Length)
		{
			throw new Exception("Start index or length is invalid.");
		}
		LOLGDHBNENP lOLGDHBNENP = LMPEJLGIGEJ(LOFOELMBDBM);
		if (!lOLGDHBNENP.AFFJPPPMDLD)
		{
			return 0;
		}
		if (JKGKBGCPPDN > lOLGDHBNENP.LFBGOBBCKDE)
		{
			JKGKBGCPPDN = lOLGDHBNENP.LFBGOBBCKDE;
		}
		if (JKGKBGCPPDN > 0)
		{
			fixed (byte* ptr = EJAPKFKLGAL)
			{
				UnsafeUtility.MemCpy(ptr + INLLLLLKLDA, CEAPOLOMDIP + lOLGDHBNENP.ADFJIOPPCGK, JKGKBGCPPDN);
				return JKGKBGCPPDN;
			}
		}
		return 0;
	}

	public bool BCIONBEEPJC(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public unsafe void KDJGOAOGOLM()
	{
		POGOMOLJOMN.Clear();
		BPNFDHNCADF = 0;
		JJODNHKHBPB = 0;
		FCCFCFBDJEP = 0;
		KLEOACKPCFN?.Dispose();
		AJGLHONLBEP?.SafeMemoryMappedViewHandle.ReleasePointer();
		AJGLHONLBEP?.Dispose();
		CEAPOLOMDIP = null;
	}

	private unsafe BMFANIMAOEP BDCDFDIMHFH(int IENNJEPLPGO)
	{
		return Unsafe.AsRef<BMFANIMAOEP>(CEAPOLOMDIP + JJODNHKHBPB + MEPJHHHPCCA * IENNJEPLPGO);
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int JKGKBGCPPDN)
	{
		return FIJEGAJMHOE(LOFOELMBDBM, 0, EJAPKFKLGAL, 0, JKGKBGCPPDN);
	}

	private unsafe void BALENGOOMOE()
	{
		fixed (byte* jBOJMDBBJKE = JBOJMDBBJKE)
		{
			UnsafeUtility.MemCpy(jBOJMDBBJKE, CEAPOLOMDIP, KDIBJDCHNKO);
			DGBNFLNJAHM = PMBOGLBKANM.HJHBGNIOEKN.CNJCKOCFKHN<HeaderData>(KDIBJDCHNKO, JBOJMDBBJKE);
		}
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, byte[] EJAPKFKLGAL)
	{
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		return FIJEGAJMHOE(LOFOELMBDBM, 0, EJAPKFKLGAL, 0, EJAPKFKLGAL.Length);
	}

	public int HMDHHDCNIGE(string LOFOELMBDBM, byte[] EJAPKFKLGAL)
	{
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		return HMDHHDCNIGE(LOFOELMBDBM, EJAPKFKLGAL, 0, EJAPKFKLGAL.Length);
	}

	public bool BCIONBEEPJC(string LOFOELMBDBM, byte[] EJAPKFKLGAL)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool EDJGPNJDBAJ(string BMEKHPMPCGC, string PKLAGNOAFOO)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private unsafe void GDOODBNONBC()
	{
		BPNFDHNCADF = KDIBJDCHNKO;
		JJODNHKHBPB = BPNFDHNCADF + KHNMAPOKOKL * DGBNFLNJAHM.MaxBlockCount;
		FCCFCFBDJEP = (int)HeaderData.GetUpBoundClusterOffset(JJODNHKHBPB + MEPJHHHPCCA * DGBNFLNJAHM.MaxFileCount);
		MEHPAIBLHNI = (BlockData*)(CEAPOLOMDIP + BPNFDHNCADF);
		POGOMOLJOMN = new Dictionary<BMFANIMAOEP, int>();
		for (int i = 0; i < DGBNFLNJAHM.BlockCount; i++)
		{
			BlockData blockData = MEHPAIBLHNI[i];
			if (blockData.Using)
			{
				POGOMOLJOMN.Add(BDCDFDIMHFH(blockData.StringIndex), i);
			}
		}
	}

	public bool BCIONBEEPJC(string LOFOELMBDBM, Stream MLJAAIOBKGA)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool GACHOMNKFBC(string LOFOELMBDBM)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public unsafe int FIJEGAJMHOE(string LOFOELMBDBM, int MKEMAJFGGCH, Stream MLJAAIOBKGA, int JKGKBGCPPDN)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		if (MKEMAJFGGCH < 0)
		{
			throw new Exception("Index is invalid.");
		}
		if (MLJAAIOBKGA == null)
		{
			throw new Exception("Stream is invalid.");
		}
		if (!MLJAAIOBKGA.CanWrite)
		{
			throw new Exception("Stream is not writable.");
		}
		if (JKGKBGCPPDN < 0)
		{
			throw new Exception("Length is invalid.");
		}
		LOLGDHBNENP lOLGDHBNENP = LMPEJLGIGEJ(LOFOELMBDBM);
		if (!lOLGDHBNENP.AFFJPPPMDLD)
		{
			return 0;
		}
		if (MKEMAJFGGCH > lOLGDHBNENP.LFBGOBBCKDE)
		{
			MKEMAJFGGCH = lOLGDHBNENP.LFBGOBBCKDE;
		}
		int num = lOLGDHBNENP.LFBGOBBCKDE - MKEMAJFGGCH;
		if (JKGKBGCPPDN > num)
		{
			JKGKBGCPPDN = num;
		}
		if (JKGKBGCPPDN > 0)
		{
			byte* source = CEAPOLOMDIP + MKEMAJFGGCH;
			int i = 0;
			fixed (byte* jBOJMDBBJKE = JBOJMDBBJKE)
			{
				int num2;
				for (; i < JKGKBGCPPDN; i += num2)
				{
					num2 = Math.Min(0, Math.Max(JBOJMDBBJKE.Length, JKGKBGCPPDN - i));
					UnsafeUtility.MemCpy(jBOJMDBBJKE, source, num2);
					MLJAAIOBKGA.Write(JBOJMDBBJKE, 0, num2);
				}
			}
			return i;
		}
		return 0;
	}

	public unsafe byte[] HMDHHDCNIGE(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		LOLGDHBNENP lOLGDHBNENP = LMPEJLGIGEJ(LOFOELMBDBM);
		if (!lOLGDHBNENP.AFFJPPPMDLD)
		{
			return null;
		}
		int num = lOLGDHBNENP.LFBGOBBCKDE;
		byte[] array = new byte[num];
		if (num > 0)
		{
			fixed (byte* destination = array)
			{
				UnsafeUtility.MemCpy(destination, CEAPOLOMDIP + lOLGDHBNENP.ADFJIOPPCGK, num);
			}
		}
		return array;
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, int MKEMAJFGGCH, byte[] EJAPKFKLGAL, int JKGKBGCPPDN)
	{
		return FIJEGAJMHOE(LOFOELMBDBM, MKEMAJFGGCH, EJAPKFKLGAL, 0, JKGKBGCPPDN);
	}

	public bool BCIONBEEPJC(string LOFOELMBDBM, string FBIHLBMACFJ)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public unsafe LOLGDHBNENP LMPEJLGIGEJ(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		int value = 0;
		if (!POGOMOLJOMN.TryGetValue(BMFANIMAOEP.JAFOHIEOJMD(LOFOELMBDBM, DGBNFLNJAHM.GetEncryptBytes()), out value))
		{
			return default;
		}
		BlockData blockData = MEHPAIBLHNI[value];
		return new LOLGDHBNENP(LOFOELMBDBM, HeaderData.GetClusterOffset(blockData.ClusterIndex), blockData.Length);
	}

	public static NFPNALGNEKF HCNACLAIJAB(string LAIGGDHAOMK)
	{
		NFPNALGNEKF nFPNALGNEKF = new NFPNALGNEKF(LAIGGDHAOMK);
		nFPNALGNEKF.BALENGOOMOE();
		if (!nFPNALGNEKF.DGBNFLNJAHM.IsValid)
		{
			return null;
		}
		nFPNALGNEKF.GDOODBNONBC();
		return nFPNALGNEKF;
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, int MKEMAJFGGCH, byte[] EJAPKFKLGAL)
	{
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		return FIJEGAJMHOE(LOFOELMBDBM, MKEMAJFGGCH, EJAPKFKLGAL, 0, EJAPKFKLGAL.Length);
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, Stream MLJAAIOBKGA, int JKGKBGCPPDN)
	{
		return FIJEGAJMHOE(LOFOELMBDBM, 0, MLJAAIOBKGA, JKGKBGCPPDN);
	}
}
