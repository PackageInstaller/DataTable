using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FCMLMNHKGGN : FNJFJGIKAEC, IMessage<FCMLMNHKGGN>, IMessage, IEquatable<FCMLMNHKGGN>, IDeepCloneable<FCMLMNHKGGN>
{
	private static readonly MessageParser<FCMLMNHKGGN> MMNJJHHIGGP = new MessageParser<FCMLMNHKGGN>(() => new FCMLMNHKGGN());

	public const int KODDNINCJBM = 1;

	private uint BALIJLJHPGD;

	public const int FHJKBCIEDLG = 2;

	private uint CJHDCGMEFHH;

	[DebuggerNonUserCode]
	public static MessageParser<FCMLMNHKGGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PushPackageTimingTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NBEHNODMOJC
	{
		get
		{
			return BALIJLJHPGD;
		}
		set
		{
			BALIJLJHPGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCEJNNKAPCH
	{
		get
		{
			return CJHDCGMEFHH;
		}
		set
		{
			CJHDCGMEFHH = value;
		}
	}

	public uint LODKOCMAEEN => NBEHNODMOJC;

	public uint PKEGLMIMGBJ => MCEJNNKAPCH;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FCMLMNHKGGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NBEHNODMOJC != FAGMGGJEEDO.NBEHNODMOJC)
		{
			return false;
		}
		if (MCEJNNKAPCH != FAGMGGJEEDO.MCEJNNKAPCH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NBEHNODMOJC != 0)
		{
			num ^= NBEHNODMOJC.GetHashCode();
		}
		if (MCEJNNKAPCH != 0)
		{
			num ^= MCEJNNKAPCH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NBEHNODMOJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NBEHNODMOJC);
		}
		if (MCEJNNKAPCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCEJNNKAPCH);
		}
	}

	[DebuggerNonUserCode]
	public FCMLMNHKGGN(FCMLMNHKGGN FAGMGGJEEDO)
		: this()
	{
		BALIJLJHPGD = FAGMGGJEEDO.BALIJLJHPGD;
		CJHDCGMEFHH = FAGMGGJEEDO.CJHDCGMEFHH;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCMLMNHKGGN);
	}

	[DebuggerNonUserCode]
	public FCMLMNHKGGN Clone()
	{
		return new FCMLMNHKGGN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FCMLMNHKGGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NBEHNODMOJC != 0)
			{
				NBEHNODMOJC = FAGMGGJEEDO.NBEHNODMOJC;
			}
			if (FAGMGGJEEDO.MCEJNNKAPCH != 0)
			{
				MCEJNNKAPCH = FAGMGGJEEDO.MCEJNNKAPCH;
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
				NBEHNODMOJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MCEJNNKAPCH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FCMLMNHKGGN()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NBEHNODMOJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBEHNODMOJC);
		}
		if (MCEJNNKAPCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCEJNNKAPCH);
		}
		return num;
	}

	public override long GetID()
	{
		return NBEHNODMOJC;
	}
}
