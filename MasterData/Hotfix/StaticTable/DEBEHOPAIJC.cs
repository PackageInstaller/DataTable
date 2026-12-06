using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DEBEHOPAIJC : FNJFJGIKAEC, IMessage<DEBEHOPAIJC>, IMessage, IEquatable<DEBEHOPAIJC>, IDeepCloneable<DEBEHOPAIJC>
{
	private static readonly MessageParser<DEBEHOPAIJC> MMNJJHHIGGP = new MessageParser<DEBEHOPAIJC>(() => new DEBEHOPAIJC());

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int IBBIHMDJMON = 2;

	private uint PCFPMIJGFPO;

	[DebuggerNonUserCode]
	public static MessageParser<DEBEHOPAIJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RobotLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NJAPFKJDJBP
	{
		get
		{
			return PCFPMIJGFPO;
		}
		set
		{
			PCFPMIJGFPO = value;
		}
	}

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	[DebuggerNonUserCode]
	public bool Equals(DEBEHOPAIJC FAGMGGJEEDO)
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
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return CBLHHMLLKCE;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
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
		return Equals(FAGMGGJEEDO as DEBEHOPAIJC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DEBEHOPAIJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
			{
				NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
			}
		}
	}

	[DebuggerNonUserCode]
	public DEBEHOPAIJC(DEBEHOPAIJC FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (NJAPFKJDJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DEBEHOPAIJC()
	{
	}

	[DebuggerNonUserCode]
	public DEBEHOPAIJC Clone()
	{
		return new DEBEHOPAIJC(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
