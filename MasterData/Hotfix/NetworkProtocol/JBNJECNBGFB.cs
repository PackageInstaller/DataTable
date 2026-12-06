using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class JBNJECNBGFB : IMessage<JBNJECNBGFB>, IMessage, IEquatable<JBNJECNBGFB>, IDeepCloneable<JBNJECNBGFB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JBNJECNBGFB> MMNJJHHIGGP = new MessageParser<JBNJECNBGFB>(() => new JBNJECNBGFB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LAJALFJENKH = 1;

	private OIGKOIMDAHL PIHDDFKBLJN;

	public const int LPNIFPNICNF = 2;

	private uint IOGECOCCCDD;

	public const int COFKAKMLFGO = 3;

	private MHKHOABNEPG PBJMDGGFMAC;

	public const int BAOPGGIHJAP = 4;

	private MACCJLECEOM KJMMOBHAHDE;

	public const int DOMOCCNBDCF = 5;

	private uint CNBLICCGEEG;

	public const int AMFOCAABFPE = 6;

	private static readonly MapField<uint, EAJIBFMKFHD>.Codec BCELDGKJPOD = new MapField<uint, EAJIBFMKFHD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EAJIBFMKFHD.IDHIIDONIOL), 50u);

	private readonly MapField<uint, EAJIBFMKFHD> CKEOJDMMDNK = new MapField<uint, EAJIBFMKFHD>();

	public const int PABKILGJILD = 7;

	private static readonly FieldCodec<ulong> JHAAKEDHBGP = FieldCodec.ForUInt64(58u);

	private readonly RepeatedField<ulong> AFHMNHHHBCK = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JBNJECNBGFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpHighReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIGKOIMDAHL IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CMNFIDONDJH
	{
		get
		{
			return IOGECOCCCDD;
		}
		set
		{
			IOGECOCCCDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MHKHOABNEPG PPKCPCNMHNA
	{
		get
		{
			return PBJMDGGFMAC;
		}
		set
		{
			PBJMDGGFMAC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MACCJLECEOM KDLNPIECBIH
	{
		get
		{
			return KJMMOBHAHDE;
		}
		set
		{
			KJMMOBHAHDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BKMPPONFLCO
	{
		get
		{
			return CNBLICCGEEG;
		}
		set
		{
			CNBLICCGEEG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EAJIBFMKFHD> HHIOOFOEJNE => CKEOJDMMDNK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> IADOBGDLNGK => AFHMNHHHBCK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PIHDDFKBLJN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IILPPJKCLIO);
		}
		if (CMNFIDONDJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMNFIDONDJH);
		}
		if (PBJMDGGFMAC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PPKCPCNMHNA);
		}
		if (KJMMOBHAHDE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KDLNPIECBIH);
		}
		if (BKMPPONFLCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKMPPONFLCO);
		}
		num += CKEOJDMMDNK.CalculateSize(BCELDGKJPOD);
		num += AFHMNHHHBCK.CalculateSize(JHAAKEDHBGP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				if (PIHDDFKBLJN == null)
				{
					IILPPJKCLIO = new OIGKOIMDAHL();
				}
				NJLELAOLJLP.ReadMessage(IILPPJKCLIO);
				break;
			case 16u:
				CMNFIDONDJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (PBJMDGGFMAC == null)
				{
					PPKCPCNMHNA = new MHKHOABNEPG();
				}
				NJLELAOLJLP.ReadMessage(PPKCPCNMHNA);
				break;
			case 34u:
				if (KJMMOBHAHDE == null)
				{
					KDLNPIECBIH = new MACCJLECEOM();
				}
				NJLELAOLJLP.ReadMessage(KDLNPIECBIH);
				break;
			case 40u:
				BKMPPONFLCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				CKEOJDMMDNK.AddEntriesFrom(ref NJLELAOLJLP, BCELDGKJPOD);
				break;
			case 56u:
			case 58u:
				AFHMNHHHBCK.AddEntriesFrom(ref NJLELAOLJLP, JHAAKEDHBGP);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBNJECNBGFB(JBNJECNBGFB FAGMGGJEEDO)
		: this()
	{
		PIHDDFKBLJN = ((FAGMGGJEEDO.PIHDDFKBLJN != null) ? FAGMGGJEEDO.PIHDDFKBLJN.Clone() : null);
		IOGECOCCCDD = FAGMGGJEEDO.IOGECOCCCDD;
		PBJMDGGFMAC = ((FAGMGGJEEDO.PBJMDGGFMAC != null) ? FAGMGGJEEDO.PBJMDGGFMAC.Clone() : null);
		KJMMOBHAHDE = ((FAGMGGJEEDO.KJMMOBHAHDE != null) ? FAGMGGJEEDO.KJMMOBHAHDE.Clone() : null);
		CNBLICCGEEG = FAGMGGJEEDO.CNBLICCGEEG;
		CKEOJDMMDNK = FAGMGGJEEDO.CKEOJDMMDNK.Clone();
		AFHMNHHHBCK = FAGMGGJEEDO.AFHMNHHHBCK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PIHDDFKBLJN != null)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (CMNFIDONDJH != 0)
		{
			num ^= CMNFIDONDJH.GetHashCode();
		}
		if (PBJMDGGFMAC != null)
		{
			num ^= PPKCPCNMHNA.GetHashCode();
		}
		if (KJMMOBHAHDE != null)
		{
			num ^= KDLNPIECBIH.GetHashCode();
		}
		if (BKMPPONFLCO != 0)
		{
			num ^= BKMPPONFLCO.GetHashCode();
		}
		num ^= HHIOOFOEJNE.GetHashCode();
		num ^= AFHMNHHHBCK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JBNJECNBGFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(IILPPJKCLIO, FAGMGGJEEDO.IILPPJKCLIO))
		{
			return false;
		}
		if (CMNFIDONDJH != FAGMGGJEEDO.CMNFIDONDJH)
		{
			return false;
		}
		if (!object.Equals(PPKCPCNMHNA, FAGMGGJEEDO.PPKCPCNMHNA))
		{
			return false;
		}
		if (!object.Equals(KDLNPIECBIH, FAGMGGJEEDO.KDLNPIECBIH))
		{
			return false;
		}
		if (BKMPPONFLCO != FAGMGGJEEDO.BKMPPONFLCO)
		{
			return false;
		}
		if (!HHIOOFOEJNE.Equals(FAGMGGJEEDO.HHIOOFOEJNE))
		{
			return false;
		}
		if (!AFHMNHHHBCK.Equals(FAGMGGJEEDO.AFHMNHHHBCK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PIHDDFKBLJN != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(IILPPJKCLIO);
		}
		if (CMNFIDONDJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CMNFIDONDJH);
		}
		if (PBJMDGGFMAC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PPKCPCNMHNA);
		}
		if (KJMMOBHAHDE != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KDLNPIECBIH);
		}
		if (BKMPPONFLCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BKMPPONFLCO);
		}
		CKEOJDMMDNK.WriteTo(ref PIDKCNDGKEF, BCELDGKJPOD);
		AFHMNHHHBCK.WriteTo(ref PIDKCNDGKEF, JHAAKEDHBGP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20102u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBNJECNBGFB Clone()
	{
		return new JBNJECNBGFB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBNJECNBGFB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBNJECNBGFB()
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
	public void MergeFrom(JBNJECNBGFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PIHDDFKBLJN != null)
		{
			if (PIHDDFKBLJN == null)
			{
				IILPPJKCLIO = new OIGKOIMDAHL();
			}
			IILPPJKCLIO.MergeFrom(FAGMGGJEEDO.IILPPJKCLIO);
		}
		if (FAGMGGJEEDO.CMNFIDONDJH != 0)
		{
			CMNFIDONDJH = FAGMGGJEEDO.CMNFIDONDJH;
		}
		if (FAGMGGJEEDO.PBJMDGGFMAC != null)
		{
			if (PBJMDGGFMAC == null)
			{
				PPKCPCNMHNA = new MHKHOABNEPG();
			}
			PPKCPCNMHNA.MergeFrom(FAGMGGJEEDO.PPKCPCNMHNA);
		}
		if (FAGMGGJEEDO.KJMMOBHAHDE != null)
		{
			if (KJMMOBHAHDE == null)
			{
				KDLNPIECBIH = new MACCJLECEOM();
			}
			KDLNPIECBIH.MergeFrom(FAGMGGJEEDO.KDLNPIECBIH);
		}
		if (FAGMGGJEEDO.BKMPPONFLCO != 0)
		{
			BKMPPONFLCO = FAGMGGJEEDO.BKMPPONFLCO;
		}
		CKEOJDMMDNK.Add(FAGMGGJEEDO.CKEOJDMMDNK);
		AFHMNHHHBCK.Add(FAGMGGJEEDO.AFHMNHHHBCK);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
