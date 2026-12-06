using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OAINEPKPGBH : FNJFJGIKAEC, IMessage<OAINEPKPGBH>, IMessage, IEquatable<OAINEPKPGBH>, IDeepCloneable<OAINEPKPGBH>
{
	private static readonly MessageParser<OAINEPKPGBH> MMNJJHHIGGP = new MessageParser<OAINEPKPGBH>(() => new OAINEPKPGBH());

	public const int JCMBBPCJIDG = 1;

	private uint EDLGOEDCCMM;

	public const int NDBAOOJHMOK = 2;

	private string NADPBGIAMCD = "";

	[DebuggerNonUserCode]
	public static MessageParser<OAINEPKPGBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyHandmadeTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PNKPLOFJLNE
	{
		get
		{
			return EDLGOEDCCMM;
		}
		set
		{
			EDLGOEDCCMM = value;
		}
	}

	[DebuggerNonUserCode]
	public string HNBAJOBBJHJ
	{
		get
		{
			return NADPBGIAMCD;
		}
		set
		{
			NADPBGIAMCD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint KBCJMOCGLAE => PNKPLOFJLNE;

	public string PEFKNNBECBM => HNBAJOBBJHJ;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OAINEPKPGBH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OAINEPKPGBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PNKPLOFJLNE != 0)
			{
				PNKPLOFJLNE = FAGMGGJEEDO.PNKPLOFJLNE;
			}
			if (FAGMGGJEEDO.HNBAJOBBJHJ.Length != 0)
			{
				HNBAJOBBJHJ = FAGMGGJEEDO.HNBAJOBBJHJ;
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
				PNKPLOFJLNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				HNBAJOBBJHJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OAINEPKPGBH(OAINEPKPGBH FAGMGGJEEDO)
		: this()
	{
		EDLGOEDCCMM = FAGMGGJEEDO.EDLGOEDCCMM;
		NADPBGIAMCD = FAGMGGJEEDO.NADPBGIAMCD;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OAINEPKPGBH()
	{
	}

	[DebuggerNonUserCode]
	public OAINEPKPGBH Clone()
	{
		return new OAINEPKPGBH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PNKPLOFJLNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PNKPLOFJLNE);
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(HNBAJOBBJHJ);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PNKPLOFJLNE != 0)
		{
			num ^= PNKPLOFJLNE.GetHashCode();
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			num ^= HNBAJOBBJHJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OAINEPKPGBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PNKPLOFJLNE != FAGMGGJEEDO.PNKPLOFJLNE)
		{
			return false;
		}
		if (HNBAJOBBJHJ != FAGMGGJEEDO.HNBAJOBBJHJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PNKPLOFJLNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNKPLOFJLNE);
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HNBAJOBBJHJ);
		}
		return num;
	}

	public override long GetID()
	{
		return PNKPLOFJLNE;
	}
}
