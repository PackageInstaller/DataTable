using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ALDMKCAPGHO : FNJFJGIKAEC, IMessage<ALDMKCAPGHO>, IMessage, IEquatable<ALDMKCAPGHO>, IDeepCloneable<ALDMKCAPGHO>
{
	private static readonly MessageParser<ALDMKCAPGHO> MMNJJHHIGGP = new MessageParser<ALDMKCAPGHO>(() => new ALDMKCAPGHO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int AJMGBPBOJID = 3;

	private string BMACJBCEGDD = "";

	public const int GNKBFDBKOBP = 4;

	private string GGEHBHAODEP = "";

	public const int POBINJGNKPC = 5;

	private string EFLEIHGJPCA = "";

	public const int DDDIBKOKHKK = 6;

	private uint CBEDEOEGADN;

	public const int JAJJCINJNCP = 7;

	private uint GJIJIGLLDCD;

	[DebuggerNonUserCode]
	public static MessageParser<ALDMKCAPGHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DGGFIGIHFLK
	{
		get
		{
			return BMACJBCEGDD;
		}
		set
		{
			BMACJBCEGDD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OPEILMDEOON
	{
		get
		{
			return GGEHBHAODEP;
		}
		set
		{
			GGEHBHAODEP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FDGEILFLDCM
	{
		get
		{
			return EFLEIHGJPCA;
		}
		set
		{
			EFLEIHGJPCA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CKENMDODMMH
	{
		get
		{
			return GJIJIGLLDCD;
		}
		set
		{
			GJIJIGLLDCD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string OGLCAFBABKI => DGGFIGIHFLK;

	public string EHEMNOHPNOM => OPEILMDEOON;

	public string DKMPBDOFJNA => FDGEILFLDCM;

	public uint FGEANDDHBBM => GOLAOIABNFD;

	public uint IOKCLFJGEJG => CKENMDODMMH;

	[DebuggerNonUserCode]
	public ALDMKCAPGHO Clone()
	{
		return new ALDMKCAPGHO(this);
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				DGGFIGIHFLK = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				OPEILMDEOON = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				FDGEILFLDCM = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				GOLAOIABNFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				CKENMDODMMH = NJLELAOLJLP.ReadUInt32();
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (DGGFIGIHFLK.Length != 0)
		{
			num ^= DGGFIGIHFLK.GetHashCode();
		}
		if (OPEILMDEOON.Length != 0)
		{
			num ^= OPEILMDEOON.GetHashCode();
		}
		if (FDGEILFLDCM.Length != 0)
		{
			num ^= FDGEILFLDCM.GetHashCode();
		}
		if (GOLAOIABNFD != 0)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (CKENMDODMMH != 0)
		{
			num ^= CKENMDODMMH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (DGGFIGIHFLK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DGGFIGIHFLK);
		}
		if (OPEILMDEOON.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OPEILMDEOON);
		}
		if (FDGEILFLDCM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FDGEILFLDCM);
		}
		if (GOLAOIABNFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GOLAOIABNFD);
		}
		if (CKENMDODMMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CKENMDODMMH);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(ALDMKCAPGHO FAGMGGJEEDO)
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
		if (DGGFIGIHFLK != FAGMGGJEEDO.DGGFIGIHFLK)
		{
			return false;
		}
		if (OPEILMDEOON != FAGMGGJEEDO.OPEILMDEOON)
		{
			return false;
		}
		if (FDGEILFLDCM != FAGMGGJEEDO.FDGEILFLDCM)
		{
			return false;
		}
		if (GOLAOIABNFD != FAGMGGJEEDO.GOLAOIABNFD)
		{
			return false;
		}
		if (CKENMDODMMH != FAGMGGJEEDO.CKENMDODMMH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ALDMKCAPGHO(ALDMKCAPGHO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		BMACJBCEGDD = FAGMGGJEEDO.BMACJBCEGDD;
		GGEHBHAODEP = FAGMGGJEEDO.GGEHBHAODEP;
		EFLEIHGJPCA = FAGMGGJEEDO.EFLEIHGJPCA;
		CBEDEOEGADN = FAGMGGJEEDO.CBEDEOEGADN;
		GJIJIGLLDCD = FAGMGGJEEDO.GJIJIGLLDCD;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (DGGFIGIHFLK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DGGFIGIHFLK);
		}
		if (OPEILMDEOON.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPEILMDEOON);
		}
		if (FDGEILFLDCM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDGEILFLDCM);
		}
		if (GOLAOIABNFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOLAOIABNFD);
		}
		if (CKENMDODMMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKENMDODMMH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ALDMKCAPGHO()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALDMKCAPGHO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ALDMKCAPGHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.DGGFIGIHFLK.Length != 0)
			{
				DGGFIGIHFLK = FAGMGGJEEDO.DGGFIGIHFLK;
			}
			if (FAGMGGJEEDO.OPEILMDEOON.Length != 0)
			{
				OPEILMDEOON = FAGMGGJEEDO.OPEILMDEOON;
			}
			if (FAGMGGJEEDO.FDGEILFLDCM.Length != 0)
			{
				FDGEILFLDCM = FAGMGGJEEDO.FDGEILFLDCM;
			}
			if (FAGMGGJEEDO.GOLAOIABNFD != 0)
			{
				GOLAOIABNFD = FAGMGGJEEDO.GOLAOIABNFD;
			}
			if (FAGMGGJEEDO.CKENMDODMMH != 0)
			{
				CKENMDODMMH = FAGMGGJEEDO.CKENMDODMMH;
			}
		}
	}
}
