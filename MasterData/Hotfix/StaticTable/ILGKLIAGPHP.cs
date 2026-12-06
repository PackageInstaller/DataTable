using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ILGKLIAGPHP : FNJFJGIKAEC, IMessage<ILGKLIAGPHP>, IMessage, IEquatable<ILGKLIAGPHP>, IDeepCloneable<ILGKLIAGPHP>
{
	private static readonly MessageParser<ILGKLIAGPHP> MMNJJHHIGGP = new MessageParser<ILGKLIAGPHP>(() => new ILGKLIAGPHP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int HKKKCBGPEBO = 3;

	private uint FEJJBALAEIF;

	public const int NOMLOFEHAPB = 4;

	private static readonly FieldCodec<uint> MLOEBJBENAD = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> FHNHJIAGHHC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ILGKLIAGPHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunWeaponTipsReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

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
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HOHEFNPLCLH => FHNHJIAGHHC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public RepeatedField<uint> CHNGIMPJNKH => HOHEFNPLCLH;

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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				FHNHJIAGHHC.AddEntriesFrom(NJLELAOLJLP, MLOEBJBENAD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ILGKLIAGPHP(ILGKLIAGPHP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		FHNHJIAGHHC.WriteTo(PIDKCNDGKEF, MLOEBJBENAD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILGKLIAGPHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
			{
				GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
			}
			FHNHJIAGHHC.Add(FAGMGGJEEDO.FHNHJIAGHHC);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILGKLIAGPHP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		return num + FHNHJIAGHHC.CalculateSize(MLOEBJBENAD);
	}

	[DebuggerNonUserCode]
	public ILGKLIAGPHP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ILGKLIAGPHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (!FHNHJIAGHHC.Equals(FAGMGGJEEDO.FHNHJIAGHHC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ILGKLIAGPHP Clone()
	{
		return new ILGKLIAGPHP(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		return num ^ FHNHJIAGHHC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
