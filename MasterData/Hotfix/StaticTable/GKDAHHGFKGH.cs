using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GKDAHHGFKGH : FNJFJGIKAEC, IMessage<GKDAHHGFKGH>, IMessage, IEquatable<GKDAHHGFKGH>, IDeepCloneable<GKDAHHGFKGH>
{
	private static readonly MessageParser<GKDAHHGFKGH> MMNJJHHIGGP = new MessageParser<GKDAHHGFKGH>(() => new GKDAHHGFKGH());

	public const int GGLGHGLBKAC = 1;

	private uint HNJDMLFOINA;

	public const int BIPCGBFDEJM = 2;

	private double DCMFFHBOKEL;

	public const int BKDBIALKEHC = 3;

	private string PLFAKFAAGOP = "";

	[DebuggerNonUserCode]
	public static MessageParser<GKDAHHGFKGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MnShootConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GPILJPDEAJL
	{
		get
		{
			return HNJDMLFOINA;
		}
		set
		{
			HNJDMLFOINA = value;
		}
	}

	[DebuggerNonUserCode]
	public double GANHFJJOMAE
	{
		get
		{
			return DCMFFHBOKEL;
		}
		set
		{
			DCMFFHBOKEL = value;
		}
	}

	[DebuggerNonUserCode]
	public string JIJALAPNDAG
	{
		get
		{
			return PLFAKFAAGOP;
		}
		set
		{
			PLFAKFAAGOP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public GKDAHHGFKGH(GKDAHHGFKGH FAGMGGJEEDO)
		: this()
	{
		HNJDMLFOINA = FAGMGGJEEDO.HNJDMLFOINA;
		DCMFFHBOKEL = FAGMGGJEEDO.DCMFFHBOKEL;
		PLFAKFAAGOP = FAGMGGJEEDO.PLFAKFAAGOP;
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
		if (GPILJPDEAJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPILJPDEAJL);
		}
		if (GANHFJJOMAE != 0.0)
		{
			num += 9;
		}
		if (JIJALAPNDAG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JIJALAPNDAG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GKDAHHGFKGH Clone()
	{
		return new GKDAHHGFKGH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(GKDAHHGFKGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPILJPDEAJL != FAGMGGJEEDO.GPILJPDEAJL)
		{
			return false;
		}
		if (GANHFJJOMAE != FAGMGGJEEDO.GANHFJJOMAE)
		{
			return false;
		}
		if (JIJALAPNDAG != FAGMGGJEEDO.JIJALAPNDAG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKDAHHGFKGH);
	}

	public override long GetID()
	{
		return 0L;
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
				GPILJPDEAJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 17u:
				GANHFJJOMAE = NJLELAOLJLP.ReadDouble();
				break;
			case 26u:
				JIJALAPNDAG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GPILJPDEAJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GPILJPDEAJL);
		}
		if (GANHFJJOMAE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(17);
			PIDKCNDGKEF.WriteDouble(GANHFJJOMAE);
		}
		if (JIJALAPNDAG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JIJALAPNDAG);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKDAHHGFKGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPILJPDEAJL != 0)
			{
				GPILJPDEAJL = FAGMGGJEEDO.GPILJPDEAJL;
			}
			if (FAGMGGJEEDO.GANHFJJOMAE != 0.0)
			{
				GANHFJJOMAE = FAGMGGJEEDO.GANHFJJOMAE;
			}
			if (FAGMGGJEEDO.JIJALAPNDAG.Length != 0)
			{
				JIJALAPNDAG = FAGMGGJEEDO.JIJALAPNDAG;
			}
		}
	}

	[DebuggerNonUserCode]
	public GKDAHHGFKGH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPILJPDEAJL != 0)
		{
			num ^= GPILJPDEAJL.GetHashCode();
		}
		if (GANHFJJOMAE != 0.0)
		{
			num ^= GANHFJJOMAE.GetHashCode();
		}
		if (JIJALAPNDAG.Length != 0)
		{
			num ^= JIJALAPNDAG.GetHashCode();
		}
		return num;
	}
}
