using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JPOJDHFJHEG : IMessage<JPOJDHFJHEG>, IMessage, IEquatable<JPOJDHFJHEG>, IDeepCloneable<JPOJDHFJHEG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JPOJDHFJHEG> MMNJJHHIGGP = new MessageParser<JPOJDHFJHEG>(() => new JPOJDHFJHEG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PMNJFJBCPOF = 1;

	private static readonly FieldCodec<uint> HAMLOEIKLOK = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> GMAEGAGBNEP = new RepeatedField<uint>();

	public const int KABCJDMEANE = 2;

	private static readonly MapField<uint, DLEAJKHDAKD.CPJBHCHJAMI.CEGBEJMACKH>.Codec NNLDHBEMKOE = new MapField<uint, DLEAJKHDAKD.CPJBHCHJAMI.CEGBEJMACKH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DLEAJKHDAKD.CPJBHCHJAMI.CEGBEJMACKH.IDHIIDONIOL), 18u);

	private readonly MapField<uint, DLEAJKHDAKD.CPJBHCHJAMI.CEGBEJMACKH> MNKFNLNMKAD = new MapField<uint, DLEAJKHDAKD.CPJBHCHJAMI.CEGBEJMACKH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JPOJDHFJHEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(111);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GMNOFFPKLPG => GMAEGAGBNEP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DLEAJKHDAKD.CPJBHCHJAMI.CEGBEJMACKH> ACIDBBLGGGK => MNKFNLNMKAD;

	public uint KGGCAEPMFHB()
	{
		return 26059u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GMAEGAGBNEP.WriteTo(ref PIDKCNDGKEF, HAMLOEIKLOK);
		MNKFNLNMKAD.WriteTo(ref PIDKCNDGKEF, NNLDHBEMKOE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JPOJDHFJHEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GMAEGAGBNEP.Equals(FAGMGGJEEDO.GMAEGAGBNEP))
		{
			return false;
		}
		if (!ACIDBBLGGGK.Equals(FAGMGGJEEDO.ACIDBBLGGGK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				GMAEGAGBNEP.AddEntriesFrom(ref NJLELAOLJLP, HAMLOEIKLOK);
				break;
			case 18u:
				MNKFNLNMKAD.AddEntriesFrom(ref NJLELAOLJLP, NNLDHBEMKOE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += GMAEGAGBNEP.CalculateSize(HAMLOEIKLOK);
		num += MNKFNLNMKAD.CalculateSize(NNLDHBEMKOE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPOJDHFJHEG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPOJDHFJHEG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JPOJDHFJHEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GMAEGAGBNEP.Add(FAGMGGJEEDO.GMAEGAGBNEP);
			MNKFNLNMKAD.Add(FAGMGGJEEDO.MNKFNLNMKAD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GMAEGAGBNEP.GetHashCode();
		num ^= ACIDBBLGGGK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPOJDHFJHEG(JPOJDHFJHEG FAGMGGJEEDO)
		: this()
	{
		GMAEGAGBNEP = FAGMGGJEEDO.GMAEGAGBNEP.Clone();
		MNKFNLNMKAD = FAGMGGJEEDO.MNKFNLNMKAD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPOJDHFJHEG Clone()
	{
		return new JPOJDHFJHEG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
