using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NPNFJKLMKJD : FNJFJGIKAEC, IMessage<NPNFJKLMKJD>, IMessage, IEquatable<NPNFJKLMKJD>, IDeepCloneable<NPNFJKLMKJD>
{
	private static readonly MessageParser<NPNFJKLMKJD> MMNJJHHIGGP = new MessageParser<NPNFJKLMKJD>(() => new NPNFJKLMKJD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LAJALFJENKH = 2;

	private uint PIHDDFKBLJN;

	public const int CILIMEJFIJD = 3;

	private static readonly FieldCodec<uint> GJMKPOMPMBP = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GLIELKLMPMO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NPNFJKLMKJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarMonsterSequenceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> EJINJNLEOFD => GLIELKLMPMO;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public RepeatedField<uint> CKGCAOMHEGM => EJINJNLEOFD;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		return num ^ GLIELKLMPMO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NPNFJKLMKJD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPNFJKLMKJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			GLIELKLMPMO.Add(FAGMGGJEEDO.GLIELKLMPMO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NPNFJKLMKJD FAGMGGJEEDO)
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
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (!GLIELKLMPMO.Equals(FAGMGGJEEDO.GLIELKLMPMO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NPNFJKLMKJD Clone()
	{
		return new NPNFJKLMKJD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		GLIELKLMPMO.WriteTo(PIDKCNDGKEF, GJMKPOMPMBP);
	}

	[DebuggerNonUserCode]
	public NPNFJKLMKJD(NPNFJKLMKJD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO.Clone();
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
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				GLIELKLMPMO.AddEntriesFrom(NJLELAOLJLP, GJMKPOMPMBP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		return num + GLIELKLMPMO.CalculateSize(GJMKPOMPMBP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPNFJKLMKJD);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
