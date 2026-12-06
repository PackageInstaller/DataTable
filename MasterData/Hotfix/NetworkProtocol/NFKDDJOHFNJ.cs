using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NFKDDJOHFNJ : IMessage<NFKDDJOHFNJ>, IMessage, IEquatable<NFKDDJOHFNJ>, IDeepCloneable<NFKDDJOHFNJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NFKDDJOHFNJ> MMNJJHHIGGP = new MessageParser<NFKDDJOHFNJ>(() => new NFKDDJOHFNJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKPBJFDBGIJ = 1;

	private static readonly FieldCodec<KJOIANMADPL> CDJAKNNAJPL = FieldCodec.ForMessage(10u, KJOIANMADPL.IDHIIDONIOL);

	private readonly RepeatedField<KJOIANMADPL> BBNALJPIKLN = new RepeatedField<KJOIANMADPL>();

	public const int NOBHELNGJBJ = 2;

	private bool DOJHCJBDHPI;

	public const int EGBMIKAICMN = 3;

	private ulong DDALEGIBMPF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NFKDDJOHFNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PracticeBossReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KJOIANMADPL> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JOECGJJLBAB
	{
		get
		{
			return DOJHCJBDHPI;
		}
		set
		{
			DOJHCJBDHPI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong JKOMPEJJNBC
	{
		get
		{
			return DDALEGIBMPF;
		}
		set
		{
			DDALEGIBMPF = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 23307u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BBNALJPIKLN.GetHashCode();
		if (JOECGJJLBAB)
		{
			num ^= JOECGJJLBAB.GetHashCode();
		}
		if (JKOMPEJJNBC != 0L)
		{
			num ^= JKOMPEJJNBC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFKDDJOHFNJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NFKDDJOHFNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			if (FAGMGGJEEDO.JOECGJJLBAB)
			{
				JOECGJJLBAB = FAGMGGJEEDO.JOECGJJLBAB;
			}
			if (FAGMGGJEEDO.JKOMPEJJNBC != 0L)
			{
				JKOMPEJJNBC = FAGMGGJEEDO.JKOMPEJJNBC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (JOECGJJLBAB)
		{
			num += 2;
		}
		if (JKOMPEJJNBC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKOMPEJJNBC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFKDDJOHFNJ Clone()
	{
		return new NFKDDJOHFNJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NFKDDJOHFNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (JOECGJJLBAB != FAGMGGJEEDO.JOECGJJLBAB)
		{
			return false;
		}
		if (JKOMPEJJNBC != FAGMGGJEEDO.JKOMPEJJNBC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NFKDDJOHFNJ(NFKDDJOHFNJ FAGMGGJEEDO)
		: this()
	{
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		DOJHCJBDHPI = FAGMGGJEEDO.DOJHCJBDHPI;
		DDALEGIBMPF = FAGMGGJEEDO.DDALEGIBMPF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFKDDJOHFNJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (JOECGJJLBAB)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(JOECGJJLBAB);
		}
		if (JKOMPEJJNBC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(JKOMPEJJNBC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 16u:
				JOECGJJLBAB = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				JKOMPEJJNBC = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}
}
