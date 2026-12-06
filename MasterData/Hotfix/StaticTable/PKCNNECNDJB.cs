using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PKCNNECNDJB : FNJFJGIKAEC, IMessage<PKCNNECNDJB>, IMessage, IEquatable<PKCNNECNDJB>, IDeepCloneable<PKCNNECNDJB>
{
	private static readonly MessageParser<PKCNNECNDJB> MMNJJHHIGGP = new MessageParser<PKCNNECNDJB>(() => new PKCNNECNDJB());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int NECNOFPNLIJ = 2;

	private string LANALCOGJDC = "";

	public const int COAIOEOCEJL = 3;

	private string MKGIPOGHEPC = "";

	public const int DPCGDCCECEK = 4;

	private uint MPAFKKOMDFK;

	[DebuggerNonUserCode]
	public static MessageParser<PKCNNECNDJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovEnvConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JFDCJHCLCCB
	{
		get
		{
			return ICJFMKKBMCI;
		}
		set
		{
			ICJFMKKBMCI = value;
		}
	}

	[DebuggerNonUserCode]
	public string NPNNHOABEEE
	{
		get
		{
			return LANALCOGJDC;
		}
		set
		{
			LANALCOGJDC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ANIGDBPNDFE
	{
		get
		{
			return MKGIPOGHEPC;
		}
		set
		{
			MKGIPOGHEPC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KOAFJLOINMN
	{
		get
		{
			return MPAFKKOMDFK;
		}
		set
		{
			MPAFKKOMDFK = value;
		}
	}

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public string JKHGACPNEMP => NPNNHOABEEE;

	public string ELNHEKLHDIE => ANIGDBPNDFE;

	public uint LPMJINJEHIA => KOAFJLOINMN;

	[DebuggerNonUserCode]
	public bool Equals(PKCNNECNDJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (NPNNHOABEEE != FAGMGGJEEDO.NPNNHOABEEE)
		{
			return false;
		}
		if (ANIGDBPNDFE != FAGMGGJEEDO.ANIGDBPNDFE)
		{
			return false;
		}
		if (KOAFJLOINMN != FAGMGGJEEDO.KOAFJLOINMN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (NPNNHOABEEE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NPNNHOABEEE);
		}
		if (ANIGDBPNDFE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ANIGDBPNDFE);
		}
		if (KOAFJLOINMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOAFJLOINMN);
		}
		return num;
	}

	public override long GetID()
	{
		return JFDCJHCLCCB;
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
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NPNNHOABEEE = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				ANIGDBPNDFE = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				KOAFJLOINMN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PKCNNECNDJB(PKCNNECNDJB FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		LANALCOGJDC = FAGMGGJEEDO.LANALCOGJDC;
		MKGIPOGHEPC = FAGMGGJEEDO.MKGIPOGHEPC;
		MPAFKKOMDFK = FAGMGGJEEDO.MPAFKKOMDFK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKCNNECNDJB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (NPNNHOABEEE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NPNNHOABEEE);
		}
		if (ANIGDBPNDFE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(ANIGDBPNDFE);
		}
		if (KOAFJLOINMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KOAFJLOINMN);
		}
	}

	[DebuggerNonUserCode]
	public PKCNNECNDJB Clone()
	{
		return new PKCNNECNDJB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKCNNECNDJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
			{
				JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
			}
			if (FAGMGGJEEDO.NPNNHOABEEE.Length != 0)
			{
				NPNNHOABEEE = FAGMGGJEEDO.NPNNHOABEEE;
			}
			if (FAGMGGJEEDO.ANIGDBPNDFE.Length != 0)
			{
				ANIGDBPNDFE = FAGMGGJEEDO.ANIGDBPNDFE;
			}
			if (FAGMGGJEEDO.KOAFJLOINMN != 0)
			{
				KOAFJLOINMN = FAGMGGJEEDO.KOAFJLOINMN;
			}
		}
	}

	[DebuggerNonUserCode]
	public PKCNNECNDJB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (NPNNHOABEEE.Length != 0)
		{
			num ^= NPNNHOABEEE.GetHashCode();
		}
		if (ANIGDBPNDFE.Length != 0)
		{
			num ^= ANIGDBPNDFE.GetHashCode();
		}
		if (KOAFJLOINMN != 0)
		{
			num ^= KOAFJLOINMN.GetHashCode();
		}
		return num;
	}
}
