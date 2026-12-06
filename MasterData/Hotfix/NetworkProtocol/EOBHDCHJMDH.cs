using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EOBHDCHJMDH : IMessage<EOBHDCHJMDH>, IMessage, IEquatable<EOBHDCHJMDH>, IDeepCloneable<EOBHDCHJMDH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EOBHDCHJMDH> MMNJJHHIGGP = new MessageParser<EOBHDCHJMDH>(() => new EOBHDCHJMDH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KPADOHCIGOB = 1;

	private static readonly MapField<uint, DNGADFMMIEE>.Codec AKLOELDFCFK = new MapField<uint, DNGADFMMIEE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DNGADFMMIEE.IDHIIDONIOL), 10u);

	private readonly MapField<uint, DNGADFMMIEE> BDOHEEIFDIM = new MapField<uint, DNGADFMMIEE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EOBHDCHJMDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDurabilityReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DNGADFMMIEE> JNIIDHIFMBF => BDOHEEIFDIM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EOBHDCHJMDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BDOHEEIFDIM.Add(FAGMGGJEEDO.BDOHEEIFDIM);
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
	public EOBHDCHJMDH Clone()
	{
		return new EOBHDCHJMDH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EOBHDCHJMDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JNIIDHIFMBF.Equals(FAGMGGJEEDO.JNIIDHIFMBF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JNIIDHIFMBF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		num += BDOHEEIFDIM.CalculateSize(AKLOELDFCFK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EOBHDCHJMDH()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 29490u;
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
				BDOHEEIFDIM.AddEntriesFrom(ref NJLELAOLJLP, AKLOELDFCFK);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOBHDCHJMDH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BDOHEEIFDIM.WriteTo(ref PIDKCNDGKEF, AKLOELDFCFK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EOBHDCHJMDH(EOBHDCHJMDH FAGMGGJEEDO)
		: this()
	{
		BDOHEEIFDIM = FAGMGGJEEDO.BDOHEEIFDIM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
