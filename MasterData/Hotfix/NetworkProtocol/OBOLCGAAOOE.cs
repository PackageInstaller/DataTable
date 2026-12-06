using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OBOLCGAAOOE : IMessage<OBOLCGAAOOE>, IMessage, IEquatable<OBOLCGAAOOE>, IDeepCloneable<OBOLCGAAOOE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OBOLCGAAOOE> MMNJJHHIGGP = new MessageParser<OBOLCGAAOOE>(() => new OBOLCGAAOOE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int INIGABEOPCA = 1;

	private uint ENLJFLLJKGL;

	public const int CFLEHIOMHBP = 2;

	private static readonly FieldCodec<uint> BEBKJPADDMB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LCHJDJJBNME = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OBOLCGAAOOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DEBEPIIDFEC
	{
		get
		{
			return ENLJFLLJKGL;
		}
		set
		{
			ENLJFLLJKGL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MBKDIPHKEFF => LCHJDJJBNME;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DEBEPIIDFEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DEBEPIIDFEC);
		}
		num += LCHJDJJBNME.CalculateSize(BEBKJPADDMB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public OBOLCGAAOOE(OBOLCGAAOOE FAGMGGJEEDO)
		: this()
	{
		ENLJFLLJKGL = FAGMGGJEEDO.ENLJFLLJKGL;
		LCHJDJJBNME = FAGMGGJEEDO.LCHJDJJBNME.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 22012u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DEBEPIIDFEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DEBEPIIDFEC);
		}
		LCHJDJJBNME.WriteTo(ref PIDKCNDGKEF, BEBKJPADDMB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OBOLCGAAOOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DEBEPIIDFEC != 0)
			{
				DEBEPIIDFEC = FAGMGGJEEDO.DEBEPIIDFEC;
			}
			LCHJDJJBNME.Add(FAGMGGJEEDO.LCHJDJJBNME);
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
				DEBEPIIDFEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LCHJDJJBNME.AddEntriesFrom(ref NJLELAOLJLP, BEBKJPADDMB);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OBOLCGAAOOE Clone()
	{
		return new OBOLCGAAOOE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OBOLCGAAOOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DEBEPIIDFEC != FAGMGGJEEDO.DEBEPIIDFEC)
		{
			return false;
		}
		if (!LCHJDJJBNME.Equals(FAGMGGJEEDO.LCHJDJJBNME))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OBOLCGAAOOE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DEBEPIIDFEC != 0)
		{
			num ^= DEBEPIIDFEC.GetHashCode();
		}
		num ^= LCHJDJJBNME.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBOLCGAAOOE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
