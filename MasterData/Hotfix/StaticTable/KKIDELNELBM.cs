using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KKIDELNELBM : FNJFJGIKAEC, IMessage<KKIDELNELBM>, IMessage, IEquatable<KKIDELNELBM>, IDeepCloneable<KKIDELNELBM>
{
	private static readonly MessageParser<KKIDELNELBM> MMNJJHHIGGP = new MessageParser<KKIDELNELBM>(() => new KKIDELNELBM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BHBOHDCNJKF = 2;

	private uint BNLCALBPALD;

	[DebuggerNonUserCode]
	public static MessageParser<KKIDELNELBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsIobjTypeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ENDLCOLOBBJ
	{
		get
		{
			return BNLCALBPALD;
		}
		set
		{
			BNLCALBPALD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HOBCJMLODFI => ENDLCOLOBBJ;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ENDLCOLOBBJ != 0)
		{
			num ^= ENDLCOLOBBJ.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				ENDLCOLOBBJ = NJLELAOLJLP.ReadUInt32();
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
		if (ENDLCOLOBBJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENDLCOLOBBJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KKIDELNELBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ENDLCOLOBBJ != 0)
			{
				ENDLCOLOBBJ = FAGMGGJEEDO.ENDLCOLOBBJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KKIDELNELBM FAGMGGJEEDO)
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
		if (ENDLCOLOBBJ != FAGMGGJEEDO.ENDLCOLOBBJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ENDLCOLOBBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ENDLCOLOBBJ);
		}
	}

	[DebuggerNonUserCode]
	public KKIDELNELBM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKIDELNELBM);
	}

	[DebuggerNonUserCode]
	public KKIDELNELBM(KKIDELNELBM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BNLCALBPALD = FAGMGGJEEDO.BNLCALBPALD;
	}

	[DebuggerNonUserCode]
	public KKIDELNELBM Clone()
	{
		return new KKIDELNELBM(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
