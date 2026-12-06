using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AMFFFIDGLBF : FNJFJGIKAEC, IMessage<AMFFFIDGLBF>, IMessage, IEquatable<AMFFFIDGLBF>, IDeepCloneable<AMFFFIDGLBF>
{
	private static readonly MessageParser<AMFFFIDGLBF> MMNJJHHIGGP = new MessageParser<AMFFFIDGLBF>(() => new AMFFFIDGLBF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int ODEOEHMHHPL = 3;

	private static readonly FieldCodec<uint> HEGDOLJAOBH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FGNNDOBPBGN = new RepeatedField<uint>();

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int MHEJCDGCBPB = 5;

	private string FLANIHDJIJL = "";

	public const int FJKCAJLBKHH = 6;

	private string HDAMALAOKHJ = "";

	public const int MKEFFHDOCGL = 7;

	private uint GOFEIJEKMDE;

	public const int ENKEAJJFBOI = 8;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int GGOECJMOCLC = 9;

	private JPKBLHJDOAI BIEBIKNGKIC;

	[DebuggerNonUserCode]
	public static MessageParser<AMFFFIDGLBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildSignReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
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
	public RepeatedField<uint> LPCJFHNJHGJ => FGNNDOBPBGN;

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EDPGOJBOMAD
	{
		get
		{
			return FLANIHDJIJL;
		}
		set
		{
			FLANIHDJIJL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NEJDBDLEDGL
	{
		get
		{
			return HDAMALAOKHJ;
		}
		set
		{
			HDAMALAOKHJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JKDMCLFLPLF
	{
		get
		{
			return GOFEIJEKMDE;
		}
		set
		{
			GOFEIJEKMDE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> KLPBPBCLAML => LPCJFHNJHGJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string KKDPMDMMMKD => EDPGOJBOMAD;

	public string JNDOOIGNALN => NEJDBDLEDGL;

	public uint DPLICJAPNMI => JKDMCLFLPLF;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += FGNNDOBPBGN.CalculateSize(HEGDOLJAOBH);
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (EDPGOJBOMAD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EDPGOJBOMAD);
		}
		if (NEJDBDLEDGL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NEJDBDLEDGL);
		}
		if (JKDMCLFLPLF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKDMCLFLPLF);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMFFFIDGLBF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		FGNNDOBPBGN.WriteTo(PIDKCNDGKEF, HEGDOLJAOBH);
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (EDPGOJBOMAD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(EDPGOJBOMAD);
		}
		if (NEJDBDLEDGL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(NEJDBDLEDGL);
		}
		if (JKDMCLFLPLF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JKDMCLFLPLF);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
	}

	[DebuggerNonUserCode]
	public AMFFFIDGLBF()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= FGNNDOBPBGN.GetHashCode();
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (EDPGOJBOMAD.Length != 0)
		{
			num ^= EDPGOJBOMAD.GetHashCode();
		}
		if (NEJDBDLEDGL.Length != 0)
		{
			num ^= NEJDBDLEDGL.GetHashCode();
		}
		if (JKDMCLFLPLF != 0)
		{
			num ^= JKDMCLFLPLF.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		return num;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				FGNNDOBPBGN.AddEntriesFrom(NJLELAOLJLP, HEGDOLJAOBH);
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				EDPGOJBOMAD = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				NEJDBDLEDGL = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				JKDMCLFLPLF = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 74u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AMFFFIDGLBF Clone()
	{
		return new AMFFFIDGLBF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMFFFIDGLBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		FGNNDOBPBGN.Add(FAGMGGJEEDO.FGNNDOBPBGN);
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.EDPGOJBOMAD.Length != 0)
		{
			EDPGOJBOMAD = FAGMGGJEEDO.EDPGOJBOMAD;
		}
		if (FAGMGGJEEDO.NEJDBDLEDGL.Length != 0)
		{
			NEJDBDLEDGL = FAGMGGJEEDO.NEJDBDLEDGL;
		}
		if (FAGMGGJEEDO.JKDMCLFLPLF != 0)
		{
			JKDMCLFLPLF = FAGMGGJEEDO.JKDMCLFLPLF;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AMFFFIDGLBF FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!FGNNDOBPBGN.Equals(FAGMGGJEEDO.FGNNDOBPBGN))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (EDPGOJBOMAD != FAGMGGJEEDO.EDPGOJBOMAD)
		{
			return false;
		}
		if (NEJDBDLEDGL != FAGMGGJEEDO.NEJDBDLEDGL)
		{
			return false;
		}
		if (JKDMCLFLPLF != FAGMGGJEEDO.JKDMCLFLPLF)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AMFFFIDGLBF(AMFFFIDGLBF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FGNNDOBPBGN = FAGMGGJEEDO.FGNNDOBPBGN.Clone();
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		FLANIHDJIJL = FAGMGGJEEDO.FLANIHDJIJL;
		HDAMALAOKHJ = FAGMGGJEEDO.HDAMALAOKHJ;
		GOFEIJEKMDE = FAGMGGJEEDO.GOFEIJEKMDE;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
	}
}
