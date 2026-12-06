using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AHPDGDEPHKO : FNJFJGIKAEC, IMessage<AHPDGDEPHKO>, IMessage, IEquatable<AHPDGDEPHKO>, IDeepCloneable<AHPDGDEPHKO>
{
	private static readonly MessageParser<AHPDGDEPHKO> MMNJJHHIGGP = new MessageParser<AHPDGDEPHKO>(() => new AHPDGDEPHKO());

	public const int BPNGEAEBADD = 1;

	private uint DPBEDHHICML;

	public const int LBKCBBCOLFN = 2;

	private static readonly FieldCodec<uint> CEIBCNPACHD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GBLMDLHBCJN = new RepeatedField<uint>();

	public const int NJGNNPLEKFC = 3;

	private static readonly FieldCodec<uint> ECLLDJHHNKF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ENCEIONMFJD = new RepeatedField<uint>();

	public const int KEGJGAKBFCN = 4;

	private uint EGDHGBDMHMD;

	[DebuggerNonUserCode]
	public static MessageParser<AHPDGDEPHKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ExpandSkillReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MEDJNCDKELI
	{
		get
		{
			return DPBEDHHICML;
		}
		set
		{
			DPBEDHHICML = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EDNMOGOFAGA => GBLMDLHBCJN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FEHKNAAJKHH => ENCEIONMFJD;

	[DebuggerNonUserCode]
	public uint DKHLGLEFMLO
	{
		get
		{
			return EGDHGBDMHMD;
		}
		set
		{
			EGDHGBDMHMD = value;
		}
	}

	public uint HNBKFFKIKJE => MEDJNCDKELI;

	public RepeatedField<uint> HHEEPKGMKHE => EDNMOGOFAGA;

	public RepeatedField<uint> EEOJLBCFKBG => FEHKNAAJKHH;

	public uint EPFMLLMGACF => DKHLGLEFMLO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHPDGDEPHKO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MEDJNCDKELI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEDJNCDKELI);
		}
		num += GBLMDLHBCJN.CalculateSize(CEIBCNPACHD);
		num += ENCEIONMFJD.CalculateSize(ECLLDJHHNKF);
		if (DKHLGLEFMLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKHLGLEFMLO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MEDJNCDKELI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MEDJNCDKELI);
		}
		GBLMDLHBCJN.WriteTo(PIDKCNDGKEF, CEIBCNPACHD);
		ENCEIONMFJD.WriteTo(PIDKCNDGKEF, ECLLDJHHNKF);
		if (DKHLGLEFMLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DKHLGLEFMLO);
		}
	}

	[DebuggerNonUserCode]
	public AHPDGDEPHKO(AHPDGDEPHKO FAGMGGJEEDO)
		: this()
	{
		DPBEDHHICML = FAGMGGJEEDO.DPBEDHHICML;
		GBLMDLHBCJN = FAGMGGJEEDO.GBLMDLHBCJN.Clone();
		ENCEIONMFJD = FAGMGGJEEDO.ENCEIONMFJD.Clone();
		EGDHGBDMHMD = FAGMGGJEEDO.EGDHGBDMHMD;
	}

	[DebuggerNonUserCode]
	public bool Equals(AHPDGDEPHKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MEDJNCDKELI != FAGMGGJEEDO.MEDJNCDKELI)
		{
			return false;
		}
		if (!GBLMDLHBCJN.Equals(FAGMGGJEEDO.GBLMDLHBCJN))
		{
			return false;
		}
		if (!ENCEIONMFJD.Equals(FAGMGGJEEDO.ENCEIONMFJD))
		{
			return false;
		}
		if (DKHLGLEFMLO != FAGMGGJEEDO.DKHLGLEFMLO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AHPDGDEPHKO()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MEDJNCDKELI != 0)
		{
			num ^= MEDJNCDKELI.GetHashCode();
		}
		num ^= GBLMDLHBCJN.GetHashCode();
		num ^= ENCEIONMFJD.GetHashCode();
		if (DKHLGLEFMLO != 0)
		{
			num ^= DKHLGLEFMLO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AHPDGDEPHKO Clone()
	{
		return new AHPDGDEPHKO(this);
	}

	public override long GetID()
	{
		return MEDJNCDKELI;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AHPDGDEPHKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MEDJNCDKELI != 0)
			{
				MEDJNCDKELI = FAGMGGJEEDO.MEDJNCDKELI;
			}
			GBLMDLHBCJN.Add(FAGMGGJEEDO.GBLMDLHBCJN);
			ENCEIONMFJD.Add(FAGMGGJEEDO.ENCEIONMFJD);
			if (FAGMGGJEEDO.DKHLGLEFMLO != 0)
			{
				DKHLGLEFMLO = FAGMGGJEEDO.DKHLGLEFMLO;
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
				MEDJNCDKELI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				GBLMDLHBCJN.AddEntriesFrom(NJLELAOLJLP, CEIBCNPACHD);
				break;
			case 24u:
			case 26u:
				ENCEIONMFJD.AddEntriesFrom(NJLELAOLJLP, ECLLDJHHNKF);
				break;
			case 32u:
				DKHLGLEFMLO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
