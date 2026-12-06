using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EGGDPBHKNPM : IMessage<EGGDPBHKNPM>, IMessage, IEquatable<EGGDPBHKNPM>, IDeepCloneable<EGGDPBHKNPM>, IBufferMessage
{
	private static readonly MessageParser<EGGDPBHKNPM> MMNJJHHIGGP = new MessageParser<EGGDPBHKNPM>(() => new EGGDPBHKNPM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PMMEHNFNKFM = 2;

	private uint BFFCAJPHALA;

	public const int IMJGDBNEBDG = 3;

	private FGFKFCHDKBK HCDILJHPFHM;

	public const int ABOENALLNEM = 4;

	private uint OKHAMAJNBBO;

	public const int OFOFEPLKLBH = 5;

	private uint IPOABDEFOIK;

	public const int JHOAMIBHBEO = 6;

	private uint NBMFGMNGMNM;

	public const int OHNDKJLAFDJ = 7;

	private static readonly FieldCodec<uint> NPHPPHIIALG = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> CMKBFAMGDBM = new RepeatedField<uint>();

	public const int LDBGPLNEDFL = 8;

	private bool DOMCILJPAJE;

	public const int ANDAJJEGIEJ = 9;

	private bool OFAIGBPFJDH;

	public const int BFOADEMHKPJ = 10;

	private uint ONOGJCGIHEM;

	public const int FOPCIGHHJJG = 11;

	private uint BAADNKHADIN;

	public const int CPHGJKEPAPG = 12;

	private uint DLDDAHJJDIO;

	public const int GECMPFPJGJA = 13;

	private static readonly MapField<uint, InheritProperty>.Codec JKAFDDODHGP = new MapField<uint, InheritProperty>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, InheritProperty.Parser), 106u);

	private readonly MapField<uint, InheritProperty> AAPHMOGDCPO = new MapField<uint, InheritProperty>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EGGDPBHKNPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HDEKOGOEOCI
	{
		get
		{
			return BFFCAJPHALA;
		}
		set
		{
			BFFCAJPHALA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGFKFCHDKBK PFGCFLADCDD
	{
		get
		{
			return HCDILJHPFHM;
		}
		set
		{
			HCDILJHPFHM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EJBNJDCABFH
	{
		get
		{
			return OKHAMAJNBBO;
		}
		set
		{
			OKHAMAJNBBO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HADINCFPJCC
	{
		get
		{
			return IPOABDEFOIK;
		}
		set
		{
			IPOABDEFOIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IGNNOADDMKG
	{
		get
		{
			return NBMFGMNGMNM;
		}
		set
		{
			NBMFGMNGMNM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> ILDMKHGEDIP => CMKBFAMGDBM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IGIGMFBACPM
	{
		get
		{
			return DOMCILJPAJE;
		}
		set
		{
			DOMCILJPAJE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AFCGNJAHIIE
	{
		get
		{
			return OFAIGBPFJDH;
		}
		set
		{
			OFAIGBPFJDH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PDBOBPKFEDM
	{
		get
		{
			return ONOGJCGIHEM;
		}
		set
		{
			ONOGJCGIHEM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BLJKLOPMKJG
	{
		get
		{
			return BAADNKHADIN;
		}
		set
		{
			BAADNKHADIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NCIGKMGMEJI
	{
		get
		{
			return DLDDAHJJDIO;
		}
		set
		{
			DLDDAHJJDIO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, InheritProperty> KJIGDEPFNDA => AAPHMOGDCPO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HDEKOGOEOCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDEKOGOEOCI);
		}
		if (PFGCFLADCDD != FGFKFCHDKBK.GuildWarEnemyBehaviorNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PFGCFLADCDD);
		}
		if (EJBNJDCABFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJBNJDCABFH);
		}
		if (HADINCFPJCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADINCFPJCC);
		}
		if (IGNNOADDMKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGNNOADDMKG);
		}
		num += CMKBFAMGDBM.CalculateSize(NPHPPHIIALG);
		if (IGIGMFBACPM)
		{
			num += 2;
		}
		if (AFCGNJAHIIE)
		{
			num += 2;
		}
		if (PDBOBPKFEDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDBOBPKFEDM);
		}
		if (BLJKLOPMKJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLJKLOPMKJG);
		}
		if (NCIGKMGMEJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCIGKMGMEJI);
		}
		num += AAPHMOGDCPO.CalculateSize(JKAFDDODHGP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EGGDPBHKNPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HDEKOGOEOCI != 0)
			{
				HDEKOGOEOCI = FAGMGGJEEDO.HDEKOGOEOCI;
			}
			if (FAGMGGJEEDO.PFGCFLADCDD != FGFKFCHDKBK.GuildWarEnemyBehaviorNone)
			{
				PFGCFLADCDD = FAGMGGJEEDO.PFGCFLADCDD;
			}
			if (FAGMGGJEEDO.EJBNJDCABFH != 0)
			{
				EJBNJDCABFH = FAGMGGJEEDO.EJBNJDCABFH;
			}
			if (FAGMGGJEEDO.HADINCFPJCC != 0)
			{
				HADINCFPJCC = FAGMGGJEEDO.HADINCFPJCC;
			}
			if (FAGMGGJEEDO.IGNNOADDMKG != 0)
			{
				IGNNOADDMKG = FAGMGGJEEDO.IGNNOADDMKG;
			}
			CMKBFAMGDBM.Add(FAGMGGJEEDO.CMKBFAMGDBM);
			if (FAGMGGJEEDO.IGIGMFBACPM)
			{
				IGIGMFBACPM = FAGMGGJEEDO.IGIGMFBACPM;
			}
			if (FAGMGGJEEDO.AFCGNJAHIIE)
			{
				AFCGNJAHIIE = FAGMGGJEEDO.AFCGNJAHIIE;
			}
			if (FAGMGGJEEDO.PDBOBPKFEDM != 0)
			{
				PDBOBPKFEDM = FAGMGGJEEDO.PDBOBPKFEDM;
			}
			if (FAGMGGJEEDO.BLJKLOPMKJG != 0)
			{
				BLJKLOPMKJG = FAGMGGJEEDO.BLJKLOPMKJG;
			}
			if (FAGMGGJEEDO.NCIGKMGMEJI != 0)
			{
				NCIGKMGMEJI = FAGMGGJEEDO.NCIGKMGMEJI;
			}
			AAPHMOGDCPO.Add(FAGMGGJEEDO.AAPHMOGDCPO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HDEKOGOEOCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HDEKOGOEOCI);
		}
		if (PFGCFLADCDD != FGFKFCHDKBK.GuildWarEnemyBehaviorNone)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)PFGCFLADCDD);
		}
		if (EJBNJDCABFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EJBNJDCABFH);
		}
		if (HADINCFPJCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HADINCFPJCC);
		}
		if (IGNNOADDMKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IGNNOADDMKG);
		}
		CMKBFAMGDBM.WriteTo(ref PIDKCNDGKEF, NPHPPHIIALG);
		if (IGIGMFBACPM)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(IGIGMFBACPM);
		}
		if (AFCGNJAHIIE)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(AFCGNJAHIIE);
		}
		if (PDBOBPKFEDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PDBOBPKFEDM);
		}
		if (BLJKLOPMKJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BLJKLOPMKJG);
		}
		if (NCIGKMGMEJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(NCIGKMGMEJI);
		}
		AAPHMOGDCPO.WriteTo(ref PIDKCNDGKEF, JKAFDDODHGP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGGDPBHKNPM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EGGDPBHKNPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (HDEKOGOEOCI != FAGMGGJEEDO.HDEKOGOEOCI)
		{
			return false;
		}
		if (PFGCFLADCDD != FAGMGGJEEDO.PFGCFLADCDD)
		{
			return false;
		}
		if (EJBNJDCABFH != FAGMGGJEEDO.EJBNJDCABFH)
		{
			return false;
		}
		if (HADINCFPJCC != FAGMGGJEEDO.HADINCFPJCC)
		{
			return false;
		}
		if (IGNNOADDMKG != FAGMGGJEEDO.IGNNOADDMKG)
		{
			return false;
		}
		if (!CMKBFAMGDBM.Equals(FAGMGGJEEDO.CMKBFAMGDBM))
		{
			return false;
		}
		if (IGIGMFBACPM != FAGMGGJEEDO.IGIGMFBACPM)
		{
			return false;
		}
		if (AFCGNJAHIIE != FAGMGGJEEDO.AFCGNJAHIIE)
		{
			return false;
		}
		if (PDBOBPKFEDM != FAGMGGJEEDO.PDBOBPKFEDM)
		{
			return false;
		}
		if (BLJKLOPMKJG != FAGMGGJEEDO.BLJKLOPMKJG)
		{
			return false;
		}
		if (NCIGKMGMEJI != FAGMGGJEEDO.NCIGKMGMEJI)
		{
			return false;
		}
		if (!KJIGDEPFNDA.Equals(FAGMGGJEEDO.KJIGDEPFNDA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGGDPBHKNPM Clone()
	{
		return new EGGDPBHKNPM(this);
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
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HDEKOGOEOCI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PFGCFLADCDD = (FGFKFCHDKBK)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				EJBNJDCABFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HADINCFPJCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IGNNOADDMKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				CMKBFAMGDBM.AddEntriesFrom(ref NJLELAOLJLP, NPHPPHIIALG);
				break;
			case 64u:
				IGIGMFBACPM = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				AFCGNJAHIIE = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				PDBOBPKFEDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				BLJKLOPMKJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				NCIGKMGMEJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				AAPHMOGDCPO.AddEntriesFrom(ref NJLELAOLJLP, JKAFDDODHGP);
				break;
			}
		}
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
		return Equals(FAGMGGJEEDO as EGGDPBHKNPM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HDEKOGOEOCI != 0)
		{
			num ^= HDEKOGOEOCI.GetHashCode();
		}
		if (PFGCFLADCDD != FGFKFCHDKBK.GuildWarEnemyBehaviorNone)
		{
			num ^= PFGCFLADCDD.GetHashCode();
		}
		if (EJBNJDCABFH != 0)
		{
			num ^= EJBNJDCABFH.GetHashCode();
		}
		if (HADINCFPJCC != 0)
		{
			num ^= HADINCFPJCC.GetHashCode();
		}
		if (IGNNOADDMKG != 0)
		{
			num ^= IGNNOADDMKG.GetHashCode();
		}
		num ^= CMKBFAMGDBM.GetHashCode();
		if (IGIGMFBACPM)
		{
			num ^= IGIGMFBACPM.GetHashCode();
		}
		if (AFCGNJAHIIE)
		{
			num ^= AFCGNJAHIIE.GetHashCode();
		}
		if (PDBOBPKFEDM != 0)
		{
			num ^= PDBOBPKFEDM.GetHashCode();
		}
		if (BLJKLOPMKJG != 0)
		{
			num ^= BLJKLOPMKJG.GetHashCode();
		}
		if (NCIGKMGMEJI != 0)
		{
			num ^= NCIGKMGMEJI.GetHashCode();
		}
		num ^= KJIGDEPFNDA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGGDPBHKNPM(EGGDPBHKNPM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BFFCAJPHALA = FAGMGGJEEDO.BFFCAJPHALA;
		HCDILJHPFHM = FAGMGGJEEDO.HCDILJHPFHM;
		OKHAMAJNBBO = FAGMGGJEEDO.OKHAMAJNBBO;
		IPOABDEFOIK = FAGMGGJEEDO.IPOABDEFOIK;
		NBMFGMNGMNM = FAGMGGJEEDO.NBMFGMNGMNM;
		CMKBFAMGDBM = FAGMGGJEEDO.CMKBFAMGDBM.Clone();
		DOMCILJPAJE = FAGMGGJEEDO.DOMCILJPAJE;
		OFAIGBPFJDH = FAGMGGJEEDO.OFAIGBPFJDH;
		ONOGJCGIHEM = FAGMGGJEEDO.ONOGJCGIHEM;
		BAADNKHADIN = FAGMGGJEEDO.BAADNKHADIN;
		DLDDAHJJDIO = FAGMGGJEEDO.DLDDAHJJDIO;
		AAPHMOGDCPO = FAGMGGJEEDO.AAPHMOGDCPO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
