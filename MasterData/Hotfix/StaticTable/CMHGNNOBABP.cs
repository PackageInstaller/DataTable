using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CMHGNNOBABP : FNJFJGIKAEC, IMessage<CMHGNNOBABP>, IMessage, IEquatable<CMHGNNOBABP>, IDeepCloneable<CMHGNNOBABP>
{
	private static readonly MessageParser<CMHGNNOBABP> MMNJJHHIGGP = new MessageParser<CMHGNNOBABP>(() => new CMHGNNOBABP());

	public const int NIIONJHDINK = 1;

	private uint PAKHBKBAFBN;

	public const int APPBKACHGME = 2;

	private string ELEOMOJGHCM = "";

	[DebuggerNonUserCode]
	public static MessageParser<CMHGNNOBABP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PartsResourceReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HLENHFPIGJE
	{
		get
		{
			return PAKHBKBAFBN;
		}
		set
		{
			PAKHBKBAFBN = value;
		}
	}

	[DebuggerNonUserCode]
	public string KIGDECNBDCI
	{
		get
		{
			return ELEOMOJGHCM;
		}
		set
		{
			ELEOMOJGHCM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint LMCOACNPLMM => HLENHFPIGJE;

	public string OFPNKNNLKLM => KIGDECNBDCI;

	[DebuggerNonUserCode]
	public CMHGNNOBABP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HLENHFPIGJE != 0)
		{
			num ^= HLENHFPIGJE.GetHashCode();
		}
		if (KIGDECNBDCI.Length != 0)
		{
			num ^= KIGDECNBDCI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(CMHGNNOBABP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HLENHFPIGJE != FAGMGGJEEDO.HLENHFPIGJE)
		{
			return false;
		}
		if (KIGDECNBDCI != FAGMGGJEEDO.KIGDECNBDCI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMHGNNOBABP);
	}

	[DebuggerNonUserCode]
	public CMHGNNOBABP(CMHGNNOBABP FAGMGGJEEDO)
		: this()
	{
		PAKHBKBAFBN = FAGMGGJEEDO.PAKHBKBAFBN;
		ELEOMOJGHCM = FAGMGGJEEDO.ELEOMOJGHCM;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CMHGNNOBABP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HLENHFPIGJE != 0)
			{
				HLENHFPIGJE = FAGMGGJEEDO.HLENHFPIGJE;
			}
			if (FAGMGGJEEDO.KIGDECNBDCI.Length != 0)
			{
				KIGDECNBDCI = FAGMGGJEEDO.KIGDECNBDCI;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HLENHFPIGJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLENHFPIGJE);
		}
		if (KIGDECNBDCI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KIGDECNBDCI);
		}
		return num;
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
				HLENHFPIGJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				KIGDECNBDCI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return HLENHFPIGJE;
	}

	[DebuggerNonUserCode]
	public CMHGNNOBABP Clone()
	{
		return new CMHGNNOBABP(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HLENHFPIGJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HLENHFPIGJE);
		}
		if (KIGDECNBDCI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(KIGDECNBDCI);
		}
	}
}
