using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IOHHEIGOPMJ : IMessage<IOHHEIGOPMJ>, IMessage, IEquatable<IOHHEIGOPMJ>, IDeepCloneable<IOHHEIGOPMJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IOHHEIGOPMJ> MMNJJHHIGGP = new MessageParser<IOHHEIGOPMJ>(() => new IOHHEIGOPMJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GMIIGIJDAAH = 1;

	private static readonly MapField<uint, CIDGKELKDDP>.Codec NJNCKKKKKPJ = new MapField<uint, CIDGKELKDDP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CIDGKELKDDP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CIDGKELKDDP> KMFGAHMDGJI = new MapField<uint, CIDGKELKDDP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IOHHEIGOPMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(45);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CIDGKELKDDP> JICKNHBFFIB => KMFGAHMDGJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IOHHEIGOPMJ Clone()
	{
		return new IOHHEIGOPMJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IOHHEIGOPMJ(IOHHEIGOPMJ FAGMGGJEEDO)
		: this()
	{
		KMFGAHMDGJI = FAGMGGJEEDO.KMFGAHMDGJI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IOHHEIGOPMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KMFGAHMDGJI.Add(FAGMGGJEEDO.KMFGAHMDGJI);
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
	public IOHHEIGOPMJ()
	{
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
				KMFGAHMDGJI.AddEntriesFrom(ref NJLELAOLJLP, NJNCKKKKKPJ);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JICKNHBFFIB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 23207u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KMFGAHMDGJI.WriteTo(ref PIDKCNDGKEF, NJNCKKKKKPJ);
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
		num += KMFGAHMDGJI.CalculateSize(NJNCKKKKKPJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IOHHEIGOPMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JICKNHBFFIB.Equals(FAGMGGJEEDO.JICKNHBFFIB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IOHHEIGOPMJ);
	}
}
