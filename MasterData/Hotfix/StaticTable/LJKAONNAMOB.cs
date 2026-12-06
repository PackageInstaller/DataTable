using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LJKAONNAMOB : FNJFJGIKAEC, IMessage<LJKAONNAMOB>, IMessage, IEquatable<LJKAONNAMOB>, IDeepCloneable<LJKAONNAMOB>
{
	private static readonly MessageParser<LJKAONNAMOB> MMNJJHHIGGP = new MessageParser<LJKAONNAMOB>(() => new LJKAONNAMOB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HIKHBDAEHBC = 2;

	private JPKBLHJDOAI EEMFJGEEEHA;

	[DebuggerNonUserCode]
	public static MessageParser<LJKAONNAMOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HintReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI EIMFKKINHMG
	{
		get
		{
			return EEMFJGEEEHA;
		}
		set
		{
			EEMFJGEEEHA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI NHIJNFCHPLL => EIMFKKINHMG;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EEMFJGEEEHA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EIMFKKINHMG);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EEMFJGEEEHA != null)
		{
			num ^= EIMFKKINHMG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJKAONNAMOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EEMFJGEEEHA != null)
		{
			if (EEMFJGEEEHA == null)
			{
				EEMFJGEEEHA = new JPKBLHJDOAI();
			}
			EIMFKKINHMG.MergeFrom(FAGMGGJEEDO.EIMFKKINHMG);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LJKAONNAMOB(LJKAONNAMOB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EIMFKKINHMG = ((FAGMGGJEEDO.EEMFJGEEEHA != null) ? FAGMGGJEEDO.EIMFKKINHMG.Clone() : null);
	}

	[DebuggerNonUserCode]
	public LJKAONNAMOB Clone()
	{
		return new LJKAONNAMOB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EEMFJGEEEHA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EIMFKKINHMG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LJKAONNAMOB FAGMGGJEEDO)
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
		if (!object.Equals(EIMFKKINHMG, FAGMGGJEEDO.EIMFKKINHMG))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LJKAONNAMOB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJKAONNAMOB);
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
			case 18u:
				if (EEMFJGEEEHA == null)
				{
					EEMFJGEEEHA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EEMFJGEEEHA);
				break;
			}
		}
	}
}
