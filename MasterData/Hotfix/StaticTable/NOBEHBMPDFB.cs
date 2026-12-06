using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NOBEHBMPDFB : FNJFJGIKAEC, IMessage<NOBEHBMPDFB>, IMessage, IEquatable<NOBEHBMPDFB>, IDeepCloneable<NOBEHBMPDFB>
{
	private static readonly MessageParser<NOBEHBMPDFB> MMNJJHHIGGP = new MessageParser<NOBEHBMPDFB>(() => new NOBEHBMPDFB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MLLOOEKPNOI = 2;

	private uint DDHJBBPMIEC;

	public const int LHLFNLGIOKO = 3;

	private string PDOJEGBIAOH = "";

	[DebuggerNonUserCode]
	public static MessageParser<NOBEHBMPDFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SoundRangeEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JBOIMFAFEIA
	{
		get
		{
			return DDHJBBPMIEC;
		}
		set
		{
			DDHJBBPMIEC = value;
		}
	}

	[DebuggerNonUserCode]
	public string GOGEFKFJNFP
	{
		get
		{
			return PDOJEGBIAOH;
		}
		set
		{
			PDOJEGBIAOH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NNKNAELJKJM => JBOIMFAFEIA;

	public string BGMOEJMODFF => GOGEFKFJNFP;

	[DebuggerNonUserCode]
	public NOBEHBMPDFB Clone()
	{
		return new NOBEHBMPDFB(this);
	}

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
		if (JBOIMFAFEIA != 0)
		{
			num ^= JBOIMFAFEIA.GetHashCode();
		}
		if (GOGEFKFJNFP.Length != 0)
		{
			num ^= GOGEFKFJNFP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NOBEHBMPDFB);
	}

	[DebuggerNonUserCode]
	public NOBEHBMPDFB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NOBEHBMPDFB FAGMGGJEEDO)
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
		if (JBOIMFAFEIA != FAGMGGJEEDO.JBOIMFAFEIA)
		{
			return false;
		}
		if (GOGEFKFJNFP != FAGMGGJEEDO.GOGEFKFJNFP)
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
		if (JBOIMFAFEIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JBOIMFAFEIA);
		}
		if (GOGEFKFJNFP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GOGEFKFJNFP);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NOBEHBMPDFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JBOIMFAFEIA != 0)
			{
				JBOIMFAFEIA = FAGMGGJEEDO.JBOIMFAFEIA;
			}
			if (FAGMGGJEEDO.GOGEFKFJNFP.Length != 0)
			{
				GOGEFKFJNFP = FAGMGGJEEDO.GOGEFKFJNFP;
			}
		}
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
				JBOIMFAFEIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				GOGEFKFJNFP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NOBEHBMPDFB(NOBEHBMPDFB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DDHJBBPMIEC = FAGMGGJEEDO.DDHJBBPMIEC;
		PDOJEGBIAOH = FAGMGGJEEDO.PDOJEGBIAOH;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JBOIMFAFEIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBOIMFAFEIA);
		}
		if (GOGEFKFJNFP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GOGEFKFJNFP);
		}
		return num;
	}
}
