using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CAEPGJEPBDH : FNJFJGIKAEC, IMessage<CAEPGJEPBDH>, IMessage, IEquatable<CAEPGJEPBDH>, IDeepCloneable<CAEPGJEPBDH>
{
	private static readonly MessageParser<CAEPGJEPBDH> MMNJJHHIGGP = new MessageParser<CAEPGJEPBDH>(() => new CAEPGJEPBDH());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int AHPCCAMPION = 2;

	private string FGKHLDKKLJL = "";

	[DebuggerNonUserCode]
	public static MessageParser<CAEPGJEPBDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyPatrolPathReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	public string IJKEAFKNBND
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint FJLPDJOIEAI => EEKPIJAHOFK;

	public string MGGAMAAKFEI => IJKEAFKNBND;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (IJKEAFKNBND.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IJKEAFKNBND);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CAEPGJEPBDH()
	{
	}

	[DebuggerNonUserCode]
	public CAEPGJEPBDH Clone()
	{
		return new CAEPGJEPBDH(this);
	}

	[DebuggerNonUserCode]
	public CAEPGJEPBDH(CAEPGJEPBDH FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
	}

	[DebuggerNonUserCode]
	public bool Equals(CAEPGJEPBDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAEPGJEPBDH);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IJKEAFKNBND = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CAEPGJEPBDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.IJKEAFKNBND.Length != 0)
			{
				IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (IJKEAFKNBND.Length != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return EEKPIJAHOFK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (IJKEAFKNBND.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(IJKEAFKNBND);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
