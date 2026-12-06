using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LDEKHMNHICJ : FNJFJGIKAEC, IMessage<LDEKHMNHICJ>, IMessage, IEquatable<LDEKHMNHICJ>, IDeepCloneable<LDEKHMNHICJ>
{
	private static readonly MessageParser<LDEKHMNHICJ> MMNJJHHIGGP = new MessageParser<LDEKHMNHICJ>(() => new LDEKHMNHICJ());

	public const int CJAIDBBKJLF = 1;

	private uint DILGNLDHIAD;

	public const int OBIJNEEFBCA = 2;

	private uint JOOMKMPGJND;

	public const int OMCECJLKAKA = 3;

	private uint AOJEBELKCGG;

	public const int MJOJOCCODOF = 4;

	private uint OKCIGEFNANL;

	public const int AOFIDJBGCDJ = 5;

	private JPKBLHJDOAI COAEIKIPPHC;

	[DebuggerNonUserCode]
	public static MessageParser<LDEKHMNHICJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PazzleStageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ADOJIOMJMAD
	{
		get
		{
			return DILGNLDHIAD;
		}
		set
		{
			DILGNLDHIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KLOAHFAOKCP
	{
		get
		{
			return AOJEBELKCGG;
		}
		set
		{
			AOJEBELKCGG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OBAJFLIOIOL
	{
		get
		{
			return COAEIKIPPHC;
		}
		set
		{
			COAEIKIPPHC = value;
		}
	}

	public uint DHKHKODMHFB => ADOJIOMJMAD;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	public uint ALIEKLKFKJL => KLOAHFAOKCP;

	public uint FGFDEEDIBAO => MKFKIGOPDGB;

	public JPKBLHJDOAI NAHDCIPLDHF => OBAJFLIOIOL;

	[DebuggerNonUserCode]
	public LDEKHMNHICJ Clone()
	{
		return new LDEKHMNHICJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ADOJIOMJMAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ADOJIOMJMAD);
		}
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
		if (KLOAHFAOKCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KLOAHFAOKCP);
		}
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		if (COAEIKIPPHC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(OBAJFLIOIOL);
		}
	}

	public override long GetID()
	{
		return ADOJIOMJMAD;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LDEKHMNHICJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ADOJIOMJMAD != FAGMGGJEEDO.ADOJIOMJMAD)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (KLOAHFAOKCP != FAGMGGJEEDO.KLOAHFAOKCP)
		{
			return false;
		}
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
		{
			return false;
		}
		if (!object.Equals(OBAJFLIOIOL, FAGMGGJEEDO.OBAJFLIOIOL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LDEKHMNHICJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ADOJIOMJMAD != 0)
		{
			ADOJIOMJMAD = FAGMGGJEEDO.ADOJIOMJMAD;
		}
		if (FAGMGGJEEDO.EAFGFACGJOP != 0)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		if (FAGMGGJEEDO.KLOAHFAOKCP != 0)
		{
			KLOAHFAOKCP = FAGMGGJEEDO.KLOAHFAOKCP;
		}
		if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
		{
			MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
		}
		if (FAGMGGJEEDO.COAEIKIPPHC != null)
		{
			if (COAEIKIPPHC == null)
			{
				COAEIKIPPHC = new JPKBLHJDOAI();
			}
			OBAJFLIOIOL.MergeFrom(FAGMGGJEEDO.OBAJFLIOIOL);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDEKHMNHICJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ADOJIOMJMAD != 0)
		{
			num ^= ADOJIOMJMAD.GetHashCode();
		}
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (KLOAHFAOKCP != 0)
		{
			num ^= KLOAHFAOKCP.GetHashCode();
		}
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (COAEIKIPPHC != null)
		{
			num ^= OBAJFLIOIOL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LDEKHMNHICJ()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ADOJIOMJMAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ADOJIOMJMAD);
		}
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
		}
		if (KLOAHFAOKCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLOAHFAOKCP);
		}
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		if (COAEIKIPPHC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OBAJFLIOIOL);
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
				ADOJIOMJMAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KLOAHFAOKCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (COAEIKIPPHC == null)
				{
					COAEIKIPPHC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(COAEIKIPPHC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LDEKHMNHICJ(LDEKHMNHICJ FAGMGGJEEDO)
		: this()
	{
		DILGNLDHIAD = FAGMGGJEEDO.DILGNLDHIAD;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		AOJEBELKCGG = FAGMGGJEEDO.AOJEBELKCGG;
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		OBAJFLIOIOL = ((FAGMGGJEEDO.COAEIKIPPHC != null) ? FAGMGGJEEDO.OBAJFLIOIOL.Clone() : null);
	}
}
