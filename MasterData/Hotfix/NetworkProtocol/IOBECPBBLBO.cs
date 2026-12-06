using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IOBECPBBLBO : IMessage<IOBECPBBLBO>, IMessage, IEquatable<IOBECPBBLBO>, IDeepCloneable<IOBECPBBLBO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IOBECPBBLBO> MMNJJHHIGGP = new MessageParser<IOBECPBBLBO>(() => new IOBECPBBLBO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ADPDJHAPKEB = 1;

	private uint OCFEFLMNFDH;

	public const int PCBDGBFMMNA = 2;

	private static readonly FieldCodec<uint> NLPDAHCNFDD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NMMLKALPPDO = new RepeatedField<uint>();

	public const int GMIJBHMMJPH = 3;

	private uint JCBGFDPAJJD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IOBECPBBLBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(63);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MLOGMAKDOEA => NMMLKALPPDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IOBECPBBLBO()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IOBECPBBLBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BBIPLPPPFFN != FAGMGGJEEDO.BBIPLPPPFFN)
		{
			return false;
		}
		if (!NMMLKALPPDO.Equals(FAGMGGJEEDO.NMMLKALPPDO))
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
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
				BBIPLPPPFFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NMMLKALPPDO.AddEntriesFrom(ref NJLELAOLJLP, NLPDAHCNFDD);
				break;
			case 24u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IOBECPBBLBO(IOBECPBBLBO FAGMGGJEEDO)
		: this()
	{
		OCFEFLMNFDH = FAGMGGJEEDO.OCFEFLMNFDH;
		NMMLKALPPDO = FAGMGGJEEDO.NMMLKALPPDO.Clone();
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BBIPLPPPFFN != 0)
		{
			num ^= BBIPLPPPFFN.GetHashCode();
		}
		num ^= NMMLKALPPDO.GetHashCode();
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IOBECPBBLBO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IOBECPBBLBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BBIPLPPPFFN != 0)
			{
				BBIPLPPPFFN = FAGMGGJEEDO.BBIPLPPPFFN;
			}
			NMMLKALPPDO.Add(FAGMGGJEEDO.NMMLKALPPDO);
			if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
			{
				DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BBIPLPPPFFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BBIPLPPPFFN);
		}
		NMMLKALPPDO.WriteTo(ref PIDKCNDGKEF, NLPDAHCNFDD);
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10452u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IOBECPBBLBO Clone()
	{
		return new IOBECPBBLBO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BBIPLPPPFFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBIPLPPPFFN);
		}
		num += NMMLKALPPDO.CalculateSize(NLPDAHCNFDD);
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
