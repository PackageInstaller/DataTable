using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using AOTFramework;
using AOTFramework.FileSystem;

internal sealed class APPFKAFMJJA : JBMGDGGGIDD
{
	private static readonly int KDIBJDCHNKO = Marshal.SizeOf(typeof(HeaderData));

	private static readonly int KHNMAPOKOKL = Marshal.SizeOf(typeof(BlockData));

	private static readonly int MEPJHHHPCCA = Marshal.SizeOf(typeof(StringData));

	private static readonly byte[] AMDBJGJAGKP = new byte[4096];

	private readonly string LMIIHGIAILA;

	private readonly EGBIDPMOOIH CBLKIKHLBML;

	private readonly LKIMADEPCBK HOAAJBMBNMO;

	private readonly Dictionary<string, int> POGOMOLJOMN;

	private readonly List<BlockData> MEHPAIBLHNI;

	private readonly global::GKAJPPMJAOM<int, int> GPKDECBGILH;

	private readonly SortedDictionary<int, StringData> KJBBOGFLEKN;

	private readonly Queue<int> JGPLMNPCMJO;

	private readonly Queue<StringData> NKIEDODNGIP;

	private readonly byte[] HHPCFFGGHIF = new byte[4096];

	private HeaderData DGBNFLNJAHM;

	private int BPNFDHNCADF;

	private int JJODNHKHBPB;

	private int FCCFCFBDJEP;

	public string LFHINKPFKOH => LMIIHGIAILA;

	public EGBIDPMOOIH DMNCEJPFOMK => CBLKIKHLBML;

	public int FNBGFAFBOHD => POGOMOLJOMN.Count;

	public int KAPLLDIHGPL => DGBNFLNJAHM.MaxFileCount;

	public int HMDHHDCNIGE(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int INLLLLLKLDA)
	{
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		return HMDHHDCNIGE(LOFOELMBDBM, EJAPKFKLGAL, INLLLLLKLDA, EJAPKFKLGAL.Length - INLLLLLKLDA);
	}

	private void IIKIMCMEOEH()
	{
		DGBNFLNJAHM = DGBNFLNJAHM.SetBlockCount(MEHPAIBLHNI.Count);
		PMBOGLBKANM.HJHBGNIOEKN.HGBIIOIBCDE(DGBNFLNJAHM, KDIBJDCHNKO, HHPCFFGGHIF);
		HOAAJBMBNMO.BMPKMJAHGJB = 0L;
		HOAAJBMBNMO.KKOFLOEDLCF(HHPCFFGGHIF, 0, KDIBJDCHNKO);
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, int MKEMAJFGGCH, byte[] EJAPKFKLGAL, int JKGKBGCPPDN)
	{
		return FIJEGAJMHOE(LOFOELMBDBM, MKEMAJFGGCH, EJAPKFKLGAL, 0, JKGKBGCPPDN);
	}

