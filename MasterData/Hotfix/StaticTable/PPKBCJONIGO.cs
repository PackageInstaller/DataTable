using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PPKBCJONIGO : FNJFJGIKAEC, IMessage<PPKBCJONIGO>, IMessage, IEquatable<PPKBCJONIGO>, IDeepCloneable<PPKBCJONIGO>
{
	private static readonly MessageParser<PPKBCJONIGO> MMNJJHHIGGP = new MessageParser<PPKBCJONIGO>(() => new PPKBCJONIGO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LAJALFJENKH = 2;

	private uint PIHDDFKBLJN;

	public const int HGDPAEDOMCG = 3;

	private uint NPLJLMHKGDE;

	public const int CILIMEJFIJD = 4;

	private static readonly FieldCodec<uint> GJMKPOMPMBP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GLIELKLMPMO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PPKBCJONIGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarResourceSequenceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EJINJNLEOFD => GLIELKLMPMO;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public RepeatedField<uint> CKGCAOMHEGM => EJINJNLEOFD;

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
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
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
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num + GLIELKLMPMO.CalculateSize(GJMKPOMPMBP);
	}

	[DebuggerNonUserCode]
	public PPKBCJONIGO(PPKBCJONIGO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPKBCJONIGO FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			GLIELKLMPMO.Add(FAGMGGJEEDO.GLIELKLMPMO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PPKBCJONIGO FAGMGGJEEDO)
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
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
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
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num ^ GLIELKLMPMO.GetHashCode();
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
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		GLIELKLMPMO.WriteTo(PIDKCNDGKEF, GJMKPOMPMBP);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPKBCJONIGO);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PPKBCJONIGO Clone()
	{
		return new PPKBCJONIGO(this);
	}

	[DebuggerNonUserCode]
	public PPKBCJONIGO()
	{
	}
}
