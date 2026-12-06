using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HJBICEPFOKJ : IMessage<HJBICEPFOKJ>, IMessage, IEquatable<HJBICEPFOKJ>, IDeepCloneable<HJBICEPFOKJ>, IBufferMessage
{
	private static readonly MessageParser<HJBICEPFOKJ> MMNJJHHIGGP = new MessageParser<HJBICEPFOKJ>(() => new HJBICEPFOKJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OFKJFHPCGIK = 1;

	private uint FLNBBFMKILD;

	public const int CDGFILGJFGC = 2;

	private bool MIEOMLKBJIF;

	public const int LFICDCOHGLF = 3;

	private static readonly MapField<uint, NDOLFDMGNHD>.Codec GJHCIAJDKNK = new MapField<uint, NDOLFDMGNHD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NDOLFDMGNHD.IDHIIDONIOL), 26u);

	private readonly MapField<uint, NDOLFDMGNHD> KECKOODOAJP = new MapField<uint, NDOLFDMGNHD>();

	public const int OFOFEPLKLBH = 4;

	private static readonly FieldCodec<NDOLFDMGNHD> CPPNKJKDLHP = FieldCodec.ForMessage(34u, NDOLFDMGNHD.IDHIIDONIOL);

	private readonly RepeatedField<NDOLFDMGNHD> IPOABDEFOIK = new RepeatedField<NDOLFDMGNHD>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HJBICEPFOKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(50);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HLONONMPEDJ
	{
		get
		{
			return FLNBBFMKILD;
		}
		set
		{
			FLNBBFMKILD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OCMKMMFMIAG
	{
		get
		{
			return MIEOMLKBJIF;
		}
		set
		{
			MIEOMLKBJIF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NDOLFDMGNHD> CONMKNPOAPA => KECKOODOAJP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NDOLFDMGNHD> HADINCFPJCC => IPOABDEFOIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HJBICEPFOKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HLONONMPEDJ != FAGMGGJEEDO.HLONONMPEDJ)
		{
			return false;
		}
		if (OCMKMMFMIAG != FAGMGGJEEDO.OCMKMMFMIAG)
		{
			return false;
		}
		if (!CONMKNPOAPA.Equals(FAGMGGJEEDO.CONMKNPOAPA))
		{
			return false;
		}
		if (!IPOABDEFOIK.Equals(FAGMGGJEEDO.IPOABDEFOIK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HJBICEPFOKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HLONONMPEDJ != 0)
			{
				HLONONMPEDJ = FAGMGGJEEDO.HLONONMPEDJ;
			}
			if (FAGMGGJEEDO.OCMKMMFMIAG)
			{
				OCMKMMFMIAG = FAGMGGJEEDO.OCMKMMFMIAG;
			}
			KECKOODOAJP.Add(FAGMGGJEEDO.KECKOODOAJP);
			IPOABDEFOIK.Add(FAGMGGJEEDO.IPOABDEFOIK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HLONONMPEDJ != 0)
		{
			num ^= HLONONMPEDJ.GetHashCode();
		}
		if (OCMKMMFMIAG)
		{
			num ^= OCMKMMFMIAG.GetHashCode();
		}
		num ^= CONMKNPOAPA.GetHashCode();
		num ^= IPOABDEFOIK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HLONONMPEDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HLONONMPEDJ);
		}
		if (OCMKMMFMIAG)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(OCMKMMFMIAG);
		}
		KECKOODOAJP.WriteTo(ref PIDKCNDGKEF, GJHCIAJDKNK);
		IPOABDEFOIK.WriteTo(ref PIDKCNDGKEF, CPPNKJKDLHP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJBICEPFOKJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				HLONONMPEDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OCMKMMFMIAG = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				KECKOODOAJP.AddEntriesFrom(ref NJLELAOLJLP, GJHCIAJDKNK);
				break;
			case 34u:
				IPOABDEFOIK.AddEntriesFrom(ref NJLELAOLJLP, CPPNKJKDLHP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJBICEPFOKJ Clone()
	{
		return new HJBICEPFOKJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJBICEPFOKJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJBICEPFOKJ(HJBICEPFOKJ FAGMGGJEEDO)
		: this()
	{
		FLNBBFMKILD = FAGMGGJEEDO.FLNBBFMKILD;
		MIEOMLKBJIF = FAGMGGJEEDO.MIEOMLKBJIF;
		KECKOODOAJP = FAGMGGJEEDO.KECKOODOAJP.Clone();
		IPOABDEFOIK = FAGMGGJEEDO.IPOABDEFOIK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HLONONMPEDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLONONMPEDJ);
		}
		if (OCMKMMFMIAG)
		{
			num += 2;
		}
		num += KECKOODOAJP.CalculateSize(GJHCIAJDKNK);
		num += IPOABDEFOIK.CalculateSize(CPPNKJKDLHP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
