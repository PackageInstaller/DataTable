using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DHBILMGKDOF : IMessage<DHBILMGKDOF>, IMessage, IEquatable<DHBILMGKDOF>, IDeepCloneable<DHBILMGKDOF>, IBufferMessage
{
	private static readonly MessageParser<DHBILMGKDOF> MMNJJHHIGGP = new MessageParser<DHBILMGKDOF>(() => new DHBILMGKDOF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBJEDKKDIFC = 1;

	private uint NMFECJBAHHM;

	public const int MLECFIKKAPI = 2;

	private int NDMFPCFFMCO;

	public const int BGJFOJGBMLF = 3;

	private bool OLDOPJDKCBG;

	public const int LLOAJAGEMOG = 4;

	private BNDOBNBJFBP OEEGLIIALBM;

	public const int BJPCGFDBFOA = 5;

	private static readonly FieldCodec<FCCBPBKGKCN> PPPOLCOHCNA = FieldCodec.ForMessage(42u, FCCBPBKGKCN.IDHIIDONIOL);

	private readonly RepeatedField<FCCBPBKGKCN> BNAEAELJFHN = new RepeatedField<FCCBPBKGKCN>();

	public const int IEACENADGMB = 6;

	private uint KDDKLLPLLEL;

	public const int AGCFEKLLKCM = 7;

	private uint LCFNPDMEOEF;

	public const int NDNJBBHLOCL = 8;

	private BNDOBNBJFBP DOGLAIGGFEI;

	public const int OPHOKFPLINP = 9;

	private uint NEKMDJHHIND;

	public const int AAGFMLFFGLC = 10;

	private int IGFALMOBNAD;

	public const int CKEBHLGHOHM = 11;

	private BNDOBNBJFBP GPENHMHIKND;

	public const int IIGNFMJLBDA = 12;

	private uint BLMOBJKMCHP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DHBILMGKDOF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PMHNEKNPFGC
	{
		get
		{
			return NMFECJBAHHM;
		}
		set
		{
			NMFECJBAHHM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DOIKNOJGGDL
	{
		get
		{
			return NDMFPCFFMCO;
		}
		set
		{
			NDMFPCFFMCO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public bool FBNGPDLOGJI
	{
		get
		{
			return OLDOPJDKCBG;
		}
		set
		{
			OLDOPJDKCBG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNDOBNBJFBP GCBNNBNEIDI
	{
		get
		{
			return OEEGLIIALBM;
		}
		set
		{
			OEEGLIIALBM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FCCBPBKGKCN> DMLLCKODJPJ => BNAEAELJFHN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GDCJCGOHAHK
	{
		get
		{
			return KDDKLLPLLEL;
		}
		set
		{
			KDDKLLPLLEL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LCHNGBEKAGI
	{
		get
		{
			return LCFNPDMEOEF;
		}
		set
		{
			LCFNPDMEOEF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BNDOBNBJFBP HNEDANLHLHP
	{
		get
		{
			return DOGLAIGGFEI;
		}
		set
		{
			DOGLAIGGFEI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MIOJKMECLEO
	{
		get
		{
			return NEKMDJHHIND;
		}
		set
		{
			NEKMDJHHIND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PGHDMHHPBCD
	{
		get
		{
			return IGFALMOBNAD;
		}
		set
		{
			IGFALMOBNAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNDOBNBJFBP IIJCMIJDBFC
	{
		get
		{
			return GPENHMHIKND;
		}
		set
		{
			GPENHMHIKND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FMAEDOJIBLA
	{
		get
		{
			return BLMOBJKMCHP;
		}
		set
		{
			BLMOBJKMCHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMHNEKNPFGC != 0)
		{
			num ^= PMHNEKNPFGC.GetHashCode();
		}
		if (DOIKNOJGGDL != 0)
		{
			num ^= DOIKNOJGGDL.GetHashCode();
		}
		if (FBNGPDLOGJI)
		{
			num ^= FBNGPDLOGJI.GetHashCode();
		}
		if (OEEGLIIALBM != null)
		{
			num ^= GCBNNBNEIDI.GetHashCode();
		}
		num ^= BNAEAELJFHN.GetHashCode();
		if (GDCJCGOHAHK != 0)
		{
			num ^= GDCJCGOHAHK.GetHashCode();
		}
		if (LCHNGBEKAGI != 0)
		{
			num ^= LCHNGBEKAGI.GetHashCode();
		}
		if (DOGLAIGGFEI != null)
		{
			num ^= HNEDANLHLHP.GetHashCode();
		}
		if (MIOJKMECLEO != 0)
		{
			num ^= MIOJKMECLEO.GetHashCode();
		}
		if (PGHDMHHPBCD != 0)
		{
			num ^= PGHDMHHPBCD.GetHashCode();
		}
		if (GPENHMHIKND != null)
		{
			num ^= IIJCMIJDBFC.GetHashCode();
		}
		if (FMAEDOJIBLA != 0)
		{
			num ^= FMAEDOJIBLA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DHBILMGKDOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PMHNEKNPFGC != 0)
		{
			PMHNEKNPFGC = FAGMGGJEEDO.PMHNEKNPFGC;
		}
		if (FAGMGGJEEDO.DOIKNOJGGDL != 0)
		{
			DOIKNOJGGDL = FAGMGGJEEDO.DOIKNOJGGDL;
		}
		if (FAGMGGJEEDO.FBNGPDLOGJI)
		{
			FBNGPDLOGJI = FAGMGGJEEDO.FBNGPDLOGJI;
		}
		if (FAGMGGJEEDO.OEEGLIIALBM != null)
		{
			if (OEEGLIIALBM == null)
			{
				GCBNNBNEIDI = new BNDOBNBJFBP();
			}
			GCBNNBNEIDI.MergeFrom(FAGMGGJEEDO.GCBNNBNEIDI);
		}
		BNAEAELJFHN.Add(FAGMGGJEEDO.BNAEAELJFHN);
		if (FAGMGGJEEDO.GDCJCGOHAHK != 0)
		{
			GDCJCGOHAHK = FAGMGGJEEDO.GDCJCGOHAHK;
		}
		if (FAGMGGJEEDO.LCHNGBEKAGI != 0)
		{
			LCHNGBEKAGI = FAGMGGJEEDO.LCHNGBEKAGI;
		}
		if (FAGMGGJEEDO.DOGLAIGGFEI != null)
		{
			if (DOGLAIGGFEI == null)
			{
				HNEDANLHLHP = new BNDOBNBJFBP();
			}
			HNEDANLHLHP.MergeFrom(FAGMGGJEEDO.HNEDANLHLHP);
		}
		if (FAGMGGJEEDO.MIOJKMECLEO != 0)
		{
			MIOJKMECLEO = FAGMGGJEEDO.MIOJKMECLEO;
		}
		if (FAGMGGJEEDO.PGHDMHHPBCD != 0)
		{
			PGHDMHHPBCD = FAGMGGJEEDO.PGHDMHHPBCD;
		}
		if (FAGMGGJEEDO.GPENHMHIKND != null)
		{
			if (GPENHMHIKND == null)
			{
				IIJCMIJDBFC = new BNDOBNBJFBP();
			}
			IIJCMIJDBFC.MergeFrom(FAGMGGJEEDO.IIJCMIJDBFC);
		}
		if (FAGMGGJEEDO.FMAEDOJIBLA != 0)
		{
			FMAEDOJIBLA = FAGMGGJEEDO.FMAEDOJIBLA;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PMHNEKNPFGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PMHNEKNPFGC);
		}
		if (DOIKNOJGGDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(DOIKNOJGGDL);
		}
		if (FBNGPDLOGJI)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(FBNGPDLOGJI);
		}
		if (OEEGLIIALBM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GCBNNBNEIDI);
		}
		BNAEAELJFHN.WriteTo(ref PIDKCNDGKEF, PPPOLCOHCNA);
		if (GDCJCGOHAHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GDCJCGOHAHK);
		}
		if (LCHNGBEKAGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LCHNGBEKAGI);
		}
		if (DOGLAIGGFEI != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(HNEDANLHLHP);
		}
		if (MIOJKMECLEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MIOJKMECLEO);
		}
		if (PGHDMHHPBCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(PGHDMHHPBCD);
		}
		if (GPENHMHIKND != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(IIJCMIJDBFC);
		}
		if (FMAEDOJIBLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(FMAEDOJIBLA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHBILMGKDOF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DHBILMGKDOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMHNEKNPFGC != FAGMGGJEEDO.PMHNEKNPFGC)
		{
			return false;
		}
		if (DOIKNOJGGDL != FAGMGGJEEDO.DOIKNOJGGDL)
		{
			return false;
		}
		if (FBNGPDLOGJI != FAGMGGJEEDO.FBNGPDLOGJI)
		{
			return false;
		}
		if (!object.Equals(GCBNNBNEIDI, FAGMGGJEEDO.GCBNNBNEIDI))
		{
			return false;
		}
		if (!BNAEAELJFHN.Equals(FAGMGGJEEDO.BNAEAELJFHN))
		{
			return false;
		}
		if (GDCJCGOHAHK != FAGMGGJEEDO.GDCJCGOHAHK)
		{
			return false;
		}
		if (LCHNGBEKAGI != FAGMGGJEEDO.LCHNGBEKAGI)
		{
			return false;
		}
		if (!object.Equals(HNEDANLHLHP, FAGMGGJEEDO.HNEDANLHLHP))
		{
			return false;
		}
		if (MIOJKMECLEO != FAGMGGJEEDO.MIOJKMECLEO)
		{
			return false;
		}
		if (PGHDMHHPBCD != FAGMGGJEEDO.PGHDMHHPBCD)
		{
			return false;
		}
		if (!object.Equals(IIJCMIJDBFC, FAGMGGJEEDO.IIJCMIJDBFC))
		{
			return false;
		}
		if (FMAEDOJIBLA != FAGMGGJEEDO.FMAEDOJIBLA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHBILMGKDOF Clone()
	{
		return new DHBILMGKDOF(this);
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
				PMHNEKNPFGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DOIKNOJGGDL = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				FBNGPDLOGJI = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				if (OEEGLIIALBM == null)
				{
					GCBNNBNEIDI = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(GCBNNBNEIDI);
				break;
			case 42u:
				BNAEAELJFHN.AddEntriesFrom(ref NJLELAOLJLP, PPPOLCOHCNA);
				break;
			case 48u:
				GDCJCGOHAHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LCHNGBEKAGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (DOGLAIGGFEI == null)
				{
					HNEDANLHLHP = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(HNEDANLHLHP);
				break;
			case 72u:
				MIOJKMECLEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				PGHDMHHPBCD = NJLELAOLJLP.ReadInt32();
				break;
			case 90u:
				if (GPENHMHIKND == null)
				{
					IIJCMIJDBFC = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(IIJCMIJDBFC);
				break;
			case 96u:
				FMAEDOJIBLA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DHBILMGKDOF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHBILMGKDOF(DHBILMGKDOF FAGMGGJEEDO)
		: this()
	{
		NMFECJBAHHM = FAGMGGJEEDO.NMFECJBAHHM;
		NDMFPCFFMCO = FAGMGGJEEDO.NDMFPCFFMCO;
		OLDOPJDKCBG = FAGMGGJEEDO.OLDOPJDKCBG;
		OEEGLIIALBM = ((FAGMGGJEEDO.OEEGLIIALBM != null) ? FAGMGGJEEDO.OEEGLIIALBM.Clone() : null);
		BNAEAELJFHN = FAGMGGJEEDO.BNAEAELJFHN.Clone();
		KDDKLLPLLEL = FAGMGGJEEDO.KDDKLLPLLEL;
		LCFNPDMEOEF = FAGMGGJEEDO.LCFNPDMEOEF;
		DOGLAIGGFEI = ((FAGMGGJEEDO.DOGLAIGGFEI != null) ? FAGMGGJEEDO.DOGLAIGGFEI.Clone() : null);
		NEKMDJHHIND = FAGMGGJEEDO.NEKMDJHHIND;
		IGFALMOBNAD = FAGMGGJEEDO.IGFALMOBNAD;
		GPENHMHIKND = ((FAGMGGJEEDO.GPENHMHIKND != null) ? FAGMGGJEEDO.GPENHMHIKND.Clone() : null);
		BLMOBJKMCHP = FAGMGGJEEDO.BLMOBJKMCHP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PMHNEKNPFGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMHNEKNPFGC);
		}
		if (DOIKNOJGGDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DOIKNOJGGDL);
		}
		if (FBNGPDLOGJI)
		{
			num += 2;
		}
		if (OEEGLIIALBM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GCBNNBNEIDI);
		}
		num += BNAEAELJFHN.CalculateSize(PPPOLCOHCNA);
		if (GDCJCGOHAHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDCJCGOHAHK);
		}
		if (LCHNGBEKAGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCHNGBEKAGI);
		}
		if (DOGLAIGGFEI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HNEDANLHLHP);
		}
		if (MIOJKMECLEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIOJKMECLEO);
		}
		if (PGHDMHHPBCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PGHDMHHPBCD);
		}
		if (GPENHMHIKND != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IIJCMIJDBFC);
		}
		if (FMAEDOJIBLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMAEDOJIBLA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
