using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CBDNONLEOFL : FNJFJGIKAEC, IMessage<CBDNONLEOFL>, IMessage, IEquatable<CBDNONLEOFL>, IDeepCloneable<CBDNONLEOFL>
{
	private static readonly MessageParser<CBDNONLEOFL> MMNJJHHIGGP = new MessageParser<CBDNONLEOFL>(() => new CBDNONLEOFL());

	public const int EEGMOAAGOMA = 1;

	private uint EKLHBHHEEEM;

	public const int AHIIGKAKOEP = 2;

	private uint ICJFMKKBMCI;

	[DebuggerNonUserCode]
	public static MessageParser<CBDNONLEOFL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEquipCountReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DCPIPPLDOFG
	{
		get
		{
			return EKLHBHHEEEM;
		}
		set
		{
			EKLHBHHEEEM = value;
		}
	}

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

	public uint HMAMJFBDMBD => DCPIPPLDOFG;

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DCPIPPLDOFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCPIPPLDOFG);
		}
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CBDNONLEOFL Clone()
	{
		return new CBDNONLEOFL(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DCPIPPLDOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DCPIPPLDOFG);
		}
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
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
				DCPIPPLDOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CBDNONLEOFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DCPIPPLDOFG != 0)
			{
				DCPIPPLDOFG = FAGMGGJEEDO.DCPIPPLDOFG;
			}
			if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
			{
				JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
			}
		}
	}

	public override long GetID()
	{
		return DCPIPPLDOFG;
	}

	[DebuggerNonUserCode]
	public CBDNONLEOFL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DCPIPPLDOFG != 0)
		{
			num ^= DCPIPPLDOFG.GetHashCode();
		}
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CBDNONLEOFL(CBDNONLEOFL FAGMGGJEEDO)
		: this()
	{
		EKLHBHHEEEM = FAGMGGJEEDO.EKLHBHHEEEM;
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
	}

	[DebuggerNonUserCode]
	public bool Equals(CBDNONLEOFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DCPIPPLDOFG != FAGMGGJEEDO.DCPIPPLDOFG)
		{
			return false;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBDNONLEOFL);
	}
}
