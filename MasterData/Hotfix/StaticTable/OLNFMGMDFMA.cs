using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OLNFMGMDFMA : FNJFJGIKAEC, IMessage<OLNFMGMDFMA>, IMessage, IEquatable<OLNFMGMDFMA>, IDeepCloneable<OLNFMGMDFMA>
{
	private static readonly MessageParser<OLNFMGMDFMA> MMNJJHHIGGP = new MessageParser<OLNFMGMDFMA>(() => new OLNFMGMDFMA());

	public const int EKJEKMCIOOH = 1;

	private uint LIIHLGMNBHJ;

	public const int HPCDDBJNPMP = 2;

	private uint JGHCFHEEODI;

	[DebuggerNonUserCode]
	public static MessageParser<OLNFMGMDFMA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitComboSubReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PDMKPKOJOFD
	{
		get
		{
			return LIIHLGMNBHJ;
		}
		set
		{
			LIIHLGMNBHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KGBNGNFPNGB
	{
		get
		{
			return JGHCFHEEODI;
		}
		set
		{
			JGHCFHEEODI = value;
		}
	}

	public uint EBGDFPKGDBA => PDMKPKOJOFD;

	public uint EMLOALDLNFJ => KGBNGNFPNGB;

	[DebuggerNonUserCode]
	public OLNFMGMDFMA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OLNFMGMDFMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PDMKPKOJOFD != 0)
			{
				PDMKPKOJOFD = FAGMGGJEEDO.PDMKPKOJOFD;
			}
			if (FAGMGGJEEDO.KGBNGNFPNGB != 0)
			{
				KGBNGNFPNGB = FAGMGGJEEDO.KGBNGNFPNGB;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PDMKPKOJOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PDMKPKOJOFD);
		}
		if (KGBNGNFPNGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KGBNGNFPNGB);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PDMKPKOJOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDMKPKOJOFD);
		}
		if (KGBNGNFPNGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGBNGNFPNGB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLNFMGMDFMA);
	}

	[DebuggerNonUserCode]
	public OLNFMGMDFMA Clone()
	{
		return new OLNFMGMDFMA(this);
	}

	[DebuggerNonUserCode]
	public OLNFMGMDFMA(OLNFMGMDFMA FAGMGGJEEDO)
		: this()
	{
		LIIHLGMNBHJ = FAGMGGJEEDO.LIIHLGMNBHJ;
		JGHCFHEEODI = FAGMGGJEEDO.JGHCFHEEODI;
	}

	[DebuggerNonUserCode]
	public bool Equals(OLNFMGMDFMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PDMKPKOJOFD != FAGMGGJEEDO.PDMKPKOJOFD)
		{
			return false;
		}
		if (KGBNGNFPNGB != FAGMGGJEEDO.KGBNGNFPNGB)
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
				PDMKPKOJOFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KGBNGNFPNGB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (PDMKPKOJOFD != 0)
		{
			num ^= PDMKPKOJOFD.GetHashCode();
		}
		if (KGBNGNFPNGB != 0)
		{
			num ^= KGBNGNFPNGB.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return PDMKPKOJOFD;
	}
}
