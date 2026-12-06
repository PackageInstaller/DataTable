using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OOIAIHNJJPF : IMessage<OOIAIHNJJPF>, IMessage, IEquatable<OOIAIHNJJPF>, IDeepCloneable<OOIAIHNJJPF>, IBufferMessage
{
	private static readonly MessageParser<OOIAIHNJJPF> MMNJJHHIGGP = new MessageParser<OOIAIHNJJPF>(() => new OOIAIHNJJPF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HAGMMLLLLDI = 1;

	private ANCNMGOLNPK IFNMCMPECJA;

	public const int PHGFKNPNADH = 2;

	private uint HOLNHNGKNHB;

	public const int BAHNGLKAFHC = 3;

	private static readonly FieldCodec<uint> AGNDLKOMGAB = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> LLGCFJIENPD = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OOIAIHNJJPF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANCNMGOLNPK GKMODMOHLKF
	{
		get
		{
			return IFNMCMPECJA;
		}
		set
		{
			IFNMCMPECJA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FOKLLOPJJGI
	{
		get
		{
			return HOLNHNGKNHB;
		}
		set
		{
			HOLNHNGKNHB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> CLANEOJBLPB => LLGCFJIENPD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOIAIHNJJPF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GKMODMOHLKF != ANCNMGOLNPK.PauseNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GKMODMOHLKF);
		}
		if (FOKLLOPJJGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FOKLLOPJJGI);
		}
		num += LLGCFJIENPD.CalculateSize(AGNDLKOMGAB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOIAIHNJJPF Clone()
	{
		return new OOIAIHNJJPF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOIAIHNJJPF(OOIAIHNJJPF FAGMGGJEEDO)
		: this()
	{
		IFNMCMPECJA = FAGMGGJEEDO.IFNMCMPECJA;
		HOLNHNGKNHB = FAGMGGJEEDO.HOLNHNGKNHB;
		LLGCFJIENPD = FAGMGGJEEDO.LLGCFJIENPD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GKMODMOHLKF != ANCNMGOLNPK.PauseNone)
		{
			num ^= GKMODMOHLKF.GetHashCode();
		}
		if (FOKLLOPJJGI != 0)
		{
			num ^= FOKLLOPJJGI.GetHashCode();
		}
		num ^= LLGCFJIENPD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOIAIHNJJPF()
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
	public void MergeFrom(OOIAIHNJJPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GKMODMOHLKF != ANCNMGOLNPK.PauseNone)
			{
				GKMODMOHLKF = FAGMGGJEEDO.GKMODMOHLKF;
			}
			if (FAGMGGJEEDO.FOKLLOPJJGI != 0)
			{
				FOKLLOPJJGI = FAGMGGJEEDO.FOKLLOPJJGI;
			}
			LLGCFJIENPD.Add(FAGMGGJEEDO.LLGCFJIENPD);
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
			case 8u:
				GKMODMOHLKF = (ANCNMGOLNPK)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				FOKLLOPJJGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				LLGCFJIENPD.AddEntriesFrom(ref NJLELAOLJLP, AGNDLKOMGAB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GKMODMOHLKF != ANCNMGOLNPK.PauseNone)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)GKMODMOHLKF);
		}
		if (FOKLLOPJJGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FOKLLOPJJGI);
		}
		LLGCFJIENPD.WriteTo(ref PIDKCNDGKEF, AGNDLKOMGAB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OOIAIHNJJPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GKMODMOHLKF != FAGMGGJEEDO.GKMODMOHLKF)
		{
			return false;
		}
		if (FOKLLOPJJGI != FAGMGGJEEDO.FOKLLOPJJGI)
		{
			return false;
		}
		if (!LLGCFJIENPD.Equals(FAGMGGJEEDO.LLGCFJIENPD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
