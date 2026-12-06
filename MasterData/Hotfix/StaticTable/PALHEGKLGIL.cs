using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PALHEGKLGIL : FNJFJGIKAEC, IMessage<PALHEGKLGIL>, IMessage, IEquatable<PALHEGKLGIL>, IDeepCloneable<PALHEGKLGIL>
{
	private static readonly MessageParser<PALHEGKLGIL> MMNJJHHIGGP = new MessageParser<PALHEGKLGIL>(() => new PALHEGKLGIL());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int NBLCDLOMCPN = 2;

	private string GNNEPCJGFON = "";

	[DebuggerNonUserCode]
	public static MessageParser<PALHEGKLGIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCustomwallPreviewReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string JDJCOFCPDLN
	{
		get
		{
			return GNNEPCJGFON;
		}
		set
		{
			GNNEPCJGFON = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public string EALOGOBLEGN => JDJCOFCPDLN;

	[DebuggerNonUserCode]
	public void MergeFrom(PALHEGKLGIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.JDJCOFCPDLN.Length != 0)
			{
				JDJCOFCPDLN = FAGMGGJEEDO.JDJCOFCPDLN;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PALHEGKLGIL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (JDJCOFCPDLN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JDJCOFCPDLN);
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
		if (JDJCOFCPDLN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(JDJCOFCPDLN);
		}
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public PALHEGKLGIL(PALHEGKLGIL FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		GNNEPCJGFON = FAGMGGJEEDO.GNNEPCJGFON;
	}

	[DebuggerNonUserCode]
	public PALHEGKLGIL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PALHEGKLGIL FAGMGGJEEDO)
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
		if (JDJCOFCPDLN != FAGMGGJEEDO.JDJCOFCPDLN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PALHEGKLGIL Clone()
	{
		return new PALHEGKLGIL(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 18u:
				JDJCOFCPDLN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (JDJCOFCPDLN.Length != 0)
		{
			num ^= JDJCOFCPDLN.GetHashCode();
		}
		return num;
	}
}
