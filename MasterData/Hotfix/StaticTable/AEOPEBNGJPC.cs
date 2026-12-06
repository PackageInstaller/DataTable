using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AEOPEBNGJPC : FNJFJGIKAEC, IMessage<AEOPEBNGJPC>, IMessage, IEquatable<AEOPEBNGJPC>, IDeepCloneable<AEOPEBNGJPC>
{
	private static readonly MessageParser<AEOPEBNGJPC> MMNJJHHIGGP = new MessageParser<AEOPEBNGJPC>(() => new AEOPEBNGJPC());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int KDONNEGFLEO = 2;

	private static readonly MapField<uint, double>.Codec APCMIJHADMM = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForDouble(17u), 18u);

	private readonly MapField<uint, double> MNCENOIPFML = new MapField<uint, double>();

	[DebuggerNonUserCode]
	public static MessageParser<AEOPEBNGJPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FightingAddsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, double> PGOKHPKADLJ => MNCENOIPFML;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public MapField<uint, double> HKIEMMNIGCH => PGOKHPKADLJ;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEOPEBNGJPC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		MNCENOIPFML.WriteTo(PIDKCNDGKEF, APCMIJHADMM);
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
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
			case 18u:
				MNCENOIPFML.AddEntriesFrom(NJLELAOLJLP, APCMIJHADMM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		return num ^ PGOKHPKADLJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AEOPEBNGJPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			MNCENOIPFML.Add(FAGMGGJEEDO.MNCENOIPFML);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		return num + MNCENOIPFML.CalculateSize(APCMIJHADMM);
	}

	[DebuggerNonUserCode]
	public AEOPEBNGJPC Clone()
	{
		return new AEOPEBNGJPC(this);
	}

	[DebuggerNonUserCode]
	public AEOPEBNGJPC()
	{
	}

	[DebuggerNonUserCode]
	public AEOPEBNGJPC(AEOPEBNGJPC FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MNCENOIPFML = FAGMGGJEEDO.MNCENOIPFML.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(AEOPEBNGJPC FAGMGGJEEDO)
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
		if (!PGOKHPKADLJ.Equals(FAGMGGJEEDO.PGOKHPKADLJ))
		{
			return false;
		}
		return true;
	}
}
