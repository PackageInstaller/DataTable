using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CHJMLOONCMJ : FNJFJGIKAEC, IMessage<CHJMLOONCMJ>, IMessage, IEquatable<CHJMLOONCMJ>, IDeepCloneable<CHJMLOONCMJ>
{
	private static readonly MessageParser<CHJMLOONCMJ> MMNJJHHIGGP = new MessageParser<CHJMLOONCMJ>(() => new CHJMLOONCMJ());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int CFDIIBNDIOH = 2;

	private JPKBLHJDOAI GOGNJMEJHIA;

	public const int KDNDIOKOEIB = 3;

	private JHCFGJPMEPJ CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public static MessageParser<CHJMLOONCMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicStagesReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KALLEFHBJFH
	{
		get
		{
			return GOGNJMEJHIA;
		}
		set
		{
			GOGNJMEJHIA = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = value;
		}
	}

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public JPKBLHJDOAI MOBGCLOEIOB => KALLEFHBJFH;

	public JHCFGJPMEPJ AGIAEBKPEIM => NLDIEBOKMDP;

	[DebuggerNonUserCode]
	public CHJMLOONCMJ Clone()
	{
		return new CHJMLOONCMJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHJMLOONCMJ);
	}

	[DebuggerNonUserCode]
	public CHJMLOONCMJ()
	{
	}

	[DebuggerNonUserCode]
	public CHJMLOONCMJ(CHJMLOONCMJ FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		KALLEFHBJFH = ((FAGMGGJEEDO.GOGNJMEJHIA != null) ? FAGMGGJEEDO.KALLEFHBJFH.Clone() : null);
		NLDIEBOKMDP = ((FAGMGGJEEDO.CCBJIGCMCBH != null) ? FAGMGGJEEDO.NLDIEBOKMDP.Clone() : null);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (GOGNJMEJHIA == null)
				{
					GOGNJMEJHIA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GOGNJMEJHIA);
				break;
			case 26u:
				if (CCBJIGCMCBH == null)
				{
					CCBJIGCMCBH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(CCBJIGCMCBH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (GOGNJMEJHIA != null)
		{
			num ^= KALLEFHBJFH.GetHashCode();
		}
		if (CCBJIGCMCBH != null)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (GOGNJMEJHIA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KALLEFHBJFH);
		}
		if (CCBJIGCMCBH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLDIEBOKMDP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public bool Equals(CHJMLOONCMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!object.Equals(KALLEFHBJFH, FAGMGGJEEDO.KALLEFHBJFH))
		{
			return false;
		}
		if (!object.Equals(NLDIEBOKMDP, FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (GOGNJMEJHIA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KALLEFHBJFH);
		}
		if (CCBJIGCMCBH != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NLDIEBOKMDP);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CHJMLOONCMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.GOGNJMEJHIA != null)
		{
			if (GOGNJMEJHIA == null)
			{
				GOGNJMEJHIA = new JPKBLHJDOAI();
			}
			KALLEFHBJFH.MergeFrom(FAGMGGJEEDO.KALLEFHBJFH);
		}
		if (FAGMGGJEEDO.CCBJIGCMCBH != null)
		{
			if (CCBJIGCMCBH == null)
			{
				CCBJIGCMCBH = new JHCFGJPMEPJ();
			}
			NLDIEBOKMDP.MergeFrom(FAGMGGJEEDO.NLDIEBOKMDP);
		}
	}
}
