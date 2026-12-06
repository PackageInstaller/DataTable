using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JEKKCIJLEMH : FNJFJGIKAEC, IMessage<JEKKCIJLEMH>, IMessage, IEquatable<JEKKCIJLEMH>, IDeepCloneable<JEKKCIJLEMH>
{
	private static readonly MessageParser<JEKKCIJLEMH> MMNJJHHIGGP = new MessageParser<JEKKCIJLEMH>(() => new JEKKCIJLEMH());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int NMFCEOMLGNI = 2;

	private uint IGCNLLFMOAL;

	[DebuggerNonUserCode]
	public static MessageParser<JEKKCIJLEMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Slg2DzCellConvertReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IBNAPFKOLOK
	{
		get
		{
			return IGCNLLFMOAL;
		}
		set
		{
			IGCNLLFMOAL = value;
		}
	}

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public uint KHOIJOJHBEH => IBNAPFKOLOK;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (IBNAPFKOLOK != 0)
		{
			num ^= IBNAPFKOLOK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JEKKCIJLEMH Clone()
	{
		return new JEKKCIJLEMH(this);
	}

	[DebuggerNonUserCode]
	public JEKKCIJLEMH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEKKCIJLEMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
			{
				JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
			}
			if (FAGMGGJEEDO.IBNAPFKOLOK != 0)
			{
				IBNAPFKOLOK = FAGMGGJEEDO.IBNAPFKOLOK;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (IBNAPFKOLOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IBNAPFKOLOK);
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
		if (IBNAPFKOLOK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IBNAPFKOLOK);
		}
		return num;
	}

	public override long GetID()
	{
		return JFDCJHCLCCB;
	}

	[DebuggerNonUserCode]
	public JEKKCIJLEMH(JEKKCIJLEMH FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		IGCNLLFMOAL = FAGMGGJEEDO.IGCNLLFMOAL;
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
			case 16u:
				IBNAPFKOLOK = NJLELAOLJLP.ReadUInt32();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEKKCIJLEMH);
	}

	[DebuggerNonUserCode]
	public bool Equals(JEKKCIJLEMH FAGMGGJEEDO)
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
		if (IBNAPFKOLOK != FAGMGGJEEDO.IBNAPFKOLOK)
		{
			return false;
		}
		return true;
	}
}
