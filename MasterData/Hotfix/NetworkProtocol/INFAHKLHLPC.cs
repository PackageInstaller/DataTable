using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class INFAHKLHLPC : IMessage<INFAHKLHLPC>, IMessage, IEquatable<INFAHKLHLPC>, IDeepCloneable<INFAHKLHLPC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<INFAHKLHLPC> MMNJJHHIGGP = new MessageParser<INFAHKLHLPC>(() => new INFAHKLHLPC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int CJLKHMNIDDC = 2;

	private static readonly FieldCodec<uint> FJEFBAHJCDD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MMFPLBDGHHF = new RepeatedField<uint>();

	public const int IIBDEKBFBOD = 3;

	private static readonly MapField<uint, uint>.Codec EEFDHLLIBGC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> LCBEDMMOODC = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<INFAHKLHLPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(101);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DNDNKIGPCDN => MMFPLBDGHHF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OJFBPEDLJJL => LCBEDMMOODC;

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
			case 8u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				MMFPLBDGHHF.AddEntriesFrom(ref NJLELAOLJLP, FJEFBAHJCDD);
				break;
			case 26u:
				LCBEDMMOODC.AddEntriesFrom(ref NJLELAOLJLP, EEFDHLLIBGC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public INFAHKLHLPC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		MMFPLBDGHHF.WriteTo(ref PIDKCNDGKEF, FJEFBAHJCDD);
		LCBEDMMOODC.WriteTo(ref PIDKCNDGKEF, EEFDHLLIBGC);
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
	public bool Equals(INFAHKLHLPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (!MMFPLBDGHHF.Equals(FAGMGGJEEDO.MMFPLBDGHHF))
		{
			return false;
		}
		if (!OJFBPEDLJJL.Equals(FAGMGGJEEDO.OJFBPEDLJJL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public INFAHKLHLPC(INFAHKLHLPC FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		MMFPLBDGHHF = FAGMGGJEEDO.MMFPLBDGHHF.Clone();
		LCBEDMMOODC = FAGMGGJEEDO.LCBEDMMOODC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INFAHKLHLPC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		num += MMFPLBDGHHF.CalculateSize(FJEFBAHJCDD);
		num += LCBEDMMOODC.CalculateSize(EEFDHLLIBGC);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public INFAHKLHLPC Clone()
	{
		return new INFAHKLHLPC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(INFAHKLHLPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			MMFPLBDGHHF.Add(FAGMGGJEEDO.MMFPLBDGHHF);
			LCBEDMMOODC.Add(FAGMGGJEEDO.LCBEDMMOODC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21768u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		num ^= MMFPLBDGHHF.GetHashCode();
		num ^= OJFBPEDLJJL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
