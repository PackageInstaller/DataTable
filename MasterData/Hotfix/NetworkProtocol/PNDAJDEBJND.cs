using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PNDAJDEBJND : IMessage<PNDAJDEBJND>, IMessage, IEquatable<PNDAJDEBJND>, IDeepCloneable<PNDAJDEBJND>, IBufferMessage
{
	private static readonly MessageParser<PNDAJDEBJND> MMNJJHHIGGP = new MessageParser<PNDAJDEBJND>(() => new PNDAJDEBJND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EGLAOKGNPBJ = 1;

	private static readonly MapField<uint, uint>.Codec EBIKPIECKKF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> CJIJKGMAOBM = new MapField<uint, uint>();

	public const int IDCJNHDABJI = 2;

	private static readonly MapField<uint, bool>.Codec JGDPCGEJEKD = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> BBJCJEJNBKC = new MapField<uint, bool>();

	public const int MNDMHFCBHNK = 3;

	private static readonly MapField<uint, bool>.Codec IFEDHAPAFFF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> LFBAOOIGKPP = new MapField<uint, bool>();

	public const int BMJLLNAFMHO = 4;

	private bool AKKMFALLFGE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PNDAJDEBJND> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> PGKIEKHGOOM => CJIJKGMAOBM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> ODOKBPFAOLH => BBJCJEJNBKC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> NAOECOLAEKL => LFBAOOIGKPP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LGPEAMJNJIC
	{
		get
		{
			return AKKMFALLFGE;
		}
		set
		{
			AKKMFALLFGE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PNDAJDEBJND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PGKIEKHGOOM.Equals(FAGMGGJEEDO.PGKIEKHGOOM))
		{
			return false;
		}
		if (!ODOKBPFAOLH.Equals(FAGMGGJEEDO.ODOKBPFAOLH))
		{
			return false;
		}
		if (!NAOECOLAEKL.Equals(FAGMGGJEEDO.NAOECOLAEKL))
		{
			return false;
		}
		if (LGPEAMJNJIC != FAGMGGJEEDO.LGPEAMJNJIC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		num += CJIJKGMAOBM.CalculateSize(EBIKPIECKKF);
		num += BBJCJEJNBKC.CalculateSize(JGDPCGEJEKD);
		num += LFBAOOIGKPP.CalculateSize(IFEDHAPAFFF);
		if (LGPEAMJNJIC)
		{
			num += 2;
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PNDAJDEBJND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJIJKGMAOBM.Add(FAGMGGJEEDO.CJIJKGMAOBM);
			BBJCJEJNBKC.Add(FAGMGGJEEDO.BBJCJEJNBKC);
			LFBAOOIGKPP.Add(FAGMGGJEEDO.LFBAOOIGKPP);
			if (FAGMGGJEEDO.LGPEAMJNJIC)
			{
				LGPEAMJNJIC = FAGMGGJEEDO.LGPEAMJNJIC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PGKIEKHGOOM.GetHashCode();
		num ^= ODOKBPFAOLH.GetHashCode();
		num ^= NAOECOLAEKL.GetHashCode();
		if (LGPEAMJNJIC)
		{
			num ^= LGPEAMJNJIC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJIJKGMAOBM.WriteTo(ref PIDKCNDGKEF, EBIKPIECKKF);
		BBJCJEJNBKC.WriteTo(ref PIDKCNDGKEF, JGDPCGEJEKD);
		LFBAOOIGKPP.WriteTo(ref PIDKCNDGKEF, IFEDHAPAFFF);
		if (LGPEAMJNJIC)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(LGPEAMJNJIC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNDAJDEBJND Clone()
	{
		return new PNDAJDEBJND(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PNDAJDEBJND()
	{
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
				CJIJKGMAOBM.AddEntriesFrom(ref NJLELAOLJLP, EBIKPIECKKF);
				break;
			case 18u:
				BBJCJEJNBKC.AddEntriesFrom(ref NJLELAOLJLP, JGDPCGEJEKD);
				break;
			case 26u:
				LFBAOOIGKPP.AddEntriesFrom(ref NJLELAOLJLP, IFEDHAPAFFF);
				break;
			case 32u:
				LGPEAMJNJIC = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNDAJDEBJND);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PNDAJDEBJND(PNDAJDEBJND FAGMGGJEEDO)
		: this()
	{
		CJIJKGMAOBM = FAGMGGJEEDO.CJIJKGMAOBM.Clone();
		BBJCJEJNBKC = FAGMGGJEEDO.BBJCJEJNBKC.Clone();
		LFBAOOIGKPP = FAGMGGJEEDO.LFBAOOIGKPP.Clone();
		AKKMFALLFGE = FAGMGGJEEDO.AKKMFALLFGE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
