using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MMLMEFGGGFA : FNJFJGIKAEC, IMessage<MMLMEFGGGFA>, IMessage, IEquatable<MMLMEFGGGFA>, IDeepCloneable<MMLMEFGGGFA>
{
	private static readonly MessageParser<MMLMEFGGGFA> MMNJJHHIGGP = new MessageParser<MMLMEFGGGFA>(() => new MMLMEFGGGFA());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int EGFHMMNBCEJ = 2;

	private uint JFAPKGALADB;

	[DebuggerNonUserCode]
	public static MessageParser<MMLMEFGGGFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemFastOpenReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMAFGKMNBOI
	{
		get
		{
			return JFAPKGALADB;
		}
		set
		{
			JFAPKGALADB = value;
		}
	}

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint CIBEBLIKFNH => GMAFGKMNBOI;

	[DebuggerNonUserCode]
	public bool Equals(MMLMEFGGGFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (GMAFGKMNBOI != FAGMGGJEEDO.GMAFGKMNBOI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (GMAFGKMNBOI != 0)
		{
			num ^= GMAFGKMNBOI.GetHashCode();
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GMAFGKMNBOI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MMLMEFGGGFA(MMLMEFGGGFA FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		JFAPKGALADB = FAGMGGJEEDO.JFAPKGALADB;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MMLMEFGGGFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.GMAFGKMNBOI != 0)
			{
				GMAFGKMNBOI = FAGMGGJEEDO.GMAFGKMNBOI;
			}
		}
	}

	[DebuggerNonUserCode]
	public MMLMEFGGGFA Clone()
	{
		return new MMLMEFGGGFA(this);
	}

	[DebuggerNonUserCode]
	public MMLMEFGGGFA()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMLMEFGGGFA);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (GMAFGKMNBOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMAFGKMNBOI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (GMAFGKMNBOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GMAFGKMNBOI);
		}
	}
}
