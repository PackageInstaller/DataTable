using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KNBKMMNDPLH : IMessage<KNBKMMNDPLH>, IMessage, IEquatable<KNBKMMNDPLH>, IDeepCloneable<KNBKMMNDPLH>, IBufferMessage
{
	private static readonly MessageParser<KNBKMMNDPLH> MMNJJHHIGGP = new MessageParser<KNBKMMNDPLH>(() => new KNBKMMNDPLH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int AMFFFDKGHLG = 2;

	private uint DMDBDDIJLAC;

	public const int DMBLANODMLL = 3;

	private uint AKOBLLEIPPI;

	public const int GEONDMGMIOK = 4;

	private static readonly MapField<uint, uint>.Codec AEEEBDIIIKG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> LCAGEDJBDMO = new MapField<uint, uint>();

	public const int HMEABKCMPAA = 5;

	private uint GMLCIOKKEDM;

	public const int HNPGJLBJCIO = 6;

	private double FDFLNENFINM;

	public const int ECLKOGFOPII = 7;

	private uint HFKKKJOOMBP;

	public const int IMBIDGMFPDB = 8;

	private bool EJHADAJOIGB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KNBKMMNDPLH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ENLDMDHAMFI
	{
		get
		{
			return DMDBDDIJLAC;
		}
		set
		{
			DMDBDDIJLAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MBDABOECGJH
	{
		get
		{
			return AKOBLLEIPPI;
		}
		set
		{
			AKOBLLEIPPI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NBGJBKAKGMN => LCAGEDJBDMO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint COJBKELKCPM
	{
		get
		{
			return GMLCIOKKEDM;
		}
		set
		{
			GMLCIOKKEDM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public double FDGIKCFGPLB
	{
		get
		{
			return FDFLNENFINM;
		}
		set
		{
			FDFLNENFINM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool DLLKDGKOJAN
	{
		get
		{
			return EJHADAJOIGB;
		}
		set
		{
			EJHADAJOIGB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KNBKMMNDPLH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (ENLDMDHAMFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENLDMDHAMFI);
		}
		if (MBDABOECGJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBDABOECGJH);
		}
		num += LCAGEDJBDMO.CalculateSize(AEEEBDIIIKG);
		if (COJBKELKCPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(COJBKELKCPM);
		}
		if (FDGIKCFGPLB != 0.0)
		{
			num += 9;
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (DLLKDGKOJAN)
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
	public void MergeFrom(KNBKMMNDPLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.ENLDMDHAMFI != 0)
			{
				ENLDMDHAMFI = FAGMGGJEEDO.ENLDMDHAMFI;
			}
			if (FAGMGGJEEDO.MBDABOECGJH != 0)
			{
				MBDABOECGJH = FAGMGGJEEDO.MBDABOECGJH;
			}
			LCAGEDJBDMO.Add(FAGMGGJEEDO.LCAGEDJBDMO);
			if (FAGMGGJEEDO.COJBKELKCPM != 0)
			{
				COJBKELKCPM = FAGMGGJEEDO.COJBKELKCPM;
			}
			if (FAGMGGJEEDO.FDGIKCFGPLB != 0.0)
			{
				FDGIKCFGPLB = FAGMGGJEEDO.FDGIKCFGPLB;
			}
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.DLLKDGKOJAN)
			{
				DLLKDGKOJAN = FAGMGGJEEDO.DLLKDGKOJAN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (ENLDMDHAMFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ENLDMDHAMFI);
		}
		if (MBDABOECGJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MBDABOECGJH);
		}
		LCAGEDJBDMO.WriteTo(ref PIDKCNDGKEF, AEEEBDIIIKG);
		if (COJBKELKCPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(COJBKELKCPM);
		}
		if (FDGIKCFGPLB != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(FDGIKCFGPLB);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (DLLKDGKOJAN)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(DLLKDGKOJAN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ENLDMDHAMFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MBDABOECGJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				LCAGEDJBDMO.AddEntriesFrom(ref NJLELAOLJLP, AEEEBDIIIKG);
				break;
			case 40u:
				COJBKELKCPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 49u:
				FDGIKCFGPLB = NJLELAOLJLP.ReadDouble();
				break;
			case 56u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				DLLKDGKOJAN = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KNBKMMNDPLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (ENLDMDHAMFI != FAGMGGJEEDO.ENLDMDHAMFI)
		{
			return false;
		}
		if (MBDABOECGJH != FAGMGGJEEDO.MBDABOECGJH)
		{
			return false;
		}
		if (!NBGJBKAKGMN.Equals(FAGMGGJEEDO.NBGJBKAKGMN))
		{
			return false;
		}
		if (COJBKELKCPM != FAGMGGJEEDO.COJBKELKCPM)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(FDGIKCFGPLB, FAGMGGJEEDO.FDGIKCFGPLB))
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (DLLKDGKOJAN != FAGMGGJEEDO.DLLKDGKOJAN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KNBKMMNDPLH Clone()
	{
		return new KNBKMMNDPLH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNBKMMNDPLH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KNBKMMNDPLH(KNBKMMNDPLH FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		DMDBDDIJLAC = FAGMGGJEEDO.DMDBDDIJLAC;
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI;
		LCAGEDJBDMO = FAGMGGJEEDO.LCAGEDJBDMO.Clone();
		GMLCIOKKEDM = FAGMGGJEEDO.GMLCIOKKEDM;
		FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		EJHADAJOIGB = FAGMGGJEEDO.EJHADAJOIGB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (ENLDMDHAMFI != 0)
		{
			num ^= ENLDMDHAMFI.GetHashCode();
		}
		if (MBDABOECGJH != 0)
		{
			num ^= MBDABOECGJH.GetHashCode();
		}
		num ^= NBGJBKAKGMN.GetHashCode();
		if (COJBKELKCPM != 0)
		{
			num ^= COJBKELKCPM.GetHashCode();
		}
		if (FDGIKCFGPLB != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(FDGIKCFGPLB);
		}
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (DLLKDGKOJAN)
		{
			num ^= DLLKDGKOJAN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
