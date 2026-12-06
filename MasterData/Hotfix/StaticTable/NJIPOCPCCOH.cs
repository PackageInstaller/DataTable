using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NJIPOCPCCOH : FNJFJGIKAEC, IMessage<NJIPOCPCCOH>, IMessage, IEquatable<NJIPOCPCCOH>, IDeepCloneable<NJIPOCPCCOH>
{
	private static readonly MessageParser<NJIPOCPCCOH> MMNJJHHIGGP = new MessageParser<NJIPOCPCCOH>(() => new NJIPOCPCCOH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HAHJCKNALJB = 2;

	private JPKBLHJDOAI MLDGNPGHBOP;

	public const int FBHJFMPKFJI = 3;

	private uint LECGHCBBJJC;

	public const int JGBAAJDJIOI = 4;

	private uint HEBEBFMDEHO;

	public const int IFGMDDMHFMJ = 5;

	private static readonly FieldCodec<uint> IFJMJEFAPIM = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> AHCGDGMEKII = new RepeatedField<uint>();

	public const int MPNKCMFKADA = 6;

	private string EOFMBLHEDJO = "";

	public const int FLFFMFDMDBA = 7;

	private string BJECEKJOOKB = "";

	public const int JGHMJDEJOCD = 8;

	private uint DABBNEPCNOC;

	[DebuggerNonUserCode]
	public static MessageParser<NJIPOCPCCOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovGlobalEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI ABLCKAODLNM
	{
		get
		{
			return MLDGNPGHBOP;
		}
		set
		{
			MLDGNPGHBOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JJEIJPAPPME
	{
		get
		{
			return LECGHCBBJJC;
		}
		set
		{
			LECGHCBBJJC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKGDADKEBFL
	{
		get
		{
			return HEBEBFMDEHO;
		}
		set
		{
			HEBEBFMDEHO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AMDCKFGLGJF => AHCGDGMEKII;

	[DebuggerNonUserCode]
	public string EACPIODOGJB
	{
		get
		{
			return EOFMBLHEDJO;
		}
		set
		{
			EOFMBLHEDJO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NBAJHIOHHID
	{
		get
		{
			return BJECEKJOOKB;
		}
		set
		{
			BJECEKJOOKB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GNNMAIPDODC
	{
		get
		{
			return DABBNEPCNOC;
		}
		set
		{
			DABBNEPCNOC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI OBDIMOACNBE => ABLCKAODLNM;

	public uint ONGNCEJOLOF => JJEIJPAPPME;

	public uint OHONBAIHFMB => OKGDADKEBFL;

	public RepeatedField<uint> OJBCICLPBKE => AMDCKFGLGJF;

	public string HMNKCKFMFCH => EACPIODOGJB;

	public string GECJANICDID => NBAJHIOHHID;

	public uint EIMPBHBOCKM => GNNMAIPDODC;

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
			case 18u:
				if (MLDGNPGHBOP == null)
				{
					MLDGNPGHBOP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MLDGNPGHBOP);
				break;
			case 24u:
				JJEIJPAPPME = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OKGDADKEBFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				AHCGDGMEKII.AddEntriesFrom(NJLELAOLJLP, IFJMJEFAPIM);
				break;
			case 50u:
				EACPIODOGJB = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				NBAJHIOHHID = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				GNNMAIPDODC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NJIPOCPCCOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MLDGNPGHBOP != null)
		{
			if (MLDGNPGHBOP == null)
			{
				MLDGNPGHBOP = new JPKBLHJDOAI();
			}
			ABLCKAODLNM.MergeFrom(FAGMGGJEEDO.ABLCKAODLNM);
		}
		if (FAGMGGJEEDO.JJEIJPAPPME != 0)
		{
			JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
		}
		if (FAGMGGJEEDO.OKGDADKEBFL != 0)
		{
			OKGDADKEBFL = FAGMGGJEEDO.OKGDADKEBFL;
		}
		AHCGDGMEKII.Add(FAGMGGJEEDO.AHCGDGMEKII);
		if (FAGMGGJEEDO.EACPIODOGJB.Length != 0)
		{
			EACPIODOGJB = FAGMGGJEEDO.EACPIODOGJB;
		}
		if (FAGMGGJEEDO.NBAJHIOHHID.Length != 0)
		{
			NBAJHIOHHID = FAGMGGJEEDO.NBAJHIOHHID;
		}
		if (FAGMGGJEEDO.GNNMAIPDODC != 0)
		{
			GNNMAIPDODC = FAGMGGJEEDO.GNNMAIPDODC;
		}
	}

	[DebuggerNonUserCode]
	public NJIPOCPCCOH(NJIPOCPCCOH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ABLCKAODLNM = ((FAGMGGJEEDO.MLDGNPGHBOP != null) ? FAGMGGJEEDO.ABLCKAODLNM.Clone() : null);
		LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
		HEBEBFMDEHO = FAGMGGJEEDO.HEBEBFMDEHO;
		AHCGDGMEKII = FAGMGGJEEDO.AHCGDGMEKII.Clone();
		EOFMBLHEDJO = FAGMGGJEEDO.EOFMBLHEDJO;
		BJECEKJOOKB = FAGMGGJEEDO.BJECEKJOOKB;
		DABBNEPCNOC = FAGMGGJEEDO.DABBNEPCNOC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MLDGNPGHBOP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ABLCKAODLNM);
		}
		if (JJEIJPAPPME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJEIJPAPPME);
		}
		if (OKGDADKEBFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKGDADKEBFL);
		}
		num += AHCGDGMEKII.CalculateSize(IFJMJEFAPIM);
		if (EACPIODOGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EACPIODOGJB);
		}
		if (NBAJHIOHHID.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBAJHIOHHID);
		}
		if (GNNMAIPDODC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNNMAIPDODC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NJIPOCPCCOH Clone()
	{
		return new NJIPOCPCCOH(this);
	}

	[DebuggerNonUserCode]
	public NJIPOCPCCOH()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJIPOCPCCOH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MLDGNPGHBOP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ABLCKAODLNM);
		}
		if (JJEIJPAPPME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JJEIJPAPPME);
		}
		if (OKGDADKEBFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OKGDADKEBFL);
		}
		AHCGDGMEKII.WriteTo(PIDKCNDGKEF, IFJMJEFAPIM);
		if (EACPIODOGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(EACPIODOGJB);
		}
		if (NBAJHIOHHID.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NBAJHIOHHID);
		}
		if (GNNMAIPDODC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GNNMAIPDODC);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NJIPOCPCCOH FAGMGGJEEDO)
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
		if (!object.Equals(ABLCKAODLNM, FAGMGGJEEDO.ABLCKAODLNM))
		{
			return false;
		}
		if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
		{
			return false;
		}
		if (OKGDADKEBFL != FAGMGGJEEDO.OKGDADKEBFL)
		{
			return false;
		}
		if (!AHCGDGMEKII.Equals(FAGMGGJEEDO.AHCGDGMEKII))
		{
			return false;
		}
		if (EACPIODOGJB != FAGMGGJEEDO.EACPIODOGJB)
		{
			return false;
		}
		if (NBAJHIOHHID != FAGMGGJEEDO.NBAJHIOHHID)
		{
			return false;
		}
		if (GNNMAIPDODC != FAGMGGJEEDO.GNNMAIPDODC)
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
		if (MLDGNPGHBOP != null)
		{
			num ^= ABLCKAODLNM.GetHashCode();
		}
		if (JJEIJPAPPME != 0)
		{
			num ^= JJEIJPAPPME.GetHashCode();
		}
		if (OKGDADKEBFL != 0)
		{
			num ^= OKGDADKEBFL.GetHashCode();
		}
		num ^= AHCGDGMEKII.GetHashCode();
		if (EACPIODOGJB.Length != 0)
		{
			num ^= EACPIODOGJB.GetHashCode();
		}
		if (NBAJHIOHHID.Length != 0)
		{
			num ^= NBAJHIOHHID.GetHashCode();
		}
		if (GNNMAIPDODC != 0)
		{
			num ^= GNNMAIPDODC.GetHashCode();
		}
		return num;
	}
}
