using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CEAODCAJDKB : IMessage<CEAODCAJDKB>, IMessage, IEquatable<CEAODCAJDKB>, IDeepCloneable<CEAODCAJDKB>, IBufferMessage
{
	private static readonly MessageParser<CEAODCAJDKB> MMNJJHHIGGP = new MessageParser<CEAODCAJDKB>(() => new CEAODCAJDKB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int HPGEMLICBKA = 2;

	private long PHFOHHDLABG;

	public const int MEHMNJDGBPH = 3;

	private static readonly FieldCodec<NFGJMEPCAGM> JLCGLBDBPNL = FieldCodec.ForMessage(26u, NFGJMEPCAGM.IDHIIDONIOL);

	private readonly RepeatedField<NFGJMEPCAGM> CFJLNFPLJOE = new RepeatedField<NFGJMEPCAGM>();

	public const int JCPFIHABGJF = 4;

	private uint EBCFFIJJPBG;

	public const int PLGJECIAJIG = 5;

	private static readonly FieldCodec<uint> OCBIMPJMCIM = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> GJFGPIHOOII = new RepeatedField<uint>();

	public const int KOEKFGCFMFB = 6;

	private static readonly MapField<uint, int>.Codec NHACKFPHKKN = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 50u);

	private readonly MapField<uint, int> GPAMNPOPFPL = new MapField<uint, int>();

	public const int AOGOAPGNMBL = 7;

	private static readonly FieldCodec<uint> NADEDPJCIFM = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> CEOIJBALPBN = new RepeatedField<uint>();

	public const int BBLFMMOJFGB = 8;

	private static readonly FieldCodec<DNDFEJLBELI.FCHPLCNBJOF.JNKALKGNNAF> AMKHHIBLGIO = FieldCodec.ForMessage(66u, DNDFEJLBELI.FCHPLCNBJOF.JNKALKGNNAF.IDHIIDONIOL);

	private readonly RepeatedField<DNDFEJLBELI.FCHPLCNBJOF.JNKALKGNNAF> DKLIGADJMCL = new RepeatedField<DNDFEJLBELI.FCHPLCNBJOF.JNKALKGNNAF>();

	public const int OFOEEIGJJHN = 9;

	private uint BHFLMEFJCLM;

	public const int AOMFEELIAMI = 10;

	private DBEAIPHACLO JOAMJMMGLNE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CEAODCAJDKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IAPGEFJKMMO
	{
		get
		{
			return PHFOHHDLABG;
		}
		set
		{
			PHFOHHDLABG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NFGJMEPCAGM> FFBMNJKKICC => CFJLNFPLJOE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JHMDPFGBALN => GJFGPIHOOII;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> GCJPJIEABIH => GPAMNPOPFPL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OICIMMHAOJA => CEOIJBALPBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DNDFEJLBELI.FCHPLCNBJOF.JNKALKGNNAF> NMBKOAHJKPN => DKLIGADJMCL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MCHJEBJNKIO
	{
		get
		{
			return BHFLMEFJCLM;
		}
		set
		{
			BHFLMEFJCLM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBEAIPHACLO DPKKCNDIHKI
	{
		get
		{
			return JOAMJMMGLNE;
		}
		set
		{
			JOAMJMMGLNE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (IAPGEFJKMMO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(IAPGEFJKMMO);
		}
		CFJLNFPLJOE.WriteTo(ref PIDKCNDGKEF, JLCGLBDBPNL);
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		GJFGPIHOOII.WriteTo(ref PIDKCNDGKEF, OCBIMPJMCIM);
		GPAMNPOPFPL.WriteTo(ref PIDKCNDGKEF, NHACKFPHKKN);
		CEOIJBALPBN.WriteTo(ref PIDKCNDGKEF, NADEDPJCIFM);
		DKLIGADJMCL.WriteTo(ref PIDKCNDGKEF, AMKHHIBLGIO);
		if (MCHJEBJNKIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MCHJEBJNKIO);
		}
		if (JOAMJMMGLNE != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(DPKKCNDIHKI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CEAODCAJDKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (IAPGEFJKMMO != FAGMGGJEEDO.IAPGEFJKMMO)
		{
			return false;
		}
		if (!CFJLNFPLJOE.Equals(FAGMGGJEEDO.CFJLNFPLJOE))
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (!GJFGPIHOOII.Equals(FAGMGGJEEDO.GJFGPIHOOII))
		{
			return false;
		}
		if (!GCJPJIEABIH.Equals(FAGMGGJEEDO.GCJPJIEABIH))
		{
			return false;
		}
		if (!CEOIJBALPBN.Equals(FAGMGGJEEDO.CEOIJBALPBN))
		{
			return false;
		}
		if (!DKLIGADJMCL.Equals(FAGMGGJEEDO.DKLIGADJMCL))
		{
			return false;
		}
		if (MCHJEBJNKIO != FAGMGGJEEDO.MCHJEBJNKIO)
		{
			return false;
		}
		if (!object.Equals(DPKKCNDIHKI, FAGMGGJEEDO.DPKKCNDIHKI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (IAPGEFJKMMO != 0L)
		{
			num ^= IAPGEFJKMMO.GetHashCode();
		}
		num ^= CFJLNFPLJOE.GetHashCode();
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		num ^= GJFGPIHOOII.GetHashCode();
		num ^= GCJPJIEABIH.GetHashCode();
		num ^= CEOIJBALPBN.GetHashCode();
		num ^= DKLIGADJMCL.GetHashCode();
		if (MCHJEBJNKIO != 0)
		{
			num ^= MCHJEBJNKIO.GetHashCode();
		}
		if (JOAMJMMGLNE != null)
		{
			num ^= DPKKCNDIHKI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CEAODCAJDKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.IAPGEFJKMMO != 0L)
		{
			IAPGEFJKMMO = FAGMGGJEEDO.IAPGEFJKMMO;
		}
		CFJLNFPLJOE.Add(FAGMGGJEEDO.CFJLNFPLJOE);
		if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
		{
			FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
		}
		GJFGPIHOOII.Add(FAGMGGJEEDO.GJFGPIHOOII);
		GPAMNPOPFPL.Add(FAGMGGJEEDO.GPAMNPOPFPL);
		CEOIJBALPBN.Add(FAGMGGJEEDO.CEOIJBALPBN);
		DKLIGADJMCL.Add(FAGMGGJEEDO.DKLIGADJMCL);
		if (FAGMGGJEEDO.MCHJEBJNKIO != 0)
		{
			MCHJEBJNKIO = FAGMGGJEEDO.MCHJEBJNKIO;
		}
		if (FAGMGGJEEDO.JOAMJMMGLNE != null)
		{
			if (JOAMJMMGLNE == null)
			{
				DPKKCNDIHKI = new DBEAIPHACLO();
			}
			DPKKCNDIHKI.MergeFrom(FAGMGGJEEDO.DPKKCNDIHKI);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEAODCAJDKB Clone()
	{
		return new CEAODCAJDKB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (IAPGEFJKMMO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IAPGEFJKMMO);
		}
		num += CFJLNFPLJOE.CalculateSize(JLCGLBDBPNL);
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		num += GJFGPIHOOII.CalculateSize(OCBIMPJMCIM);
		num += GPAMNPOPFPL.CalculateSize(NHACKFPHKKN);
		num += CEOIJBALPBN.CalculateSize(NADEDPJCIFM);
		num += DKLIGADJMCL.CalculateSize(AMKHHIBLGIO);
		if (MCHJEBJNKIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCHJEBJNKIO);
		}
		if (JOAMJMMGLNE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DPKKCNDIHKI);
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IAPGEFJKMMO = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				CFJLNFPLJOE.AddEntriesFrom(ref NJLELAOLJLP, JLCGLBDBPNL);
				break;
			case 32u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				GJFGPIHOOII.AddEntriesFrom(ref NJLELAOLJLP, OCBIMPJMCIM);
				break;
			case 50u:
				GPAMNPOPFPL.AddEntriesFrom(ref NJLELAOLJLP, NHACKFPHKKN);
				break;
			case 56u:
			case 58u:
				CEOIJBALPBN.AddEntriesFrom(ref NJLELAOLJLP, NADEDPJCIFM);
				break;
			case 66u:
				DKLIGADJMCL.AddEntriesFrom(ref NJLELAOLJLP, AMKHHIBLGIO);
				break;
			case 72u:
				MCHJEBJNKIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (JOAMJMMGLNE == null)
				{
					DPKKCNDIHKI = new DBEAIPHACLO();
				}
				NJLELAOLJLP.ReadMessage(DPKKCNDIHKI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CEAODCAJDKB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEAODCAJDKB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEAODCAJDKB(CEAODCAJDKB FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		PHFOHHDLABG = FAGMGGJEEDO.PHFOHHDLABG;
		CFJLNFPLJOE = FAGMGGJEEDO.CFJLNFPLJOE.Clone();
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		GJFGPIHOOII = FAGMGGJEEDO.GJFGPIHOOII.Clone();
		GPAMNPOPFPL = FAGMGGJEEDO.GPAMNPOPFPL.Clone();
		CEOIJBALPBN = FAGMGGJEEDO.CEOIJBALPBN.Clone();
		DKLIGADJMCL = FAGMGGJEEDO.DKLIGADJMCL.Clone();
		BHFLMEFJCLM = FAGMGGJEEDO.BHFLMEFJCLM;
		JOAMJMMGLNE = ((FAGMGGJEEDO.JOAMJMMGLNE != null) ? FAGMGGJEEDO.JOAMJMMGLNE.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
