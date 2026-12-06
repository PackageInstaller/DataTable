using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FBGLDPMKMBM : FNJFJGIKAEC, IMessage<FBGLDPMKMBM>, IMessage, IEquatable<FBGLDPMKMBM>, IDeepCloneable<FBGLDPMKMBM>
{
	private static readonly MessageParser<FBGLDPMKMBM> MMNJJHHIGGP = new MessageParser<FBGLDPMKMBM>(() => new FBGLDPMKMBM());

	public const int IFDGBIKAIDP = 1;

	private uint ECGNGHNHPJI;

	public const int ILMBHIFLHNF = 2;

	private uint ECIOCNFHLFN;

	public const int PJJBKMBIJBB = 3;

	private uint OGGFNLMCENF;

	[DebuggerNonUserCode]
	public static MessageParser<FBGLDPMKMBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AIReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GJIKBDMDBJE
	{
		get
		{
			return ECIOCNFHLFN;
		}
		set
		{
			ECIOCNFHLFN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKALGIPFPNG
	{
		get
		{
			return OGGFNLMCENF;
		}
		set
		{
			OGGFNLMCENF = value;
		}
	}

	public uint EOCGNKMMAPK => BOEJKPDMCBH;

	public uint OJPNNKDDJNG => GJIKBDMDBJE;

	public uint INPJNFCKHDM => FKALGIPFPNG;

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
				GJIKBDMDBJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FKALGIPFPNG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FBGLDPMKMBM(FBGLDPMKMBM FAGMGGJEEDO)
		: this()
	{
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		ECIOCNFHLFN = FAGMGGJEEDO.ECIOCNFHLFN;
		OGGFNLMCENF = FAGMGGJEEDO.OGGFNLMCENF;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBGLDPMKMBM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FBGLDPMKMBM Clone()
	{
		return new FBGLDPMKMBM(this);
	}

	[DebuggerNonUserCode]
	public FBGLDPMKMBM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FBGLDPMKMBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
			{
				BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			}
			if (FAGMGGJEEDO.GJIKBDMDBJE != 0)
			{
				GJIKBDMDBJE = FAGMGGJEEDO.GJIKBDMDBJE;
			}
			if (FAGMGGJEEDO.FKALGIPFPNG != 0)
			{
				FKALGIPFPNG = FAGMGGJEEDO.FKALGIPFPNG;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (GJIKBDMDBJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GJIKBDMDBJE);
		}
		if (FKALGIPFPNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FKALGIPFPNG);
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
		if (GJIKBDMDBJE != 0)
		{
			num ^= GJIKBDMDBJE.GetHashCode();
		}
		if (FKALGIPFPNG != 0)
		{
			num ^= FKALGIPFPNG.GetHashCode();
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
		if (GJIKBDMDBJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJIKBDMDBJE);
		}
		if (FKALGIPFPNG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKALGIPFPNG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FBGLDPMKMBM FAGMGGJEEDO)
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
		if (GJIKBDMDBJE != FAGMGGJEEDO.GJIKBDMDBJE)
		{
			return false;
		}
		if (FKALGIPFPNG != FAGMGGJEEDO.FKALGIPFPNG)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BOEJKPDMCBH;
	}
}
