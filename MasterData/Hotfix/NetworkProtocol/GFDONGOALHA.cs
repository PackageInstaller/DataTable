using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GFDONGOALHA : IMessage<GFDONGOALHA>, IMessage, IEquatable<GFDONGOALHA>, IDeepCloneable<GFDONGOALHA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GFDONGOALHA> MMNJJHHIGGP = new MessageParser<GFDONGOALHA>(() => new GFDONGOALHA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JKNGKMLHHJC = 1;

	private static readonly FieldCodec<MKHECBNKFHP> NCAKCEDPMDG = FieldCodec.ForMessage(10u, MKHECBNKFHP.IDHIIDONIOL);

	private readonly RepeatedField<MKHECBNKFHP> IEHIGGJDGAB = new RepeatedField<MKHECBNKFHP>();

	public const int CJKNAADOOHC = 2;

	private uint MEOKILPIJBK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GFDONGOALHA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(122);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MKHECBNKFHP> GJPPMAPDKKF => IEHIGGJDGAB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ACIBPBNJPFD
	{
		get
		{
			return MEOKILPIJBK;
		}
		set
		{
			MEOKILPIJBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GFDONGOALHA(GFDONGOALHA FAGMGGJEEDO)
		: this()
	{
		IEHIGGJDGAB = FAGMGGJEEDO.IEHIGGJDGAB.Clone();
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GFDONGOALHA Clone()
	{
		return new GFDONGOALHA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GFDONGOALHA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GFDONGOALHA()
	{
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
				IEHIGGJDGAB.AddEntriesFrom(ref NJLELAOLJLP, NCAKCEDPMDG);
				break;
			case 16u:
				ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IEHIGGJDGAB.CalculateSize(NCAKCEDPMDG);
		if (ACIBPBNJPFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IEHIGGJDGAB.GetHashCode();
		if (ACIBPBNJPFD != 0)
		{
			num ^= ACIBPBNJPFD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GFDONGOALHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IEHIGGJDGAB.Equals(FAGMGGJEEDO.IEHIGGJDGAB))
		{
			return false;
		}
		if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 20022u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IEHIGGJDGAB.WriteTo(ref PIDKCNDGKEF, NCAKCEDPMDG);
		if (ACIBPBNJPFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GFDONGOALHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IEHIGGJDGAB.Add(FAGMGGJEEDO.IEHIGGJDGAB);
			if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
			{
				ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
