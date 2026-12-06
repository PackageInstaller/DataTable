using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class OLNLJCAOCGA : IMessage<OLNLJCAOCGA>, IMessage, IEquatable<OLNLJCAOCGA>, IDeepCloneable<OLNLJCAOCGA>, IBufferMessage
{
	private static readonly MessageParser<OLNLJCAOCGA> MMNJJHHIGGP = new MessageParser<OLNLJCAOCGA>(() => new OLNLJCAOCGA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GANJKIFJGNL = 1;

	private uint HMDNPLIMFDN;

	public const int LJJNKJJMAAB = 2;

	private uint JNJGENJPCPD;

	public const int EPAONHHPHNF = 3;

	private int NCEOPKOIJAF;

	public const int NNLKKPGCPPO = 4;

	private static readonly MapField<uint, POEKPBOKCDI>.Codec ACDKOHIPLFB = new MapField<uint, POEKPBOKCDI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, POEKPBOKCDI.IDHIIDONIOL), 34u);

	private readonly MapField<uint, POEKPBOKCDI> BGEFLONFCHP = new MapField<uint, POEKPBOKCDI>();

	public const int CAJJHEILAHO = 5;

	private static readonly FieldCodec<KDIKNDHONGM> AJGPEACIONG = FieldCodec.ForMessage(42u, KDIKNDHONGM.IDHIIDONIOL);

	private readonly RepeatedField<KDIKNDHONGM> MAGNBNPIICL = new RepeatedField<KDIKNDHONGM>();

	public const int PFEELDNIJNO = 6;

	private uint BCPCCHFNOAF;

	public const int OJECHPMHACE = 7;

	private MFOCBPNGPFI FAMPOOOOBCJ;

	public const int GDKHBOOJABM = 8;

	private int AGOIOPCCHFG;

	public const int PLJKBCGBMME = 9;

	private bool FBAADHFONOL;

	public const int PCALFDODMOF = 10;

	private bool EBHKGKLGLHB;

	public const int NNDFLKENLEN = 11;

	private bool EDIHFBJJJOO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OLNLJCAOCGA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDNMPBJHNCE
	{
		get
		{
			return JNJGENJPCPD;
		}
		set
		{
			JNJGENJPCPD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IAGKNNOAJLF
	{
		get
		{
			return NCEOPKOIJAF;
		}
		set
		{
			NCEOPKOIJAF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, POEKPBOKCDI> HKDFPCHFHEB => BGEFLONFCHP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KDIKNDHONGM> CIDJMOHOENG => MAGNBNPIICL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JBBFJOCHCNE
	{
		get
		{
			return BCPCCHFNOAF;
		}
		set
		{
			BCPCCHFNOAF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFOCBPNGPFI NDMLNFIJCLI
	{
		get
		{
			return FAMPOOOOBCJ;
		}
		set
		{
			FAMPOOOOBCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JFJGMMKALLB
	{
		get
		{
			return FBAADHFONOL;
		}
		set
		{
			FBAADHFONOL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KLOCBMLFGMG
	{
		get
		{
			return EBHKGKLGLHB;
		}
		set
		{
			EBHKGKLGLHB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool DPOIMOFMOLI
	{
		get
		{
			return EDIHFBJJJOO;
		}
		set
		{
			EDIHFBJJJOO = value;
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
	public OLNLJCAOCGA Clone()
	{
		return new OLNLJCAOCGA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		if (LDNMPBJHNCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDNMPBJHNCE);
		}
		if (IAGKNNOAJLF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IAGKNNOAJLF);
		}
		num += BGEFLONFCHP.CalculateSize(ACDKOHIPLFB);
		num += MAGNBNPIICL.CalculateSize(AJGPEACIONG);
		if (JBBFJOCHCNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBBFJOCHCNE);
		}
		if (FAMPOOOOBCJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NDMLNFIJCLI);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FNLEFMLEHNK);
		}
		if (JFJGMMKALLB)
		{
			num += 2;
		}
		if (KLOCBMLFGMG)
		{
			num += 2;
		}
		if (DPOIMOFMOLI)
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		if (LDNMPBJHNCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LDNMPBJHNCE);
		}
		if (IAGKNNOAJLF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IAGKNNOAJLF);
		}
		BGEFLONFCHP.WriteTo(ref PIDKCNDGKEF, ACDKOHIPLFB);
		MAGNBNPIICL.WriteTo(ref PIDKCNDGKEF, AJGPEACIONG);
		if (JBBFJOCHCNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JBBFJOCHCNE);
		}
		if (FAMPOOOOBCJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(NDMLNFIJCLI);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(FNLEFMLEHNK);
		}
		if (JFJGMMKALLB)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(JFJGMMKALLB);
		}
		if (KLOCBMLFGMG)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(KLOCBMLFGMG);
		}
		if (DPOIMOFMOLI)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(DPOIMOFMOLI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLNLJCAOCGA()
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
			case 8u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LDNMPBJHNCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IAGKNNOAJLF = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				BGEFLONFCHP.AddEntriesFrom(ref NJLELAOLJLP, ACDKOHIPLFB);
				break;
			case 42u:
				MAGNBNPIICL.AddEntriesFrom(ref NJLELAOLJLP, AJGPEACIONG);
				break;
			case 48u:
				JBBFJOCHCNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (FAMPOOOOBCJ == null)
				{
					NDMLNFIJCLI = new MFOCBPNGPFI();
				}
				NJLELAOLJLP.ReadMessage(NDMLNFIJCLI);
				break;
			case 64u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				JFJGMMKALLB = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				KLOCBMLFGMG = NJLELAOLJLP.ReadBool();
				break;
			case 88u:
				DPOIMOFMOLI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLNLJCAOCGA(OLNLJCAOCGA FAGMGGJEEDO)
		: this()
	{
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		JNJGENJPCPD = FAGMGGJEEDO.JNJGENJPCPD;
		NCEOPKOIJAF = FAGMGGJEEDO.NCEOPKOIJAF;
		BGEFLONFCHP = FAGMGGJEEDO.BGEFLONFCHP.Clone();
		MAGNBNPIICL = FAGMGGJEEDO.MAGNBNPIICL.Clone();
		BCPCCHFNOAF = FAGMGGJEEDO.BCPCCHFNOAF;
		FAMPOOOOBCJ = ((FAGMGGJEEDO.FAMPOOOOBCJ != null) ? FAGMGGJEEDO.FAMPOOOOBCJ.Clone() : null);
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		FBAADHFONOL = FAGMGGJEEDO.FBAADHFONOL;
		EBHKGKLGLHB = FAGMGGJEEDO.EBHKGKLGLHB;
		EDIHFBJJJOO = FAGMGGJEEDO.EDIHFBJJJOO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OLNLJCAOCGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
		{
			BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
		}
		if (FAGMGGJEEDO.LDNMPBJHNCE != 0)
		{
			LDNMPBJHNCE = FAGMGGJEEDO.LDNMPBJHNCE;
		}
		if (FAGMGGJEEDO.IAGKNNOAJLF != 0)
		{
			IAGKNNOAJLF = FAGMGGJEEDO.IAGKNNOAJLF;
		}
		BGEFLONFCHP.Add(FAGMGGJEEDO.BGEFLONFCHP);
		MAGNBNPIICL.Add(FAGMGGJEEDO.MAGNBNPIICL);
		if (FAGMGGJEEDO.JBBFJOCHCNE != 0)
		{
			JBBFJOCHCNE = FAGMGGJEEDO.JBBFJOCHCNE;
		}
		if (FAGMGGJEEDO.FAMPOOOOBCJ != null)
		{
			if (FAMPOOOOBCJ == null)
			{
				NDMLNFIJCLI = new MFOCBPNGPFI();
			}
			NDMLNFIJCLI.MergeFrom(FAGMGGJEEDO.NDMLNFIJCLI);
		}
		if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
		{
			FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
		}
		if (FAGMGGJEEDO.JFJGMMKALLB)
		{
			JFJGMMKALLB = FAGMGGJEEDO.JFJGMMKALLB;
		}
		if (FAGMGGJEEDO.KLOCBMLFGMG)
		{
			KLOCBMLFGMG = FAGMGGJEEDO.KLOCBMLFGMG;
		}
		if (FAGMGGJEEDO.DPOIMOFMOLI)
		{
			DPOIMOFMOLI = FAGMGGJEEDO.DPOIMOFMOLI;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		if (LDNMPBJHNCE != 0)
		{
			num ^= LDNMPBJHNCE.GetHashCode();
		}
		if (IAGKNNOAJLF != 0)
		{
			num ^= IAGKNNOAJLF.GetHashCode();
		}
		num ^= HKDFPCHFHEB.GetHashCode();
		num ^= MAGNBNPIICL.GetHashCode();
		if (JBBFJOCHCNE != 0)
		{
			num ^= JBBFJOCHCNE.GetHashCode();
		}
		if (FAMPOOOOBCJ != null)
		{
			num ^= NDMLNFIJCLI.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (JFJGMMKALLB)
		{
			num ^= JFJGMMKALLB.GetHashCode();
		}
		if (KLOCBMLFGMG)
		{
			num ^= KLOCBMLFGMG.GetHashCode();
		}
		if (DPOIMOFMOLI)
		{
			num ^= DPOIMOFMOLI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLNLJCAOCGA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OLNLJCAOCGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		if (LDNMPBJHNCE != FAGMGGJEEDO.LDNMPBJHNCE)
		{
			return false;
		}
		if (IAGKNNOAJLF != FAGMGGJEEDO.IAGKNNOAJLF)
		{
			return false;
		}
		if (!HKDFPCHFHEB.Equals(FAGMGGJEEDO.HKDFPCHFHEB))
		{
			return false;
		}
		if (!MAGNBNPIICL.Equals(FAGMGGJEEDO.MAGNBNPIICL))
		{
			return false;
		}
		if (JBBFJOCHCNE != FAGMGGJEEDO.JBBFJOCHCNE)
		{
			return false;
		}
		if (!object.Equals(NDMLNFIJCLI, FAGMGGJEEDO.NDMLNFIJCLI))
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (JFJGMMKALLB != FAGMGGJEEDO.JFJGMMKALLB)
		{
			return false;
		}
		if (KLOCBMLFGMG != FAGMGGJEEDO.KLOCBMLFGMG)
		{
			return false;
		}
		if (DPOIMOFMOLI != FAGMGGJEEDO.DPOIMOFMOLI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
