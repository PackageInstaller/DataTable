using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMHCFAKKJLJ : FNJFJGIKAEC, IMessage<LMHCFAKKJLJ>, IMessage, IEquatable<LMHCFAKKJLJ>, IDeepCloneable<LMHCFAKKJLJ>
{
	private static readonly MessageParser<LMHCFAKKJLJ> MMNJJHHIGGP = new MessageParser<LMHCFAKKJLJ>(() => new LMHCFAKKJLJ());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int GHAAEJBGEDN = 2;

	private static readonly FieldCodec<uint> PMMONDHHJPO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HPABMBEHPOC = new RepeatedField<uint>();

	public const int HECDNNCEFCC = 3;

	private static readonly FieldCodec<uint> DMJCDIPPLNA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ILBJCPOIPIK = new RepeatedField<uint>();

	public const int OJEEGLOPGJG = 4;

	private static readonly FieldCodec<uint> PHIBMLNKPKB = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> MLJHHAEMHJF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LMHCFAKKJLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveGiftSpecialReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> GGFECJHHDPD => HPABMBEHPOC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ADNOGONGIJL => ILBJCPOIPIK;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NDEPFDACOJN => MLJHHAEMHJF;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public RepeatedField<uint> HOJCIKPLGHJ => GGFECJHHDPD;

	public RepeatedField<uint> GPACBIMFMCC => ADNOGONGIJL;

	public RepeatedField<uint> BPKCHDAFHKF => NDEPFDACOJN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMHCFAKKJLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			HPABMBEHPOC.Add(FAGMGGJEEDO.HPABMBEHPOC);
			ILBJCPOIPIK.Add(FAGMGGJEEDO.ILBJCPOIPIK);
			MLJHHAEMHJF.Add(FAGMGGJEEDO.MLJHHAEMHJF);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		HPABMBEHPOC.WriteTo(PIDKCNDGKEF, PMMONDHHJPO);
		ILBJCPOIPIK.WriteTo(PIDKCNDGKEF, DMJCDIPPLNA);
		MLJHHAEMHJF.WriteTo(PIDKCNDGKEF, PHIBMLNKPKB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		num ^= HPABMBEHPOC.GetHashCode();
		num ^= ILBJCPOIPIK.GetHashCode();
		return num ^ MLJHHAEMHJF.GetHashCode();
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
			case 18u:
				HPABMBEHPOC.AddEntriesFrom(NJLELAOLJLP, PMMONDHHJPO);
				break;
			case 24u:
			case 26u:
				ILBJCPOIPIK.AddEntriesFrom(NJLELAOLJLP, DMJCDIPPLNA);
				break;
			case 32u:
			case 34u:
				MLJHHAEMHJF.AddEntriesFrom(NJLELAOLJLP, PHIBMLNKPKB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LMHCFAKKJLJ Clone()
	{
		return new LMHCFAKKJLJ(this);
	}

	[DebuggerNonUserCode]
	public LMHCFAKKJLJ(LMHCFAKKJLJ FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		HPABMBEHPOC = FAGMGGJEEDO.HPABMBEHPOC.Clone();
		ILBJCPOIPIK = FAGMGGJEEDO.ILBJCPOIPIK.Clone();
		MLJHHAEMHJF = FAGMGGJEEDO.MLJHHAEMHJF.Clone();
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public bool Equals(LMHCFAKKJLJ FAGMGGJEEDO)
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
		if (!HPABMBEHPOC.Equals(FAGMGGJEEDO.HPABMBEHPOC))
		{
			return false;
		}
		if (!ILBJCPOIPIK.Equals(FAGMGGJEEDO.ILBJCPOIPIK))
		{
			return false;
		}
		if (!MLJHHAEMHJF.Equals(FAGMGGJEEDO.MLJHHAEMHJF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		num += HPABMBEHPOC.CalculateSize(PMMONDHHJPO);
		num += ILBJCPOIPIK.CalculateSize(DMJCDIPPLNA);
		return num + MLJHHAEMHJF.CalculateSize(PHIBMLNKPKB);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMHCFAKKJLJ);
	}

	[DebuggerNonUserCode]
	public LMHCFAKKJLJ()
	{
	}
}
