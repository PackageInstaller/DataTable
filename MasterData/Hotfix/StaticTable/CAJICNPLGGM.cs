using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CAJICNPLGGM : FNJFJGIKAEC, IMessage<CAJICNPLGGM>, IMessage, IEquatable<CAJICNPLGGM>, IDeepCloneable<CAJICNPLGGM>
{
	private static readonly MessageParser<CAJICNPLGGM> MMNJJHHIGGP = new MessageParser<CAJICNPLGGM>(() => new CAJICNPLGGM());

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 2;

	private uint ECDFHGINCPC;

	public const int OJIKEELKHCE = 3;

	private uint MLFFIKEANLD;

	public const int GEEHHMPMNFO = 4;

	private uint EKIHACHHNGE;

	public const int MBHBICICEHI = 5;

	private uint EELGGHAJOKG;

	public const int JHEAFBPIOGF = 6;

	private uint ANLEBDLNHEF;

	[DebuggerNonUserCode]
	public static MessageParser<CAJICNPLGGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LevelUpReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMHEHDLLIBI
	{
		get
		{
			return MLFFIKEANLD;
		}
		set
		{
			MLFFIKEANLD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EOGKNOOBNHB
	{
		get
		{
			return EKIHACHHNGE;
		}
		set
		{
			EKIHACHHNGE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FBAEFGEIPNO
	{
		get
		{
			return EELGGHAJOKG;
		}
		set
		{
			EELGGHAJOKG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JOMEGHDCMFF
	{
		get
		{
			return ANLEBDLNHEF;
		}
		set
		{
			ANLEBDLNHEF = value;
		}
	}

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public uint LGAFLLOLIJH => DMHEHDLLIBI;

	public uint PIGPNDLPAME => EOGKNOOBNHB;

	public uint OKIGKFLJFHC => FBAEFGEIPNO;

	public uint PEOPPCIPEDO => JOMEGHDCMFF;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (DMHEHDLLIBI != 0)
		{
			num ^= DMHEHDLLIBI.GetHashCode();
		}
		if (EOGKNOOBNHB != 0)
		{
			num ^= EOGKNOOBNHB.GetHashCode();
		}
		if (FBAEFGEIPNO != 0)
		{
			num ^= FBAEFGEIPNO.GetHashCode();
		}
		if (JOMEGHDCMFF != 0)
		{
			num ^= JOMEGHDCMFF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CAJICNPLGGM Clone()
	{
		return new CAJICNPLGGM(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CAJICNPLGGM(CAJICNPLGGM FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		MLFFIKEANLD = FAGMGGJEEDO.MLFFIKEANLD;
		EKIHACHHNGE = FAGMGGJEEDO.EKIHACHHNGE;
		EELGGHAJOKG = FAGMGGJEEDO.EELGGHAJOKG;
		ANLEBDLNHEF = FAGMGGJEEDO.ANLEBDLNHEF;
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DMHEHDLLIBI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EOGKNOOBNHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FBAEFGEIPNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JOMEGHDCMFF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CAJICNPLGGM()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (DMHEHDLLIBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DMHEHDLLIBI);
		}
		if (EOGKNOOBNHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EOGKNOOBNHB);
		}
		if (FBAEFGEIPNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FBAEFGEIPNO);
		}
		if (JOMEGHDCMFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JOMEGHDCMFF);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAJICNPLGGM);
	}

	public override long GetID()
	{
		return CBLHHMLLKCE;
	}

	[DebuggerNonUserCode]
	public bool Equals(CAJICNPLGGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (DMHEHDLLIBI != FAGMGGJEEDO.DMHEHDLLIBI)
		{
			return false;
		}
		if (EOGKNOOBNHB != FAGMGGJEEDO.EOGKNOOBNHB)
		{
			return false;
		}
		if (FBAEFGEIPNO != FAGMGGJEEDO.FBAEFGEIPNO)
		{
			return false;
		}
		if (JOMEGHDCMFF != FAGMGGJEEDO.JOMEGHDCMFF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (DMHEHDLLIBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMHEHDLLIBI);
		}
		if (EOGKNOOBNHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOGKNOOBNHB);
		}
		if (FBAEFGEIPNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBAEFGEIPNO);
		}
		if (JOMEGHDCMFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOMEGHDCMFF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CAJICNPLGGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.DMHEHDLLIBI != 0)
			{
				DMHEHDLLIBI = FAGMGGJEEDO.DMHEHDLLIBI;
			}
			if (FAGMGGJEEDO.EOGKNOOBNHB != 0)
			{
				EOGKNOOBNHB = FAGMGGJEEDO.EOGKNOOBNHB;
			}
			if (FAGMGGJEEDO.FBAEFGEIPNO != 0)
			{
				FBAEFGEIPNO = FAGMGGJEEDO.FBAEFGEIPNO;
			}
			if (FAGMGGJEEDO.JOMEGHDCMFF != 0)
			{
				JOMEGHDCMFF = FAGMGGJEEDO.JOMEGHDCMFF;
			}
		}
	}
}
