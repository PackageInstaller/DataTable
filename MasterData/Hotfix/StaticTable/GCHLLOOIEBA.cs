using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GCHLLOOIEBA : FNJFJGIKAEC, IMessage<GCHLLOOIEBA>, IMessage, IEquatable<GCHLLOOIEBA>, IDeepCloneable<GCHLLOOIEBA>
{
	private static readonly MessageParser<GCHLLOOIEBA> MMNJJHHIGGP = new MessageParser<GCHLLOOIEBA>(() => new GCHLLOOIEBA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DECGGIIJIKP = 2;

	private uint MOPJNFMDPEG;

	public const int FBMELGGHDHA = 3;

	private uint FLFOEKPLICD;

	public const int OKMLHDAHKMB = 4;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GCHLLOOIEBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaClothesRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IHFKPKKOAGP
	{
		get
		{
			return MOPJNFMDPEG;
		}
		set
		{
			MOPJNFMDPEG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLOJGEPEHHL
	{
		get
		{
			return FLFOEKPLICD;
		}
		set
		{
			FLFOEKPLICD = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ALGILLNAJGE => IHFKPKKOAGP;

	public uint CCFNJIAIHMB => PLOJGEPEHHL;

	public MapField<uint, uint> MJBEIBBKNIN => CDLGLPAMBLK;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IHFKPKKOAGP != 0)
		{
			num ^= IHFKPKKOAGP.GetHashCode();
		}
		if (PLOJGEPEHHL != 0)
		{
			num ^= PLOJGEPEHHL.GetHashCode();
		}
		return num ^ CDLGLPAMBLK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GCHLLOOIEBA Clone()
	{
		return new GCHLLOOIEBA(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GCHLLOOIEBA()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IHFKPKKOAGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHFKPKKOAGP);
		}
		if (PLOJGEPEHHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
		}
		return num + NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IHFKPKKOAGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IHFKPKKOAGP);
		}
		if (PLOJGEPEHHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
		}
		NGCHFKAFNBN.WriteTo(PIDKCNDGKEF, JEHNMJICHEL);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCHLLOOIEBA);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IHFKPKKOAGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NGCHFKAFNBN.AddEntriesFrom(NJLELAOLJLP, JEHNMJICHEL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GCHLLOOIEBA(GCHLLOOIEBA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOPJNFMDPEG = FAGMGGJEEDO.MOPJNFMDPEG;
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(GCHLLOOIEBA FAGMGGJEEDO)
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
		if (IHFKPKKOAGP != FAGMGGJEEDO.IHFKPKKOAGP)
		{
			return false;
		}
		if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCHLLOOIEBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IHFKPKKOAGP != 0)
			{
				IHFKPKKOAGP = FAGMGGJEEDO.IHFKPKKOAGP;
			}
			if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
			{
				PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
			}
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
		}
	}
}
