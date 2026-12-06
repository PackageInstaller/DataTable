using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBDIIODGAHP : FNJFJGIKAEC, IMessage<IBDIIODGAHP>, IMessage, IEquatable<IBDIIODGAHP>, IDeepCloneable<IBDIIODGAHP>
{
	private static readonly MessageParser<IBDIIODGAHP> MMNJJHHIGGP = new MessageParser<IBDIIODGAHP>(() => new IBDIIODGAHP());

	public const int JDNOFOONMDK = 1;

	private uint HBIFOIEEMPK;

	public const int NKHDMCGPNBA = 2;

	private uint BJMNBNGPDCP;

	public const int OBIJNEEFBCA = 3;

	private uint JOOMKMPGJND;

	public const int BGIEDKDNMDF = 4;

	private uint CIIHHNLPIJL;

	public const int MEHOBGNJPHE = 5;

	private uint MCNILBDLPHJ;

	public const int NEHPICNHAJG = 6;

	private uint DDNADEGCNNJ;

	public const int DGHGCFJGKAA = 7;

	private static readonly MapField<uint, uint>.Codec NCFIAKANFON = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> AANBOGCLMFN = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IBDIIODGAHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgameWitnessReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FOCADKENHOP
	{
		get
		{
			return HBIFOIEEMPK;
		}
		set
		{
			HBIFOIEEMPK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKCIGIOEJIB
	{
		get
		{
			return BJMNBNGPDCP;
		}
		set
		{
			BJMNBNGPDCP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMGDPLAHCGC
	{
		get
		{
			return CIIHHNLPIJL;
		}
		set
		{
			CIIHHNLPIJL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HANFLGJHHGP
	{
		get
		{
			return MCNILBDLPHJ;
		}
		set
		{
			MCNILBDLPHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMCMBEPKFDC
	{
		get
		{
			return DDNADEGCNNJ;
		}
		set
		{
			DDNADEGCNNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CKMCMPKBDMB => AANBOGCLMFN;

	public uint JMKKBGLBBEP => FOCADKENHOP;

	public uint FCOAFLGGEJH => OKCIGIOEJIB;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	public uint MCFNCFFNAAJ => DMGDPLAHCGC;

	public uint PEONCKMGEGF => HANFLGJHHGP;

	public uint JNAEHMMFOKH => AMCMBEPKFDC;

	public MapField<uint, uint> PDEEOEDOEGA => CKMCMPKBDMB;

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
				FOCADKENHOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OKCIGIOEJIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DMGDPLAHCGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HANFLGJHHGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AMCMBEPKFDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				AANBOGCLMFN.AddEntriesFrom(NJLELAOLJLP, NCFIAKANFON);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IBDIIODGAHP Clone()
	{
		return new IBDIIODGAHP(this);
	}

	public override long GetID()
	{
		return FOCADKENHOP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBDIIODGAHP);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FOCADKENHOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FOCADKENHOP);
		}
		if (OKCIGIOEJIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OKCIGIOEJIB);
		}
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
		if (DMGDPLAHCGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DMGDPLAHCGC);
		}
		if (HANFLGJHHGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HANFLGJHHGP);
		}
		if (AMCMBEPKFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AMCMBEPKFDC);
		}
		AANBOGCLMFN.WriteTo(PIDKCNDGKEF, NCFIAKANFON);
	}

	[DebuggerNonUserCode]
	public IBDIIODGAHP(IBDIIODGAHP FAGMGGJEEDO)
		: this()
	{
		HBIFOIEEMPK = FAGMGGJEEDO.HBIFOIEEMPK;
		BJMNBNGPDCP = FAGMGGJEEDO.BJMNBNGPDCP;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		CIIHHNLPIJL = FAGMGGJEEDO.CIIHHNLPIJL;
		MCNILBDLPHJ = FAGMGGJEEDO.MCNILBDLPHJ;
		DDNADEGCNNJ = FAGMGGJEEDO.DDNADEGCNNJ;
		AANBOGCLMFN = FAGMGGJEEDO.AANBOGCLMFN.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(IBDIIODGAHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FOCADKENHOP != FAGMGGJEEDO.FOCADKENHOP)
		{
			return false;
		}
		if (OKCIGIOEJIB != FAGMGGJEEDO.OKCIGIOEJIB)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (DMGDPLAHCGC != FAGMGGJEEDO.DMGDPLAHCGC)
		{
			return false;
		}
		if (HANFLGJHHGP != FAGMGGJEEDO.HANFLGJHHGP)
		{
			return false;
		}
		if (AMCMBEPKFDC != FAGMGGJEEDO.AMCMBEPKFDC)
		{
			return false;
		}
		if (!CKMCMPKBDMB.Equals(FAGMGGJEEDO.CKMCMPKBDMB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FOCADKENHOP != 0)
		{
			num ^= FOCADKENHOP.GetHashCode();
		}
		if (OKCIGIOEJIB != 0)
		{
			num ^= OKCIGIOEJIB.GetHashCode();
		}
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (DMGDPLAHCGC != 0)
		{
			num ^= DMGDPLAHCGC.GetHashCode();
		}
		if (HANFLGJHHGP != 0)
		{
			num ^= HANFLGJHHGP.GetHashCode();
		}
		if (AMCMBEPKFDC != 0)
		{
			num ^= AMCMBEPKFDC.GetHashCode();
		}
		return num ^ CKMCMPKBDMB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FOCADKENHOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FOCADKENHOP);
		}
		if (OKCIGIOEJIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKCIGIOEJIB);
		}
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
		}
		if (DMGDPLAHCGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMGDPLAHCGC);
		}
		if (HANFLGJHHGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HANFLGJHHGP);
		}
		if (AMCMBEPKFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMCMBEPKFDC);
		}
		return num + AANBOGCLMFN.CalculateSize(NCFIAKANFON);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBDIIODGAHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FOCADKENHOP != 0)
			{
				FOCADKENHOP = FAGMGGJEEDO.FOCADKENHOP;
			}
			if (FAGMGGJEEDO.OKCIGIOEJIB != 0)
			{
				OKCIGIOEJIB = FAGMGGJEEDO.OKCIGIOEJIB;
			}
			if (FAGMGGJEEDO.EAFGFACGJOP != 0)
			{
				EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
			}
			if (FAGMGGJEEDO.DMGDPLAHCGC != 0)
			{
				DMGDPLAHCGC = FAGMGGJEEDO.DMGDPLAHCGC;
			}
			if (FAGMGGJEEDO.HANFLGJHHGP != 0)
			{
				HANFLGJHHGP = FAGMGGJEEDO.HANFLGJHHGP;
			}
			if (FAGMGGJEEDO.AMCMBEPKFDC != 0)
			{
				AMCMBEPKFDC = FAGMGGJEEDO.AMCMBEPKFDC;
			}
			AANBOGCLMFN.Add(FAGMGGJEEDO.AANBOGCLMFN);
		}
	}

	[DebuggerNonUserCode]
	public IBDIIODGAHP()
	{
	}
}
