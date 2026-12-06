using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EIMCGCHFEJM : IMessage<EIMCGCHFEJM>, IMessage, IEquatable<EIMCGCHFEJM>, IDeepCloneable<EIMCGCHFEJM>, IBufferMessage
{
	private static readonly MessageParser<EIMCGCHFEJM> MMNJJHHIGGP = new MessageParser<EIMCGCHFEJM>(() => new EIMCGCHFEJM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BCAGMBNHOFL = 1;

	private uint ELBJDDJNDPJ;

	public const int JNEMEMBHGDI = 2;

	private uint DFCKDPCGBEM;

	public const int CIHEPKKAJDM = 3;

	private static readonly FieldCodec<uint> OCOJDIEKMIM = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> IJPKAELLJDD = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EIMCGCHFEJM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HMLOCELPAKD
	{
		get
		{
			return ELBJDDJNDPJ;
		}
		set
		{
			ELBJDDJNDPJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CFJOMFNGNMJ
	{
		get
		{
			return DFCKDPCGBEM;
		}
		set
		{
			DFCKDPCGBEM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BBMCDCFNJII => IJPKAELLJDD;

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
				HMLOCELPAKD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CFJOMFNGNMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				IJPKAELLJDD.AddEntriesFrom(ref NJLELAOLJLP, OCOJDIEKMIM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EIMCGCHFEJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HMLOCELPAKD != 0)
			{
				HMLOCELPAKD = FAGMGGJEEDO.HMLOCELPAKD;
			}
			if (FAGMGGJEEDO.CFJOMFNGNMJ != 0)
			{
				CFJOMFNGNMJ = FAGMGGJEEDO.CFJOMFNGNMJ;
			}
			IJPKAELLJDD.Add(FAGMGGJEEDO.IJPKAELLJDD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIMCGCHFEJM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EIMCGCHFEJM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EIMCGCHFEJM Clone()
	{
		return new EIMCGCHFEJM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HMLOCELPAKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMLOCELPAKD);
		}
		if (CFJOMFNGNMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CFJOMFNGNMJ);
		}
		num += IJPKAELLJDD.CalculateSize(OCOJDIEKMIM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HMLOCELPAKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HMLOCELPAKD);
		}
		if (CFJOMFNGNMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CFJOMFNGNMJ);
		}
		IJPKAELLJDD.WriteTo(ref PIDKCNDGKEF, OCOJDIEKMIM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public bool Equals(EIMCGCHFEJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HMLOCELPAKD != FAGMGGJEEDO.HMLOCELPAKD)
		{
			return false;
		}
		if (CFJOMFNGNMJ != FAGMGGJEEDO.CFJOMFNGNMJ)
		{
			return false;
		}
		if (!IJPKAELLJDD.Equals(FAGMGGJEEDO.IJPKAELLJDD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EIMCGCHFEJM(EIMCGCHFEJM FAGMGGJEEDO)
		: this()
	{
		ELBJDDJNDPJ = FAGMGGJEEDO.ELBJDDJNDPJ;
		DFCKDPCGBEM = FAGMGGJEEDO.DFCKDPCGBEM;
		IJPKAELLJDD = FAGMGGJEEDO.IJPKAELLJDD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HMLOCELPAKD != 0)
		{
			num ^= HMLOCELPAKD.GetHashCode();
		}
		if (CFJOMFNGNMJ != 0)
		{
			num ^= CFJOMFNGNMJ.GetHashCode();
		}
		num ^= IJPKAELLJDD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
