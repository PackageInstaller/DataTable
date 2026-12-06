using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CNIPIEEBPIL : FNJFJGIKAEC, IMessage<CNIPIEEBPIL>, IMessage, IEquatable<CNIPIEEBPIL>, IDeepCloneable<CNIPIEEBPIL>
{
	private static readonly MessageParser<CNIPIEEBPIL> MMNJJHHIGGP = new MessageParser<CNIPIEEBPIL>(() => new CNIPIEEBPIL());

	public const int HIMPMFHIGOA = 1;

	private uint EEPJEONBCLO;

	public const int GMNHGABNBEF = 2;

	private uint EAEMBLJMOIH;

	[DebuggerNonUserCode]
	public static MessageParser<CNIPIEEBPIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentKeyBattleSkillReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MEHKCJEJPLI
	{
		get
		{
			return EEPJEONBCLO;
		}
		set
		{
			EEPJEONBCLO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BCLPJLOHLBP
	{
		get
		{
			return EAEMBLJMOIH;
		}
		set
		{
			EAEMBLJMOIH = value;
		}
	}

	public uint GNHLOGBGEIM => MEHKCJEJPLI;

	public uint OOOMLDFDAFD => BCLPJLOHLBP;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MEHKCJEJPLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MEHKCJEJPLI);
		}
		if (BCLPJLOHLBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BCLPJLOHLBP);
		}
	}

	[DebuggerNonUserCode]
	public CNIPIEEBPIL Clone()
	{
		return new CNIPIEEBPIL(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNIPIEEBPIL);
	}

	[DebuggerNonUserCode]
	public CNIPIEEBPIL(CNIPIEEBPIL FAGMGGJEEDO)
		: this()
	{
		EEPJEONBCLO = FAGMGGJEEDO.EEPJEONBCLO;
		EAEMBLJMOIH = FAGMGGJEEDO.EAEMBLJMOIH;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MEHKCJEJPLI != 0)
		{
			num ^= MEHKCJEJPLI.GetHashCode();
		}
		if (BCLPJLOHLBP != 0)
		{
			num ^= BCLPJLOHLBP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNIPIEEBPIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MEHKCJEJPLI != 0)
			{
				MEHKCJEJPLI = FAGMGGJEEDO.MEHKCJEJPLI;
			}
			if (FAGMGGJEEDO.BCLPJLOHLBP != 0)
			{
				BCLPJLOHLBP = FAGMGGJEEDO.BCLPJLOHLBP;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CNIPIEEBPIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MEHKCJEJPLI != FAGMGGJEEDO.MEHKCJEJPLI)
		{
			return false;
		}
		if (BCLPJLOHLBP != FAGMGGJEEDO.BCLPJLOHLBP)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return MEHKCJEJPLI;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MEHKCJEJPLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEHKCJEJPLI);
		}
		if (BCLPJLOHLBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCLPJLOHLBP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CNIPIEEBPIL()
	{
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
				MEHKCJEJPLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BCLPJLOHLBP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
