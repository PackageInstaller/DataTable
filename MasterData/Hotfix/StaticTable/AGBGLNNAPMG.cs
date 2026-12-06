using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AGBGLNNAPMG : FNJFJGIKAEC, IMessage<AGBGLNNAPMG>, IMessage, IEquatable<AGBGLNNAPMG>, IDeepCloneable<AGBGLNNAPMG>
{
	private static readonly MessageParser<AGBGLNNAPMG> MMNJJHHIGGP = new MessageParser<AGBGLNNAPMG>(() => new AGBGLNNAPMG());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int NECNOFPNLIJ = 2;

	private string LANALCOGJDC = "";

	public const int COAIOEOCEJL = 3;

	private string MKGIPOGHEPC = "";

	[DebuggerNonUserCode]
	public static MessageParser<AGBGLNNAPMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioGroundTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public AGBGLNNAPMG Clone()
	{
		return new AGBGLNNAPMG(this);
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

	[DebuggerNonUserCode]
	public AGBGLNNAPMG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGBGLNNAPMG);
	}

	[DebuggerNonUserCode]
	public bool Equals(AGBGLNNAPMG FAGMGGJEEDO)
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

	public override long GetID()
	{
		return JFDCJHCLCCB;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AGBGLNNAPMG FAGMGGJEEDO)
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
	public AGBGLNNAPMG(AGBGLNNAPMG FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		LANALCOGJDC = FAGMGGJEEDO.LANALCOGJDC;
		MKGIPOGHEPC = FAGMGGJEEDO.MKGIPOGHEPC;
	}
}