	public bool FMPBHEECDMI(string LOFOELMBDBM, string FBIHLBMACFJ)
	{
		if (CBLKIKHLBML != EGBIDPMOOIH.Read && CBLKIKHLBML != EGBIDPMOOIH.ReadWrite)
		{
			throw new Exception("File system is not readable.");
		}
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		if (string.IsNullOrEmpty(FBIHLBMACFJ))
		{
			throw new Exception("File path is invalid");
		}
		LOLGDHBNENP lOLGDHBNENP = LMPEJLGIGEJ(LOFOELMBDBM);
		if (!lOLGDHBNENP.AFFJPPPMDLD)
		{
			return false;
		}
		if (File.Exists(FBIHLBMACFJ))
		{
			File.Delete(FBIHLBMACFJ);
		}
		string directoryName = Path.GetDirectoryName(FBIHLBMACFJ);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		using FileStream mLJAAIOBKGA = new FileStream(FBIHLBMACFJ, FileMode.Create, FileAccess.Write, FileShare.None);
		int num = lOLGDHBNENP.LFBGOBBCKDE;
		if (num > 0)
		{
			HOAAJBMBNMO.BMPKMJAHGJB = lOLGDHBNENP.ADFJIOPPCGK;
			return HOAAJBMBNMO.DIIELFEDCEA(mLJAAIOBKGA, num) == num;
		}
		return true;
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, int MKEMAJFGGCH, Stream MLJAAIOBKGA, int JKGKBGCPPDN)
	{
		if (CBLKIKHLBML != EGBIDPMOOIH.Read && CBLKIKHLBML != EGBIDPMOOIH.ReadWrite)
		{
			throw new Exception("File system is not readable.");
		}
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
			HOAAJBMBNMO.BMPKMJAHGJB = lOLGDHBNENP.ADFJIOPPCGK + MKEMAJFGGCH;
			return HOAAJBMBNMO.DIIELFEDCEA(MLJAAIOBKGA, JKGKBGCPPDN);
		}
		return 0;
	}

	public int HMDHHDCNIGE(string LOFOELMBDBM, byte[] EJAPKFKLGAL)
	{
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		return HMDHHDCNIGE(LOFOELMBDBM, EJAPKFKLGAL, 0, EJAPKFKLGAL.Length);
	}

	public bool BCIONBEEPJC(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		if (CBLKIKHLBML != EGBIDPMOOIH.Write && CBLKIKHLBML != EGBIDPMOOIH.ReadWrite)
		{
			throw new Exception("File system is not writable.");
		}
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		if (LOFOELMBDBM.Length > 255)
		{
			throw new Exception($"Name '{LOFOELMBDBM}' is too long.");
		}
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		if (INLLLLLKLDA < 0 || JKGKBGCPPDN < 0 || INLLLLLKLDA + JKGKBGCPPDN > EJAPKFKLGAL.Length)
		{
			throw new Exception("Start index or length is invalid.");
		}
		bool flag = false;
		int value = -1;
		if (POGOMOLJOMN.TryGetValue(LOFOELMBDBM, out value))
		{
			flag = true;
		}
		if (!flag && POGOMOLJOMN.Count >= DGBNFLNJAHM.MaxFileCount)
		{
			return false;
		}
		int num = BAAHDLGGMCP(JKGKBGCPPDN);
		if (num < 0)
		{
			return false;
		}
		if (JKGKBGCPPDN > 0)
		{
			HOAAJBMBNMO.BMPKMJAHGJB = HeaderData.GetClusterOffset(MEHPAIBLHNI.get_Item(num).ClusterIndex);
			HOAAJBMBNMO.KKOFLOEDLCF(EJAPKFKLGAL, INLLLLLKLDA, JKGKBGCPPDN);
		}
		OOJOAADJLLL(LOFOELMBDBM, flag, value, num, JKGKBGCPPDN);
		HOAAJBMBNMO.MLLJGOONJAF();
		return true;
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, int MKEMAJFGGCH, byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		if (CBLKIKHLBML != EGBIDPMOOIH.Read && CBLKIKHLBML != EGBIDPMOOIH.ReadWrite)
		{
			throw new Exception("File system is not readable.");
		}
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
			HOAAJBMBNMO.BMPKMJAHGJB = lOLGDHBNENP.ADFJIOPPCGK + MKEMAJFGGCH;
			return HOAAJBMBNMO.DIIELFEDCEA(EJAPKFKLGAL, INLLLLLKLDA, JKGKBGCPPDN);
		}
		return 0;
	}

	public bool GACHOMNKFBC(string LOFOELMBDBM)
	{
		if (CBLKIKHLBML != EGBIDPMOOIH.Write && CBLKIKHLBML != EGBIDPMOOIH.ReadWrite)
		{
			throw new Exception("File system is not writable.");
		}
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		int value = 0;
		if (!POGOMOLJOMN.TryGetValue(LOFOELMBDBM, out value))
		{
			return false;
		}
		POGOMOLJOMN.Remove(LOFOELMBDBM);
		BlockData blockData = MEHPAIBLHNI.get_Item(value);
		int stringIndex = blockData.StringIndex;
		StringData stringData = KJBBOGFLEKN.get_Item(stringIndex).Clear();
		JGPLMNPCMJO.Enqueue(stringIndex);
		NKIEDODNGIP.Enqueue(stringData);
		KJBBOGFLEKN.Remove(stringIndex);
		CEEOFIJBELO(stringIndex, stringData);
		blockData = blockData.Free();
		MEHPAIBLHNI.set_Item(value, blockData);
		if (!LOIJBMNEPOD(value))
		{
			GPKDECBGILH.LDLOOKIHCMO(blockData.Length, value);
			KINNKOJLKCA(value);
		}
		HOAAJBMBNMO.MLLJGOONJAF();
		return true;
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int JKGKBGCPPDN)
	{
		return FIJEGAJMHOE(LOFOELMBDBM, 0, EJAPKFKLGAL, 0, JKGKBGCPPDN);
	}

	private int NONEIKKOFHO(string IMBDBDFDNLH)
	{
		int num = -1;
		StringData stringData = default;
		num = ((JGPLMNPCMJO.Count <= 0) ? KJBBOGFLEKN.Count : JGPLMNPCMJO.Dequeue());
		if (NKIEDODNGIP.Count > 0)
		{
			stringData = NKIEDODNGIP.Dequeue();
		}
		else
		{
			byte[] array = new byte[255];
			Utility.Random.GetRandomBytes(array);
			stringData = new StringData(0, array);
		}
		stringData = stringData.SetString(IMBDBDFDNLH, DGBNFLNJAHM.GetEncryptBytes());
		KJBBOGFLEKN.Add(num, stringData);
		CEEOFIJBELO(num, stringData);
		return num;
	}

	public byte[] HMDHHDCNIGE(string LOFOELMBDBM)
	{
		if (CBLKIKHLBML != EGBIDPMOOIH.Read && CBLKIKHLBML != EGBIDPMOOIH.ReadWrite)
		{
			throw new Exception("File system is not readable.");
		}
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
			HOAAJBMBNMO.BMPKMJAHGJB = lOLGDHBNENP.ADFJIOPPCGK;
			HOAAJBMBNMO.DIIELFEDCEA(array, 0, num);
		}
		return array;
	}

	public byte[] FIJEGAJMHOE(string LOFOELMBDBM, int MKEMAJFGGCH, int JKGKBGCPPDN)
	{
		if (CBLKIKHLBML != EGBIDPMOOIH.Read && CBLKIKHLBML != EGBIDPMOOIH.ReadWrite)
		{
			throw new Exception("File system is not readable.");
		}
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
			HOAAJBMBNMO.BMPKMJAHGJB = lOLGDHBNENP.ADFJIOPPCGK + MKEMAJFGGCH;
			HOAAJBMBNMO.DIIELFEDCEA(array, 0, JKGKBGCPPDN);
		}
		return array;
	}

	public void DOEAJJMPADO(List<LOLGDHBNENP> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			throw new Exception("Results is invalid.");
		}
		JNPKKNPHAOK.Clear();
		foreach (KeyValuePair<string, int> item in POGOMOLJOMN)
		{
			BlockData blockData = MEHPAIBLHNI.get_Item(item.Value);
			JNPKKNPHAOK.Add(new LOLGDHBNENP(item.Key, HeaderData.GetClusterOffset(blockData.ClusterIndex), blockData.Length));
		}
	}

	public bool CJDLCFCCHMN(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		return POGOMOLJOMN.ContainsKey(LOFOELMBDBM);
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, int MKEMAJFGGCH, byte[] EJAPKFKLGAL)
	{
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		return FIJEGAJMHOE(LOFOELMBDBM, MKEMAJFGGCH, EJAPKFKLGAL, 0, EJAPKFKLGAL.Length);
	}

	private static void DJFALCEKCNB(APPFKAFMJJA KLNHMEDOAFO)
	{
		KLNHMEDOAFO.BPNFDHNCADF = KDIBJDCHNKO;
		KLNHMEDOAFO.JJODNHKHBPB = KLNHMEDOAFO.BPNFDHNCADF + KHNMAPOKOKL * KLNHMEDOAFO.DGBNFLNJAHM.MaxBlockCount;
		KLNHMEDOAFO.FCCFCFBDJEP = (int)HeaderData.GetUpBoundClusterOffset(KLNHMEDOAFO.JJODNHKHBPB + MEPJHHHPCCA * KLNHMEDOAFO.DGBNFLNJAHM.MaxFileCount);
	}

	public byte[] FIJEGAJMHOE(string LOFOELMBDBM, int JKGKBGCPPDN)
	{
		return FIJEGAJMHOE(LOFOELMBDBM, 0, JKGKBGCPPDN);
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, Stream MLJAAIOBKGA, int JKGKBGCPPDN)
	{
		return FIJEGAJMHOE(LOFOELMBDBM, 0, MLJAAIOBKGA, JKGKBGCPPDN);
	}

	private APPFKAFMJJA(string LAIGGDHAOMK, EGBIDPMOOIH KFAPJKBMCHH, LKIMADEPCBK MLJAAIOBKGA)
	{
		if (string.IsNullOrEmpty(LAIGGDHAOMK))
		{
			throw new Exception("Full path is invalid.");
		}
		if (KFAPJKBMCHH == EGBIDPMOOIH.Unspecified)
		{
			throw new Exception("Access is invalid.");
		}
		if (MLJAAIOBKGA == null)
		{
			throw new Exception("Stream is invalid.");
		}
		LMIIHGIAILA = LAIGGDHAOMK;
		CBLKIKHLBML = KFAPJKBMCHH;
		HOAAJBMBNMO = MLJAAIOBKGA;
		POGOMOLJOMN = new Dictionary<string, int>(StringComparer.Ordinal);
		MEHPAIBLHNI = new List<BlockData>();
		GPKDECBGILH = new global::GKAJPPMJAOM<int, int>();
		KJBBOGFLEKN = new SortedDictionary<int, StringData>();
		JGPLMNPCMJO = new Queue<int>();
		NKIEDODNGIP = new Queue<StringData>();
		DGBNFLNJAHM = default;
		BPNFDHNCADF = 0;
		JJODNHKHBPB = 0;
		FCCFCFBDJEP = 0;
		PMBOGLBKANM.HJHBGNIOEKN.KHLIGDNBOJN(4096);
	}

	public int HMDHHDCNIGE(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		if (CBLKIKHLBML != EGBIDPMOOIH.Read && CBLKIKHLBML != EGBIDPMOOIH.ReadWrite)
		{
			throw new Exception("File system is not readable.");
		}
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
		HOAAJBMBNMO.BMPKMJAHGJB = lOLGDHBNENP.ADFJIOPPCGK;
		if (JKGKBGCPPDN > lOLGDHBNENP.LFBGOBBCKDE)
		{
			JKGKBGCPPDN = lOLGDHBNENP.LFBGOBBCKDE;
		}
		if (JKGKBGCPPDN > 0)
		{
			return HOAAJBMBNMO.DIIELFEDCEA(EJAPKFKLGAL, INLLLLLKLDA, JKGKBGCPPDN);
		}
		return 0;
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, byte[] EJAPKFKLGAL)
	{
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		return FIJEGAJMHOE(LOFOELMBDBM, 0, EJAPKFKLGAL, 0, EJAPKFKLGAL.Length);
	}

	public int HMDHHDCNIGE(string LOFOELMBDBM, Stream MLJAAIOBKGA)
	{
		if (CBLKIKHLBML != EGBIDPMOOIH.Read && CBLKIKHLBML != EGBIDPMOOIH.ReadWrite)
		{
			throw new Exception("File system is not readable.");
		}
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
			HOAAJBMBNMO.BMPKMJAHGJB = lOLGDHBNENP.ADFJIOPPCGK;
			return HOAAJBMBNMO.DIIELFEDCEA(MLJAAIOBKGA, num);
		}
		return 0;
	}

	public LOLGDHBNENP LMPEJLGIGEJ(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		int value = 0;
		if (!POGOMOLJOMN.TryGetValue(LOFOELMBDBM, out value))
		{
			return default;
		}
		BlockData blockData = MEHPAIBLHNI.get_Item(value);
		return new LOLGDHBNENP(LOFOELMBDBM, HeaderData.GetClusterOffset(blockData.ClusterIndex), blockData.Length);
	}

	private void CEEOFIJBELO(int IENNJEPLPGO, StringData KDNNFJDBLKM)
	{
		PMBOGLBKANM.HJHBGNIOEKN.HGBIIOIBCDE(KDNNFJDBLKM, MEPJHHHPCCA, HHPCFFGGHIF);
		HOAAJBMBNMO.BMPKMJAHGJB = JJODNHKHBPB + MEPJHHHPCCA * IENNJEPLPGO;
		HOAAJBMBNMO.KKOFLOEDLCF(HHPCFFGGHIF, 0, MEPJHHHPCCA);
	}

	public bool BCIONBEEPJC(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int INLLLLLKLDA)
	{
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		return BCIONBEEPJC(LOFOELMBDBM, EJAPKFKLGAL, INLLLLLKLDA, EJAPKFKLGAL.Length - INLLLLLKLDA);
	}

	private int BAAHDLGGMCP(int JKGKBGCPPDN)
	{
		if (JKGKBGCPPDN <= 0)
		{
			return GILEAHJMHKL();
		}
		JKGKBGCPPDN = (int)HeaderData.GetUpBoundClusterOffset(JKGKBGCPPDN);
		int num = -1;
		global::IBIIKBCBDBP<int> iBIIKBCBDBP = default;
		using (global::GKAJPPMJAOM<int, int>.FKHHBIIMLLB fKHHBIIMLLB = GPKDECBGILH.GGGLCIHLBOA())
		{
			while (fKHHBIIMLLB.MoveNext())
			{
				KeyValuePair<int, global::IBIIKBCBDBP<int>> current = fKHHBIIMLLB.CPBCCELOMJJ;
				if (current.Key >= JKGKBGCPPDN && (num < 0 || num >= current.Key))
				{
					num = current.Key;
					iBIIKBCBDBP = current.Value;
				}
			}
		}
		if (num >= 0)
		{
			if (num > JKGKBGCPPDN && MEHPAIBLHNI.Count >= DGBNFLNJAHM.MaxBlockCount)
			{
				return -1;
			}
			int value = iBIIKBCBDBP.AMIMBJODCHH.Value;
			GPKDECBGILH.BPHECINOEEH(num, value);
			if (num > JKGKBGCPPDN)
			{
				BlockData blockData = MEHPAIBLHNI.get_Item(value);
				MEHPAIBLHNI.set_Item(value, new BlockData(blockData.ClusterIndex, JKGKBGCPPDN));
				KINNKOJLKCA(value);
				int num2 = num - JKGKBGCPPDN;
				int num3 = GILEAHJMHKL();
				MEHPAIBLHNI.set_Item(num3, new BlockData(blockData.ClusterIndex + HeaderData.GetUpBoundClusterCount(JKGKBGCPPDN), num2));
				GPKDECBGILH.LDLOOKIHCMO(num2, num3);
				KINNKOJLKCA(num3);
			}
			return value;
		}
		int num4 = GILEAHJMHKL();
		if (num4 < 0)
		{
			return -1;
		}
		long num5 = HOAAJBMBNMO.LFBGOBBCKDE;
		try
		{
			HOAAJBMBNMO.NJDFOMMNMDG(num5 + JKGKBGCPPDN);
		}
		catch
		{
			return -1;
		}
		MEHPAIBLHNI.set_Item(num4, new BlockData(HeaderData.GetUpBoundClusterCount(num5), JKGKBGCPPDN));
		KINNKOJLKCA(num4);
		return num4;
	}

	public bool EDJGPNJDBAJ(string BMEKHPMPCGC, string PKLAGNOAFOO)
	{
		if (CBLKIKHLBML != EGBIDPMOOIH.Write && CBLKIKHLBML != EGBIDPMOOIH.ReadWrite)
		{
			throw new Exception("File system is not writable.");
		}
		if (string.IsNullOrEmpty(BMEKHPMPCGC))
		{
			throw new Exception("Old name is invalid.");
		}
		if (string.IsNullOrEmpty(PKLAGNOAFOO))
		{
			throw new Exception("New name is invalid.");
		}
		if (PKLAGNOAFOO.Length > 255)
		{
			throw new Exception($"New name '{PKLAGNOAFOO}' is too long.");
		}
		if (BMEKHPMPCGC == PKLAGNOAFOO)
		{
			return true;
		}
		if (POGOMOLJOMN.ContainsKey(PKLAGNOAFOO))
		{
			return false;
		}
		int value = 0;
		if (!POGOMOLJOMN.TryGetValue(BMEKHPMPCGC, out value))
		{
			return false;
		}
		int stringIndex = MEHPAIBLHNI.get_Item(value).StringIndex;
		StringData stringData = KJBBOGFLEKN.get_Item(stringIndex).SetString(PKLAGNOAFOO, DGBNFLNJAHM.GetEncryptBytes());
		KJBBOGFLEKN.set_Item(stringIndex, stringData);
		CEEOFIJBELO(stringIndex, stringData);
		POGOMOLJOMN.Add(PKLAGNOAFOO, value);
		POGOMOLJOMN.Remove(BMEKHPMPCGC);
		HOAAJBMBNMO.MLLJGOONJAF();
		return true;
	}

	private int GILEAHJMHKL()
	{
		global::IBIIKBCBDBP<int> FMDDONDECMJ = default;
		if (GPKDECBGILH.PJLPKNLMIEL(0, out FMDDONDECMJ))
		{
			int value = FMDDONDECMJ.AMIMBJODCHH.Value;
			GPKDECBGILH.BPHECINOEEH(0, value);
			return value;
		}
		if (MEHPAIBLHNI.Count < DGBNFLNJAHM.MaxBlockCount)
		{
			int count = MEHPAIBLHNI.Count;
			MEHPAIBLHNI.Add(BlockData.Empty);
			IIKIMCMEOEH();
			return count;
		}
		return -1;
	}

	public void KDJGOAOGOLM()
	{
		HOAAJBMBNMO.ENGADFKMDHK();
		POGOMOLJOMN.Clear();
		MEHPAIBLHNI.Clear();
		GPKDECBGILH.NIJCKENBIHJ();
		KJBBOGFLEKN.Clear();
		JGPLMNPCMJO.Clear();
		NKIEDODNGIP.Clear();
		BPNFDHNCADF = 0;
		JJODNHKHBPB = 0;
		FCCFCFBDJEP = 0;
	}

	private StringData BDCDFDIMHFH(int IENNJEPLPGO)
	{
		HOAAJBMBNMO.BMPKMJAHGJB = JJODNHKHBPB + MEPJHHHPCCA * IENNJEPLPGO;
		HOAAJBMBNMO.DIIELFEDCEA(HHPCFFGGHIF, 0, MEPJHHHPCCA);
		return PMBOGLBKANM.HJHBGNIOEKN.CNJCKOCFKHN<StringData>(MEPJHHHPCCA, HHPCFFGGHIF);
	}

	private bool LOIJBMNEPOD(int EKFDODEPDNE)
	{
		BlockData value = MEHPAIBLHNI.get_Item(EKFDODEPDNE);
		if (value.Length <= 0)
		{
			return false;
		}
		int num = -1;
		int num2 = -1;
		int num3 = value.ClusterIndex + HeaderData.GetUpBoundClusterCount(value.Length);
		using (global::GKAJPPMJAOM<int, int>.FKHHBIIMLLB fKHHBIIMLLB = GPKDECBGILH.GGGLCIHLBOA())
		{
			while (fKHHBIIMLLB.MoveNext())
			{
				KeyValuePair<int, global::IBIIKBCBDBP<int>> current = fKHHBIIMLLB.CPBCCELOMJJ;
				if (current.Key <= 0)
				{
					continue;
				}
				int upBoundClusterCount = HeaderData.GetUpBoundClusterCount(current.Key);
				using global::IBIIKBCBDBP<int>.GHPKHINNDGD gHPKHINNDGD = current.Value.GGGLCIHLBOA();
				while (gHPKHINNDGD.MoveNext())
				{
					int current2 = gHPKHINNDGD.CPBCCELOMJJ;
					BlockData blockData = MEHPAIBLHNI.get_Item(current2);
					if (blockData.ClusterIndex + upBoundClusterCount == value.ClusterIndex)
					{
						num = current2;
					}
					else if (blockData.ClusterIndex == num3)
					{
						num2 = current2;
					}
				}
			}
		}
		if (num < 0 && num2 < 0)
		{
			return false;
		}
		GPKDECBGILH.BPHECINOEEH(value.Length, EKFDODEPDNE);
		if (num >= 0)
		{
			BlockData blockData2 = MEHPAIBLHNI.get_Item(num);
			GPKDECBGILH.BPHECINOEEH(blockData2.Length, num);
			value = new BlockData(blockData2.ClusterIndex, blockData2.Length + value.Length);
			MEHPAIBLHNI.set_Item(num, BlockData.Empty);
			GPKDECBGILH.LDLOOKIHCMO(0, num);
			KINNKOJLKCA(num);
		}
		if (num2 >= 0)
		{
			BlockData blockData3 = MEHPAIBLHNI.get_Item(num2);
			GPKDECBGILH.BPHECINOEEH(blockData3.Length, num2);
			value = new BlockData(value.ClusterIndex, value.Length + blockData3.Length);
			MEHPAIBLHNI.set_Item(num2, BlockData.Empty);
			GPKDECBGILH.LDLOOKIHCMO(0, num2);
			KINNKOJLKCA(num2);
		}
		MEHPAIBLHNI.set_Item(EKFDODEPDNE, value);
		GPKDECBGILH.LDLOOKIHCMO(value.Length, EKFDODEPDNE);
		KINNKOJLKCA(EKFDODEPDNE);
		return true;
	}

	public bool BCIONBEEPJC(string LOFOELMBDBM, Stream MLJAAIOBKGA)
	{
		if (CBLKIKHLBML != EGBIDPMOOIH.Write && CBLKIKHLBML != EGBIDPMOOIH.ReadWrite)
		{
			throw new Exception("File system is not writable.");
		}
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		if (LOFOELMBDBM.Length > 255)
		{
			throw new Exception($"Name '{LOFOELMBDBM}' is too long.");
		}
		if (MLJAAIOBKGA == null)
		{
			throw new Exception("Stream is invalid.");
		}
		if (!MLJAAIOBKGA.CanRead)
		{
			throw new Exception("Stream is not readable.");
		}
		bool flag = false;
		int value = -1;
		if (POGOMOLJOMN.TryGetValue(LOFOELMBDBM, out value))
		{
			flag = true;
		}
		if (!flag && POGOMOLJOMN.Count >= DGBNFLNJAHM.MaxFileCount)
		{
			return false;
		}
		int num = (int)(MLJAAIOBKGA.Length - MLJAAIOBKGA.Position);
		int num2 = BAAHDLGGMCP(num);
		if (num2 < 0)
		{
			return false;
		}
		if (num > 0)
		{
			HOAAJBMBNMO.BMPKMJAHGJB = HeaderData.GetClusterOffset(MEHPAIBLHNI.get_Item(num2).ClusterIndex);
			HOAAJBMBNMO.KKOFLOEDLCF(MLJAAIOBKGA, num);
		}
		OOJOAADJLLL(LOFOELMBDBM, flag, value, num2, num);
		HOAAJBMBNMO.MLLJGOONJAF();
		return true;
	}

	private void OOJOAADJLLL(string LOFOELMBDBM, bool JEONJBEMBMM, int EAPIJGIGKAI, int BEPCDGBFOAO, int JKGKBGCPPDN)
	{
		BlockData blockData = MEHPAIBLHNI.get_Item(BEPCDGBFOAO);
		if (JEONJBEMBMM)
		{
			BlockData blockData2 = MEHPAIBLHNI.get_Item(EAPIJGIGKAI);
			blockData = new BlockData(blockData2.StringIndex, blockData.ClusterIndex, JKGKBGCPPDN);
			MEHPAIBLHNI.set_Item(BEPCDGBFOAO, blockData);
			KINNKOJLKCA(BEPCDGBFOAO);
			blockData2 = blockData2.Free();
			MEHPAIBLHNI.set_Item(EAPIJGIGKAI, blockData2);
			if (!LOIJBMNEPOD(EAPIJGIGKAI))
			{
				GPKDECBGILH.LDLOOKIHCMO(blockData2.Length, EAPIJGIGKAI);
				KINNKOJLKCA(EAPIJGIGKAI);
			}
		}
		else
		{
			int stringIndex = NONEIKKOFHO(LOFOELMBDBM);
			blockData = new BlockData(stringIndex, blockData.ClusterIndex, JKGKBGCPPDN);
			MEHPAIBLHNI.set_Item(BEPCDGBFOAO, blockData);
			KINNKOJLKCA(BEPCDGBFOAO);
		}
		if (JEONJBEMBMM)
		{
			POGOMOLJOMN.set_Item(LOFOELMBDBM, BEPCDGBFOAO);
		}
		else
		{
			POGOMOLJOMN.Add(LOFOELMBDBM, BEPCDGBFOAO);
		}
	}

	public bool BCIONBEEPJC(string LOFOELMBDBM, string FBIHLBMACFJ)
	{
		if (string.IsNullOrEmpty(FBIHLBMACFJ))
		{
			throw new Exception("File path is invalid");
		}
		if (!File.Exists(FBIHLBMACFJ))
		{
			return false;
		}
		using FileStream mLJAAIOBKGA = new FileStream(FBIHLBMACFJ, FileMode.Open, FileAccess.Read, FileShare.Read);
		return BCIONBEEPJC(LOFOELMBDBM, mLJAAIOBKGA);
	}

	public static APPFKAFMJJA CPHAJOBJLKL(string LAIGGDHAOMK, EGBIDPMOOIH KFAPJKBMCHH, LKIMADEPCBK MLJAAIOBKGA, int LLLPDEAEIHF, int BIDECOOCPDN)
	{
		if (LLLPDEAEIHF <= 0)
		{
			throw new Exception("Max file count is invalid.");
		}
		if (BIDECOOCPDN <= 0)
		{
			throw new Exception("Max block count is invalid.");
		}
		if (LLLPDEAEIHF > BIDECOOCPDN)
		{
			throw new Exception("Max file count can not larger than max block count.");
		}
		APPFKAFMJJA aPPFKAFMJJA = new APPFKAFMJJA(LAIGGDHAOMK, KFAPJKBMCHH, MLJAAIOBKGA);
		aPPFKAFMJJA.DGBNFLNJAHM = new HeaderData(LLLPDEAEIHF, BIDECOOCPDN);
		DJFALCEKCNB(aPPFKAFMJJA);
		lock (AMDBJGJAGKP)
		{
			PMBOGLBKANM.HJHBGNIOEKN.HGBIIOIBCDE(aPPFKAFMJJA.DGBNFLNJAHM, KDIBJDCHNKO, AMDBJGJAGKP);
			try
			{
				MLJAAIOBKGA.KKOFLOEDLCF(AMDBJGJAGKP, 0, KDIBJDCHNKO);
				MLJAAIOBKGA.NJDFOMMNMDG(aPPFKAFMJJA.FCCFCFBDJEP);
				return aPPFKAFMJJA;
			}
			catch
			{
				aPPFKAFMJJA.KDJGOAOGOLM();
				return null;
			}
		}
	}

	public LOLGDHBNENP[] DOEAJJMPADO()
	{
		int num = 0;
		LOLGDHBNENP[] array = new LOLGDHBNENP[POGOMOLJOMN.Count];
		foreach (KeyValuePair<string, int> item in POGOMOLJOMN)
		{
			BlockData blockData = MEHPAIBLHNI.get_Item(item.Value);
			array[num++] = new LOLGDHBNENP(item.Key, HeaderData.GetClusterOffset(blockData.ClusterIndex), blockData.Length);
		}
		return array;
	}

	public int FIJEGAJMHOE(string LOFOELMBDBM, byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		return FIJEGAJMHOE(LOFOELMBDBM, 0, EJAPKFKLGAL, INLLLLLKLDA, JKGKBGCPPDN);
	}

	public bool BCIONBEEPJC(string LOFOELMBDBM, byte[] EJAPKFKLGAL)
	{
		if (EJAPKFKLGAL == null)
		{
			throw new Exception("Buffer is invalid.");
		}
		return BCIONBEEPJC(LOFOELMBDBM, EJAPKFKLGAL, 0, EJAPKFKLGAL.Length);
	}

	private void KINNKOJLKCA(int BEPCDGBFOAO)
	{
		PMBOGLBKANM.HJHBGNIOEKN.HGBIIOIBCDE(MEHPAIBLHNI.get_Item(BEPCDGBFOAO), KHNMAPOKOKL, HHPCFFGGHIF);
		HOAAJBMBNMO.BMPKMJAHGJB = BPNFDHNCADF + KHNMAPOKOKL * BEPCDGBFOAO;
		long iMBDBDFDNLH = HOAAJBMBNMO.BMPKMJAHGJB;
		HOAAJBMBNMO.KKOFLOEDLCF(HHPCFFGGHIF, 0, KHNMAPOKOKL);
		long iMBDBDFDNLH2 = HOAAJBMBNMO.BMPKMJAHGJB;
		HOAAJBMBNMO.BMPKMJAHGJB = iMBDBDFDNLH;
		byte[] array = new byte[KHNMAPOKOKL];
		HOAAJBMBNMO.DIIELFEDCEA(array, 0, KHNMAPOKOKL);
		BlockData blockData = PMBOGLBKANM.HJHBGNIOEKN.CNJCKOCFKHN<BlockData>(KHNMAPOKOKL, array);
		if (blockData.ClusterIndex == MEHPAIBLHNI.get_Item(BEPCDGBFOAO).ClusterIndex && blockData.StringIndex == MEHPAIBLHNI.get_Item(BEPCDGBFOAO).StringIndex && blockData.Length == MEHPAIBLHNI.get_Item(BEPCDGBFOAO).Length)
		{
			for (int i = 0; i < KHNMAPOKOKL; i++)
			{
				_ = HHPCFFGGHIF[i];
				_ = array[i];
			}
		}
		HOAAJBMBNMO.BMPKMJAHGJB = iMBDBDFDNLH2;
	}

	public static APPFKAFMJJA HCNACLAIJAB(string LAIGGDHAOMK, EGBIDPMOOIH KFAPJKBMCHH, LKIMADEPCBK MLJAAIOBKGA)
	{
		APPFKAFMJJA aPPFKAFMJJA = new APPFKAFMJJA(LAIGGDHAOMK, KFAPJKBMCHH, MLJAAIOBKGA);
		lock (AMDBJGJAGKP)
		{
			MLJAAIOBKGA.DIIELFEDCEA(AMDBJGJAGKP, 0, KDIBJDCHNKO);
			aPPFKAFMJJA.DGBNFLNJAHM = PMBOGLBKANM.HJHBGNIOEKN.CNJCKOCFKHN<HeaderData>(KDIBJDCHNKO, AMDBJGJAGKP);
			if (!aPPFKAFMJJA.DGBNFLNJAHM.IsValid)
			{
				return null;
			}
			DJFALCEKCNB(aPPFKAFMJJA);
			if (aPPFKAFMJJA.MEHPAIBLHNI.Capacity < aPPFKAFMJJA.DGBNFLNJAHM.BlockCount)
			{
				aPPFKAFMJJA.MEHPAIBLHNI.Capacity = aPPFKAFMJJA.DGBNFLNJAHM.BlockCount;
			}
			for (int i = 0; i < aPPFKAFMJJA.DGBNFLNJAHM.BlockCount; i++)
			{
				MLJAAIOBKGA.DIIELFEDCEA(AMDBJGJAGKP, 0, KHNMAPOKOKL);
				BlockData item = PMBOGLBKANM.HJHBGNIOEKN.CNJCKOCFKHN<BlockData>(KHNMAPOKOKL, AMDBJGJAGKP);
				aPPFKAFMJJA.MEHPAIBLHNI.Add(item);
			}
		}
		for (int j = 0; j < aPPFKAFMJJA.MEHPAIBLHNI.Count; j++)
		{
			BlockData blockData = aPPFKAFMJJA.MEHPAIBLHNI.get_Item(j);
			if (blockData.Using)
			{
				StringData value = aPPFKAFMJJA.BDCDFDIMHFH(blockData.StringIndex);
				aPPFKAFMJJA.KJBBOGFLEKN.Add(blockData.StringIndex, value);
				string key = value.GetString(aPPFKAFMJJA.DGBNFLNJAHM.GetEncryptBytes());
				aPPFKAFMJJA.POGOMOLJOMN.ContainsKey(key);
				aPPFKAFMJJA.POGOMOLJOMN.Add(key, j);
			}
			else
			{
				aPPFKAFMJJA.GPKDECBGILH.LDLOOKIHCMO(blockData.Length, j);
			}
		}
		int num = 0;
		foreach (KeyValuePair<int, StringData> item2 in aPPFKAFMJJA.KJBBOGFLEKN)
		{
			while (num < item2.Key)
			{
				aPPFKAFMJJA.JGPLMNPCMJO.Enqueue(num++);
			}
			num++;
		}
		return aPPFKAFMJJA;
	}
}
