using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IKOMPCAJCHF : FNJFJGIKAEC, IMessage<IKOMPCAJCHF>, IMessage, IEquatable<IKOMPCAJCHF>, IDeepCloneable<IKOMPCAJCHF>
{
	private static readonly MessageParser<IKOMPCAJCHF> MMNJJHHIGGP = new MessageParser<IKOMPCAJCHF>(() => new IKOMPCAJCHF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NPLOJGLIMPJ = 2;

	private JPKBLHJDOAI BPBFDECJNGD;

	[DebuggerNonUserCode]
	public static MessageParser<IKOMPCAJCHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsOptionIdReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI HILHMKMPPIO
	{
		get
		{
			return BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI GMIPMGAEFIL => HILHMKMPPIO;

	[DebuggerNonUserCode]
	public IKOMPCAJCHF(IKOMPCAJCHF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HILHMKMPPIO = ((FAGMGGJEEDO.BPBFDECJNGD != null) ? FAGMGGJEEDO.HILHMKMPPIO.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BPBFDECJNGD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HILHMKMPPIO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(IKOMPCAJCHF FAGMGGJEEDO)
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
		if (!object.Equals(HILHMKMPPIO, FAGMGGJEEDO.HILHMKMPPIO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IKOMPCAJCHF Clone()
	{
		return new IKOMPCAJCHF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BPBFDECJNGD != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HILHMKMPPIO);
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
		if (BPBFDECJNGD != null)
		{
			num ^= HILHMKMPPIO.GetHashCode();
		}
		return num;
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
				if (BPBFDECJNGD == null)
				{
					BPBFDECJNGD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BPBFDECJNGD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IKOMPCAJCHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BPBFDECJNGD != null)
		{
			if (BPBFDECJNGD == null)
			{
				BPBFDECJNGD = new JPKBLHJDOAI();
			}
			HILHMKMPPIO.MergeFrom(FAGMGGJEEDO.HILHMKMPPIO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKOMPCAJCHF);
	}

	[DebuggerNonUserCode]
	public IKOMPCAJCHF()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
