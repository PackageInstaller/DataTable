using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IACEPOAHJEE : FNJFJGIKAEC, IMessage<IACEPOAHJEE>, IMessage, IEquatable<IACEPOAHJEE>, IDeepCloneable<IACEPOAHJEE>
{
	private static readonly MessageParser<IACEPOAHJEE> MMNJJHHIGGP = new MessageParser<IACEPOAHJEE>(() => new IACEPOAHJEE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PFKCANIBGNM = 2;

	private uint FOFOMGHPCLP;

	public const int PGCNMBBJEFP = 3;

	private JHCFGJPMEPJ KKEADMGOILI;

	public const int EADHJHKICLO = 4;

	private static readonly MapField<uint, uint>.Codec KMDPBGGGCBP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> OGPAOPJNIPJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IACEPOAHJEE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventNewSystemMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OPDLOFANENP
	{
		get
		{
			return FOFOMGHPCLP;
		}
		set
		{
			FOFOMGHPCLP = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ FHEFJNDMJKF
	{
		get
		{
			return KKEADMGOILI;
		}
		set
		{
			KKEADMGOILI = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> ADIPMFNHLIE => OGPAOPJNIPJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HMDIKCIHKDD => OPDLOFANENP;

	public JHCFGJPMEPJ GBIJNHPMAPA => FHEFJNDMJKF;

	public MapField<uint, uint> ENKHLACFLGD => ADIPMFNHLIE;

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
				OPDLOFANENP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (KKEADMGOILI == null)
				{
					KKEADMGOILI = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(KKEADMGOILI);
				break;
			case 34u:
				OGPAOPJNIPJ.AddEntriesFrom(NJLELAOLJLP, KMDPBGGGCBP);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IACEPOAHJEE(IACEPOAHJEE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FOFOMGHPCLP = FAGMGGJEEDO.FOFOMGHPCLP;
		FHEFJNDMJKF = ((FAGMGGJEEDO.KKEADMGOILI != null) ? FAGMGGJEEDO.FHEFJNDMJKF.Clone() : null);
		OGPAOPJNIPJ = FAGMGGJEEDO.OGPAOPJNIPJ.Clone();
	}

	[DebuggerNonUserCode]
	public IACEPOAHJEE Clone()
	{
		return new IACEPOAHJEE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IACEPOAHJEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OPDLOFANENP != 0)
		{
			OPDLOFANENP = FAGMGGJEEDO.OPDLOFANENP;
		}
		if (FAGMGGJEEDO.KKEADMGOILI != null)
		{
			if (KKEADMGOILI == null)
			{
				KKEADMGOILI = new JHCFGJPMEPJ();
			}
			FHEFJNDMJKF.MergeFrom(FAGMGGJEEDO.FHEFJNDMJKF);
		}
		OGPAOPJNIPJ.Add(FAGMGGJEEDO.OGPAOPJNIPJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OPDLOFANENP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPDLOFANENP);
		}
		if (KKEADMGOILI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FHEFJNDMJKF);
		}
		return num + OGPAOPJNIPJ.CalculateSize(KMDPBGGGCBP);
	}

	[DebuggerNonUserCode]
	public bool Equals(IACEPOAHJEE FAGMGGJEEDO)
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
		if (OPDLOFANENP != FAGMGGJEEDO.OPDLOFANENP)
		{
			return false;
		}
		if (!object.Equals(FHEFJNDMJKF, FAGMGGJEEDO.FHEFJNDMJKF))
		{
			return false;
		}
		if (!ADIPMFNHLIE.Equals(FAGMGGJEEDO.ADIPMFNHLIE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IACEPOAHJEE);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OPDLOFANENP != 0)
		{
			num ^= OPDLOFANENP.GetHashCode();
		}
		if (KKEADMGOILI != null)
		{
			num ^= FHEFJNDMJKF.GetHashCode();
		}
		return num ^ ADIPMFNHLIE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IACEPOAHJEE()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OPDLOFANENP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OPDLOFANENP);
		}
		if (KKEADMGOILI != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FHEFJNDMJKF);
		}
		OGPAOPJNIPJ.WriteTo(PIDKCNDGKEF, KMDPBGGGCBP);
	}
}
