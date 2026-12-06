using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JMKEGCDJBFD : IMessage<JMKEGCDJBFD>, IMessage, IEquatable<JMKEGCDJBFD>, IDeepCloneable<JMKEGCDJBFD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JMKEGCDJBFD> MMNJJHHIGGP = new MessageParser<JMKEGCDJBFD>(() => new JMKEGCDJBFD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GJEINLEGGCH = 1;

	private static readonly FieldCodec<PGCEMCDNEJI> PBFIEJOEFPK = FieldCodec.ForMessage(10u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> LCMECKLNNCK = new RepeatedField<PGCEMCDNEJI>();

	public const int OGLAIJFCCMC = 2;

	private uint DKPKAHOMFFC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JMKEGCDJBFD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(65);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PGCEMCDNEJI> BGOBEEDFHOL => LCMECKLNNCK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JMKEGCDJBFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LCMECKLNNCK.Equals(FAGMGGJEEDO.LCMECKLNNCK))
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMKEGCDJBFD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JMKEGCDJBFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCMECKLNNCK.Add(FAGMGGJEEDO.LCMECKLNNCK);
			if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
			{
				BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				LCMECKLNNCK.AddEntriesFrom(ref NJLELAOLJLP, PBFIEJOEFPK);
				break;
			case 16u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCMECKLNNCK.WriteTo(ref PIDKCNDGKEF, PBFIEJOEFPK);
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LCMECKLNNCK.CalculateSize(PBFIEJOEFPK);
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMKEGCDJBFD Clone()
	{
		return new JMKEGCDJBFD(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10363u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMKEGCDJBFD(JMKEGCDJBFD FAGMGGJEEDO)
		: this()
	{
		LCMECKLNNCK = FAGMGGJEEDO.LCMECKLNNCK.Clone();
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMKEGCDJBFD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LCMECKLNNCK.GetHashCode();
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
