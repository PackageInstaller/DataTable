using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OAPANLGLCNK : FNJFJGIKAEC, IMessage<OAPANLGLCNK>, IMessage, IEquatable<OAPANLGLCNK>, IDeepCloneable<OAPANLGLCNK>
{
	private static readonly MessageParser<OAPANLGLCNK> MMNJJHHIGGP = new MessageParser<OAPANLGLCNK>(() => new OAPANLGLCNK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MMCAPMGKCOO = 2;

	private JPKBLHJDOAI PHDKBGBGMAP;

	[DebuggerNonUserCode]
	public static MessageParser<OAPANLGLCNK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookFilterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI ALODDBLOHII
	{
		get
		{
			return PHDKBGBGMAP;
		}
		set
		{
			PHDKBGBGMAP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI MODJLNFBHEH => ALODDBLOHII;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PHDKBGBGMAP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ALODDBLOHII);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OAPANLGLCNK(OAPANLGLCNK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ALODDBLOHII = ((FAGMGGJEEDO.PHDKBGBGMAP != null) ? FAGMGGJEEDO.ALODDBLOHII.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PHDKBGBGMAP != null)
		{
			num ^= ALODDBLOHII.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PHDKBGBGMAP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ALODDBLOHII);
		}
	}

	[DebuggerNonUserCode]
	public OAPANLGLCNK Clone()
	{
		return new OAPANLGLCNK(this);
	}

	[DebuggerNonUserCode]
	public OAPANLGLCNK()
	{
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
				if (PHDKBGBGMAP == null)
				{
					PHDKBGBGMAP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PHDKBGBGMAP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OAPANLGLCNK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OAPANLGLCNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.PHDKBGBGMAP != null)
		{
			if (PHDKBGBGMAP == null)
			{
				PHDKBGBGMAP = new JPKBLHJDOAI();
			}
			ALODDBLOHII.MergeFrom(FAGMGGJEEDO.ALODDBLOHII);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OAPANLGLCNK FAGMGGJEEDO)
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
		if (!object.Equals(ALODDBLOHII, FAGMGGJEEDO.ALODDBLOHII))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
