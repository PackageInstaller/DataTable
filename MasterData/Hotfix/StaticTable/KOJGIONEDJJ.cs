using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KOJGIONEDJJ : FNJFJGIKAEC, IMessage<KOJGIONEDJJ>, IMessage, IEquatable<KOJGIONEDJJ>, IDeepCloneable<KOJGIONEDJJ>
{
	private static readonly MessageParser<KOJGIONEDJJ> MMNJJHHIGGP = new MessageParser<KOJGIONEDJJ>(() => new KOJGIONEDJJ());

	public const int MGLAHAMCOBI = 1;

	private uint DJFAKMOOHHI;

	public const int BLGOBBOOCPK = 2;

	private uint HPFFJOMDNKM;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int AHJEAPBHACJ = 4;

	private static readonly FieldCodec<int> EFNKJKLDNHE = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> JKKGBJOIONI = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<KOJGIONEDJJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModAspectReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BNCHNIGOJAH
	{
		get
		{
			return DJFAKMOOHHI;
		}
		set
		{
			DJFAKMOOHHI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CNBHKKMIJFA
	{
		get
		{
			return HPFFJOMDNKM;
		}
		set
		{
			HPFFJOMDNKM = value;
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
	public RepeatedField<int> APFLPJCFKGC => JKKGBJOIONI;

	public uint OCKCHDNPAEP => BNCHNIGOJAH;

	public uint JELGIDBEOBM => CNBHKKMIJFA;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<int> FEPCDKMMEBJ => APFLPJCFKGC;

	[DebuggerNonUserCode]
	public KOJGIONEDJJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KOJGIONEDJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BNCHNIGOJAH != FAGMGGJEEDO.BNCHNIGOJAH)
		{
			return false;
		}
		if (CNBHKKMIJFA != FAGMGGJEEDO.CNBHKKMIJFA)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!JKKGBJOIONI.Equals(FAGMGGJEEDO.JKKGBJOIONI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BNCHNIGOJAH != 0)
		{
			num ^= BNCHNIGOJAH.GetHashCode();
		}
		if (CNBHKKMIJFA != 0)
		{
			num ^= CNBHKKMIJFA.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		return num ^ JKKGBJOIONI.GetHashCode();
	}

	public override long GetID()
	{
		return BNCHNIGOJAH;
	}

	[DebuggerNonUserCode]
	public KOJGIONEDJJ(KOJGIONEDJJ FAGMGGJEEDO)
		: this()
	{
		DJFAKMOOHHI = FAGMGGJEEDO.DJFAKMOOHHI;
		HPFFJOMDNKM = FAGMGGJEEDO.HPFFJOMDNKM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JKKGBJOIONI = FAGMGGJEEDO.JKKGBJOIONI.Clone();
	}

	[DebuggerNonUserCode]
	public KOJGIONEDJJ Clone()
	{
		return new KOJGIONEDJJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KOJGIONEDJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BNCHNIGOJAH != 0)
			{
				BNCHNIGOJAH = FAGMGGJEEDO.BNCHNIGOJAH;
			}
			if (FAGMGGJEEDO.CNBHKKMIJFA != 0)
			{
				CNBHKKMIJFA = FAGMGGJEEDO.CNBHKKMIJFA;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			JKKGBJOIONI.Add(FAGMGGJEEDO.JKKGBJOIONI);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOJGIONEDJJ);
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
				BNCHNIGOJAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CNBHKKMIJFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				JKKGBJOIONI.AddEntriesFrom(NJLELAOLJLP, EFNKJKLDNHE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BNCHNIGOJAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNCHNIGOJAH);
		}
		if (CNBHKKMIJFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNBHKKMIJFA);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		return num + JKKGBJOIONI.CalculateSize(EFNKJKLDNHE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BNCHNIGOJAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BNCHNIGOJAH);
		}
		if (CNBHKKMIJFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CNBHKKMIJFA);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		JKKGBJOIONI.WriteTo(PIDKCNDGKEF, EFNKJKLDNHE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
