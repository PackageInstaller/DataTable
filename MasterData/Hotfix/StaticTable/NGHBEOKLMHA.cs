using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NGHBEOKLMHA : FNJFJGIKAEC, IMessage<NGHBEOKLMHA>, IMessage, IEquatable<NGHBEOKLMHA>, IDeepCloneable<NGHBEOKLMHA>
{
	private static readonly MessageParser<NGHBEOKLMHA> MMNJJHHIGGP = new MessageParser<NGHBEOKLMHA>(() => new NGHBEOKLMHA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JCHKHGEABDC = 2;

	private uint GGALOPAKCEF;

	[DebuggerNonUserCode]
	public static MessageParser<NGHBEOKLMHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzBuffGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OBPIAGNABHH
	{
		get
		{
			return GGALOPAKCEF;
		}
		set
		{
			GGALOPAKCEF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PBDLEPADONJ => OBPIAGNABHH;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OBPIAGNABHH != 0)
		{
			num ^= OBPIAGNABHH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NGHBEOKLMHA Clone()
	{
		return new NGHBEOKLMHA(this);
	}

	[DebuggerNonUserCode]
	public NGHBEOKLMHA()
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
		if (OBPIAGNABHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBPIAGNABHH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGHBEOKLMHA);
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
				OBPIAGNABHH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OBPIAGNABHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBPIAGNABHH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NGHBEOKLMHA FAGMGGJEEDO)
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
		if (OBPIAGNABHH != FAGMGGJEEDO.OBPIAGNABHH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NGHBEOKLMHA(NGHBEOKLMHA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GGALOPAKCEF = FAGMGGJEEDO.GGALOPAKCEF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NGHBEOKLMHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OBPIAGNABHH != 0)
			{
				OBPIAGNABHH = FAGMGGJEEDO.OBPIAGNABHH;
			}
		}
	}
}
