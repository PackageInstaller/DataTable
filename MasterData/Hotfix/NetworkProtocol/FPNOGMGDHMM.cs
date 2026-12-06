using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FPNOGMGDHMM : IMessage<FPNOGMGDHMM>, IMessage, IEquatable<FPNOGMGDHMM>, IDeepCloneable<FPNOGMGDHMM>, IBufferMessage
{
	private static readonly MessageParser<FPNOGMGDHMM> MMNJJHHIGGP = new MessageParser<FPNOGMGDHMM>(() => new FPNOGMGDHMM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NBEDJHGLICA = 20;

	private EGMGADLHCKP AKMCAOAKOPC;

	public const int KIAOGPNDHEG = 21;

	private FAKAOGGEFPN FHMNLMKOPOC;

	public const int LEIELNEENLP = 10;

	private string PPGHJIPJJCG = "";

	public const int DONENAMGJOF = 11;

	private string OKAHPFHGICI = "";

	public const int JHIGGKGDABI = 12;

	private string BABGACACLHI = "";

	public const int LFCNFINBELN = 13;

	private string MJNGCJFFEKE = "";

	public const int EGMMAFAEJOB = 14;

	private string FNJAFDIBDLK = "";

	public const int GHLPGLMLKEG = 15;

	private uint AFIEKLAFENK;

	public const int IDDNPEIEHDO = 16;

	private uint CMKHAPCDGJO;

	public const int GMFPOEBMEOP = 17;

	private int LHPGKOOHJLE;

	public const int LKMBKAAOIPK = 18;

	private int ONMEJPHDOOE;

	public const int FDFKBHBOOIE = 19;

	private int AHHNGKPIILF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FPNOGMGDHMM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGMGADLHCKP DLKHDPHKFON
	{
		get
		{
			return AKMCAOAKOPC;
		}
		set
		{
			AKMCAOAKOPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAKAOGGEFPN CEGOMBCLFEM
	{
		get
		{
			return FHMNLMKOPOC;
		}
		set
		{
			FHMNLMKOPOC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string NBKKKJBMHMI
	{
		get
		{
			return PPGHJIPJJCG;
		}
		set
		{
			PPGHJIPJJCG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string NBPPJHMEIBG
	{
		get
		{
			return OKAHPFHGICI;
		}
		set
		{
			OKAHPFHGICI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string OKAALDIBBNG
	{
		get
		{
			return BABGACACLHI;
		}
		set
		{
			BABGACACLHI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string EENNFMCDAIE
	{
		get
		{
			return MJNGCJFFEKE;
		}
		set
		{
			MJNGCJFFEKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string HBGMBEPNEAE
	{
		get
		{
			return FNJAFDIBDLK;
		}
		set
		{
			FNJAFDIBDLK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint APCHGALNNDA
	{
		get
		{
			return AFIEKLAFENK;
		}
		set
		{
			AFIEKLAFENK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JAKBEEPLLGA
	{
		get
		{
			return CMKHAPCDGJO;
		}
		set
		{
			CMKHAPCDGJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int NCOHKANKFLD
	{
		get
		{
			return LHPGKOOHJLE;
		}
		set
		{
			LHPGKOOHJLE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OOJBHIDABJL
	{
		get
		{
			return ONMEJPHDOOE;
		}
		set
		{
			ONMEJPHDOOE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int MNLPMGLNLEE
	{
		get
		{
			return AHHNGKPIILF;
		}
		set
		{
			AHHNGKPIILF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPNOGMGDHMM(FPNOGMGDHMM FAGMGGJEEDO)
		: this()
	{
		AKMCAOAKOPC = ((FAGMGGJEEDO.AKMCAOAKOPC != null) ? FAGMGGJEEDO.AKMCAOAKOPC.Clone() : null);
		FHMNLMKOPOC = ((FAGMGGJEEDO.FHMNLMKOPOC != null) ? FAGMGGJEEDO.FHMNLMKOPOC.Clone() : null);
		PPGHJIPJJCG = FAGMGGJEEDO.PPGHJIPJJCG;
		OKAHPFHGICI = FAGMGGJEEDO.OKAHPFHGICI;
		BABGACACLHI = FAGMGGJEEDO.BABGACACLHI;
		MJNGCJFFEKE = FAGMGGJEEDO.MJNGCJFFEKE;
		FNJAFDIBDLK = FAGMGGJEEDO.FNJAFDIBDLK;
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		CMKHAPCDGJO = FAGMGGJEEDO.CMKHAPCDGJO;
		LHPGKOOHJLE = FAGMGGJEEDO.LHPGKOOHJLE;
		ONMEJPHDOOE = FAGMGGJEEDO.ONMEJPHDOOE;
		AHHNGKPIILF = FAGMGGJEEDO.AHHNGKPIILF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NBKKKJBMHMI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(NBKKKJBMHMI);
		}
		if (NBPPJHMEIBG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(NBPPJHMEIBG);
		}
		if (OKAALDIBBNG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(OKAALDIBBNG);
		}
		if (EENNFMCDAIE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(EENNFMCDAIE);
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(HBGMBEPNEAE);
		}
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		if (JAKBEEPLLGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(JAKBEEPLLGA);
		}
		if (NCOHKANKFLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteInt32(NCOHKANKFLD);
		}
		if (OOJBHIDABJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteInt32(OOJBHIDABJL);
		}
		if (MNLPMGLNLEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteInt32(MNLPMGLNLEE);
		}
		if (AKMCAOAKOPC != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(DLKHDPHKFON);
		}
		if (FHMNLMKOPOC != null)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(CEGOMBCLFEM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (AKMCAOAKOPC != null)
		{
			num ^= DLKHDPHKFON.GetHashCode();
		}
		if (FHMNLMKOPOC != null)
		{
			num ^= CEGOMBCLFEM.GetHashCode();
		}
		if (NBKKKJBMHMI.Length != 0)
		{
			num ^= NBKKKJBMHMI.GetHashCode();
		}
		if (NBPPJHMEIBG.Length != 0)
		{
			num ^= NBPPJHMEIBG.GetHashCode();
		}
		if (OKAALDIBBNG.Length != 0)
		{
			num ^= OKAALDIBBNG.GetHashCode();
		}
		if (EENNFMCDAIE.Length != 0)
		{
			num ^= EENNFMCDAIE.GetHashCode();
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			num ^= HBGMBEPNEAE.GetHashCode();
		}
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		if (JAKBEEPLLGA != 0)
		{
			num ^= JAKBEEPLLGA.GetHashCode();
		}
		if (NCOHKANKFLD != 0)
		{
			num ^= NCOHKANKFLD.GetHashCode();
		}
		if (OOJBHIDABJL != 0)
		{
			num ^= OOJBHIDABJL.GetHashCode();
		}
		if (MNLPMGLNLEE != 0)
		{
			num ^= MNLPMGLNLEE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AKMCAOAKOPC != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DLKHDPHKFON);
		}
		if (FHMNLMKOPOC != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CEGOMBCLFEM);
		}
		if (NBKKKJBMHMI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBKKKJBMHMI);
		}
		if (NBPPJHMEIBG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBPPJHMEIBG);
		}
		if (OKAALDIBBNG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKAALDIBBNG);
		}
		if (EENNFMCDAIE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EENNFMCDAIE);
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HBGMBEPNEAE);
		}
		if (APCHGALNNDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		if (JAKBEEPLLGA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JAKBEEPLLGA);
		}
		if (NCOHKANKFLD != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NCOHKANKFLD);
		}
		if (OOJBHIDABJL != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OOJBHIDABJL);
		}
		if (MNLPMGLNLEE != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MNLPMGLNLEE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FPNOGMGDHMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(DLKHDPHKFON, FAGMGGJEEDO.DLKHDPHKFON))
		{
			return false;
		}
		if (!object.Equals(CEGOMBCLFEM, FAGMGGJEEDO.CEGOMBCLFEM))
		{
			return false;
		}
		if (NBKKKJBMHMI != FAGMGGJEEDO.NBKKKJBMHMI)
		{
			return false;
		}
		if (NBPPJHMEIBG != FAGMGGJEEDO.NBPPJHMEIBG)
		{
			return false;
		}
		if (OKAALDIBBNG != FAGMGGJEEDO.OKAALDIBBNG)
		{
			return false;
		}
		if (EENNFMCDAIE != FAGMGGJEEDO.EENNFMCDAIE)
		{
			return false;
		}
		if (HBGMBEPNEAE != FAGMGGJEEDO.HBGMBEPNEAE)
		{
			return false;
		}
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (JAKBEEPLLGA != FAGMGGJEEDO.JAKBEEPLLGA)
		{
			return false;
		}
		if (NCOHKANKFLD != FAGMGGJEEDO.NCOHKANKFLD)
		{
			return false;
		}
		if (OOJBHIDABJL != FAGMGGJEEDO.OOJBHIDABJL)
		{
			return false;
		}
		if (MNLPMGLNLEE != FAGMGGJEEDO.MNLPMGLNLEE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPNOGMGDHMM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPNOGMGDHMM Clone()
	{
		return new FPNOGMGDHMM(this);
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
			case 82u:
				NBKKKJBMHMI = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				NBPPJHMEIBG = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				OKAALDIBBNG = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				EENNFMCDAIE = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				HBGMBEPNEAE = NJLELAOLJLP.ReadString();
				break;
			case 120u:
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				JAKBEEPLLGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				NCOHKANKFLD = NJLELAOLJLP.ReadInt32();
				break;
			case 144u:
				OOJBHIDABJL = NJLELAOLJLP.ReadInt32();
				break;
			case 152u:
				MNLPMGLNLEE = NJLELAOLJLP.ReadInt32();
				break;
			case 162u:
				if (AKMCAOAKOPC == null)
				{
					DLKHDPHKFON = new EGMGADLHCKP();
				}
				NJLELAOLJLP.ReadMessage(DLKHDPHKFON);
				break;
			case 170u:
				if (FHMNLMKOPOC == null)
				{
					CEGOMBCLFEM = new FAKAOGGEFPN();
				}
				NJLELAOLJLP.ReadMessage(CEGOMBCLFEM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FPNOGMGDHMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AKMCAOAKOPC != null)
		{
			if (AKMCAOAKOPC == null)
			{
				DLKHDPHKFON = new EGMGADLHCKP();
			}
			DLKHDPHKFON.MergeFrom(FAGMGGJEEDO.DLKHDPHKFON);
		}
		if (FAGMGGJEEDO.FHMNLMKOPOC != null)
		{
			if (FHMNLMKOPOC == null)
			{
				CEGOMBCLFEM = new FAKAOGGEFPN();
			}
			CEGOMBCLFEM.MergeFrom(FAGMGGJEEDO.CEGOMBCLFEM);
		}
		if (FAGMGGJEEDO.NBKKKJBMHMI.Length != 0)
		{
			NBKKKJBMHMI = FAGMGGJEEDO.NBKKKJBMHMI;
		}
		if (FAGMGGJEEDO.NBPPJHMEIBG.Length != 0)
		{
			NBPPJHMEIBG = FAGMGGJEEDO.NBPPJHMEIBG;
		}
		if (FAGMGGJEEDO.OKAALDIBBNG.Length != 0)
		{
			OKAALDIBBNG = FAGMGGJEEDO.OKAALDIBBNG;
		}
		if (FAGMGGJEEDO.EENNFMCDAIE.Length != 0)
		{
			EENNFMCDAIE = FAGMGGJEEDO.EENNFMCDAIE;
		}
		if (FAGMGGJEEDO.HBGMBEPNEAE.Length != 0)
		{
			HBGMBEPNEAE = FAGMGGJEEDO.HBGMBEPNEAE;
		}
		if (FAGMGGJEEDO.APCHGALNNDA != 0)
		{
			APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
		}
		if (FAGMGGJEEDO.JAKBEEPLLGA != 0)
		{
			JAKBEEPLLGA = FAGMGGJEEDO.JAKBEEPLLGA;
		}
		if (FAGMGGJEEDO.NCOHKANKFLD != 0)
		{
			NCOHKANKFLD = FAGMGGJEEDO.NCOHKANKFLD;
		}
		if (FAGMGGJEEDO.OOJBHIDABJL != 0)
		{
			OOJBHIDABJL = FAGMGGJEEDO.OOJBHIDABJL;
		}
		if (FAGMGGJEEDO.MNLPMGLNLEE != 0)
		{
			MNLPMGLNLEE = FAGMGGJEEDO.MNLPMGLNLEE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPNOGMGDHMM);
	}
}
