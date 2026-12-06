using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LKDOLPNHBCP : FNJFJGIKAEC, IMessage<LKDOLPNHBCP>, IMessage, IEquatable<LKDOLPNHBCP>, IDeepCloneable<LKDOLPNHBCP>
{
	private static readonly MessageParser<LKDOLPNHBCP> MMNJJHHIGGP = new MessageParser<LKDOLPNHBCP>(() => new LKDOLPNHBCP());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int ELEDOPCPCEI = 2;

	private string INLNADIAJNH = "";

	[DebuggerNonUserCode]
	public static MessageParser<LKDOLPNHBCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Avg3DItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string LIDBADMIFNA
	{
		get
		{
			return INLNADIAJNH;
		}
		set
		{
			INLNADIAJNH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public string MKDPAOGBGHC => LIDBADMIFNA;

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
			case 18u:
				LIDBADMIFNA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LKDOLPNHBCP FAGMGGJEEDO)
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
		if (LIDBADMIFNA != FAGMGGJEEDO.LIDBADMIFNA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LKDOLPNHBCP()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKDOLPNHBCP);
	}

	[DebuggerNonUserCode]
	public LKDOLPNHBCP Clone()
	{
		return new LKDOLPNHBCP(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (LIDBADMIFNA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LIDBADMIFNA);
		}
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (LIDBADMIFNA.Length != 0)
		{
			num ^= LIDBADMIFNA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKDOLPNHBCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.LIDBADMIFNA.Length != 0)
			{
				LIDBADMIFNA = FAGMGGJEEDO.LIDBADMIFNA;
			}
		}
	}

	[DebuggerNonUserCode]
	public LKDOLPNHBCP(LKDOLPNHBCP FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		INLNADIAJNH = FAGMGGJEEDO.INLNADIAJNH;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (LIDBADMIFNA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LIDBADMIFNA);
		}
		return num;
	}
}
