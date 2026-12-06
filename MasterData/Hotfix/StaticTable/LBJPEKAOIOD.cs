using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LBJPEKAOIOD : FNJFJGIKAEC, IMessage<LBJPEKAOIOD>, IMessage, IEquatable<LBJPEKAOIOD>, IDeepCloneable<LBJPEKAOIOD>
{
	private static readonly MessageParser<LBJPEKAOIOD> MMNJJHHIGGP = new MessageParser<LBJPEKAOIOD>(() => new LBJPEKAOIOD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDLNFFFDHBK = 2;

	private JPKBLHJDOAI AIPGIEMLEJM;

	public const int IDKDPFGJBLE = 3;

	private JPKBLHJDOAI JDCBNHBGBBD;

	[DebuggerNonUserCode]
	public static MessageParser<LBJPEKAOIOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleTextReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI OFOPKCABMPJ
	{
		get
		{
			return AIPGIEMLEJM;
		}
		set
		{
			AIPGIEMLEJM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BJKDKKNAFHC
	{
		get
		{
			return JDCBNHBGBBD;
		}
		set
		{
			JDCBNHBGBBD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI BJCDJCJFPNF => OFOPKCABMPJ;

	public JPKBLHJDOAI DINPPPAHJCF => BJKDKKNAFHC;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AIPGIEMLEJM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OFOPKCABMPJ);
		}
		if (JDCBNHBGBBD != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BJKDKKNAFHC);
		}
	}

	[DebuggerNonUserCode]
	public LBJPEKAOIOD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBJPEKAOIOD);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(LBJPEKAOIOD FAGMGGJEEDO)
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
		if (!object.Equals(OFOPKCABMPJ, FAGMGGJEEDO.OFOPKCABMPJ))
		{
			return false;
		}
		if (!object.Equals(BJKDKKNAFHC, FAGMGGJEEDO.BJKDKKNAFHC))
		{
			return false;
		}
		return true;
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
				if (AIPGIEMLEJM == null)
				{
					AIPGIEMLEJM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AIPGIEMLEJM);
				break;
			case 26u:
				if (JDCBNHBGBBD == null)
				{
					JDCBNHBGBBD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JDCBNHBGBBD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LBJPEKAOIOD Clone()
	{
		return new LBJPEKAOIOD(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AIPGIEMLEJM != null)
		{
			num ^= OFOPKCABMPJ.GetHashCode();
		}
		if (JDCBNHBGBBD != null)
		{
			num ^= BJKDKKNAFHC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LBJPEKAOIOD(LBJPEKAOIOD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OFOPKCABMPJ = ((FAGMGGJEEDO.AIPGIEMLEJM != null) ? FAGMGGJEEDO.OFOPKCABMPJ.Clone() : null);
		BJKDKKNAFHC = ((FAGMGGJEEDO.JDCBNHBGBBD != null) ? FAGMGGJEEDO.BJKDKKNAFHC.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AIPGIEMLEJM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OFOPKCABMPJ);
		}
		if (JDCBNHBGBBD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BJKDKKNAFHC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LBJPEKAOIOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.AIPGIEMLEJM != null)
		{
			if (AIPGIEMLEJM == null)
			{
				AIPGIEMLEJM = new JPKBLHJDOAI();
			}
			OFOPKCABMPJ.MergeFrom(FAGMGGJEEDO.OFOPKCABMPJ);
		}
		if (FAGMGGJEEDO.JDCBNHBGBBD != null)
		{
			if (JDCBNHBGBBD == null)
			{
				JDCBNHBGBBD = new JPKBLHJDOAI();
			}
			BJKDKKNAFHC.MergeFrom(FAGMGGJEEDO.BJKDKKNAFHC);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
