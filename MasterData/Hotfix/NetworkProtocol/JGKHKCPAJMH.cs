using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JGKHKCPAJMH : IMessage<JGKHKCPAJMH>, IMessage, IEquatable<JGKHKCPAJMH>, IDeepCloneable<JGKHKCPAJMH>, IBufferMessage
{
	private static readonly MessageParser<JGKHKCPAJMH> MMNJJHHIGGP = new MessageParser<JGKHKCPAJMH>(() => new JGKHKCPAJMH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HDLEBGIDJBK = 1;

	private static readonly MapField<uint, uint>.Codec POHDBFCBNKN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> ONCPDKJCLDO = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JGKHKCPAJMH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(47);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> KLCPALNCGAI => ONCPDKJCLDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGKHKCPAJMH(JGKHKCPAJMH FAGMGGJEEDO)
		: this()
	{
		ONCPDKJCLDO = FAGMGGJEEDO.ONCPDKJCLDO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JGKHKCPAJMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KLCPALNCGAI.Equals(FAGMGGJEEDO.KLCPALNCGAI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGKHKCPAJMH Clone()
	{
		return new JGKHKCPAJMH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ONCPDKJCLDO.CalculateSize(POHDBFCBNKN);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				ONCPDKJCLDO.AddEntriesFrom(ref NJLELAOLJLP, POHDBFCBNKN);
			}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGKHKCPAJMH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGKHKCPAJMH()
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KLCPALNCGAI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ONCPDKJCLDO.WriteTo(ref PIDKCNDGKEF, POHDBFCBNKN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JGKHKCPAJMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ONCPDKJCLDO.Add(FAGMGGJEEDO.ONCPDKJCLDO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
