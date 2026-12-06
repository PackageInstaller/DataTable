using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DNDDDAJPDLM : FNJFJGIKAEC, IMessage<DNDDDAJPDLM>, IMessage, IEquatable<DNDDDAJPDLM>, IDeepCloneable<DNDDDAJPDLM>
{
	private static readonly MessageParser<DNDDDAJPDLM> MMNJJHHIGGP = new MessageParser<DNDDDAJPDLM>(() => new DNDDDAJPDLM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HPFJDBMKMJL = 2;

	private string HAOLLHCHLLG = "";

	public const int EEEFBJCMPCB = 3;

	private uint BOJCFILIGOI;

	[DebuggerNonUserCode]
	public static MessageParser<DNDDDAJPDLM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneTalentPropertyTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string HDCHGNJBKCA
	{
		get
		{
			return HAOLLHCHLLG;
		}
		set
		{
			HAOLLHCHLLG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HFFLPBLGAJH
	{
		get
		{
			return BOJCFILIGOI;
		}
		set
		{
			BOJCFILIGOI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string IBMBLHCKKJI => HDCHGNJBKCA;

	public uint MDPGANMHHCE => HFFLPBLGAJH;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(DNDDDAJPDLM FAGMGGJEEDO)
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
		if (HDCHGNJBKCA != FAGMGGJEEDO.HDCHGNJBKCA)
		{
			return false;
		}
		if (HFFLPBLGAJH != FAGMGGJEEDO.HFFLPBLGAJH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DNDDDAJPDLM()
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
				HDCHGNJBKCA = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				HFFLPBLGAJH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNDDDAJPDLM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HDCHGNJBKCA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(HDCHGNJBKCA);
		}
		if (HFFLPBLGAJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HFFLPBLGAJH);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HDCHGNJBKCA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HDCHGNJBKCA);
		}
		if (HFFLPBLGAJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFFLPBLGAJH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DNDDDAJPDLM(DNDDDAJPDLM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HAOLLHCHLLG = FAGMGGJEEDO.HAOLLHCHLLG;
		BOJCFILIGOI = FAGMGGJEEDO.BOJCFILIGOI;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HDCHGNJBKCA.Length != 0)
		{
			num ^= HDCHGNJBKCA.GetHashCode();
		}
		if (HFFLPBLGAJH != 0)
		{
			num ^= HFFLPBLGAJH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DNDDDAJPDLM Clone()
	{
		return new DNDDDAJPDLM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DNDDDAJPDLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HDCHGNJBKCA.Length != 0)
			{
				HDCHGNJBKCA = FAGMGGJEEDO.HDCHGNJBKCA;
			}
			if (FAGMGGJEEDO.HFFLPBLGAJH != 0)
			{
				HFFLPBLGAJH = FAGMGGJEEDO.HFFLPBLGAJH;
			}
		}
	}
}
