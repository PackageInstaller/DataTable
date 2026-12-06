using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFHBGHGAILP : IMessage<OFHBGHGAILP>, IMessage, IEquatable<OFHBGHGAILP>, IDeepCloneable<OFHBGHGAILP>, IBufferMessage
{
	private static readonly MessageParser<OFHBGHGAILP> MMNJJHHIGGP = new MessageParser<OFHBGHGAILP>(() => new OFHBGHGAILP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IAOMFBALPAN = 1;

	private NJMGPBBOCHA MKMCALFLDCH;

	public const int FNAJPFNKCJL = 2;

	private int OABFADLBIAE;

	public const int AIKNDDGBIDL = 3;

	private KEGNMFOBOKH EKHGKBKCIMK;

	public const int AKBBAHOIFLJ = 4;

	private uint CKADMLMOAJL;

	public const int KPADMPHGKEE = 5;

	private uint EOMCGDABHCE;

	public const int MHNHNJIIEHO = 6;

	private bool LDBNNHNMGBA;

	public const int HFNNGJHKBGA = 7;

	private uint OJOPFCGMGIM;

	public const int BDGGDCNFBAA = 8;

	private uint GJMCACDIKGO;

	public const int AGKACFFOMEG = 9;

	private uint INNCKILGHPN;

	public const int KNMNKPCKBFF = 10;

	private FFEFCPKIPME OLIHNJMIDCA;

	public const int JFPDNDIAJGH = 11;

	private static readonly FieldCodec<DLPPKGMLIID> BEAEGNCNOPO = FieldCodec.ForMessage(90u, DLPPKGMLIID.IDHIIDONIOL);

	private readonly RepeatedField<DLPPKGMLIID> KPMLOFPCMHB = new RepeatedField<DLPPKGMLIID>();

	public const int AFHBPOMGAEG = 12;

	private CEAEFDODDFO IJGIILOIMCI;

	public const int EMLLKHNLADM = 13;

	private uint JMFEAAOAJAF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OFHBGHGAILP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJMGPBBOCHA EMELMHEJHPF
	{
		get
		{
			return MKMCALFLDCH;
		}
		set
		{
			MKMCALFLDCH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EIJECAKIIIM
	{
		get
		{
			return OABFADLBIAE;
		}
		set
		{
			OABFADLBIAE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEGNMFOBOKH HHCCPINIOMA
	{
		get
		{
			return EKHGKBKCIMK;
		}
		set
		{
			EKHGKBKCIMK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHLLOFEAJDN
	{
		get
		{
			return CKADMLMOAJL;
		}
		set
		{
			CKADMLMOAJL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OIPFDKCAJGA
	{
		get
		{
			return EOMCGDABHCE;
		}
		set
		{
			EOMCGDABHCE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KEKHKGPBCIJ
	{
		get
		{
			return LDBNNHNMGBA;
		}
		set
		{
			LDBNNHNMGBA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IKFEJIEOGIP
	{
		get
		{
			return OJOPFCGMGIM;
		}
		set
		{
			OJOPFCGMGIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HJAMBANEMFE
	{
		get
		{
			return GJMCACDIKGO;
		}
		set
		{
			GJMCACDIKGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFEFCPKIPME CHENDFHAIIL
	{
		get
		{
			return OLIHNJMIDCA;
		}
		set
		{
			OLIHNJMIDCA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DLPPKGMLIID> AMMJLLGNEGC => KPMLOFPCMHB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JIHLMKLGILI
	{
		get
		{
			return JMFEAAOAJAF;
		}
		set
		{
			JMFEAAOAJAF = value;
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
	public override string ToString()
	{
		return string.Empty;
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
				if (MKMCALFLDCH == null)
				{
					EMELMHEJHPF = new NJMGPBBOCHA();
				}
				NJLELAOLJLP.ReadMessage(EMELMHEJHPF);
				break;
			case 16u:
				EIJECAKIIIM = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				if (EKHGKBKCIMK == null)
				{
					HHCCPINIOMA = new KEGNMFOBOKH();
				}
				NJLELAOLJLP.ReadMessage(HHCCPINIOMA);
				break;
			case 32u:
				FHLLOFEAJDN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OIPFDKCAJGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KEKHKGPBCIJ = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				IKFEJIEOGIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HJAMBANEMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (OLIHNJMIDCA == null)
				{
					CHENDFHAIIL = new FFEFCPKIPME();
				}
				NJLELAOLJLP.ReadMessage(CHENDFHAIIL);
				break;
			case 90u:
				KPMLOFPCMHB.AddEntriesFrom(ref NJLELAOLJLP, BEAEGNCNOPO);
				break;
			case 98u:
				if (IJGIILOIMCI == null)
				{
					JKOHLEAJKCF = new CEAEFDODDFO();
				}
				NJLELAOLJLP.ReadMessage(JKOHLEAJKCF);
				break;
			case 104u:
				JIHLMKLGILI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MKMCALFLDCH != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(EMELMHEJHPF);
		}
		if (EIJECAKIIIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(EIJECAKIIIM);
		}
		if (EKHGKBKCIMK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HHCCPINIOMA);
		}
		if (FHLLOFEAJDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHLLOFEAJDN);
		}
		if (OIPFDKCAJGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OIPFDKCAJGA);
		}
		if (KEKHKGPBCIJ)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(KEKHKGPBCIJ);
		}
		if (IKFEJIEOGIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IKFEJIEOGIP);
		}
		if (HJAMBANEMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HJAMBANEMFE);
		}
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		if (OLIHNJMIDCA != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(CHENDFHAIIL);
		}
		KPMLOFPCMHB.WriteTo(ref PIDKCNDGKEF, BEAEGNCNOPO);
		if (IJGIILOIMCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(JKOHLEAJKCF);
		}
		if (JIHLMKLGILI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(JIHLMKLGILI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MKMCALFLDCH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EMELMHEJHPF);
		}
		if (EIJECAKIIIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EIJECAKIIIM);
		}
		if (EKHGKBKCIMK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HHCCPINIOMA);
		}
		if (FHLLOFEAJDN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHLLOFEAJDN);
		}
		if (OIPFDKCAJGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIPFDKCAJGA);
		}
		if (KEKHKGPBCIJ)
		{
			num += 2;
		}
		if (IKFEJIEOGIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKFEJIEOGIP);
		}
		if (HJAMBANEMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJAMBANEMFE);
		}
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		if (OLIHNJMIDCA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CHENDFHAIIL);
		}
		num += KPMLOFPCMHB.CalculateSize(BEAEGNCNOPO);
		if (IJGIILOIMCI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKOHLEAJKCF);
		}
		if (JIHLMKLGILI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIHLMKLGILI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFHBGHGAILP(OFHBGHGAILP FAGMGGJEEDO)
		: this()
	{
		MKMCALFLDCH = ((FAGMGGJEEDO.MKMCALFLDCH != null) ? FAGMGGJEEDO.MKMCALFLDCH.Clone() : null);
		OABFADLBIAE = FAGMGGJEEDO.OABFADLBIAE;
		EKHGKBKCIMK = ((FAGMGGJEEDO.EKHGKBKCIMK != null) ? FAGMGGJEEDO.EKHGKBKCIMK.Clone() : null);
		CKADMLMOAJL = FAGMGGJEEDO.CKADMLMOAJL;
		EOMCGDABHCE = FAGMGGJEEDO.EOMCGDABHCE;
		LDBNNHNMGBA = FAGMGGJEEDO.LDBNNHNMGBA;
		OJOPFCGMGIM = FAGMGGJEEDO.OJOPFCGMGIM;
		GJMCACDIKGO = FAGMGGJEEDO.GJMCACDIKGO;
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		OLIHNJMIDCA = ((FAGMGGJEEDO.OLIHNJMIDCA != null) ? FAGMGGJEEDO.OLIHNJMIDCA.Clone() : null);
		KPMLOFPCMHB = FAGMGGJEEDO.KPMLOFPCMHB.Clone();
		IJGIILOIMCI = ((FAGMGGJEEDO.IJGIILOIMCI != null) ? FAGMGGJEEDO.IJGIILOIMCI.Clone() : null);
		JMFEAAOAJAF = FAGMGGJEEDO.JMFEAAOAJAF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFHBGHGAILP Clone()
	{
		return new OFHBGHGAILP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OFHBGHGAILP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(EMELMHEJHPF, FAGMGGJEEDO.EMELMHEJHPF))
		{
			return false;
		}
		if (EIJECAKIIIM != FAGMGGJEEDO.EIJECAKIIIM)
		{
			return false;
		}
		if (!object.Equals(HHCCPINIOMA, FAGMGGJEEDO.HHCCPINIOMA))
		{
			return false;
		}
		if (FHLLOFEAJDN != FAGMGGJEEDO.FHLLOFEAJDN)
		{
			return false;
		}
		if (OIPFDKCAJGA != FAGMGGJEEDO.OIPFDKCAJGA)
		{
			return false;
		}
		if (KEKHKGPBCIJ != FAGMGGJEEDO.KEKHKGPBCIJ)
		{
			return false;
		}
		if (IKFEJIEOGIP != FAGMGGJEEDO.IKFEJIEOGIP)
		{
			return false;
		}
		if (HJAMBANEMFE != FAGMGGJEEDO.HJAMBANEMFE)
		{
			return false;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		if (!object.Equals(CHENDFHAIIL, FAGMGGJEEDO.CHENDFHAIIL))
		{
			return false;
		}
		if (!KPMLOFPCMHB.Equals(FAGMGGJEEDO.KPMLOFPCMHB))
		{
			return false;
		}
		if (!object.Equals(JKOHLEAJKCF, FAGMGGJEEDO.JKOHLEAJKCF))
		{
			return false;
		}
		if (JIHLMKLGILI != FAGMGGJEEDO.JIHLMKLGILI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OFHBGHGAILP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MKMCALFLDCH != null)
		{
			if (MKMCALFLDCH == null)
			{
				EMELMHEJHPF = new NJMGPBBOCHA();
			}
			EMELMHEJHPF.MergeFrom(FAGMGGJEEDO.EMELMHEJHPF);
		}
		if (FAGMGGJEEDO.EIJECAKIIIM != 0)
		{
			EIJECAKIIIM = FAGMGGJEEDO.EIJECAKIIIM;
		}
		if (FAGMGGJEEDO.EKHGKBKCIMK != null)
		{
			if (EKHGKBKCIMK == null)
			{
				HHCCPINIOMA = new KEGNMFOBOKH();
			}
			HHCCPINIOMA.MergeFrom(FAGMGGJEEDO.HHCCPINIOMA);
		}
		if (FAGMGGJEEDO.FHLLOFEAJDN != 0)
		{
			FHLLOFEAJDN = FAGMGGJEEDO.FHLLOFEAJDN;
		}
		if (FAGMGGJEEDO.OIPFDKCAJGA != 0)
		{
			OIPFDKCAJGA = FAGMGGJEEDO.OIPFDKCAJGA;
		}
		if (FAGMGGJEEDO.KEKHKGPBCIJ)
		{
			KEKHKGPBCIJ = FAGMGGJEEDO.KEKHKGPBCIJ;
		}
		if (FAGMGGJEEDO.IKFEJIEOGIP != 0)
		{
			IKFEJIEOGIP = FAGMGGJEEDO.IKFEJIEOGIP;
		}
		if (FAGMGGJEEDO.HJAMBANEMFE != 0)
		{
			HJAMBANEMFE = FAGMGGJEEDO.HJAMBANEMFE;
		}
		if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
		{
			BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
		}
		if (FAGMGGJEEDO.OLIHNJMIDCA != null)
		{
			if (OLIHNJMIDCA == null)
			{
				CHENDFHAIIL = new FFEFCPKIPME();
			}
			CHENDFHAIIL.MergeFrom(FAGMGGJEEDO.CHENDFHAIIL);
		}
		KPMLOFPCMHB.Add(FAGMGGJEEDO.KPMLOFPCMHB);
		if (FAGMGGJEEDO.IJGIILOIMCI != null)
		{
			if (IJGIILOIMCI == null)
			{
				JKOHLEAJKCF = new CEAEFDODDFO();
			}
			JKOHLEAJKCF.MergeFrom(FAGMGGJEEDO.JKOHLEAJKCF);
		}
		if (FAGMGGJEEDO.JIHLMKLGILI != 0)
		{
			JIHLMKLGILI = FAGMGGJEEDO.JIHLMKLGILI;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFHBGHGAILP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MKMCALFLDCH != null)
		{
			num ^= EMELMHEJHPF.GetHashCode();
		}
		if (EIJECAKIIIM != 0)
		{
			num ^= EIJECAKIIIM.GetHashCode();
		}
		if (EKHGKBKCIMK != null)
		{
			num ^= HHCCPINIOMA.GetHashCode();
		}
		if (FHLLOFEAJDN != 0)
		{
			num ^= FHLLOFEAJDN.GetHashCode();
		}
		if (OIPFDKCAJGA != 0)
		{
			num ^= OIPFDKCAJGA.GetHashCode();
		}
		if (KEKHKGPBCIJ)
		{
			num ^= KEKHKGPBCIJ.GetHashCode();
		}
		if (IKFEJIEOGIP != 0)
		{
			num ^= IKFEJIEOGIP.GetHashCode();
		}
		if (HJAMBANEMFE != 0)
		{
			num ^= HJAMBANEMFE.GetHashCode();
		}
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		if (OLIHNJMIDCA != null)
		{
			num ^= CHENDFHAIIL.GetHashCode();
		}
		num ^= KPMLOFPCMHB.GetHashCode();
		if (IJGIILOIMCI != null)
		{
			num ^= JKOHLEAJKCF.GetHashCode();
		}
		if (JIHLMKLGILI != 0)
		{
			num ^= JIHLMKLGILI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFHBGHGAILP()
	{
	}
}
