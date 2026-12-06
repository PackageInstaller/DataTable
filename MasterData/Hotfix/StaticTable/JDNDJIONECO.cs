using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JDNDJIONECO : FNJFJGIKAEC, IMessage<JDNDJIONECO>, IMessage, IEquatable<JDNDJIONECO>, IDeepCloneable<JDNDJIONECO>
{
	private static readonly MessageParser<JDNDJIONECO> MMNJJHHIGGP = new MessageParser<JDNDJIONECO>(() => new JDNDJIONECO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int LKMFBFFEDAK = 3;

	private static readonly FieldCodec<uint> BLFAHEALEDJ = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JIBLHLBHOCC = new RepeatedField<uint>();

	public const int BIKJMKDJJJL = 4;

	private string AKBPOOCJAFJ = "";

	public const int NGNEKMKPMII = 5;

	private string LHKFACAGMOE = "";

	public const int ADPNKPMOJBA = 6;

	private uint NCMPPBGHBLJ;

	public const int DFABELPGBDG = 7;

	private uint BOBDFKEJAPN;

	public const int MPEJONHCINL = 8;

	private string IODGGLJAALH = "";

	public const int COJMIKEEICM = 9;

	private string OOAGAGNPKBA = "";

	[DebuggerNonUserCode]
	public static MessageParser<JDNDJIONECO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventRoleTransformReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GICFPAGICGE => JIBLHLBHOCC;

	[DebuggerNonUserCode]
	public string FDNJIPNIMCM
	{
		get
		{
			return AKBPOOCJAFJ;
		}
		set
		{
			AKBPOOCJAFJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KPBJAFMJKFB
	{
		get
		{
			return LHKFACAGMOE;
		}
		set
		{
			LHKFACAGMOE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KEAADGMADJC
	{
		get
		{
			return NCMPPBGHBLJ;
		}
		set
		{
			NCMPPBGHBLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AFNCPJFDAOP
	{
		get
		{
			return BOBDFKEJAPN;
		}
		set
		{
			BOBDFKEJAPN = value;
		}
	}

	[DebuggerNonUserCode]
	public string IMIFCBNKEDE
	{
		get
		{
			return IODGGLJAALH;
		}
		set
		{
			IODGGLJAALH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BKFHMGGFCPB
	{
		get
		{
			return OOAGAGNPKBA;
		}
		set
		{
			OOAGAGNPKBA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public RepeatedField<uint> AKLDKDNDKIP => GICFPAGICGE;

	public string FNGEAAMMHNN => FDNJIPNIMCM;

	public string BGJJBAPBFAA => KPBJAFMJKFB;

	public uint LEEOJJADBJO => KEAADGMADJC;

	public uint MNOGGNIFMED => AFNCPJFDAOP;

	public string ADBGBECDIDJ => IMIFCBNKEDE;

	public string AKEBAKCOFIB => BKFHMGGFCPB;

	[DebuggerNonUserCode]
	public void MergeFrom(JDNDJIONECO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			JIBLHLBHOCC.Add(FAGMGGJEEDO.JIBLHLBHOCC);
			if (FAGMGGJEEDO.FDNJIPNIMCM.Length != 0)
			{
				FDNJIPNIMCM = FAGMGGJEEDO.FDNJIPNIMCM;
			}
			if (FAGMGGJEEDO.KPBJAFMJKFB.Length != 0)
			{
				KPBJAFMJKFB = FAGMGGJEEDO.KPBJAFMJKFB;
			}
			if (FAGMGGJEEDO.KEAADGMADJC != 0)
			{
				KEAADGMADJC = FAGMGGJEEDO.KEAADGMADJC;
			}
			if (FAGMGGJEEDO.AFNCPJFDAOP != 0)
			{
				AFNCPJFDAOP = FAGMGGJEEDO.AFNCPJFDAOP;
			}
			if (FAGMGGJEEDO.IMIFCBNKEDE.Length != 0)
			{
				IMIFCBNKEDE = FAGMGGJEEDO.IMIFCBNKEDE;
			}
			if (FAGMGGJEEDO.BKFHMGGFCPB.Length != 0)
			{
				BKFHMGGFCPB = FAGMGGJEEDO.BKFHMGGFCPB;
			}
		}
	}

	[DebuggerNonUserCode]
	public JDNDJIONECO()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		JIBLHLBHOCC.WriteTo(PIDKCNDGKEF, BLFAHEALEDJ);
		if (FDNJIPNIMCM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FDNJIPNIMCM);
		}
		if (KPBJAFMJKFB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(KPBJAFMJKFB);
		}
		if (KEAADGMADJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KEAADGMADJC);
		}
		if (AFNCPJFDAOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AFNCPJFDAOP);
		}
		if (IMIFCBNKEDE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(IMIFCBNKEDE);
		}
		if (BKFHMGGFCPB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(BKFHMGGFCPB);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		num += JIBLHLBHOCC.CalculateSize(BLFAHEALEDJ);
		if (FDNJIPNIMCM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDNJIPNIMCM);
		}
		if (KPBJAFMJKFB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KPBJAFMJKFB);
		}
		if (KEAADGMADJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEAADGMADJC);
		}
		if (AFNCPJFDAOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AFNCPJFDAOP);
		}
		if (IMIFCBNKEDE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IMIFCBNKEDE);
		}
		if (BKFHMGGFCPB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BKFHMGGFCPB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JDNDJIONECO(JDNDJIONECO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC.Clone();
		AKBPOOCJAFJ = FAGMGGJEEDO.AKBPOOCJAFJ;
		LHKFACAGMOE = FAGMGGJEEDO.LHKFACAGMOE;
		NCMPPBGHBLJ = FAGMGGJEEDO.NCMPPBGHBLJ;
		BOBDFKEJAPN = FAGMGGJEEDO.BOBDFKEJAPN;
		IODGGLJAALH = FAGMGGJEEDO.IODGGLJAALH;
		OOAGAGNPKBA = FAGMGGJEEDO.OOAGAGNPKBA;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JDNDJIONECO Clone()
	{
		return new JDNDJIONECO(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JDNDJIONECO FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!JIBLHLBHOCC.Equals(FAGMGGJEEDO.JIBLHLBHOCC))
		{
			return false;
		}
		if (FDNJIPNIMCM != FAGMGGJEEDO.FDNJIPNIMCM)
		{
			return false;
		}
		if (KPBJAFMJKFB != FAGMGGJEEDO.KPBJAFMJKFB)
		{
			return false;
		}
		if (KEAADGMADJC != FAGMGGJEEDO.KEAADGMADJC)
		{
			return false;
		}
		if (AFNCPJFDAOP != FAGMGGJEEDO.AFNCPJFDAOP)
		{
			return false;
		}
		if (IMIFCBNKEDE != FAGMGGJEEDO.IMIFCBNKEDE)
		{
			return false;
		}
		if (BKFHMGGFCPB != FAGMGGJEEDO.BKFHMGGFCPB)
		{
			return false;
		}
		return true;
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				JIBLHLBHOCC.AddEntriesFrom(NJLELAOLJLP, BLFAHEALEDJ);
				break;
			case 34u:
				FDNJIPNIMCM = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				KPBJAFMJKFB = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				KEAADGMADJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				AFNCPJFDAOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				IMIFCBNKEDE = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				BKFHMGGFCPB = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		num ^= JIBLHLBHOCC.GetHashCode();
		if (FDNJIPNIMCM.Length != 0)
		{
			num ^= FDNJIPNIMCM.GetHashCode();
		}
		if (KPBJAFMJKFB.Length != 0)
		{
			num ^= KPBJAFMJKFB.GetHashCode();
		}
		if (KEAADGMADJC != 0)
		{
			num ^= KEAADGMADJC.GetHashCode();
		}
		if (AFNCPJFDAOP != 0)
		{
			num ^= AFNCPJFDAOP.GetHashCode();
		}
		if (IMIFCBNKEDE.Length != 0)
		{
			num ^= IMIFCBNKEDE.GetHashCode();
		}
		if (BKFHMGGFCPB.Length != 0)
		{
			num ^= BKFHMGGFCPB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JDNDJIONECO);
	}
}
