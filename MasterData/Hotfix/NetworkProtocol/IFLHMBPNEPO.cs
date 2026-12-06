using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IFLHMBPNEPO : IMessage<IFLHMBPNEPO>, IMessage, IEquatable<IFLHMBPNEPO>, IDeepCloneable<IFLHMBPNEPO>, IBufferMessage
{
	private static readonly MessageParser<IFLHMBPNEPO> MMNJJHHIGGP = new MessageParser<IFLHMBPNEPO>(() => new IFLHMBPNEPO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int AKMCPJMJFHH = 4;

	private string IGFNIBMPELF = "";

	public const int EBFAFJNFHHE = 5;

	private uint MKPCNFGOCHB;

	public const int BIBOJALDHHK = 6;

	private uint IMKOFBAJBII;

	public const int JPKNPDLNHFP = 7;

	private uint MNCOAKOCBKF;

	public const int BAFJHBFLPMC = 8;

	private uint GBGLHAHNPKL;

	public const int DGCFEKDPCGF = 9;

	private CAEGLBFAMDG KFJGJLMFAFP;

	public const int MEFLGCHBACO = 10;

	private static readonly FieldCodec<uint> GLNLBEFCDDM = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> CKACONHNDPE = new RepeatedField<uint>();

	public const int FHDNCOAMHEK = 11;

	private uint OOCCGAHJHCM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IFLHMBPNEPO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong BJHIGAPDGBP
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JJOCFLFDMEB
	{
		get
		{
			return IGFNIBMPELF;
		}
		set
		{
			IGFNIBMPELF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MJFKFDBMJDM
	{
		get
		{
			return MKPCNFGOCHB;
		}
		set
		{
			MKPCNFGOCHB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IEPCNPBNCON
	{
		get
		{
			return IMKOFBAJBII;
		}
		set
		{
			IMKOFBAJBII = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FBNJHONFMOB
	{
		get
		{
			return MNCOAKOCBKF;
		}
		set
		{
			MNCOAKOCBKF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IGADLIMGCHG
	{
		get
		{
			return GBGLHAHNPKL;
		}
		set
		{
			GBGLHAHNPKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAEGLBFAMDG NJPHIOHJBJJ
	{
		get
		{
			return KFJGJLMFAFP;
		}
		set
		{
			KFJGJLMFAFP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> ABFBMMMEEHJ => CKACONHNDPE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KLIGCBFHOHF
	{
		get
		{
			return OOCCGAHJHCM;
		}
		set
		{
			OOCCGAHJHCM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IFLHMBPNEPO FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (JJOCFLFDMEB != FAGMGGJEEDO.JJOCFLFDMEB)
		{
			return false;
		}
		if (MJFKFDBMJDM != FAGMGGJEEDO.MJFKFDBMJDM)
		{
			return false;
		}
		if (IEPCNPBNCON != FAGMGGJEEDO.IEPCNPBNCON)
		{
			return false;
		}
		if (FBNJHONFMOB != FAGMGGJEEDO.FBNJHONFMOB)
		{
			return false;
		}
		if (IGADLIMGCHG != FAGMGGJEEDO.IGADLIMGCHG)
		{
			return false;
		}
		if (!object.Equals(NJPHIOHJBJJ, FAGMGGJEEDO.NJPHIOHJBJJ))
		{
			return false;
		}
		if (!CKACONHNDPE.Equals(FAGMGGJEEDO.CKACONHNDPE))
		{
			return false;
		}
		if (KLIGCBFHOHF != FAGMGGJEEDO.KLIGCBFHOHF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFLHMBPNEPO(IFLHMBPNEPO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		IGFNIBMPELF = FAGMGGJEEDO.IGFNIBMPELF;
		MKPCNFGOCHB = FAGMGGJEEDO.MKPCNFGOCHB;
		IMKOFBAJBII = FAGMGGJEEDO.IMKOFBAJBII;
		MNCOAKOCBKF = FAGMGGJEEDO.MNCOAKOCBKF;
		GBGLHAHNPKL = FAGMGGJEEDO.GBGLHAHNPKL;
		KFJGJLMFAFP = ((FAGMGGJEEDO.KFJGJLMFAFP != null) ? FAGMGGJEEDO.KFJGJLMFAFP.Clone() : null);
		CKACONHNDPE = FAGMGGJEEDO.CKACONHNDPE.Clone();
		OOCCGAHJHCM = FAGMGGJEEDO.OOCCGAHJHCM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (JJOCFLFDMEB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JJOCFLFDMEB);
		}
		if (MJFKFDBMJDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MJFKFDBMJDM);
		}
		if (IEPCNPBNCON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FBNJHONFMOB);
		}
		if (IGADLIMGCHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IGADLIMGCHG);
		}
		if (KFJGJLMFAFP != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(NJPHIOHJBJJ);
		}
		CKACONHNDPE.WriteTo(ref PIDKCNDGKEF, GLNLBEFCDDM);
		if (KLIGCBFHOHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(KLIGCBFHOHF);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				JJOCFLFDMEB = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				MJFKFDBMJDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IEPCNPBNCON = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FBNJHONFMOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IGADLIMGCHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (KFJGJLMFAFP == null)
				{
					NJPHIOHJBJJ = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(NJPHIOHJBJJ);
				break;
			case 80u:
			case 82u:
				CKACONHNDPE.AddEntriesFrom(ref NJLELAOLJLP, GLNLBEFCDDM);
				break;
			case 88u:
				KLIGCBFHOHF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFLHMBPNEPO Clone()
	{
		return new IFLHMBPNEPO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFLHMBPNEPO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (JJOCFLFDMEB.Length != 0)
		{
			num ^= JJOCFLFDMEB.GetHashCode();
		}
		if (MJFKFDBMJDM != 0)
		{
			num ^= MJFKFDBMJDM.GetHashCode();
		}
		if (IEPCNPBNCON != 0)
		{
			num ^= IEPCNPBNCON.GetHashCode();
		}
		if (FBNJHONFMOB != 0)
		{
			num ^= FBNJHONFMOB.GetHashCode();
		}
		if (IGADLIMGCHG != 0)
		{
			num ^= IGADLIMGCHG.GetHashCode();
		}
		if (KFJGJLMFAFP != null)
		{
			num ^= NJPHIOHJBJJ.GetHashCode();
		}
		num ^= CKACONHNDPE.GetHashCode();
		if (KLIGCBFHOHF != 0)
		{
			num ^= KLIGCBFHOHF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFLHMBPNEPO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IFLHMBPNEPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
		{
			MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.JJOCFLFDMEB.Length != 0)
		{
			JJOCFLFDMEB = FAGMGGJEEDO.JJOCFLFDMEB;
		}
		if (FAGMGGJEEDO.MJFKFDBMJDM != 0)
		{
			MJFKFDBMJDM = FAGMGGJEEDO.MJFKFDBMJDM;
		}
		if (FAGMGGJEEDO.IEPCNPBNCON != 0)
		{
			IEPCNPBNCON = FAGMGGJEEDO.IEPCNPBNCON;
		}
		if (FAGMGGJEEDO.FBNJHONFMOB != 0)
		{
			FBNJHONFMOB = FAGMGGJEEDO.FBNJHONFMOB;
		}
		if (FAGMGGJEEDO.IGADLIMGCHG != 0)
		{
			IGADLIMGCHG = FAGMGGJEEDO.IGADLIMGCHG;
		}
		if (FAGMGGJEEDO.KFJGJLMFAFP != null)
		{
			if (KFJGJLMFAFP == null)
			{
				NJPHIOHJBJJ = new CAEGLBFAMDG();
			}
			NJPHIOHJBJJ.MergeFrom(FAGMGGJEEDO.NJPHIOHJBJJ);
		}
		CKACONHNDPE.Add(FAGMGGJEEDO.CKACONHNDPE);
		if (FAGMGGJEEDO.KLIGCBFHOHF != 0)
		{
			KLIGCBFHOHF = FAGMGGJEEDO.KLIGCBFHOHF;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (JJOCFLFDMEB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJOCFLFDMEB);
		}
		if (MJFKFDBMJDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJFKFDBMJDM);
		}
		if (IEPCNPBNCON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBNJHONFMOB);
		}
		if (IGADLIMGCHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGADLIMGCHG);
		}
		if (KFJGJLMFAFP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NJPHIOHJBJJ);
		}
		num += CKACONHNDPE.CalculateSize(GLNLBEFCDDM);
		if (KLIGCBFHOHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLIGCBFHOHF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
