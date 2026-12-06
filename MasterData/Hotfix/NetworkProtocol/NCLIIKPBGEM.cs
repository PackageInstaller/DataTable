using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NCLIIKPBGEM : IMessage<NCLIIKPBGEM>, IMessage, IEquatable<NCLIIKPBGEM>, IDeepCloneable<NCLIIKPBGEM>, IBufferMessage
{
	private static readonly MessageParser<NCLIIKPBGEM> MMNJJHHIGGP = new MessageParser<NCLIIKPBGEM>(() => new NCLIIKPBGEM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OKMLHDAHKMB = 1;

	private static readonly FieldCodec<OKPJCFPGMEH> LPNPPHKNEAC = FieldCodec.ForMessage(10u, OKPJCFPGMEH.IDHIIDONIOL);

	private readonly RepeatedField<OKPJCFPGMEH> NGCHFKAFNBN = new RepeatedField<OKPJCFPGMEH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NCLIIKPBGEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(143);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OKPJCFPGMEH> CDLGLPAMBLK => NGCHFKAFNBN;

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
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, LPNPPHKNEAC);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NCLIIKPBGEM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, LPNPPHKNEAC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NGCHFKAFNBN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NCLIIKPBGEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NCLIIKPBGEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NGCHFKAFNBN.Equals(FAGMGGJEEDO.NGCHFKAFNBN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		return Equals(FAGMGGJEEDO as NCLIIKPBGEM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NCLIIKPBGEM(NCLIIKPBGEM FAGMGGJEEDO)
		: this()
	{
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NCLIIKPBGEM Clone()
	{
		return new NCLIIKPBGEM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NGCHFKAFNBN.CalculateSize(LPNPPHKNEAC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
