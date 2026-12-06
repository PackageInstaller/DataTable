using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PEEFHALNKJC : IMessage<PEEFHALNKJC>, IMessage, IEquatable<PEEFHALNKJC>, IDeepCloneable<PEEFHALNKJC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PEEFHALNKJC> MMNJJHHIGGP = new MessageParser<PEEFHALNKJC>(() => new PEEFHALNKJC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKPBJFDBGIJ = 1;

	private static readonly FieldCodec<KJOIANMADPL> CDJAKNNAJPL = FieldCodec.ForMessage(10u, KJOIANMADPL.IDHIIDONIOL);

	private readonly RepeatedField<KJOIANMADPL> BBNALJPIKLN = new RepeatedField<KJOIANMADPL>();

	public const int NOBHELNGJBJ = 2;

	private bool DOJHCJBDHPI;

	public const int OAGMJJIGLHF = 3;

	private uint EMPOALIKOMG;

	public const int EGBMIKAICMN = 4;

	private ulong DDALEGIBMPF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PEEFHALNKJC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(51);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KJOIANMADPL> NNLNCDFHMCM => BBNALJPIKLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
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
	public PEEFHALNKJC(PEEFHALNKJC FAGMGGJEEDO)
		: this()
	{
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		DOJHCJBDHPI = FAGMGGJEEDO.DOJHCJBDHPI;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		DDALEGIBMPF = FAGMGGJEEDO.DDALEGIBMPF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 21966u;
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
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (JKOMPEJJNBC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(JKOMPEJJNBC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PEEFHALNKJC()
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
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 16u:
				JOECGJJLBAB = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JKOMPEJJNBC = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PEEFHALNKJC Clone()
	{
		return new PEEFHALNKJC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PEEFHALNKJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			if (FAGMGGJEEDO.JOECGJJLBAB)
			{
				JOECGJJLBAB = FAGMGGJEEDO.JOECGJJLBAB;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PEEFHALNKJC FAGMGGJEEDO)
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
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (JKOMPEJJNBC != FAGMGGJEEDO.JKOMPEJJNBC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEEFHALNKJC);
	}
}
