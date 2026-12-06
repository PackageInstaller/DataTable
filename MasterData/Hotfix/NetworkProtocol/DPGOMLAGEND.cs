using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DPGOMLAGEND : IMessage<DPGOMLAGEND>, IMessage, IEquatable<DPGOMLAGEND>, IDeepCloneable<DPGOMLAGEND>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DPGOMLAGEND> MMNJJHHIGGP = new MessageParser<DPGOMLAGEND>(() => new DPGOMLAGEND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PIOJCFCPLHF = 1;

	private static readonly MapField<uint, EAIMDDBJIDF>.Codec NOPCDOGLMNN = new MapField<uint, EAIMDDBJIDF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EAIMDDBJIDF.IDHIIDONIOL), 10u);

	private readonly MapField<uint, EAIMDDBJIDF> LAEEEBBFJIA = new MapField<uint, EAIMDDBJIDF>();

	public const int PONDCFALFDI = 2;

	private static readonly MapField<uint, DIFKADAFDDC>.Codec FNJNEMPFLFD = new MapField<uint, DIFKADAFDDC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DIFKADAFDDC.IDHIIDONIOL), 18u);

	private readonly MapField<uint, DIFKADAFDDC> OPNODECNNFF = new MapField<uint, DIFKADAFDDC>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DPGOMLAGEND> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, EAIMDDBJIDF> HJGEGCDHKEF => LAEEEBBFJIA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, DIFKADAFDDC> KHLGLKDPGFI => OPNODECNNFF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPGOMLAGEND()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LAEEEBBFJIA.CalculateSize(NOPCDOGLMNN);
		num += OPNODECNNFF.CalculateSize(FNJNEMPFLFD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HJGEGCDHKEF.GetHashCode();
		num ^= KHLGLKDPGFI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DPGOMLAGEND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HJGEGCDHKEF.Equals(FAGMGGJEEDO.HJGEGCDHKEF))
		{
			return false;
		}
		if (!KHLGLKDPGFI.Equals(FAGMGGJEEDO.KHLGLKDPGFI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPGOMLAGEND(DPGOMLAGEND FAGMGGJEEDO)
		: this()
	{
		LAEEEBBFJIA = FAGMGGJEEDO.LAEEEBBFJIA.Clone();
		OPNODECNNFF = FAGMGGJEEDO.OPNODECNNFF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DPGOMLAGEND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LAEEEBBFJIA.Add(FAGMGGJEEDO.LAEEEBBFJIA);
			OPNODECNNFF.Add(FAGMGGJEEDO.OPNODECNNFF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPGOMLAGEND Clone()
	{
		return new DPGOMLAGEND(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPGOMLAGEND);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LAEEEBBFJIA.WriteTo(ref PIDKCNDGKEF, NOPCDOGLMNN);
		OPNODECNNFF.WriteTo(ref PIDKCNDGKEF, FNJNEMPFLFD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10131u;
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
				LAEEEBBFJIA.AddEntriesFrom(ref NJLELAOLJLP, NOPCDOGLMNN);
				break;
			case 18u:
				OPNODECNNFF.AddEntriesFrom(ref NJLELAOLJLP, FNJNEMPFLFD);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
