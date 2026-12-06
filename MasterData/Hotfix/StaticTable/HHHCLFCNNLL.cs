using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HHHCLFCNNLL : FNJFJGIKAEC, IMessage<HHHCLFCNNLL>, IMessage, IEquatable<HHHCLFCNNLL>, IDeepCloneable<HHHCLFCNNLL>
{
	private static readonly MessageParser<HHHCLFCNNLL> MMNJJHHIGGP = new MessageParser<HHHCLFCNNLL>(() => new HHHCLFCNNLL());

	public const int CDJDGFICLKB = 1;

	private uint DODDBMOHJEM;

	public const int IPAMNNKGIHJ = 2;

	private JPKBLHJDOAI AMKJFACAGPA;

	public const int MDEBBNPGAJJ = 3;

	private uint KLOAJHMENFF;

	[DebuggerNonUserCode]
	public static MessageParser<HHHCLFCNNLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSettingTagReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public uint MIGCHIKPBIL
	{
		get
		{
			return KLOAJHMENFF;
		}
		set
		{
			KLOAJHMENFF = value;
		}
	}

	public uint GOKKOCDHCGC => LKOFFGEAJNJ;

	public JPKBLHJDOAI BDIIAODMIIM => GNJJIDLEOAK;

	public uint IDFIBFNELBG => MIGCHIKPBIL;

	[DebuggerNonUserCode]
	public HHHCLFCNNLL()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HHHCLFCNNLL FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.MIGCHIKPBIL != 0)
		{
			MIGCHIKPBIL = FAGMGGJEEDO.MIGCHIKPBIL;
		}
	}

	[DebuggerNonUserCode]
	public HHHCLFCNNLL(HHHCLFCNNLL FAGMGGJEEDO)
		: this()
	{
		DODDBMOHJEM = FAGMGGJEEDO.DODDBMOHJEM;
		GNJJIDLEOAK = ((FAGMGGJEEDO.AMKJFACAGPA != null) ? FAGMGGJEEDO.GNJJIDLEOAK.Clone() : null);
		KLOAJHMENFF = FAGMGGJEEDO.KLOAJHMENFF;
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
			case 24u:
				MIGCHIKPBIL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (MIGCHIKPBIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MIGCHIKPBIL);
		}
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
		if (MIGCHIKPBIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIGCHIKPBIL);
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
		return LKOFFGEAJNJ;
	}

	[DebuggerNonUserCode]
	public bool Equals(HHHCLFCNNLL FAGMGGJEEDO)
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
		if (MIGCHIKPBIL != FAGMGGJEEDO.MIGCHIKPBIL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHHCLFCNNLL);
	}

	[DebuggerNonUserCode]
	public HHHCLFCNNLL Clone()
	{
		return new HHHCLFCNNLL(this);
	}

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
		if (MIGCHIKPBIL != 0)
		{
			num ^= MIGCHIKPBIL.GetHashCode();
		}
		return num;
	}
}
