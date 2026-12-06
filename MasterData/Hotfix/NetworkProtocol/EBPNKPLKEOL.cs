using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EBPNKPLKEOL : IMessage<EBPNKPLKEOL>, IMessage, IEquatable<EBPNKPLKEOL>, IDeepCloneable<EBPNKPLKEOL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EBPNKPLKEOL> MMNJJHHIGGP = new MessageParser<EBPNKPLKEOL>(() => new EBPNKPLKEOL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFLLLIECANJ = 1;

	private static readonly MapField<uint, bool>.Codec AHCNBJBHMLH = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<uint, bool> BBKGGACLNCL = new MapField<uint, bool>();

	public const int MKFAKCHKCGL = 2;

	private static readonly MapField<uint, bool>.Codec FJLOAIDNCLC = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> FLKENKENKKI = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EBPNKPLKEOL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(146);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> JKFBANODKOO => BBKGGACLNCL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> IGNKLCHJPIE => FLKENKENKKI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBPNKPLKEOL Clone()
	{
		return new EBPNKPLKEOL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EBPNKPLKEOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BBKGGACLNCL.Add(FAGMGGJEEDO.BBKGGACLNCL);
			FLKENKENKKI.Add(FAGMGGJEEDO.FLKENKENKKI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EBPNKPLKEOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JKFBANODKOO.Equals(FAGMGGJEEDO.JKFBANODKOO))
		{
			return false;
		}
		if (!IGNKLCHJPIE.Equals(FAGMGGJEEDO.IGNKLCHJPIE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBPNKPLKEOL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBPNKPLKEOL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BBKGGACLNCL.CalculateSize(AHCNBJBHMLH);
		num += FLKENKENKKI.CalculateSize(FJLOAIDNCLC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				BBKGGACLNCL.AddEntriesFrom(ref NJLELAOLJLP, AHCNBJBHMLH);
				break;
			case 18u:
				FLKENKENKKI.AddEntriesFrom(ref NJLELAOLJLP, FJLOAIDNCLC);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29170u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JKFBANODKOO.GetHashCode();
		num ^= IGNKLCHJPIE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BBKGGACLNCL.WriteTo(ref PIDKCNDGKEF, AHCNBJBHMLH);
		FLKENKENKKI.WriteTo(ref PIDKCNDGKEF, FJLOAIDNCLC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBPNKPLKEOL(EBPNKPLKEOL FAGMGGJEEDO)
		: this()
	{
		BBKGGACLNCL = FAGMGGJEEDO.BBKGGACLNCL.Clone();
		FLKENKENKKI = FAGMGGJEEDO.FLKENKENKKI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
