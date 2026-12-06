using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNJBENDKAPP : FNJFJGIKAEC, IMessage<BNJBENDKAPP>, IMessage, IEquatable<BNJBENDKAPP>, IDeepCloneable<BNJBENDKAPP>
{
	private static readonly MessageParser<BNJBENDKAPP> MMNJJHHIGGP = new MessageParser<BNJBENDKAPP>(() => new BNJBENDKAPP());

	public const int GBLMFMCDABM = 1;

	private uint IKLAAMLEBPG;

	public const int EHNCHFHHLOA = 2;

	private string CNIPJGDNKCI = "";

	public const int NDBAOOJHMOK = 3;

	private string NADPBGIAMCD = "";

	public const int BONLEHGKNGM = 4;

	private static readonly FieldCodec<uint> DNGKLKMHCCM = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> CPONCBEKFNM = new RepeatedField<uint>();

	public const int GCFJCDBCNGE = 5;

	private static readonly FieldCodec<uint> GNECCKHMFPI = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> KIHCMJHPDLK = new RepeatedField<uint>();

	public const int GPPAGIMFGCF = 6;

	private uint HIOLBIDDNIN;

	[DebuggerNonUserCode]
	public static MessageParser<BNJBENDKAPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFurnitureTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IADJDJMMGHA
	{
		get
		{
			return IKLAAMLEBPG;
		}
		set
		{
			IKLAAMLEBPG = value;
		}
	}

	[DebuggerNonUserCode]
	public string PKODEHJJAIN
	{
		get
		{
			return CNIPJGDNKCI;
		}
		set
		{
			CNIPJGDNKCI = ProtoPreconditions.CheckNotNull(value, "value");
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

	[DebuggerNonUserCode]
	public RepeatedField<uint> JNANNGOILPO => CPONCBEKFNM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> EIJNOOAOBLE => KIHCMJHPDLK;

	[DebuggerNonUserCode]
	public uint LAFAKKGLMGN
	{
		get
		{
			return HIOLBIDDNIN;
		}
		set
		{
			HIOLBIDDNIN = value;
		}
	}

	public uint BAACNPIGECH => IADJDJMMGHA;

	public string LOLMNEAPMIO => PKODEHJJAIN;

	public string PEFKNNBECBM => HNBAJOBBJHJ;

	public RepeatedField<uint> CDCOMLMNDMK => JNANNGOILPO;

	public RepeatedField<uint> CIPAJDGOEFF => EIJNOOAOBLE;

	public uint LEJCBAAFINL => LAFAKKGLMGN;

	[DebuggerNonUserCode]
	public BNJBENDKAPP Clone()
	{
		return new BNJBENDKAPP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BNJBENDKAPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IADJDJMMGHA != FAGMGGJEEDO.IADJDJMMGHA)
		{
			return false;
		}
		if (PKODEHJJAIN != FAGMGGJEEDO.PKODEHJJAIN)
		{
			return false;
		}
		if (HNBAJOBBJHJ != FAGMGGJEEDO.HNBAJOBBJHJ)
		{
			return false;
		}
		if (!CPONCBEKFNM.Equals(FAGMGGJEEDO.CPONCBEKFNM))
		{
			return false;
		}
		if (!KIHCMJHPDLK.Equals(FAGMGGJEEDO.KIHCMJHPDLK))
		{
			return false;
		}
		if (LAFAKKGLMGN != FAGMGGJEEDO.LAFAKKGLMGN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IADJDJMMGHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IADJDJMMGHA);
		}
		if (PKODEHJJAIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PKODEHJJAIN);
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HNBAJOBBJHJ);
		}
		num += CPONCBEKFNM.CalculateSize(DNGKLKMHCCM);
		num += KIHCMJHPDLK.CalculateSize(GNECCKHMFPI);
		if (LAFAKKGLMGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAFAKKGLMGN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BNJBENDKAPP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IADJDJMMGHA != 0)
		{
			num ^= IADJDJMMGHA.GetHashCode();
		}
		if (PKODEHJJAIN.Length != 0)
		{
			num ^= PKODEHJJAIN.GetHashCode();
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			num ^= HNBAJOBBJHJ.GetHashCode();
		}
		num ^= CPONCBEKFNM.GetHashCode();
		num ^= KIHCMJHPDLK.GetHashCode();
		if (LAFAKKGLMGN != 0)
		{
			num ^= LAFAKKGLMGN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IADJDJMMGHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IADJDJMMGHA);
		}
		if (PKODEHJJAIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PKODEHJJAIN);
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HNBAJOBBJHJ);
		}
		CPONCBEKFNM.WriteTo(PIDKCNDGKEF, DNGKLKMHCCM);
		KIHCMJHPDLK.WriteTo(PIDKCNDGKEF, GNECCKHMFPI);
		if (LAFAKKGLMGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LAFAKKGLMGN);
		}
	}

	public override long GetID()
	{
		return IADJDJMMGHA;
	}

	[DebuggerNonUserCode]
	public BNJBENDKAPP(BNJBENDKAPP FAGMGGJEEDO)
		: this()
	{
		IKLAAMLEBPG = FAGMGGJEEDO.IKLAAMLEBPG;
		CNIPJGDNKCI = FAGMGGJEEDO.CNIPJGDNKCI;
		NADPBGIAMCD = FAGMGGJEEDO.NADPBGIAMCD;
		CPONCBEKFNM = FAGMGGJEEDO.CPONCBEKFNM.Clone();
		KIHCMJHPDLK = FAGMGGJEEDO.KIHCMJHPDLK.Clone();
		HIOLBIDDNIN = FAGMGGJEEDO.HIOLBIDDNIN;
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
				IADJDJMMGHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				PKODEHJJAIN = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				HNBAJOBBJHJ = NJLELAOLJLP.ReadString();
				break;
			case 32u:
			case 34u:
				CPONCBEKFNM.AddEntriesFrom(NJLELAOLJLP, DNGKLKMHCCM);
				break;
			case 40u:
			case 42u:
				KIHCMJHPDLK.AddEntriesFrom(NJLELAOLJLP, GNECCKHMFPI);
				break;
			case 48u:
				LAFAKKGLMGN = NJLELAOLJLP.ReadUInt32();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNJBENDKAPP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNJBENDKAPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IADJDJMMGHA != 0)
			{
				IADJDJMMGHA = FAGMGGJEEDO.IADJDJMMGHA;
			}
			if (FAGMGGJEEDO.PKODEHJJAIN.Length != 0)
			{
				PKODEHJJAIN = FAGMGGJEEDO.PKODEHJJAIN;
			}
			if (FAGMGGJEEDO.HNBAJOBBJHJ.Length != 0)
			{
				HNBAJOBBJHJ = FAGMGGJEEDO.HNBAJOBBJHJ;
			}
			CPONCBEKFNM.Add(FAGMGGJEEDO.CPONCBEKFNM);
			KIHCMJHPDLK.Add(FAGMGGJEEDO.KIHCMJHPDLK);
			if (FAGMGGJEEDO.LAFAKKGLMGN != 0)
			{
				LAFAKKGLMGN = FAGMGGJEEDO.LAFAKKGLMGN;
			}
		}
	}
}
