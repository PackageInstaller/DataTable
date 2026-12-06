using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FGIAAONABDG : FNJFJGIKAEC, IMessage<FGIAAONABDG>, IMessage, IEquatable<FGIAAONABDG>, IDeepCloneable<FGIAAONABDG>
{
	private static readonly MessageParser<FGIAAONABDG> MMNJJHHIGGP = new MessageParser<FGIAAONABDG>(() => new FGIAAONABDG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BIKJMKDJJJL = 2;

	private string AKBPOOCJAFJ = "";

	[DebuggerNonUserCode]
	public static MessageParser<FGIAAONABDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventPublicizeReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FNGEAAMMHNN => FDNJIPNIMCM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGIAAONABDG);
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
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FGIAAONABDG FAGMGGJEEDO)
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
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FGIAAONABDG(FGIAAONABDG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AKBPOOCJAFJ = FAGMGGJEEDO.AKBPOOCJAFJ;
	}

	[DebuggerNonUserCode]
	public FGIAAONABDG Clone()
	{
		return new FGIAAONABDG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FGIAAONABDG FAGMGGJEEDO)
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
		return num;
	}

	[DebuggerNonUserCode]
	public FGIAAONABDG()
	{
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
			}
		}
	}
}
