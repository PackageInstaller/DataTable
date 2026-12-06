using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AIPBLAMJKAE : IMessage<AIPBLAMJKAE>, IMessage, IEquatable<AIPBLAMJKAE>, IDeepCloneable<AIPBLAMJKAE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AIPBLAMJKAE> MMNJJHHIGGP = new MessageParser<AIPBLAMJKAE>(() => new AIPBLAMJKAE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MHKAFIEMPOI = 1;

	private uint JOBLFBPLMGH;

	public const int JPGLLBOHKLL = 2;

	private static readonly FieldCodec<LJBEAPKEGKO> IEDMFOLOLBN = FieldCodec.ForMessage(18u, LJBEAPKEGKO.IDHIIDONIOL);

	private readonly RepeatedField<LJBEAPKEGKO> CGMEBDNGHBD = new RepeatedField<LJBEAPKEGKO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AIPBLAMJKAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(69);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPPHEOJGKCO
	{
		get
		{
			return JOBLFBPLMGH;
		}
		set
		{
			JOBLFBPLMGH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LJBEAPKEGKO> FDAHKFEJPBI => CGMEBDNGHBD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 26013u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LPPHEOJGKCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPPHEOJGKCO);
		}
		num += CGMEBDNGHBD.CalculateSize(IEDMFOLOLBN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
			case 8u:
				LPPHEOJGKCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				CGMEBDNGHBD.AddEntriesFrom(ref NJLELAOLJLP, IEDMFOLOLBN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LPPHEOJGKCO != 0)
		{
			num ^= LPPHEOJGKCO.GetHashCode();
		}
		num ^= CGMEBDNGHBD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AIPBLAMJKAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LPPHEOJGKCO != 0)
			{
				LPPHEOJGKCO = FAGMGGJEEDO.LPPHEOJGKCO;
			}
			CGMEBDNGHBD.Add(FAGMGGJEEDO.CGMEBDNGHBD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AIPBLAMJKAE(AIPBLAMJKAE FAGMGGJEEDO)
		: this()
	{
		JOBLFBPLMGH = FAGMGGJEEDO.JOBLFBPLMGH;
		CGMEBDNGHBD = FAGMGGJEEDO.CGMEBDNGHBD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LPPHEOJGKCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LPPHEOJGKCO);
		}
		CGMEBDNGHBD.WriteTo(ref PIDKCNDGKEF, IEDMFOLOLBN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AIPBLAMJKAE()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIPBLAMJKAE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AIPBLAMJKAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LPPHEOJGKCO != FAGMGGJEEDO.LPPHEOJGKCO)
		{
			return false;
		}
		if (!CGMEBDNGHBD.Equals(FAGMGGJEEDO.CGMEBDNGHBD))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIPBLAMJKAE Clone()
	{
		return new AIPBLAMJKAE(this);
	}
}
