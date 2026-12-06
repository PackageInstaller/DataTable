using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JOMBMPDFMEN : FNJFJGIKAEC, IMessage<JOMBMPDFMEN>, IMessage, IEquatable<JOMBMPDFMEN>, IDeepCloneable<JOMBMPDFMEN>
{
	private static readonly MessageParser<JOMBMPDFMEN> MMNJJHHIGGP = new MessageParser<JOMBMPDFMEN>(() => new JOMBMPDFMEN());

	public const int FLJFBAMIOAL = 1;

	private uint LCNNLAHCKDP;

	public const int JCPFIHABGJF = 2;

	private uint EBCFFIJJPBG;

	public const int JECGMLODOON = 3;

	private string IELLGLNBKIM = "";

	[DebuggerNonUserCode]
	public static MessageParser<JOMBMPDFMEN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CardConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HNCNAKNBDGO
	{
		get
		{
			return LCNNLAHCKDP;
		}
		set
		{
			LCNNLAHCKDP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	public string NHNNHGGCOIP
	{
		get
		{
			return IELLGLNBKIM;
		}
		set
		{
			IELLGLNBKIM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint MOALNNHNMHN => HNCNAKNBDGO;

	public uint PLBJLNMMDCI => FMGBEOFMIDM;

	public string PLPDBPGKNLH => NHNNHGGCOIP;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HNCNAKNBDGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HNCNAKNBDGO);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		if (NHNNHGGCOIP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NHNNHGGCOIP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(JOMBMPDFMEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HNCNAKNBDGO != FAGMGGJEEDO.HNCNAKNBDGO)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (NHNNHGGCOIP != FAGMGGJEEDO.NHNNHGGCOIP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HNCNAKNBDGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HNCNAKNBDGO);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		if (NHNNHGGCOIP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NHNNHGGCOIP);
		}
	}

	public override long GetID()
	{
		return HNCNAKNBDGO;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JOMBMPDFMEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HNCNAKNBDGO != 0)
			{
				HNCNAKNBDGO = FAGMGGJEEDO.HNCNAKNBDGO;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			if (FAGMGGJEEDO.NHNNHGGCOIP.Length != 0)
			{
				NHNNHGGCOIP = FAGMGGJEEDO.NHNNHGGCOIP;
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
				HNCNAKNBDGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NHNNHGGCOIP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JOMBMPDFMEN Clone()
	{
		return new JOMBMPDFMEN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOMBMPDFMEN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HNCNAKNBDGO != 0)
		{
			num ^= HNCNAKNBDGO.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (NHNNHGGCOIP.Length != 0)
		{
			num ^= NHNNHGGCOIP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JOMBMPDFMEN(JOMBMPDFMEN FAGMGGJEEDO)
		: this()
	{
		LCNNLAHCKDP = FAGMGGJEEDO.LCNNLAHCKDP;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		IELLGLNBKIM = FAGMGGJEEDO.IELLGLNBKIM;
	}

	[DebuggerNonUserCode]
	public JOMBMPDFMEN()
	{
	}
}
