using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DFAMFLNIKOJ : FNJFJGIKAEC, IMessage<DFAMFLNIKOJ>, IMessage, IEquatable<DFAMFLNIKOJ>, IDeepCloneable<DFAMFLNIKOJ>
{
	private static readonly MessageParser<DFAMFLNIKOJ> MMNJJHHIGGP = new MessageParser<DFAMFLNIKOJ>(() => new DFAMFLNIKOJ());

	public const int HPKNBLAHAGE = 1;

	private uint NGJNJGIFOPL;

	public const int KOKDELKPCPH = 2;

	private uint FMGABIGFDCE;

	public const int IPCDLPNHAAP = 3;

	private uint DIPBDMEHCBL;

	[DebuggerNonUserCode]
	public static MessageParser<DFAMFLNIKOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPhotoCsReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FLOPBLBKBDI
	{
		get
		{
			return NGJNJGIFOPL;
		}
		set
		{
			NGJNJGIFOPL = value;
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

	[DebuggerNonUserCode]
	public uint ILOEPHNMLOF
	{
		get
		{
			return DIPBDMEHCBL;
		}
		set
		{
			DIPBDMEHCBL = value;
		}
	}

	public uint BBMLEEDFKOI => FLOPBLBKBDI;

	public uint ONFNKGIOIAH => HGDCIDANMCL;

	public uint POACLONKDBJ => ILOEPHNMLOF;

	[DebuggerNonUserCode]
	public DFAMFLNIKOJ(DFAMFLNIKOJ FAGMGGJEEDO)
		: this()
	{
		NGJNJGIFOPL = FAGMGGJEEDO.NGJNJGIFOPL;
		FMGABIGFDCE = FAGMGGJEEDO.FMGABIGFDCE;
		DIPBDMEHCBL = FAGMGGJEEDO.DIPBDMEHCBL;
	}

	[DebuggerNonUserCode]
	public DFAMFLNIKOJ Clone()
	{
		return new DFAMFLNIKOJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DFAMFLNIKOJ()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FLOPBLBKBDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLOPBLBKBDI);
		}
		if (HGDCIDANMCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGDCIDANMCL);
		}
		if (ILOEPHNMLOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILOEPHNMLOF);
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
				FLOPBLBKBDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HGDCIDANMCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ILOEPHNMLOF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFAMFLNIKOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FLOPBLBKBDI != 0)
			{
				FLOPBLBKBDI = FAGMGGJEEDO.FLOPBLBKBDI;
			}
			if (FAGMGGJEEDO.HGDCIDANMCL != 0)
			{
				HGDCIDANMCL = FAGMGGJEEDO.HGDCIDANMCL;
			}
			if (FAGMGGJEEDO.ILOEPHNMLOF != 0)
			{
				ILOEPHNMLOF = FAGMGGJEEDO.ILOEPHNMLOF;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FLOPBLBKBDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FLOPBLBKBDI);
		}
		if (HGDCIDANMCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGDCIDANMCL);
		}
		if (ILOEPHNMLOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ILOEPHNMLOF);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FLOPBLBKBDI != 0)
		{
			num ^= FLOPBLBKBDI.GetHashCode();
		}
		if (HGDCIDANMCL != 0)
		{
			num ^= HGDCIDANMCL.GetHashCode();
		}
		if (ILOEPHNMLOF != 0)
		{
			num ^= ILOEPHNMLOF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFAMFLNIKOJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DFAMFLNIKOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FLOPBLBKBDI != FAGMGGJEEDO.FLOPBLBKBDI)
		{
			return false;
		}
		if (HGDCIDANMCL != FAGMGGJEEDO.HGDCIDANMCL)
		{
			return false;
		}
		if (ILOEPHNMLOF != FAGMGGJEEDO.ILOEPHNMLOF)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return FLOPBLBKBDI;
	}
}
