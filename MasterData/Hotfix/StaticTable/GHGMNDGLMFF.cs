using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GHGMNDGLMFF : FNJFJGIKAEC, IMessage<GHGMNDGLMFF>, IMessage, IEquatable<GHGMNDGLMFF>, IDeepCloneable<GHGMNDGLMFF>
{
	private static readonly MessageParser<GHGMNDGLMFF> MMNJJHHIGGP = new MessageParser<GHGMNDGLMFF>(() => new GHGMNDGLMFF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JJPCGMOCPEN = 2;

	private string HHBILMIFPBH = "";

	[DebuggerNonUserCode]
	public static MessageParser<GHGMNDGLMFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMapLinkReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PPGDKONNEKJ
	{
		get
		{
			return HHBILMIFPBH;
		}
		set
		{
			HHBILMIFPBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GHGMNDGLMFF()
	{
	}

	[DebuggerNonUserCode]
	public GHGMNDGLMFF(GHGMNDGLMFF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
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
			case 18u:
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHGMNDGLMFF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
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
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GHGMNDGLMFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
			{
				PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GHGMNDGLMFF FAGMGGJEEDO)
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
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GHGMNDGLMFF Clone()
	{
		return new GHGMNDGLMFF(this);
	}
}
