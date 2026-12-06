using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NICBJEDJPPC : IMessage<NICBJEDJPPC>, IMessage, IEquatable<NICBJEDJPPC>, IDeepCloneable<NICBJEDJPPC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NICBJEDJPPC> MMNJJHHIGGP = new MessageParser<NICBJEDJPPC>(() => new NICBJEDJPPC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KMKOAOLMOFG = 1;

	private static readonly MapField<ulong, CAEGLBFAMDG>.Codec LKKFPFEOEEP = new MapField<ulong, CAEGLBFAMDG>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, CAEGLBFAMDG.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, CAEGLBFAMDG> FMLAFIJHGAJ = new MapField<ulong, CAEGLBFAMDG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NICBJEDJPPC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FriendReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, CAEGLBFAMDG> COFNEJPNEJO => FMLAFIJHGAJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NICBJEDJPPC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FMLAFIJHGAJ.CalculateSize(LKKFPFEOEEP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NICBJEDJPPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FMLAFIJHGAJ.Add(FAGMGGJEEDO.FMLAFIJHGAJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NICBJEDJPPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!COFNEJPNEJO.Equals(FAGMGGJEEDO.COFNEJPNEJO))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= COFNEJPNEJO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NICBJEDJPPC Clone()
	{
		return new NICBJEDJPPC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NICBJEDJPPC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				FMLAFIJHGAJ.AddEntriesFrom(ref NJLELAOLJLP, LKKFPFEOEEP);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FMLAFIJHGAJ.WriteTo(ref PIDKCNDGKEF, LKKFPFEOEEP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10639u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NICBJEDJPPC(NICBJEDJPPC FAGMGGJEEDO)
		: this()
	{
		FMLAFIJHGAJ = FAGMGGJEEDO.FMLAFIJHGAJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
