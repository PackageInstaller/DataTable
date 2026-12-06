using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BMDHDMBEALE : FNJFJGIKAEC, IMessage<BMDHDMBEALE>, IMessage, IEquatable<BMDHDMBEALE>, IDeepCloneable<BMDHDMBEALE>
{
	private static readonly MessageParser<BMDHDMBEALE> MMNJJHHIGGP = new MessageParser<BMDHDMBEALE>(() => new BMDHDMBEALE());

	public const int CDJDGFICLKB = 1;

	private uint DODDBMOHJEM;

	public const int IPAMNNKGIHJ = 2;

	private JPKBLHJDOAI AMKJFACAGPA;

	[DebuggerNonUserCode]
	public static MessageParser<BMDHDMBEALE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsFilterTagReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LKOFFGEAJNJ
	{
		get
		{
			return DODDBMOHJEM;
		}
		set
		{
			DODDBMOHJEM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GNJJIDLEOAK
	{
		get
		{
			return AMKJFACAGPA;
		}
		set
		{
			AMKJFACAGPA = value;
		}
	}

	public uint GOKKOCDHCGC => LKOFFGEAJNJ;

	public JPKBLHJDOAI BDIIAODMIIM => GNJJIDLEOAK;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LKOFFGEAJNJ != 0)
		{
			num ^= LKOFFGEAJNJ.GetHashCode();
		}
		if (AMKJFACAGPA != null)
		{
			num ^= GNJJIDLEOAK.GetHashCode();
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
				LKOFFGEAJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (AMKJFACAGPA == null)
				{
					AMKJFACAGPA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AMKJFACAGPA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BMDHDMBEALE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LKOFFGEAJNJ != 0)
		{
			LKOFFGEAJNJ = FAGMGGJEEDO.LKOFFGEAJNJ;
		}
		if (FAGMGGJEEDO.AMKJFACAGPA != null)
		{
			if (AMKJFACAGPA == null)
			{
				AMKJFACAGPA = new JPKBLHJDOAI();
			}
			GNJJIDLEOAK.MergeFrom(FAGMGGJEEDO.GNJJIDLEOAK);
		}
	}

	public override long GetID()
	{
		return LKOFFGEAJNJ;
	}

	[DebuggerNonUserCode]
	public bool Equals(BMDHDMBEALE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LKOFFGEAJNJ != FAGMGGJEEDO.LKOFFGEAJNJ)
		{
			return false;
		}
		if (!object.Equals(GNJJIDLEOAK, FAGMGGJEEDO.GNJJIDLEOAK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMDHDMBEALE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LKOFFGEAJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LKOFFGEAJNJ);
		}
		if (AMKJFACAGPA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GNJJIDLEOAK);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BMDHDMBEALE(BMDHDMBEALE FAGMGGJEEDO)
		: this()
	{
		DODDBMOHJEM = FAGMGGJEEDO.DODDBMOHJEM;
		GNJJIDLEOAK = ((FAGMGGJEEDO.AMKJFACAGPA != null) ? FAGMGGJEEDO.GNJJIDLEOAK.Clone() : null);
	}

	[DebuggerNonUserCode]
	public BMDHDMBEALE()
	{
	}

	[DebuggerNonUserCode]
	public BMDHDMBEALE Clone()
	{
		return new BMDHDMBEALE(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LKOFFGEAJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKOFFGEAJNJ);
		}
		if (AMKJFACAGPA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNJJIDLEOAK);
		}
		return num;
	}
}
