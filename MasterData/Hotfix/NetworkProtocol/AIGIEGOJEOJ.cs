using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AIGIEGOJEOJ : IMessage<AIGIEGOJEOJ>, IMessage, IEquatable<AIGIEGOJEOJ>, IDeepCloneable<AIGIEGOJEOJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AIGIEGOJEOJ> MMNJJHHIGGP = new MessageParser<AIGIEGOJEOJ>(() => new AIGIEGOJEOJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPCPEMCECJK = 1;

	private static readonly FieldCodec<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> MIFEKFIAHGL = FieldCodec.ForMessage(10u, JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK.IDHIIDONIOL);

	private readonly RepeatedField<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> MGEJCPJBMAK = new RepeatedField<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AIGIEGOJEOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(74);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK> GBNDMKJBCKO => MGEJCPJBMAK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += MGEJCPJBMAK.CalculateSize(MIFEKFIAHGL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIGIEGOJEOJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AIGIEGOJEOJ Clone()
	{
		return new AIGIEGOJEOJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AIGIEGOJEOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MGEJCPJBMAK.Add(FAGMGGJEEDO.MGEJCPJBMAK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MGEJCPJBMAK.WriteTo(ref PIDKCNDGKEF, MIFEKFIAHGL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AIGIEGOJEOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MGEJCPJBMAK.Equals(FAGMGGJEEDO.MGEJCPJBMAK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MGEJCPJBMAK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10373u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AIGIEGOJEOJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AIGIEGOJEOJ(AIGIEGOJEOJ FAGMGGJEEDO)
		: this()
	{
		MGEJCPJBMAK = FAGMGGJEEDO.MGEJCPJBMAK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				MGEJCPJBMAK.AddEntriesFrom(ref NJLELAOLJLP, MIFEKFIAHGL);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
