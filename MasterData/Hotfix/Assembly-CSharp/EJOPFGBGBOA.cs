using System;
using System.IO;

public sealed class EJOPFGBGBOA : LKIMADEPCBK, IDisposable
{
	private readonly FileStream GFFALHNLAIH;

	protected internal override long BMPKMJAHGJB
	{
		get
		{
			return GFFALHNLAIH.Position;
		}
		set
		{
			GFFALHNLAIH.Position = value;
		}
	}

	protected internal override long LFBGOBBCKDE => GFFALHNLAIH.Length;

	protected internal override int LNKDGOMIAMC()
	{
		return GFFALHNLAIH.ReadByte();
	}

	protected internal override void ENGADFKMDHK()
	{
		GFFALHNLAIH.Close();
	}

	protected internal override void FJHOBBDJDBP(long MKEMAJFGGCH, SeekOrigin FPCBBCBABEO)
	{
		GFFALHNLAIH.Seek(MKEMAJFGGCH, FPCBBCBABEO);
	}

	protected internal override int DIIELFEDCEA(byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		return GFFALHNLAIH.Read(EJAPKFKLGAL, INLLLLLKLDA, JKGKBGCPPDN);
	}

	protected internal override void NJDFOMMNMDG(long JKGKBGCPPDN)
	{
		GFFALHNLAIH.SetLength(JKGKBGCPPDN);
	}

	protected internal override void KKOFLOEDLCF(byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN)
	{
		GFFALHNLAIH.Write(EJAPKFKLGAL, INLLLLLKLDA, JKGKBGCPPDN);
	}

	protected internal override void MLLJGOONJAF()
	{
		GFFALHNLAIH.Flush();
	}

	protected internal override void CLNKDGHHHDO(byte IMBDBDFDNLH)
	{
		GFFALHNLAIH.WriteByte(IMBDBDFDNLH);
	}

	public void Dispose()
	{
		GFFALHNLAIH.Dispose();
	}

	public EJOPFGBGBOA(string LAIGGDHAOMK, EGBIDPMOOIH KFAPJKBMCHH, bool NDDDAAMFJBO)
	{
		if (string.IsNullOrEmpty(LAIGGDHAOMK))
		{
			throw new Exception("Full path is invalid.");
		}
		switch (KFAPJKBMCHH)
		{
		case EGBIDPMOOIH.Read:
			GFFALHNLAIH = new FileStream(LAIGGDHAOMK, FileMode.Open, FileAccess.Read, FileShare.Read);
			break;
		case EGBIDPMOOIH.Write:
			GFFALHNLAIH = new FileStream(LAIGGDHAOMK, NDDDAAMFJBO ? FileMode.Create : FileMode.Open, FileAccess.Write, FileShare.Read);
			break;
		case EGBIDPMOOIH.ReadWrite:
			GFFALHNLAIH = new FileStream(LAIGGDHAOMK, NDDDAAMFJBO ? FileMode.Create : FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
			break;
		default:
			throw new Exception("Access is invalid.");
		}
	}
}
