using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NLMANLJLMCM : FNJFJGIKAEC, IMessage<NLMANLJLMCM>, IMessage, IEquatable<NLMANLJLMCM>, IDeepCloneable<NLMANLJLMCM>
{
	private static readonly MessageParser<NLMANLJLMCM> MMNJJHHIGGP = new MessageParser<NLMANLJLMCM>(() => new NLMANLJLMCM());

	public const int OJKJICMFCAN = 1;

	private uint KAPGPGMAAPL;

	public const int JJPCGMOCPEN = 2;

	private string HHBILMIFPBH = "";

	[DebuggerNonUserCode]
	public static MessageParser<NLMANLJLMCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeMapDetailReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MIABIJBFLBE
	{
		get
		{
			return KAPGPGMAAPL;
		}
		set
		{
			KAPGPGMAAPL = value;
		}
	}

	[DebuggerNonUserCode]
	public string PPGDKONNEKJ
	{
		get
		{
			return HHBILMIFPBH;
		}
		set
		{
			HHBILMIFPBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint HODONNEBPND => MIABIJBFLBE;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MIABIJBFLBE != 0)
		{
			num ^= MIABIJBFLBE.GetHashCode();
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MIABIJBFLBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIABIJBFLBE);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLMANLJLMCM);
	}

	[DebuggerNonUserCode]
	public NLMANLJLMCM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLMANLJLMCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MIABIJBFLBE != 0)
			{
				MIABIJBFLBE = FAGMGGJEEDO.MIABIJBFLBE;
			}
			if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
			{
				PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NLMANLJLMCM(NLMANLJLMCM FAGMGGJEEDO)
		: this()
	{
		KAPGPGMAAPL = FAGMGGJEEDO.KAPGPGMAAPL;
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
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
				MIABIJBFLBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MIABIJBFLBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MIABIJBFLBE);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
		}
	}

	public override long GetID()
	{
		return MIABIJBFLBE;
	}

	[DebuggerNonUserCode]
	public NLMANLJLMCM Clone()
	{
		return new NLMANLJLMCM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NLMANLJLMCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MIABIJBFLBE != FAGMGGJEEDO.MIABIJBFLBE)
		{
			return false;
		}
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		return true;
	}
}
