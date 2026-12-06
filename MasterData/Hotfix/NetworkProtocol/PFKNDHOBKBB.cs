using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PFKNDHOBKBB : IMessage<PFKNDHOBKBB>, IMessage, IEquatable<PFKNDHOBKBB>, IDeepCloneable<PFKNDHOBKBB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PFKNDHOBKBB> MMNJJHHIGGP = new MessageParser<PFKNDHOBKBB>(() => new PFKNDHOBKBB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HAIDOICEGIH = 1;

	private static readonly FieldCodec<BLKGNMKEDLH> NIPEIMEECMB = FieldCodec.ForMessage(10u, BLKGNMKEDLH.IDHIIDONIOL);

	private readonly RepeatedField<BLKGNMKEDLH> EMMBANKFKIO = new RepeatedField<BLKGNMKEDLH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PFKNDHOBKBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(24);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BLKGNMKEDLH> ABBLKNDPPEL => EMMBANKFKIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EMMBANKFKIO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EMMBANKFKIO.WriteTo(ref PIDKCNDGKEF, NIPEIMEECMB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PFKNDHOBKBB Clone()
	{
		return new PFKNDHOBKBB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PFKNDHOBKBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EMMBANKFKIO.Equals(FAGMGGJEEDO.EMMBANKFKIO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PFKNDHOBKBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EMMBANKFKIO.Add(FAGMGGJEEDO.EMMBANKFKIO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PFKNDHOBKBB(PFKNDHOBKBB FAGMGGJEEDO)
		: this()
	{
		EMMBANKFKIO = FAGMGGJEEDO.EMMBANKFKIO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFKNDHOBKBB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				EMMBANKFKIO.AddEntriesFrom(ref NJLELAOLJLP, NIPEIMEECMB);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFKNDHOBKBB);
	}

	public uint KGGCAEPMFHB()
	{
		return 11138u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += EMMBANKFKIO.CalculateSize(NIPEIMEECMB);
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
}
