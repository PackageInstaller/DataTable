using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LEKPCDDJEAN : FNJFJGIKAEC, IMessage<LEKPCDDJEAN>, IMessage, IEquatable<LEKPCDDJEAN>, IDeepCloneable<LEKPCDDJEAN>
{
	private static readonly MessageParser<LEKPCDDJEAN> MMNJJHHIGGP = new MessageParser<LEKPCDDJEAN>(() => new LEKPCDDJEAN());

	public const int LAJALFJENKH = 1;

	private uint PIHDDFKBLJN;

	public const int AFDLJKJACPF = 2;

	private uint ENKHHFMNEDH;

	public const int CIDPIDMIOLC = 3;

	private uint OBKHLIBIKNM;

	[DebuggerNonUserCode]
	public static MessageParser<LEKPCDDJEAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AfkGuildbattleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JECALPKCGAH
	{
		get
		{
			return ENKHHFMNEDH;
		}
		set
		{
			ENKHHFMNEDH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NDFNMFMPCFF
	{
		get
		{
			return OBKHLIBIKNM;
		}
		set
		{
			OBKHLIBIKNM = value;
		}
	}

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint OCHPJOOGPJG => JECALPKCGAH;

	public uint PENJPKHEEKH => NDFNMFMPCFF;

	[DebuggerNonUserCode]
	public LEKPCDDJEAN Clone()
	{
		return new LEKPCDDJEAN(this);
	}

	[DebuggerNonUserCode]
	public LEKPCDDJEAN(LEKPCDDJEAN FAGMGGJEEDO)
		: this()
	{
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH;
		OBKHLIBIKNM = FAGMGGJEEDO.OBKHLIBIKNM;
	}

	public override long GetID()
	{
		return IILPPJKCLIO;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEKPCDDJEAN);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (JECALPKCGAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JECALPKCGAH);
		}
		if (NDFNMFMPCFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NDFNMFMPCFF);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (JECALPKCGAH != 0)
		{
			num ^= JECALPKCGAH.GetHashCode();
		}
		if (NDFNMFMPCFF != 0)
		{
			num ^= NDFNMFMPCFF.GetHashCode();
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
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JECALPKCGAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NDFNMFMPCFF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LEKPCDDJEAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (JECALPKCGAH != FAGMGGJEEDO.JECALPKCGAH)
		{
			return false;
		}
		if (NDFNMFMPCFF != FAGMGGJEEDO.NDFNMFMPCFF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEKPCDDJEAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.JECALPKCGAH != 0)
			{
				JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH;
			}
			if (FAGMGGJEEDO.NDFNMFMPCFF != 0)
			{
				NDFNMFMPCFF = FAGMGGJEEDO.NDFNMFMPCFF;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (JECALPKCGAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JECALPKCGAH);
		}
		if (NDFNMFMPCFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDFNMFMPCFF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LEKPCDDJEAN()
	{
	}
}
