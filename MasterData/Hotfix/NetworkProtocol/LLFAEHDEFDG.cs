using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LLFAEHDEFDG : IMessage<LLFAEHDEFDG>, IMessage, IEquatable<LLFAEHDEFDG>, IDeepCloneable<LLFAEHDEFDG>, IBufferMessage
{
	private static readonly MessageParser<LLFAEHDEFDG> MMNJJHHIGGP = new MessageParser<LLFAEHDEFDG>(() => new LLFAEHDEFDG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AFHBPOMGAEG = 1;

	private CEAEFDODDFO IJGIILOIMCI;

	public const int DPFHIFBOMON = 2;

	private uint MPDGFGNCCCF;

	public const int DCADEEJFFHE = 3;

	private string EBBOMNENJGD = "";

	public const int HKLELLBJJIJ = 10;

	private Property EFNPLDPDBEL;

	public const int LGANJMLFDEG = 12;

	private InheritProperty NHFHMNNECCP;

	public const int KNAAPMHBHDA = 11;

	private GHAIJHLMINJ LDBCLKEICOM;

	public const int DBFDPJMFONN = 22;

	private LFDNCDBCDAB FLFLKJJNAEH;

	public const int FMOIIJMABOJ = 23;

	private LFDNCDBCDAB FFDPNEMJJPJ;

	public const int MBKDANLEPDK = 20;

	private LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM GCMIOPOCHGH;

	public const int CEEOFHFENAA = 21;

	private CAEGLBFAMDG POMJDLOGLLM;

	public const int CILIMEJFIJD = 24;

	private uint GLIELKLMPMO;

	public const int PAIMCPPOHAI = 25;

	private ulong BCMPLBCHPBF;

	public const int OAGMJJIGLHF = 26;

	private static readonly FieldCodec<uint> HCEKGPLPKOF = FieldCodec.ForUInt32(210u);

	private readonly RepeatedField<uint> EMPOALIKOMG = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LLFAEHDEFDG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CEAEFDODDFO JKOHLEAJKCF
	{
		get
		{
			return IJGIILOIMCI;
		}
		set
		{
			IJGIILOIMCI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NDOJOCLFNJM
	{
		get
		{
			return MPDGFGNCCCF;
		}
		set
		{
			MPDGFGNCCCF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string HLOBBFGOMMH
	{
		get
		{
			return EBBOMNENJGD;
		}
		set
		{
			EBBOMNENJGD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Property OPPJLAANDMD
	{
		get
		{
			return EFNPLDPDBEL;
		}
		set
		{
			EFNPLDPDBEL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public InheritProperty EEBDPKHMIID
	{
		get
		{
			return NHFHMNNECCP;
		}
		set
		{
			NHFHMNNECCP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHAIJHLMINJ GOKKPHDNOII
	{
		get
		{
			return LDBCLKEICOM;
		}
		set
		{
			LDBCLKEICOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LFDNCDBCDAB FIBJGOPMPBK
	{
		get
		{
			return FLFLKJJNAEH;
		}
		set
		{
			FLFLKJJNAEH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFDNCDBCDAB OCCGECDCILC
	{
		get
		{
			return FFDPNEMJJPJ;
		}
		set
		{
			FFDPNEMJJPJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAEGLBFAMDG BPGBGHNBPBI
	{
		get
		{
			return POMJDLOGLLM;
		}
		set
		{
			POMJDLOGLLM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EJINJNLEOFD
	{
		get
		{
			return GLIELKLMPMO;
		}
		set
		{
			GLIELKLMPMO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MCECGOJNAPA => EMPOALIKOMG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LLFAEHDEFDG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LLFAEHDEFDG Clone()
	{
		return new LLFAEHDEFDG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IJGIILOIMCI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKOHLEAJKCF);
		}
		if (NDOJOCLFNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDOJOCLFNJM);
		}
		if (HLOBBFGOMMH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLOBBFGOMMH);
		}
		if (EFNPLDPDBEL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OPPJLAANDMD);
		}
		if (NHFHMNNECCP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEBDPKHMIID);
		}
		if (LDBCLKEICOM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOKKPHDNOII);
		}
		if (FLFLKJJNAEH != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FIBJGOPMPBK);
		}
		if (FFDPNEMJJPJ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OCCGECDCILC);
		}
		if (NLCEOGLCJCH != LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM.Other)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (POMJDLOGLLM != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BPGBGHNBPBI);
		}
		if (EJINJNLEOFD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EJINJNLEOFD);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		num += EMPOALIKOMG.CalculateSize(HCEKGPLPKOF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				if (IJGIILOIMCI == null)
				{
					JKOHLEAJKCF = new CEAEFDODDFO();
				}
				NJLELAOLJLP.ReadMessage(JKOHLEAJKCF);
				break;
			case 16u:
				NDOJOCLFNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HLOBBFGOMMH = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				if (EFNPLDPDBEL == null)
				{
					OPPJLAANDMD = new Property();
				}
				NJLELAOLJLP.ReadMessage(OPPJLAANDMD);
				break;
			case 90u:
				if (LDBCLKEICOM == null)
				{
					GOKKPHDNOII = new GHAIJHLMINJ();
				}
				NJLELAOLJLP.ReadMessage(GOKKPHDNOII);
				break;
			case 98u:
				if (NHFHMNNECCP == null)
				{
					EEBDPKHMIID = new InheritProperty();
				}
				NJLELAOLJLP.ReadMessage(EEBDPKHMIID);
				break;
			case 160u:
				NLCEOGLCJCH = (LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM)NJLELAOLJLP.ReadEnum();
				break;
			case 170u:
				if (POMJDLOGLLM == null)
				{
					BPGBGHNBPBI = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(BPGBGHNBPBI);
				break;
			case 178u:
				if (FLFLKJJNAEH == null)
				{
					FIBJGOPMPBK = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(FIBJGOPMPBK);
				break;
			case 186u:
				if (FFDPNEMJJPJ == null)
				{
					OCCGECDCILC = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(OCCGECDCILC);
				break;
			case 192u:
				EJINJNLEOFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 200u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 208u:
			case 210u:
				EMPOALIKOMG.AddEntriesFrom(ref NJLELAOLJLP, HCEKGPLPKOF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IJGIILOIMCI != null)
		{
			num ^= JKOHLEAJKCF.GetHashCode();
		}
		if (NDOJOCLFNJM != 0)
		{
			num ^= NDOJOCLFNJM.GetHashCode();
		}
		if (HLOBBFGOMMH.Length != 0)
		{
			num ^= HLOBBFGOMMH.GetHashCode();
		}
		if (EFNPLDPDBEL != null)
		{
			num ^= OPPJLAANDMD.GetHashCode();
		}
		if (NHFHMNNECCP != null)
		{
			num ^= EEBDPKHMIID.GetHashCode();
		}
		if (LDBCLKEICOM != null)
		{
			num ^= GOKKPHDNOII.GetHashCode();
		}
		if (FLFLKJJNAEH != null)
		{
			num ^= FIBJGOPMPBK.GetHashCode();
		}
		if (FFDPNEMJJPJ != null)
		{
			num ^= OCCGECDCILC.GetHashCode();
		}
		if (NLCEOGLCJCH != LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM.Other)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (POMJDLOGLLM != null)
		{
			num ^= BPGBGHNBPBI.GetHashCode();
		}
		if (EJINJNLEOFD != 0)
		{
			num ^= EJINJNLEOFD.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		num ^= EMPOALIKOMG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IJGIILOIMCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JKOHLEAJKCF);
		}
		if (NDOJOCLFNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NDOJOCLFNJM);
		}
		if (HLOBBFGOMMH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HLOBBFGOMMH);
		}
		if (EFNPLDPDBEL != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(OPPJLAANDMD);
		}
		if (LDBCLKEICOM != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(GOKKPHDNOII);
		}
		if (NHFHMNNECCP != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(EEBDPKHMIID);
		}
		if (NLCEOGLCJCH != LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM.Other)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (POMJDLOGLLM != null)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(BPGBGHNBPBI);
		}
		if (FLFLKJJNAEH != null)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(FIBJGOPMPBK);
		}
		if (FFDPNEMJJPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(OCCGECDCILC);
		}
		if (EJINJNLEOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(EJINJNLEOFD);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		EMPOALIKOMG.WriteTo(ref PIDKCNDGKEF, HCEKGPLPKOF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LLFAEHDEFDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IJGIILOIMCI != null)
		{
			if (IJGIILOIMCI == null)
			{
				JKOHLEAJKCF = new CEAEFDODDFO();
			}
			JKOHLEAJKCF.MergeFrom(FAGMGGJEEDO.JKOHLEAJKCF);
		}
		if (FAGMGGJEEDO.NDOJOCLFNJM != 0)
		{
			NDOJOCLFNJM = FAGMGGJEEDO.NDOJOCLFNJM;
		}
		if (FAGMGGJEEDO.HLOBBFGOMMH.Length != 0)
		{
			HLOBBFGOMMH = FAGMGGJEEDO.HLOBBFGOMMH;
		}
		if (FAGMGGJEEDO.EFNPLDPDBEL != null)
		{
			if (EFNPLDPDBEL == null)
			{
				OPPJLAANDMD = new Property();
			}
			OPPJLAANDMD.MergeFrom(FAGMGGJEEDO.OPPJLAANDMD);
		}
		if (FAGMGGJEEDO.NHFHMNNECCP != null)
		{
			if (NHFHMNNECCP == null)
			{
				EEBDPKHMIID = new InheritProperty();
			}
			EEBDPKHMIID.MergeFrom(FAGMGGJEEDO.EEBDPKHMIID);
		}
		if (FAGMGGJEEDO.LDBCLKEICOM != null)
		{
			if (LDBCLKEICOM == null)
			{
				GOKKPHDNOII = new GHAIJHLMINJ();
			}
			GOKKPHDNOII.MergeFrom(FAGMGGJEEDO.GOKKPHDNOII);
		}
		if (FAGMGGJEEDO.FLFLKJJNAEH != null)
		{
			if (FLFLKJJNAEH == null)
			{
				FIBJGOPMPBK = new LFDNCDBCDAB();
			}
			FIBJGOPMPBK.MergeFrom(FAGMGGJEEDO.FIBJGOPMPBK);
		}
		if (FAGMGGJEEDO.FFDPNEMJJPJ != null)
		{
			if (FFDPNEMJJPJ == null)
			{
				OCCGECDCILC = new LFDNCDBCDAB();
			}
			OCCGECDCILC.MergeFrom(FAGMGGJEEDO.OCCGECDCILC);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM.Other)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.POMJDLOGLLM != null)
		{
			if (POMJDLOGLLM == null)
			{
				BPGBGHNBPBI = new CAEGLBFAMDG();
			}
			BPGBGHNBPBI.MergeFrom(FAGMGGJEEDO.BPGBGHNBPBI);
		}
		if (FAGMGGJEEDO.EJINJNLEOFD != 0)
		{
			EJINJNLEOFD = FAGMGGJEEDO.EJINJNLEOFD;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		EMPOALIKOMG.Add(FAGMGGJEEDO.EMPOALIKOMG);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LLFAEHDEFDG(LLFAEHDEFDG FAGMGGJEEDO)
		: this()
	{
		IJGIILOIMCI = ((FAGMGGJEEDO.IJGIILOIMCI != null) ? FAGMGGJEEDO.IJGIILOIMCI.Clone() : null);
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF;
		EBBOMNENJGD = FAGMGGJEEDO.EBBOMNENJGD;
		EFNPLDPDBEL = ((FAGMGGJEEDO.EFNPLDPDBEL != null) ? FAGMGGJEEDO.EFNPLDPDBEL.Clone() : null);
		NHFHMNNECCP = ((FAGMGGJEEDO.NHFHMNNECCP != null) ? FAGMGGJEEDO.NHFHMNNECCP.Clone() : null);
		LDBCLKEICOM = ((FAGMGGJEEDO.LDBCLKEICOM != null) ? FAGMGGJEEDO.LDBCLKEICOM.Clone() : null);
		FLFLKJJNAEH = ((FAGMGGJEEDO.FLFLKJJNAEH != null) ? FAGMGGJEEDO.FLFLKJJNAEH.Clone() : null);
		FFDPNEMJJPJ = ((FAGMGGJEEDO.FFDPNEMJJPJ != null) ? FAGMGGJEEDO.FFDPNEMJJPJ.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		POMJDLOGLLM = ((FAGMGGJEEDO.POMJDLOGLLM != null) ? FAGMGGJEEDO.POMJDLOGLLM.Clone() : null);
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LLFAEHDEFDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JKOHLEAJKCF, FAGMGGJEEDO.JKOHLEAJKCF))
		{
			return false;
		}
		if (NDOJOCLFNJM != FAGMGGJEEDO.NDOJOCLFNJM)
		{
			return false;
		}
		if (HLOBBFGOMMH != FAGMGGJEEDO.HLOBBFGOMMH)
		{
			return false;
		}
		if (!object.Equals(OPPJLAANDMD, FAGMGGJEEDO.OPPJLAANDMD))
		{
			return false;
		}
		if (!object.Equals(EEBDPKHMIID, FAGMGGJEEDO.EEBDPKHMIID))
		{
			return false;
		}
		if (!object.Equals(GOKKPHDNOII, FAGMGGJEEDO.GOKKPHDNOII))
		{
			return false;
		}
		if (!object.Equals(FIBJGOPMPBK, FAGMGGJEEDO.FIBJGOPMPBK))
		{
			return false;
		}
		if (!object.Equals(OCCGECDCILC, FAGMGGJEEDO.OCCGECDCILC))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(BPGBGHNBPBI, FAGMGGJEEDO.BPGBGHNBPBI))
		{
			return false;
		}
		if (EJINJNLEOFD != FAGMGGJEEDO.EJINJNLEOFD)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (!EMPOALIKOMG.Equals(FAGMGGJEEDO.EMPOALIKOMG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLFAEHDEFDG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
