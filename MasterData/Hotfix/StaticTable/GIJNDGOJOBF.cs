using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GIJNDGOJOBF : FNJFJGIKAEC, IMessage<GIJNDGOJOBF>, IMessage, IEquatable<GIJNDGOJOBF>, IDeepCloneable<GIJNDGOJOBF>
{
	private static readonly MessageParser<GIJNDGOJOBF> MMNJJHHIGGP = new MessageParser<GIJNDGOJOBF>(() => new GIJNDGOJOBF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DECGGIIJIKP = 2;

	private uint MOPJNFMDPEG;

	public const int ADPDJHAPKEB = 3;

	private uint OCFEFLMNFDH;

	public const int ANDGAPJHICK = 4;

	private static readonly MapField<uint, uint>.Codec PKBEBKDKNEA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> MDKGCHAPDEJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GIJNDGOJOBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaClothesExchangeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IHFKPKKOAGP
	{
		get
		{
			return MOPJNFMDPEG;
		}
		set
		{
			MOPJNFMDPEG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBIPLPPPFFN
	{
		get
		{
			return OCFEFLMNFDH;
		}
		set
		{
			OCFEFLMNFDH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IHACBMHLDFM => MDKGCHAPDEJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ALGILLNAJGE => IHFKPKKOAGP;

	public uint OIAPNLFMIFI => BBIPLPPPFFN;

	public MapField<uint, uint> AHAKCEDFIBO => IHACBMHLDFM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IHFKPKKOAGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHFKPKKOAGP);
		}
		if (BBIPLPPPFFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBIPLPPPFFN);
		}
		return num + MDKGCHAPDEJ.CalculateSize(PKBEBKDKNEA);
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
				IHFKPKKOAGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BBIPLPPPFFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				MDKGCHAPDEJ.AddEntriesFrom(NJLELAOLJLP, PKBEBKDKNEA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GIJNDGOJOBF(GIJNDGOJOBF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOPJNFMDPEG = FAGMGGJEEDO.MOPJNFMDPEG;
		OCFEFLMNFDH = FAGMGGJEEDO.OCFEFLMNFDH;
		MDKGCHAPDEJ = FAGMGGJEEDO.MDKGCHAPDEJ.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(GIJNDGOJOBF FAGMGGJEEDO)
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
		if (IHFKPKKOAGP != FAGMGGJEEDO.IHFKPKKOAGP)
		{
			return false;
		}
		if (BBIPLPPPFFN != FAGMGGJEEDO.BBIPLPPPFFN)
		{
			return false;
		}
		if (!IHACBMHLDFM.Equals(FAGMGGJEEDO.IHACBMHLDFM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GIJNDGOJOBF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IHFKPKKOAGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IHFKPKKOAGP);
		}
		if (BBIPLPPPFFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BBIPLPPPFFN);
		}
		MDKGCHAPDEJ.WriteTo(PIDKCNDGKEF, PKBEBKDKNEA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IHFKPKKOAGP != 0)
		{
			num ^= IHFKPKKOAGP.GetHashCode();
		}
		if (BBIPLPPPFFN != 0)
		{
			num ^= BBIPLPPPFFN.GetHashCode();
		}
		return num ^ IHACBMHLDFM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GIJNDGOJOBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IHFKPKKOAGP != 0)
			{
				IHFKPKKOAGP = FAGMGGJEEDO.IHFKPKKOAGP;
			}
			if (FAGMGGJEEDO.BBIPLPPPFFN != 0)
			{
				BBIPLPPPFFN = FAGMGGJEEDO.BBIPLPPPFFN;
			}
			MDKGCHAPDEJ.Add(FAGMGGJEEDO.MDKGCHAPDEJ);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GIJNDGOJOBF Clone()
	{
		return new GIJNDGOJOBF(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GIJNDGOJOBF()
	{
	}
}
