using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FEBHIFOAKGB : FNJFJGIKAEC, IMessage<FEBHIFOAKGB>, IMessage, IEquatable<FEBHIFOAKGB>, IDeepCloneable<FEBHIFOAKGB>
{
	private static readonly MessageParser<FEBHIFOAKGB> MMNJJHHIGGP = new MessageParser<FEBHIFOAKGB>(() => new FEBHIFOAKGB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NBLEOLBNFKJ = 2;

	private uint BALMBFGHHHK;

	public const int KOKDELKPCPH = 3;

	private uint FMGABIGFDCE;

	[DebuggerNonUserCode]
	public static MessageParser<FEBHIFOAKGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDualInterSkinIdReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PPELAJBDGDG
	{
		get
		{
			return BALMBFGHHHK;
		}
		set
		{
			BALMBFGHHHK = value;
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

	public uint OPCDNGHFMDE => PPELAJBDGDG;

	public uint ONFNKGIOIAH => HGDCIDANMCL;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEBHIFOAKGB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PPELAJBDGDG != 0)
		{
			num ^= PPELAJBDGDG.GetHashCode();
		}
		if (HGDCIDANMCL != 0)
		{
			num ^= HGDCIDANMCL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FEBHIFOAKGB FAGMGGJEEDO)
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
		if (PPELAJBDGDG != FAGMGGJEEDO.PPELAJBDGDG)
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
				PPELAJBDGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HGDCIDANMCL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FEBHIFOAKGB Clone()
	{
		return new FEBHIFOAKGB(this);
	}

	[DebuggerNonUserCode]
	public FEBHIFOAKGB(FEBHIFOAKGB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BALMBFGHHHK = FAGMGGJEEDO.BALMBFGHHHK;
		FMGABIGFDCE = FAGMGGJEEDO.FMGABIGFDCE;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PPELAJBDGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPELAJBDGDG);
		}
		if (HGDCIDANMCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGDCIDANMCL);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FEBHIFOAKGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PPELAJBDGDG != 0)
			{
				PPELAJBDGDG = FAGMGGJEEDO.PPELAJBDGDG;
			}
			if (FAGMGGJEEDO.HGDCIDANMCL != 0)
			{
				HGDCIDANMCL = FAGMGGJEEDO.HGDCIDANMCL;
			}
		}
	}

	[DebuggerNonUserCode]
	public FEBHIFOAKGB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PPELAJBDGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PPELAJBDGDG);
		}
		if (HGDCIDANMCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HGDCIDANMCL);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
