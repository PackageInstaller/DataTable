using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LDPDEPIBLBF : FNJFJGIKAEC, IMessage<LDPDEPIBLBF>, IMessage, IEquatable<LDPDEPIBLBF>, IDeepCloneable<LDPDEPIBLBF>
{
	private static readonly MessageParser<LDPDEPIBLBF> MMNJJHHIGGP = new MessageParser<LDPDEPIBLBF>(() => new LDPDEPIBLBF());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int NOAPCGNPDNK = 2;

	private uint KJAGMAKCPNM;

	public const int EENPIBOPGEE = 3;

	private uint OFFDMKKDFPL;

	[DebuggerNonUserCode]
	public static MessageParser<LDPDEPIBLBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WithdrawalHintReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LKCPCJDBNGF
	{
		get
		{
			return KJAGMAKCPNM;
		}
		set
		{
			KJAGMAKCPNM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CCLKGMNFFOM
	{
		get
		{
			return OFFDMKKDFPL;
		}
		set
		{
			OFFDMKKDFPL = value;
		}
	}

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint PPOCNBAMMCH => LKCPCJDBNGF;

	public uint ABMMACDJIMN => CCLKGMNFFOM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (LKCPCJDBNGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKCPCJDBNGF);
		}
		if (CCLKGMNFFOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCLKGMNFFOM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (LKCPCJDBNGF != 0)
		{
			num ^= LKCPCJDBNGF.GetHashCode();
		}
		if (CCLKGMNFFOM != 0)
		{
			num ^= CCLKGMNFFOM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LDPDEPIBLBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (LKCPCJDBNGF != FAGMGGJEEDO.LKCPCJDBNGF)
		{
			return false;
		}
		if (CCLKGMNFFOM != FAGMGGJEEDO.CCLKGMNFFOM)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public LDPDEPIBLBF Clone()
	{
		return new LDPDEPIBLBF(this);
	}

	[DebuggerNonUserCode]
	public LDPDEPIBLBF(LDPDEPIBLBF FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		KJAGMAKCPNM = FAGMGGJEEDO.KJAGMAKCPNM;
		OFFDMKKDFPL = FAGMGGJEEDO.OFFDMKKDFPL;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDPDEPIBLBF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LDPDEPIBLBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.LKCPCJDBNGF != 0)
			{
				LKCPCJDBNGF = FAGMGGJEEDO.LKCPCJDBNGF;
			}
			if (FAGMGGJEEDO.CCLKGMNFFOM != 0)
			{
				CCLKGMNFFOM = FAGMGGJEEDO.CCLKGMNFFOM;
			}
		}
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LKCPCJDBNGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CCLKGMNFFOM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LDPDEPIBLBF()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (LKCPCJDBNGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LKCPCJDBNGF);
		}
		if (CCLKGMNFFOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CCLKGMNFFOM);
		}
	}
}
