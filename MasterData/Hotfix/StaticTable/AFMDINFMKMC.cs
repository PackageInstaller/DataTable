using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AFMDINFMKMC : FNJFJGIKAEC, IMessage<AFMDINFMKMC>, IMessage, IEquatable<AFMDINFMKMC>, IDeepCloneable<AFMDINFMKMC>
{
	private static readonly MessageParser<AFMDINFMKMC> MMNJJHHIGGP = new MessageParser<AFMDINFMKMC>(() => new AFMDINFMKMC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FBIOEEDHCCA = 2;

	private uint ANJANGGFHBD;

	public const int DCNILFMJKJN = 3;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int CBJPOENHIHP = 4;

	private uint MJBCDIEELCI;

	public const int PBHEIAHKNJD = 5;

	private string GNLIAMDGJOG = "";

	public const int LGGHMEGCALN = 6;

	private uint MJLALMLBKDN;

	public const int OEIBMLKLDLK = 7;

	private uint CBCOGMJEDDI;

	[DebuggerNonUserCode]
	public static MessageParser<AFMDINFMKMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneUnlockFunctionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPAKIMLEGHO
	{
		get
		{
			return ANJANGGFHBD;
		}
		set
		{
			ANJANGGFHBD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BACOFLHIHAM
	{
		get
		{
			return MJBCDIEELCI;
		}
		set
		{
			MJBCDIEELCI = value;
		}
	}

	[DebuggerNonUserCode]
	public string LPKNPCOLKDJ
	{
		get
		{
			return GNLIAMDGJOG;
		}
		set
		{
			GNLIAMDGJOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EJPKLBMDCCI
	{
		get
		{
			return CBCOGMJEDDI;
		}
		set
		{
			CBCOGMJEDDI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IMHEEMOMFHG => JPAKIMLEGHO;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public uint LLKLNEIEIJE => BACOFLHIHAM;

	public string LJOKKHADJFE => LPKNPCOLKDJ;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public uint AGHCBEEMCKG => EJPKLBMDCCI;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JPAKIMLEGHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JPAKIMLEGHO);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (BACOFLHIHAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BACOFLHIHAM);
		}
		if (LPKNPCOLKDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(LPKNPCOLKDJ);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (EJPKLBMDCCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EJPKLBMDCCI);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AFMDINFMKMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (JPAKIMLEGHO != FAGMGGJEEDO.JPAKIMLEGHO)
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (BACOFLHIHAM != FAGMGGJEEDO.BACOFLHIHAM)
		{
			return false;
		}
		if (LPKNPCOLKDJ != FAGMGGJEEDO.LPKNPCOLKDJ)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (EJPKLBMDCCI != FAGMGGJEEDO.EJPKLBMDCCI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JPAKIMLEGHO != 0)
		{
			num ^= JPAKIMLEGHO.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (BACOFLHIHAM != 0)
		{
			num ^= BACOFLHIHAM.GetHashCode();
		}
		if (LPKNPCOLKDJ.Length != 0)
		{
			num ^= LPKNPCOLKDJ.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (EJPKLBMDCCI != 0)
		{
			num ^= EJPKLBMDCCI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AFMDINFMKMC Clone()
	{
		return new AFMDINFMKMC(this);
	}

	[DebuggerNonUserCode]
	public AFMDINFMKMC(AFMDINFMKMC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANJANGGFHBD = FAGMGGJEEDO.ANJANGGFHBD;
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		MJBCDIEELCI = FAGMGGJEEDO.MJBCDIEELCI;
		GNLIAMDGJOG = FAGMGGJEEDO.GNLIAMDGJOG;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		CBCOGMJEDDI = FAGMGGJEEDO.CBCOGMJEDDI;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AFMDINFMKMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JPAKIMLEGHO != 0)
		{
			JPAKIMLEGHO = FAGMGGJEEDO.JPAKIMLEGHO;
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.BACOFLHIHAM != 0)
		{
			BACOFLHIHAM = FAGMGGJEEDO.BACOFLHIHAM;
		}
		if (FAGMGGJEEDO.LPKNPCOLKDJ.Length != 0)
		{
			LPKNPCOLKDJ = FAGMGGJEEDO.LPKNPCOLKDJ;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.EJPKLBMDCCI != 0)
		{
			EJPKLBMDCCI = FAGMGGJEEDO.EJPKLBMDCCI;
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JPAKIMLEGHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 32u:
				BACOFLHIHAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				LPKNPCOLKDJ = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EJPKLBMDCCI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AFMDINFMKMC()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFMDINFMKMC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JPAKIMLEGHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPAKIMLEGHO);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (BACOFLHIHAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BACOFLHIHAM);
		}
		if (LPKNPCOLKDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LPKNPCOLKDJ);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (EJPKLBMDCCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJPKLBMDCCI);
		}
		return num;
	}
}
