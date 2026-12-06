using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NMCFMHGJDAH : FNJFJGIKAEC, IMessage<NMCFMHGJDAH>, IMessage, IEquatable<NMCFMHGJDAH>, IDeepCloneable<NMCFMHGJDAH>
{
	private static readonly MessageParser<NMCFMHGJDAH> MMNJJHHIGGP = new MessageParser<NMCFMHGJDAH>(() => new NMCFMHGJDAH());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int NECNOFPNLIJ = 2;

	private string LANALCOGJDC = "";

	public const int COAIOEOCEJL = 3;

	private string MKGIPOGHEPC = "";

	[DebuggerNonUserCode]
	public static MessageParser<NMCFMHGJDAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioWeaponTypeReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public string JKHGACPNEMP => NPNNHOABEEE;

	public string ELNHEKLHDIE => ANIGDBPNDFE;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NMCFMHGJDAH(NMCFMHGJDAH FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		LANALCOGJDC = FAGMGGJEEDO.LANALCOGJDC;
		MKGIPOGHEPC = FAGMGGJEEDO.MKGIPOGHEPC;
	}

	public override long GetID()
	{
		return JFDCJHCLCCB;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMCFMHGJDAH FAGMGGJEEDO)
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
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NMCFMHGJDAH FAGMGGJEEDO)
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
		return true;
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
	}

	[DebuggerNonUserCode]
	public NMCFMHGJDAH Clone()
	{
		return new NMCFMHGJDAH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMCFMHGJDAH);
	}

	[DebuggerNonUserCode]
	public NMCFMHGJDAH()
	{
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
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NPNNHOABEEE = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				ANIGDBPNDFE = NJLELAOLJLP.ReadString();
				break;
			}
		}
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
		return num;
	}
}
