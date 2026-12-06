using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FKMNILKEKEL : FNJFJGIKAEC, IMessage<FKMNILKEKEL>, IMessage, IEquatable<FKMNILKEKEL>, IDeepCloneable<FKMNILKEKEL>
{
	private static readonly MessageParser<FKMNILKEKEL> MMNJJHHIGGP = new MessageParser<FKMNILKEKEL>(() => new FKMNILKEKEL());

	public const int IEAHLCIAPEL = 1;

	private uint KAFIPENOOAF;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int AHIHAGHEBFC = 3;

	private JPKBLHJDOAI MIHNHNPEMFJ;

	public const int IICKFJMAJPL = 4;

	private string LBCLLGCEHPF = "";

	public const int LAJALFJENKH = 5;

	private uint PIHDDFKBLJN;

	public const int NBALKCEFGNF = 6;

	private static readonly FieldCodec<uint> FMHLCONFEEN = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> EJGKNDCNJFM = new RepeatedField<uint>();

	public const int IGHPDMJIMGE = 7;

	private static readonly FieldCodec<uint> HIKGICNACPK = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> BKHAMEGEKDM = new RepeatedField<uint>();

	public const int LBDHLPEOPDA = 8;

	private bool KGPMPJOKBLJ;

	public const int OMCECJLKAKA = 9;

	private uint AOJEBELKCGG;

	[DebuggerNonUserCode]
	public static MessageParser<FKMNILKEKEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyNpcReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OIOGIAAKIGN
	{
		get
		{
			return KAFIPENOOAF;
		}
		set
		{
			KAFIPENOOAF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BAIJDLBJCBP
	{
		get
		{
			return MIHNHNPEMFJ;
		}
		set
		{
			MIHNHNPEMFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OANDEJAGGKH => EJGKNDCNJFM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LPKHEECLCMA => BKHAMEGEKDM;

	[DebuggerNonUserCode]
	public bool BBIDGEAFPDI
	{
		get
		{
			return KGPMPJOKBLJ;
		}
		set
		{
			KGPMPJOKBLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KLOAHFAOKCP
	{
		get
		{
			return AOJEBELKCGG;
		}
		set
		{
			AOJEBELKCGG = value;
		}
	}

	public uint CEIHHNFIKJP => OIOGIAAKIGN;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI MCLDOCHAHIA => BAIJDLBJCBP;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public RepeatedField<uint> NCAGOAPHEGC => OANDEJAGGKH;

	public RepeatedField<uint> FIPEMHKGJEO => LPKHEECLCMA;

	public bool GEGJFFENGFG => BBIDGEAFPDI;

	public uint ALIEKLKFKJL => KLOAHFAOKCP;

	[DebuggerNonUserCode]
	public FKMNILKEKEL Clone()
	{
		return new FKMNILKEKEL(this);
	}

	[DebuggerNonUserCode]
	public FKMNILKEKEL()
	{
	}

	[DebuggerNonUserCode]
	public FKMNILKEKEL(FKMNILKEKEL FAGMGGJEEDO)
		: this()
	{
		KAFIPENOOAF = FAGMGGJEEDO.KAFIPENOOAF;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		BAIJDLBJCBP = ((FAGMGGJEEDO.MIHNHNPEMFJ != null) ? FAGMGGJEEDO.BAIJDLBJCBP.Clone() : null);
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		EJGKNDCNJFM = FAGMGGJEEDO.EJGKNDCNJFM.Clone();
		BKHAMEGEKDM = FAGMGGJEEDO.BKHAMEGEKDM.Clone();
		KGPMPJOKBLJ = FAGMGGJEEDO.KGPMPJOKBLJ;
		AOJEBELKCGG = FAGMGGJEEDO.AOJEBELKCGG;
	}

	public override long GetID()
	{
		return OIOGIAAKIGN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKMNILKEKEL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OIOGIAAKIGN != 0)
		{
			num ^= OIOGIAAKIGN.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (MIHNHNPEMFJ != null)
		{
			num ^= BAIJDLBJCBP.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		num ^= EJGKNDCNJFM.GetHashCode();
		num ^= BKHAMEGEKDM.GetHashCode();
		if (BBIDGEAFPDI)
		{
			num ^= BBIDGEAFPDI.GetHashCode();
		}
		if (KLOAHFAOKCP != 0)
		{
			num ^= KLOAHFAOKCP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FKMNILKEKEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OIOGIAAKIGN != FAGMGGJEEDO.OIOGIAAKIGN)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(BAIJDLBJCBP, FAGMGGJEEDO.BAIJDLBJCBP))
		{
			return false;
		}
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (!EJGKNDCNJFM.Equals(FAGMGGJEEDO.EJGKNDCNJFM))
		{
			return false;
		}
		if (!BKHAMEGEKDM.Equals(FAGMGGJEEDO.BKHAMEGEKDM))
		{
			return false;
		}
		if (BBIDGEAFPDI != FAGMGGJEEDO.BBIDGEAFPDI)
		{
			return false;
		}
		if (KLOAHFAOKCP != FAGMGGJEEDO.KLOAHFAOKCP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FKMNILKEKEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OIOGIAAKIGN != 0)
		{
			OIOGIAAKIGN = FAGMGGJEEDO.OIOGIAAKIGN;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.MIHNHNPEMFJ != null)
		{
			if (MIHNHNPEMFJ == null)
			{
				MIHNHNPEMFJ = new JPKBLHJDOAI();
			}
			BAIJDLBJCBP.MergeFrom(FAGMGGJEEDO.BAIJDLBJCBP);
		}
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		EJGKNDCNJFM.Add(FAGMGGJEEDO.EJGKNDCNJFM);
		BKHAMEGEKDM.Add(FAGMGGJEEDO.BKHAMEGEKDM);
		if (FAGMGGJEEDO.BBIDGEAFPDI)
		{
			BBIDGEAFPDI = FAGMGGJEEDO.BBIDGEAFPDI;
		}
		if (FAGMGGJEEDO.KLOAHFAOKCP != 0)
		{
			KLOAHFAOKCP = FAGMGGJEEDO.KLOAHFAOKCP;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OIOGIAAKIGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OIOGIAAKIGN);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (MIHNHNPEMFJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BAIJDLBJCBP);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		EJGKNDCNJFM.WriteTo(PIDKCNDGKEF, FMHLCONFEEN);
		BKHAMEGEKDM.WriteTo(PIDKCNDGKEF, HIKGICNACPK);
		if (BBIDGEAFPDI)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(BBIDGEAFPDI);
		}
		if (KLOAHFAOKCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(KLOAHFAOKCP);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				OIOGIAAKIGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (MIHNHNPEMFJ == null)
				{
					MIHNHNPEMFJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MIHNHNPEMFJ);
				break;
			case 34u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				EJGKNDCNJFM.AddEntriesFrom(NJLELAOLJLP, FMHLCONFEEN);
				break;
			case 56u:
			case 58u:
				BKHAMEGEKDM.AddEntriesFrom(NJLELAOLJLP, HIKGICNACPK);
				break;
			case 64u:
				BBIDGEAFPDI = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				KLOAHFAOKCP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OIOGIAAKIGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIOGIAAKIGN);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (MIHNHNPEMFJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BAIJDLBJCBP);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		num += EJGKNDCNJFM.CalculateSize(FMHLCONFEEN);
		num += BKHAMEGEKDM.CalculateSize(HIKGICNACPK);
		if (BBIDGEAFPDI)
		{
			num += 2;
		}
		if (KLOAHFAOKCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLOAHFAOKCP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
