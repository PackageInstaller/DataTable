using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NOIBPIDKCII : IMessage<NOIBPIDKCII>, IMessage, IEquatable<NOIBPIDKCII>, IDeepCloneable<NOIBPIDKCII>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NOIBPIDKCII> MMNJJHHIGGP = new MessageParser<NOIBPIDKCII>(() => new NOIBPIDKCII());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFFKMDNFIBN = 1;

	private static readonly MapField<ulong, CAEGLBFAMDG>.Codec DMFMEALCAPE = new MapField<ulong, CAEGLBFAMDG>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, CAEGLBFAMDG.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, CAEGLBFAMDG> AILMACHBHLC = new MapField<ulong, CAEGLBFAMDG>();

	public const int PDAONJHPNHN = 2;

	private bool KGCNLDLIIPP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NOIBPIDKCII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(57);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, CAEGLBFAMDG> FDADICAIGDD => AILMACHBHLC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GMIACNLMPAB
	{
		get
		{
			return KGCNLDLIIPP;
		}
		set
		{
			KGCNLDLIIPP = value;
		}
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
			case 10u:
				AILMACHBHLC.AddEntriesFrom(ref NJLELAOLJLP, DMFMEALCAPE);
				break;
			case 16u:
				GMIACNLMPAB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NOIBPIDKCII Clone()
	{
		return new NOIBPIDKCII(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NOIBPIDKCII(NOIBPIDKCII FAGMGGJEEDO)
		: this()
	{
		AILMACHBHLC = FAGMGGJEEDO.AILMACHBHLC.Clone();
		KGCNLDLIIPP = FAGMGGJEEDO.KGCNLDLIIPP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AILMACHBHLC.WriteTo(ref PIDKCNDGKEF, DMFMEALCAPE);
		if (GMIACNLMPAB)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(GMIACNLMPAB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NOIBPIDKCII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FDADICAIGDD.Equals(FAGMGGJEEDO.FDADICAIGDD))
		{
			return false;
		}
		if (GMIACNLMPAB != FAGMGGJEEDO.GMIACNLMPAB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += AILMACHBHLC.CalculateSize(DMFMEALCAPE);
		if (GMIACNLMPAB)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10595u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NOIBPIDKCII);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NOIBPIDKCII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AILMACHBHLC.Add(FAGMGGJEEDO.AILMACHBHLC);
			if (FAGMGGJEEDO.GMIACNLMPAB)
			{
				GMIACNLMPAB = FAGMGGJEEDO.GMIACNLMPAB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FDADICAIGDD.GetHashCode();
		if (GMIACNLMPAB)
		{
			num ^= GMIACNLMPAB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NOIBPIDKCII()
	{
	}
}
