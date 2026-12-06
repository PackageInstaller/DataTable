using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IPNHDJKEPCC : FNJFJGIKAEC, IMessage<IPNHDJKEPCC>, IMessage, IEquatable<IPNHDJKEPCC>, IDeepCloneable<IPNHDJKEPCC>
{
	private static readonly MessageParser<IPNHDJKEPCC> MMNJJHHIGGP = new MessageParser<IPNHDJKEPCC>(() => new IPNHDJKEPCC());

	public const int KOKDELKPCPH = 1;

	private uint FMGABIGFDCE;

	public const int GPPAGIMFGCF = 2;

	private uint HIOLBIDDNIN;

	[DebuggerNonUserCode]
	public static MessageParser<IPNHDJKEPCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFurnitureOutfitReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public uint LAFAKKGLMGN
	{
		get
		{
			return HIOLBIDDNIN;
		}
		set
		{
			HIOLBIDDNIN = value;
		}
	}

	public uint ONFNKGIOIAH => HGDCIDANMCL;

	public uint LEJCBAAFINL => LAFAKKGLMGN;

	[DebuggerNonUserCode]
	public IPNHDJKEPCC(IPNHDJKEPCC FAGMGGJEEDO)
		: this()
	{
		FMGABIGFDCE = FAGMGGJEEDO.FMGABIGFDCE;
		HIOLBIDDNIN = FAGMGGJEEDO.HIOLBIDDNIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HGDCIDANMCL != 0)
		{
			num ^= HGDCIDANMCL.GetHashCode();
		}
		if (LAFAKKGLMGN != 0)
		{
			num ^= LAFAKKGLMGN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HGDCIDANMCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGDCIDANMCL);
		}
		if (LAFAKKGLMGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAFAKKGLMGN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IPNHDJKEPCC Clone()
	{
		return new IPNHDJKEPCC(this);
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
				HGDCIDANMCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LAFAKKGLMGN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPNHDJKEPCC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPNHDJKEPCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HGDCIDANMCL != 0)
			{
				HGDCIDANMCL = FAGMGGJEEDO.HGDCIDANMCL;
			}
			if (FAGMGGJEEDO.LAFAKKGLMGN != 0)
			{
				LAFAKKGLMGN = FAGMGGJEEDO.LAFAKKGLMGN;
			}
		}
	}

	public override long GetID()
	{
		return HGDCIDANMCL;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HGDCIDANMCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HGDCIDANMCL);
		}
		if (LAFAKKGLMGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LAFAKKGLMGN);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IPNHDJKEPCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HGDCIDANMCL != FAGMGGJEEDO.HGDCIDANMCL)
		{
			return false;
		}
		if (LAFAKKGLMGN != FAGMGGJEEDO.LAFAKKGLMGN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IPNHDJKEPCC()
	{
	}
}
