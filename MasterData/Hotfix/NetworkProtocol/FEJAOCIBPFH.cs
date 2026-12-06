using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FEJAOCIBPFH : IMessage<FEJAOCIBPFH>, IMessage, IEquatable<FEJAOCIBPFH>, IDeepCloneable<FEJAOCIBPFH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FEJAOCIBPFH> MMNJJHHIGGP = new MessageParser<FEJAOCIBPFH>(() => new FEJAOCIBPFH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IOGEMDLEJJP = 1;

	private static readonly MapField<uint, IJOEPJHJOFJ>.Codec FKGOLCKGOMD = new MapField<uint, IJOEPJHJOFJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IJOEPJHJOFJ.IDHIIDONIOL), 10u);

	private readonly MapField<uint, IJOEPJHJOFJ> MJGNEPKPIAH = new MapField<uint, IJOEPJHJOFJ>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FEJAOCIBPFH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandRoomReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, IJOEPJHJOFJ> DICPOPODGAO => MJGNEPKPIAH;

	public uint KGGCAEPMFHB()
	{
		return 10921u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				MJGNEPKPIAH.AddEntriesFrom(ref NJLELAOLJLP, FKGOLCKGOMD);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FEJAOCIBPFH Clone()
	{
		return new FEJAOCIBPFH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MJGNEPKPIAH.WriteTo(ref PIDKCNDGKEF, FKGOLCKGOMD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += MJGNEPKPIAH.CalculateSize(FKGOLCKGOMD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FEJAOCIBPFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MJGNEPKPIAH.Add(FAGMGGJEEDO.MJGNEPKPIAH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FEJAOCIBPFH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEJAOCIBPFH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DICPOPODGAO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FEJAOCIBPFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DICPOPODGAO.Equals(FAGMGGJEEDO.DICPOPODGAO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FEJAOCIBPFH(FEJAOCIBPFH FAGMGGJEEDO)
		: this()
	{
		MJGNEPKPIAH = FAGMGGJEEDO.MJGNEPKPIAH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
