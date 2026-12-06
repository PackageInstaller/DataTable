using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BBGIGIOKOGF : FNJFJGIKAEC, IMessage<BBGIGIOKOGF>, IMessage, IEquatable<BBGIGIOKOGF>, IDeepCloneable<BBGIGIOKOGF>
{
	private static readonly MessageParser<BBGIGIOKOGF> MMNJJHHIGGP = new MessageParser<BBGIGIOKOGF>(() => new BBGIGIOKOGF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BIKJMKDJJJL = 2;

	private string AKBPOOCJAFJ = "";

	public const int OEMNBEAJAHI = 3;

	private string JIBDBINBDPO = "";

	public const int NGNEKMKPMII = 4;

	private string LHKFACAGMOE = "";

	public const int FELGGCEEADO = 5;

	private uint ACJBJBGHEEC;

	[DebuggerNonUserCode]
	public static MessageParser<BBGIGIOKOGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventRoleTrialReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BCHKCJMBCJF
	{
		get
		{
			return JIBDBINBDPO;
		}
		set
		{
			JIBDBINBDPO = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint LGNJBPECPDK
	{
		get
		{
			return ACJBJBGHEEC;
		}
		set
		{
			ACJBJBGHEEC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FNGEAAMMHNN => FDNJIPNIMCM;

	public string MMDPLJAANBI => BCHKCJMBCJF;

	public string BGJJBAPBFAA => KPBJAFMJKFB;

	public uint KBACEINNKIC => LGNJBPECPDK;

	[DebuggerNonUserCode]
	public BBGIGIOKOGF(BBGIGIOKOGF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AKBPOOCJAFJ = FAGMGGJEEDO.AKBPOOCJAFJ;
		JIBDBINBDPO = FAGMGGJEEDO.JIBDBINBDPO;
		LHKFACAGMOE = FAGMGGJEEDO.LHKFACAGMOE;
		ACJBJBGHEEC = FAGMGGJEEDO.ACJBJBGHEEC;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBGIGIOKOGF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 18u:
				FDNJIPNIMCM = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				BCHKCJMBCJF = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				KPBJAFMJKFB = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				LGNJBPECPDK = NJLELAOLJLP.ReadUInt32();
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
		if (FDNJIPNIMCM.Length != 0)
		{
			num ^= FDNJIPNIMCM.GetHashCode();
		}
		if (BCHKCJMBCJF.Length != 0)
		{
			num ^= BCHKCJMBCJF.GetHashCode();
		}
		if (KPBJAFMJKFB.Length != 0)
		{
			num ^= KPBJAFMJKFB.GetHashCode();
		}
		if (LGNJBPECPDK != 0)
		{
			num ^= LGNJBPECPDK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BBGIGIOKOGF Clone()
	{
		return new BBGIGIOKOGF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FDNJIPNIMCM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(FDNJIPNIMCM);
		}
		if (BCHKCJMBCJF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BCHKCJMBCJF);
		}
		if (KPBJAFMJKFB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(KPBJAFMJKFB);
		}
		if (LGNJBPECPDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LGNJBPECPDK);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BBGIGIOKOGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FDNJIPNIMCM.Length != 0)
			{
				FDNJIPNIMCM = FAGMGGJEEDO.FDNJIPNIMCM;
			}
			if (FAGMGGJEEDO.BCHKCJMBCJF.Length != 0)
			{
				BCHKCJMBCJF = FAGMGGJEEDO.BCHKCJMBCJF;
			}
			if (FAGMGGJEEDO.KPBJAFMJKFB.Length != 0)
			{
				KPBJAFMJKFB = FAGMGGJEEDO.KPBJAFMJKFB;
			}
			if (FAGMGGJEEDO.LGNJBPECPDK != 0)
			{
				LGNJBPECPDK = FAGMGGJEEDO.LGNJBPECPDK;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FDNJIPNIMCM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDNJIPNIMCM);
		}
		if (BCHKCJMBCJF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCHKCJMBCJF);
		}
		if (KPBJAFMJKFB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KPBJAFMJKFB);
		}
		if (LGNJBPECPDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGNJBPECPDK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(BBGIGIOKOGF FAGMGGJEEDO)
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
		if (FDNJIPNIMCM != FAGMGGJEEDO.FDNJIPNIMCM)
		{
			return false;
		}
		if (BCHKCJMBCJF != FAGMGGJEEDO.BCHKCJMBCJF)
		{
			return false;
		}
		if (KPBJAFMJKFB != FAGMGGJEEDO.KPBJAFMJKFB)
		{
			return false;
		}
		if (LGNJBPECPDK != FAGMGGJEEDO.LGNJBPECPDK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BBGIGIOKOGF()
	{
	}
}
