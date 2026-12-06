using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NLPOGECFGFG : FNJFJGIKAEC, IMessage<NLPOGECFGFG>, IMessage, IEquatable<NLPOGECFGFG>, IDeepCloneable<NLPOGECFGFG>
{
	private static readonly MessageParser<NLPOGECFGFG> MMNJJHHIGGP = new MessageParser<NLPOGECFGFG>(() => new NLPOGECFGFG());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int EJMMJFLNMJL = 2;

	private uint OKJNAPBFKCG;

	public const int DLGLBLBPFNP = 3;

	private int HLOHLCDGMDN;

	public const int NCINFPFKICI = 4;

	private string JIOBJNKOKNA = "";

	public const int FAKMHJIJPKI = 5;

	private int BAAIJAJGJBA;

	public const int OMCECJLKAKA = 6;

	private string AOJEBELKCGG = "";

	[DebuggerNonUserCode]
	public static MessageParser<NLPOGECFGFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsPlayerSpawnV1Reflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IPJLIJJDJBC
	{
		get
		{
			return OKJNAPBFKCG;
		}
		set
		{
			OKJNAPBFKCG = value;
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
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int IONGNCKDGBP
	{
		get
		{
			return BAAIJAJGJBA;
		}
		set
		{
			BAAIJAJGJBA = value;
		}
	}

	[DebuggerNonUserCode]
	public string KLOAHFAOKCP
	{
		get
		{
			return AOJEBELKCGG;
		}
		set
		{
			AOJEBELKCGG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint FJLPDJOIEAI => EEKPIJAHOFK;

	public uint JOJEAODDCHL => IPJLIJJDJBC;

	public int CNIAKPFKFJF => MMDABBJGEAC;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public int DHGMFPJDFNG => IONGNCKDGBP;

	public string ALIEKLKFKJL => KLOAHFAOKCP;

	[DebuggerNonUserCode]
	public void MergeFrom(NLPOGECFGFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.IPJLIJJDJBC != 0)
			{
				IPJLIJJDJBC = FAGMGGJEEDO.IPJLIJJDJBC;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
			{
				BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
			}
			if (FAGMGGJEEDO.IONGNCKDGBP != 0)
			{
				IONGNCKDGBP = FAGMGGJEEDO.IONGNCKDGBP;
			}
			if (FAGMGGJEEDO.KLOAHFAOKCP.Length != 0)
			{
				KLOAHFAOKCP = FAGMGGJEEDO.KLOAHFAOKCP;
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
		if (IPJLIJJDJBC != 0)
		{
			num ^= IPJLIJJDJBC.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (IONGNCKDGBP != 0)
		{
			num ^= IONGNCKDGBP.GetHashCode();
		}
		if (KLOAHFAOKCP.Length != 0)
		{
			num ^= KLOAHFAOKCP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NLPOGECFGFG Clone()
	{
		return new NLPOGECFGFG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NLPOGECFGFG FAGMGGJEEDO)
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
		if (IPJLIJJDJBC != FAGMGGJEEDO.IPJLIJJDJBC)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (IONGNCKDGBP != FAGMGGJEEDO.IONGNCKDGBP)
		{
			return false;
		}
		if (KLOAHFAOKCP != FAGMGGJEEDO.KLOAHFAOKCP)
		{
			return false;
		}
		return true;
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IPJLIJJDJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MMDABBJGEAC = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				IONGNCKDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 50u:
				KLOAHFAOKCP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NLPOGECFGFG(NLPOGECFGFG FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		OKJNAPBFKCG = FAGMGGJEEDO.OKJNAPBFKCG;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		BAAIJAJGJBA = FAGMGGJEEDO.BAAIJAJGJBA;
		AOJEBELKCGG = FAGMGGJEEDO.AOJEBELKCGG;
	}

	public override long GetID()
	{
		return EEKPIJAHOFK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLPOGECFGFG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (IPJLIJJDJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPJLIJJDJBC);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMDABBJGEAC);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (IONGNCKDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IONGNCKDGBP);
		}
		if (KLOAHFAOKCP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KLOAHFAOKCP);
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
		if (IPJLIJJDJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IPJLIJJDJBC);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MMDABBJGEAC);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (IONGNCKDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(IONGNCKDGBP);
		}
		if (KLOAHFAOKCP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(KLOAHFAOKCP);
		}
	}

	[DebuggerNonUserCode]
	public NLPOGECFGFG()
	{
	}
}
