using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class HHEKKKLEKIO : IMessage<HHEKKKLEKIO>, IMessage, IEquatable<HHEKKKLEKIO>, IDeepCloneable<HHEKKKLEKIO>, IBufferMessage
{
	private static readonly MessageParser<HHEKKKLEKIO> MMNJJHHIGGP = new MessageParser<HHEKKKLEKIO>(() => new HHEKKKLEKIO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DIELFANMGBH = 1;

	private static readonly MapField<uint, uint>.Codec CPOGDDHHFOK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> CKNGNGGOEFP = new MapField<uint, uint>();

	public const int DOCHKNOMADI = 2;

	private static readonly MapField<uint, uint>.Codec MCJFOFAMNHG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> AIPNPGJLHDO = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HHEKKKLEKIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> LJGCKMJIEFE => CKNGNGGOEFP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> AKFJJPOBKKG => AIPNPGJLHDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CKNGNGGOEFP.WriteTo(ref PIDKCNDGKEF, CPOGDDHHFOK);
		AIPNPGJLHDO.WriteTo(ref PIDKCNDGKEF, MCJFOFAMNHG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHEKKKLEKIO(HHEKKKLEKIO FAGMGGJEEDO)
		: this()
	{
		CKNGNGGOEFP = FAGMGGJEEDO.CKNGNGGOEFP.Clone();
		AIPNPGJLHDO = FAGMGGJEEDO.AIPNPGJLHDO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CKNGNGGOEFP.CalculateSize(CPOGDDHHFOK);
		num += AIPNPGJLHDO.CalculateSize(MCJFOFAMNHG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LJGCKMJIEFE.GetHashCode();
		num ^= AKFJJPOBKKG.GetHashCode();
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
		return Equals(FAGMGGJEEDO as HHEKKKLEKIO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HHEKKKLEKIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CKNGNGGOEFP.Add(FAGMGGJEEDO.CKNGNGGOEFP);
			AIPNPGJLHDO.Add(FAGMGGJEEDO.AIPNPGJLHDO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHEKKKLEKIO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				CKNGNGGOEFP.AddEntriesFrom(ref NJLELAOLJLP, CPOGDDHHFOK);
				break;
			case 18u:
				AIPNPGJLHDO.AddEntriesFrom(ref NJLELAOLJLP, MCJFOFAMNHG);
				break;
			}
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
	public HHEKKKLEKIO Clone()
	{
		return new HHEKKKLEKIO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HHEKKKLEKIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LJGCKMJIEFE.Equals(FAGMGGJEEDO.LJGCKMJIEFE))
		{
			return false;
		}
		if (!AKFJJPOBKKG.Equals(FAGMGGJEEDO.AKFJJPOBKKG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
