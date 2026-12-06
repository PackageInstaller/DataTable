using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AKDLDHANMCP : FNJFJGIKAEC, IMessage<AKDLDHANMCP>, IMessage, IEquatable<AKDLDHANMCP>, IDeepCloneable<AKDLDHANMCP>
{
	private static readonly MessageParser<AKDLDHANMCP> MMNJJHHIGGP = new MessageParser<AKDLDHANMCP>(() => new AKDLDHANMCP());

	public const int IFDGBIKAIDP = 1;

	private uint ECGNGHNHPJI;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int LPGKGEFGMPK = 3;

	private uint PBCJDKJAKAI;

	public const int DLIDOPPJGDH = 4;

	private uint HCBJODBMHIK;

	[DebuggerNonUserCode]
	public static MessageParser<AKDLDHANMCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2SkillReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DKBMLKJBFGP
	{
		get
		{
			return PBCJDKJAKAI;
		}
		set
		{
			PBCJDKJAKAI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
		}
	}

	public uint EOCGNKMMAPK => BOEJKPDMCBH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint AHBDNJBNMKM => DKBMLKJBFGP;

	public uint BLBAOLKJKLI => DDFILLABJKL;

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
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DKBMLKJBFGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DDFILLABJKL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (DKBMLKJBFGP != 0)
		{
			num ^= DKBMLKJBFGP.GetHashCode();
		}
		if (DDFILLABJKL != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (DKBMLKJBFGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKBMLKJBFGP);
		}
		if (DDFILLABJKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDFILLABJKL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AKDLDHANMCP Clone()
	{
		return new AKDLDHANMCP(this);
	}

	public override long GetID()
	{
		return BOEJKPDMCBH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AKDLDHANMCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
			{
				BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.DKBMLKJBFGP != 0)
			{
				DKBMLKJBFGP = FAGMGGJEEDO.DKBMLKJBFGP;
			}
			if (FAGMGGJEEDO.DDFILLABJKL != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
			}
		}
	}

	[DebuggerNonUserCode]
	public AKDLDHANMCP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AKDLDHANMCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (DKBMLKJBFGP != FAGMGGJEEDO.DKBMLKJBFGP)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKDLDHANMCP);
	}

	[DebuggerNonUserCode]
	public AKDLDHANMCP(AKDLDHANMCP FAGMGGJEEDO)
		: this()
	{
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PBCJDKJAKAI = FAGMGGJEEDO.PBCJDKJAKAI;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (DKBMLKJBFGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DKBMLKJBFGP);
		}
		if (DDFILLABJKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DDFILLABJKL);
		}
	}
}
