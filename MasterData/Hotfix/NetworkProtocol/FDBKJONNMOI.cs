using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FDBKJONNMOI : IMessage<FDBKJONNMOI>, IMessage, IEquatable<FDBKJONNMOI>, IDeepCloneable<FDBKJONNMOI>, IBufferMessage
{
	private static readonly MessageParser<FDBKJONNMOI> MMNJJHHIGGP = new MessageParser<FDBKJONNMOI>(() => new FDBKJONNMOI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JMCJEGIBDFJ = 1;

	private HOPJKOJOIEB ENNAGGKPKNC;

	public const int LBDIJAHDECJ = 2;

	private HOPJKOJOIEB CEGEHONJGNE;

	public const int ALDJNKICJHO = 3;

	private DDOOKCBEAAO KEGCBDMINOC;

	public const int AGNPGPHKLIE = 4;

	private static readonly FieldCodec<NJEDNGHNLKB> KOHFONKEJBK = FieldCodec.ForMessage(34u, NJEDNGHNLKB.IDHIIDONIOL);

	private readonly RepeatedField<NJEDNGHNLKB> IMBJECEMFPI = new RepeatedField<NJEDNGHNLKB>();

	public const int KCHOHIOIEMK = 5;

	private static readonly MapField<uint, int>.Codec OLNHGCEIGPJ = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 42u);

	private readonly MapField<uint, int> JNGMPMPOBIA = new MapField<uint, int>();

	public const int DMIAPJGJEED = 6;

	private static readonly FieldCodec<uint> MCEMMDJLIPE = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> HNBJJKPFMDA = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FDBKJONNMOI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(13);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOPJKOJOIEB HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOPJKOJOIEB MFAMKIKPLOC
	{
		get
		{
			return CEGEHONJGNE;
		}
		set
		{
			CEGEHONJGNE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DDOOKCBEAAO DDMKPDCCCLL
	{
		get
		{
			return KEGCBDMINOC;
		}
		set
		{
			KEGCBDMINOC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NJEDNGHNLKB> OLDCFFCHHMK => IMBJECEMFPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> CPNDFIDKOMJ => JNGMPMPOBIA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LENNGJOLFLO => HNBJJKPFMDA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FDBKJONNMOI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDBKJONNMOI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDBKJONNMOI Clone()
	{
		return new FDBKJONNMOI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		if (CEGEHONJGNE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MFAMKIKPLOC);
		}
		if (KEGCBDMINOC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DDMKPDCCCLL);
		}
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, KOHFONKEJBK);
		JNGMPMPOBIA.WriteTo(ref PIDKCNDGKEF, OLNHGCEIGPJ);
		HNBJJKPFMDA.WriteTo(ref PIDKCNDGKEF, MCEMMDJLIPE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (CEGEHONJGNE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MFAMKIKPLOC);
		}
		if (KEGCBDMINOC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DDMKPDCCCLL);
		}
		num += IMBJECEMFPI.CalculateSize(KOHFONKEJBK);
		num += JNGMPMPOBIA.CalculateSize(OLNHGCEIGPJ);
		num += HNBJJKPFMDA.CalculateSize(MCEMMDJLIPE);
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
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (CEGEHONJGNE != null)
		{
			num ^= MFAMKIKPLOC.GetHashCode();
		}
		if (KEGCBDMINOC != null)
		{
			num ^= DDMKPDCCCLL.GetHashCode();
		}
		num ^= IMBJECEMFPI.GetHashCode();
		num ^= CPNDFIDKOMJ.GetHashCode();
		num ^= HNBJJKPFMDA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDBKJONNMOI(FDBKJONNMOI FAGMGGJEEDO)
		: this()
	{
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		CEGEHONJGNE = ((FAGMGGJEEDO.CEGEHONJGNE != null) ? FAGMGGJEEDO.CEGEHONJGNE.Clone() : null);
		KEGCBDMINOC = ((FAGMGGJEEDO.KEGCBDMINOC != null) ? FAGMGGJEEDO.KEGCBDMINOC.Clone() : null);
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA.Clone();
		HNBJJKPFMDA = FAGMGGJEEDO.HNBJJKPFMDA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new HOPJKOJOIEB();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 18u:
				if (CEGEHONJGNE == null)
				{
					MFAMKIKPLOC = new HOPJKOJOIEB();
				}
				NJLELAOLJLP.ReadMessage(MFAMKIKPLOC);
				break;
			case 26u:
				if (KEGCBDMINOC == null)
				{
					DDMKPDCCCLL = new DDOOKCBEAAO();
				}
				NJLELAOLJLP.ReadMessage(DDMKPDCCCLL);
				break;
			case 34u:
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, KOHFONKEJBK);
				break;
			case 42u:
				JNGMPMPOBIA.AddEntriesFrom(ref NJLELAOLJLP, OLNHGCEIGPJ);
				break;
			case 48u:
			case 50u:
				HNBJJKPFMDA.AddEntriesFrom(ref NJLELAOLJLP, MCEMMDJLIPE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FDBKJONNMOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new HOPJKOJOIEB();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		if (FAGMGGJEEDO.CEGEHONJGNE != null)
		{
			if (CEGEHONJGNE == null)
			{
				MFAMKIKPLOC = new HOPJKOJOIEB();
			}
			MFAMKIKPLOC.MergeFrom(FAGMGGJEEDO.MFAMKIKPLOC);
		}
		if (FAGMGGJEEDO.KEGCBDMINOC != null)
		{
			if (KEGCBDMINOC == null)
			{
				DDMKPDCCCLL = new DDOOKCBEAAO();
			}
			DDMKPDCCCLL.MergeFrom(FAGMGGJEEDO.DDMKPDCCCLL);
		}
		IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
		JNGMPMPOBIA.Add(FAGMGGJEEDO.JNGMPMPOBIA);
		HNBJJKPFMDA.Add(FAGMGGJEEDO.HNBJJKPFMDA);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FDBKJONNMOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!object.Equals(MFAMKIKPLOC, FAGMGGJEEDO.MFAMKIKPLOC))
		{
			return false;
		}
		if (!object.Equals(DDMKPDCCCLL, FAGMGGJEEDO.DDMKPDCCCLL))
		{
			return false;
		}
		if (!IMBJECEMFPI.Equals(FAGMGGJEEDO.IMBJECEMFPI))
		{
			return false;
		}
		if (!CPNDFIDKOMJ.Equals(FAGMGGJEEDO.CPNDFIDKOMJ))
		{
			return false;
		}
		if (!HNBJJKPFMDA.Equals(FAGMGGJEEDO.HNBJJKPFMDA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
