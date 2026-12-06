using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AEOAJOBDNPC : IMessage<AEOAJOBDNPC>, IMessage, IEquatable<AEOAJOBDNPC>, IDeepCloneable<AEOAJOBDNPC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AEOAJOBDNPC> MMNJJHHIGGP = new MessageParser<AEOAJOBDNPC>(() => new AEOAJOBDNPC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JGIMAMIJIBD = 1;

	private static readonly MapField<uint, NJKKILMJAPE>.Codec OCKPAEHDPFG = new MapField<uint, NJKKILMJAPE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NJKKILMJAPE.IDHIIDONIOL), 10u);

	private readonly MapField<uint, NJKKILMJAPE> IACACGKKHKD = new MapField<uint, NJKKILMJAPE>();

	public const int LPMOEDNHAJP = 9;

	private static readonly MapField<uint, uint>.Codec DCDHLNJPKAM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 74u);

	private readonly MapField<uint, uint> PHDMIIFCONG = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AEOAJOBDNPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(50);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NJKKILMJAPE> BHNMCKJEKOB => IACACGKKHKD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> HBIDNAKKDHE => PHDMIIFCONG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEOAJOBDNPC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AEOAJOBDNPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BHNMCKJEKOB.Equals(FAGMGGJEEDO.BHNMCKJEKOB))
		{
			return false;
		}
		if (!HBIDNAKKDHE.Equals(FAGMGGJEEDO.HBIDNAKKDHE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				IACACGKKHKD.AddEntriesFrom(ref NJLELAOLJLP, OCKPAEHDPFG);
				break;
			case 74u:
				PHDMIIFCONG.AddEntriesFrom(ref NJLELAOLJLP, DCDHLNJPKAM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AEOAJOBDNPC Clone()
	{
		return new AEOAJOBDNPC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AEOAJOBDNPC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AEOAJOBDNPC(AEOAJOBDNPC FAGMGGJEEDO)
		: this()
	{
		IACACGKKHKD = FAGMGGJEEDO.IACACGKKHKD.Clone();
		PHDMIIFCONG = FAGMGGJEEDO.PHDMIIFCONG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IACACGKKHKD.WriteTo(ref PIDKCNDGKEF, OCKPAEHDPFG);
		PHDMIIFCONG.WriteTo(ref PIDKCNDGKEF, DCDHLNJPKAM);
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
		num += IACACGKKHKD.CalculateSize(OCKPAEHDPFG);
		num += PHDMIIFCONG.CalculateSize(DCDHLNJPKAM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10331u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AEOAJOBDNPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IACACGKKHKD.Add(FAGMGGJEEDO.IACACGKKHKD);
			PHDMIIFCONG.Add(FAGMGGJEEDO.PHDMIIFCONG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BHNMCKJEKOB.GetHashCode();
		num ^= HBIDNAKKDHE.GetHashCode();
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
}
