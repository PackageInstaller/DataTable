using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DKOELFLDODN : FNJFJGIKAEC, IMessage<DKOELFLDODN>, IMessage, IEquatable<DKOELFLDODN>, IDeepCloneable<DKOELFLDODN>
{
	private static readonly MessageParser<DKOELFLDODN> MMNJJHHIGGP = new MessageParser<DKOELFLDODN>(() => new DKOELFLDODN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GNBKDNJMDMG = 2;

	private static readonly FieldCodec<uint> KHCBPLGHICJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> IJGJCIJFIOH = new RepeatedField<uint>();

	public const int AIELIMDIJJM = 3;

	private bool EPOLECAPKPI;

	public const int JGGHJKFHGDB = 4;

	private static readonly FieldCodec<uint> BPKPHIPEBII = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> OLPJOGMOFKI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DKOELFLDODN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemTutorialMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> GCJPPKFIMNA => IJGJCIJFIOH;

	[DebuggerNonUserCode]
	public bool BMEAOJCMJOB
	{
		get
		{
			return EPOLECAPKPI;
		}
		set
		{
			EPOLECAPKPI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PANLKDCBJBA => OLPJOGMOFKI;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> KHFGLHBFLCD => GCJPPKFIMNA;

	public bool JJOHADAKGIM => BMEAOJCMJOB;

	public RepeatedField<uint> GIEDGHCPHFO => PANLKDCBJBA;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += IJGJCIJFIOH.CalculateSize(KHCBPLGHICJ);
		if (BMEAOJCMJOB)
		{
			num += 2;
		}
		return num + OLPJOGMOFKI.CalculateSize(BPKPHIPEBII);
	}

	[DebuggerNonUserCode]
	public DKOELFLDODN Clone()
	{
		return new DKOELFLDODN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKOELFLDODN);
	}

	[DebuggerNonUserCode]
	public DKOELFLDODN(DKOELFLDODN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IJGJCIJFIOH = FAGMGGJEEDO.IJGJCIJFIOH.Clone();
		EPOLECAPKPI = FAGMGGJEEDO.EPOLECAPKPI;
		OLPJOGMOFKI = FAGMGGJEEDO.OLPJOGMOFKI.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= IJGJCIJFIOH.GetHashCode();
		if (BMEAOJCMJOB)
		{
			num ^= BMEAOJCMJOB.GetHashCode();
		}
		return num ^ OLPJOGMOFKI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(DKOELFLDODN FAGMGGJEEDO)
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
		if (!IJGJCIJFIOH.Equals(FAGMGGJEEDO.IJGJCIJFIOH))
		{
			return false;
		}
		if (BMEAOJCMJOB != FAGMGGJEEDO.BMEAOJCMJOB)
		{
			return false;
		}
		if (!OLPJOGMOFKI.Equals(FAGMGGJEEDO.OLPJOGMOFKI))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
			case 18u:
				IJGJCIJFIOH.AddEntriesFrom(NJLELAOLJLP, KHCBPLGHICJ);
				break;
			case 24u:
				BMEAOJCMJOB = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
			case 34u:
				OLPJOGMOFKI.AddEntriesFrom(NJLELAOLJLP, BPKPHIPEBII);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DKOELFLDODN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			IJGJCIJFIOH.Add(FAGMGGJEEDO.IJGJCIJFIOH);
			if (FAGMGGJEEDO.BMEAOJCMJOB)
			{
				BMEAOJCMJOB = FAGMGGJEEDO.BMEAOJCMJOB;
			}
			OLPJOGMOFKI.Add(FAGMGGJEEDO.OLPJOGMOFKI);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		IJGJCIJFIOH.WriteTo(PIDKCNDGKEF, KHCBPLGHICJ);
		if (BMEAOJCMJOB)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(BMEAOJCMJOB);
		}
		OLPJOGMOFKI.WriteTo(PIDKCNDGKEF, BPKPHIPEBII);
	}

	[DebuggerNonUserCode]
	public DKOELFLDODN()
	{
	}
}
