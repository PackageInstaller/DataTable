using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GKAEIFINIKB : FNJFJGIKAEC, IMessage<GKAEIFINIKB>, IMessage, IEquatable<GKAEIFINIKB>, IDeepCloneable<GKAEIFINIKB>
{
	private static readonly MessageParser<GKAEIFINIKB> MMNJJHHIGGP = new MessageParser<GKAEIFINIKB>(() => new GKAEIFINIKB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KNPLGCJIAMO = 2;

	private uint FNBDIEJNGMI;

	public const int HCMOLKHOPDB = 3;

	private uint EHDKKJCMAFP;

	public const int KOKDELKPCPH = 4;

	private uint FMGABIGFDCE;

	[DebuggerNonUserCode]
	public static MessageParser<GKAEIFINIKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCustomwallDiyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EONPIPBMKBP
	{
		get
		{
			return EHDKKJCMAFP;
		}
		set
		{
			EHDKKJCMAFP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HGDCIDANMCL
	{
		get
		{
			return FMGABIGFDCE;
		}
		set
		{
			FMGABIGFDCE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DFIEAENAOEP => IDCDOBMGOKG;

	public uint MNMFEKNDHKC => EONPIPBMKBP;

	public uint ONFNKGIOIAH => HGDCIDANMCL;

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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EONPIPBMKBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HGDCIDANMCL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GKAEIFINIKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (EONPIPBMKBP != FAGMGGJEEDO.EONPIPBMKBP)
		{
			return false;
		}
		if (HGDCIDANMCL != FAGMGGJEEDO.HGDCIDANMCL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GKAEIFINIKB Clone()
	{
		return new GKAEIFINIKB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (EONPIPBMKBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EONPIPBMKBP);
		}
		if (HGDCIDANMCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGDCIDANMCL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GKAEIFINIKB(GKAEIFINIKB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		EHDKKJCMAFP = FAGMGGJEEDO.EHDKKJCMAFP;
		FMGABIGFDCE = FAGMGGJEEDO.FMGABIGFDCE;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GKAEIFINIKB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (EONPIPBMKBP != 0)
		{
			num ^= EONPIPBMKBP.GetHashCode();
		}
		if (HGDCIDANMCL != 0)
		{
			num ^= HGDCIDANMCL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKAEIFINIKB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (EONPIPBMKBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EONPIPBMKBP);
		}
		if (HGDCIDANMCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HGDCIDANMCL);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKAEIFINIKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.EONPIPBMKBP != 0)
			{
				EONPIPBMKBP = FAGMGGJEEDO.EONPIPBMKBP;
			}
			if (FAGMGGJEEDO.HGDCIDANMCL != 0)
			{
				HGDCIDANMCL = FAGMGGJEEDO.HGDCIDANMCL;
			}
		}
	}
}
