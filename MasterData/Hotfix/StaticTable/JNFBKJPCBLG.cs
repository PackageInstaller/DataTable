using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JNFBKJPCBLG : FNJFJGIKAEC, IMessage<JNFBKJPCBLG>, IMessage, IEquatable<JNFBKJPCBLG>, IDeepCloneable<JNFBKJPCBLG>
{
	private static readonly MessageParser<JNFBKJPCBLG> MMNJJHHIGGP = new MessageParser<JNFBKJPCBLG>(() => new JNFBKJPCBLG());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int DLGLBLBPFNP = 2;

	private int HLOHLCDGMDN;

	public const int AHPCCAMPION = 3;

	private string FGKHLDKKLJL = "";

	[DebuggerNonUserCode]
	public static MessageParser<JNFBKJPCBLG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyPatrolPathV1Reflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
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

	public int CNIAKPFKFJF => MMDABBJGEAC;

	public string MGGAMAAKFEI => IJKEAFKNBND;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (IJKEAFKNBND.Length != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(JNFBKJPCBLG FAGMGGJEEDO)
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
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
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
	public JNFBKJPCBLG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNFBKJPCBLG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JNFBKJPCBLG Clone()
	{
		return new JNFBKJPCBLG(this);
	}

	public override long GetID()
	{
		return EEKPIJAHOFK;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JNFBKJPCBLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			if (FAGMGGJEEDO.IJKEAFKNBND.Length != 0)
			{
				IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
			}
		}
	}

	[DebuggerNonUserCode]
	public JNFBKJPCBLG(JNFBKJPCBLG FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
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
			case 16u:
				MMDABBJGEAC = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				IJKEAFKNBND = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMDABBJGEAC);
		}
		if (IJKEAFKNBND.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IJKEAFKNBND);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(MMDABBJGEAC);
		}
		if (IJKEAFKNBND.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IJKEAFKNBND);
		}
	}
}
