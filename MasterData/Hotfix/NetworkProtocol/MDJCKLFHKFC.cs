using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MDJCKLFHKFC : IMessage<MDJCKLFHKFC>, IMessage, IEquatable<MDJCKLFHKFC>, IDeepCloneable<MDJCKLFHKFC>, IBufferMessage
{
	private static readonly MessageParser<MDJCKLFHKFC> MMNJJHHIGGP = new MessageParser<MDJCKLFHKFC>(() => new MDJCKLFHKFC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KBHPGFBDDED = 1;

	private uint FNEHFJCJEDJ;

	public const int ADPHGOFLNEF = 2;

	private uint EKCKMKOPMBB;

	public const int MLECFIKKAPI = 3;

	private int NDMFPCFFMCO;

	public const int BGJFOJGBMLF = 4;

	private bool OLDOPJDKCBG;

	public const int LLOAJAGEMOG = 5;

	private BNDOBNBJFBP OEEGLIIALBM;

	public const int BJPCGFDBFOA = 6;

	private static readonly FieldCodec<FCCBPBKGKCN> PPPOLCOHCNA = FieldCodec.ForMessage(50u, FCCBPBKGKCN.IDHIIDONIOL);

	private readonly RepeatedField<FCCBPBKGKCN> BNAEAELJFHN = new RepeatedField<FCCBPBKGKCN>();

	public const int AGCFEKLLKCM = 7;

	private uint LCFNPDMEOEF;

	public const int NDNJBBHLOCL = 8;

	private BNDOBNBJFBP DOGLAIGGFEI;

	public const int OPHOKFPLINP = 9;

	private uint NEKMDJHHIND;

	public const int AAGFMLFFGLC = 10;

	private int IGFALMOBNAD;

	public const int OIEDEOHDKIE = 11;

	private int NDIKBADNOPL;

	public const int IOMJNJDPBIA = 12;

	private static readonly FieldCodec<uint> DFBBIDKOEAF = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> DEMLJIIGCDL = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MDJCKLFHKFC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OEGEIPJPMFH
	{
		get
		{
			return FNEHFJCJEDJ;
		}
		set
		{
			FNEHFJCJEDJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BHIOBENDMLP
	{
		get
		{
			return EKCKMKOPMBB;
		}
		set
		{
			EKCKMKOPMBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FCCBPBKGKCN> DMLLCKODJPJ => BNAEAELJFHN;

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
	public int BFOOLIADKKB
	{
		get
		{
			return NDIKBADNOPL;
		}
		set
		{
			NDIKBADNOPL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NBLJEGMCCML => DEMLJIIGCDL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MDJCKLFHKFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OEGEIPJPMFH != FAGMGGJEEDO.OEGEIPJPMFH)
		{
			return false;
		}
		if (BHIOBENDMLP != FAGMGGJEEDO.BHIOBENDMLP)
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
		if (BFOOLIADKKB != FAGMGGJEEDO.BFOOLIADKKB)
		{
			return false;
		}
		if (!DEMLJIIGCDL.Equals(FAGMGGJEEDO.DEMLJIIGCDL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDJCKLFHKFC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDJCKLFHKFC(MDJCKLFHKFC FAGMGGJEEDO)
		: this()
	{
		FNEHFJCJEDJ = FAGMGGJEEDO.FNEHFJCJEDJ;
		EKCKMKOPMBB = FAGMGGJEEDO.EKCKMKOPMBB;
		NDMFPCFFMCO = FAGMGGJEEDO.NDMFPCFFMCO;
		OLDOPJDKCBG = FAGMGGJEEDO.OLDOPJDKCBG;
		OEEGLIIALBM = ((FAGMGGJEEDO.OEEGLIIALBM != null) ? FAGMGGJEEDO.OEEGLIIALBM.Clone() : null);
		BNAEAELJFHN = FAGMGGJEEDO.BNAEAELJFHN.Clone();
		LCFNPDMEOEF = FAGMGGJEEDO.LCFNPDMEOEF;
		DOGLAIGGFEI = ((FAGMGGJEEDO.DOGLAIGGFEI != null) ? FAGMGGJEEDO.DOGLAIGGFEI.Clone() : null);
		NEKMDJHHIND = FAGMGGJEEDO.NEKMDJHHIND;
		IGFALMOBNAD = FAGMGGJEEDO.IGFALMOBNAD;
		NDIKBADNOPL = FAGMGGJEEDO.NDIKBADNOPL;
		DEMLJIIGCDL = FAGMGGJEEDO.DEMLJIIGCDL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OEGEIPJPMFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEGEIPJPMFH);
		}
		if (BHIOBENDMLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHIOBENDMLP);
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
		if (BFOOLIADKKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BFOOLIADKKB);
		}
		num += DEMLJIIGCDL.CalculateSize(DFBBIDKOEAF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MDJCKLFHKFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OEGEIPJPMFH != 0)
		{
			OEGEIPJPMFH = FAGMGGJEEDO.OEGEIPJPMFH;
		}
		if (FAGMGGJEEDO.BHIOBENDMLP != 0)
		{
			BHIOBENDMLP = FAGMGGJEEDO.BHIOBENDMLP;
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
		if (FAGMGGJEEDO.BFOOLIADKKB != 0)
		{
			BFOOLIADKKB = FAGMGGJEEDO.BFOOLIADKKB;
		}
		DEMLJIIGCDL.Add(FAGMGGJEEDO.DEMLJIIGCDL);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MDJCKLFHKFC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OEGEIPJPMFH != 0)
		{
			num ^= OEGEIPJPMFH.GetHashCode();
		}
		if (BHIOBENDMLP != 0)
		{
			num ^= BHIOBENDMLP.GetHashCode();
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
		if (BFOOLIADKKB != 0)
		{
			num ^= BFOOLIADKKB.GetHashCode();
		}
		num ^= DEMLJIIGCDL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDJCKLFHKFC Clone()
	{
		return new MDJCKLFHKFC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				OEGEIPJPMFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BHIOBENDMLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DOIKNOJGGDL = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				FBNGPDLOGJI = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				if (OEEGLIIALBM == null)
				{
					GCBNNBNEIDI = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(GCBNNBNEIDI);
				break;
			case 50u:
				BNAEAELJFHN.AddEntriesFrom(ref NJLELAOLJLP, PPPOLCOHCNA);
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
			case 88u:
				BFOOLIADKKB = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
			case 98u:
				DEMLJIIGCDL.AddEntriesFrom(ref NJLELAOLJLP, DFBBIDKOEAF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OEGEIPJPMFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OEGEIPJPMFH);
		}
		if (BHIOBENDMLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BHIOBENDMLP);
		}
		if (DOIKNOJGGDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(DOIKNOJGGDL);
		}
		if (FBNGPDLOGJI)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(FBNGPDLOGJI);
		}
		if (OEEGLIIALBM != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GCBNNBNEIDI);
		}
		BNAEAELJFHN.WriteTo(ref PIDKCNDGKEF, PPPOLCOHCNA);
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
		if (BFOOLIADKKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(BFOOLIADKKB);
		}
		DEMLJIIGCDL.WriteTo(ref PIDKCNDGKEF, DFBBIDKOEAF);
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
}
