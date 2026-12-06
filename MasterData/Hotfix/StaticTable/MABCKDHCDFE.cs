using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MABCKDHCDFE : FNJFJGIKAEC, IMessage<MABCKDHCDFE>, IMessage, IEquatable<MABCKDHCDFE>, IDeepCloneable<MABCKDHCDFE>
{
	private static readonly MessageParser<MABCKDHCDFE> MMNJJHHIGGP = new MessageParser<MABCKDHCDFE>(() => new MABCKDHCDFE());

	public const int JLPJOKNDOPL = 1;

	private uint OMAJMNCHCPC;

	public const int IIKDCPLJFHG = 2;

	private JPKBLHJDOAI ILBHMMKKOAE;

	[DebuggerNonUserCode]
	public static MessageParser<MABCKDHCDFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSettingTitleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ONDJFLLNLHM
	{
		get
		{
			return OMAJMNCHCPC;
		}
		set
		{
			OMAJMNCHCPC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JOMCOELLJGI
	{
		get
		{
			return ILBHMMKKOAE;
		}
		set
		{
			ILBHMMKKOAE = value;
		}
	}

	public uint LELJHKCGHAA => ONDJFLLNLHM;

	public JPKBLHJDOAI HJDPILCKJMM => JOMCOELLJGI;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ONDJFLLNLHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ONDJFLLNLHM);
		}
		if (ILBHMMKKOAE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JOMCOELLJGI);
		}
	}

	public override long GetID()
	{
		return ONDJFLLNLHM;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ONDJFLLNLHM != 0)
		{
			num ^= ONDJFLLNLHM.GetHashCode();
		}
		if (ILBHMMKKOAE != null)
		{
			num ^= JOMCOELLJGI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MABCKDHCDFE);
	}

	[DebuggerNonUserCode]
	public MABCKDHCDFE(MABCKDHCDFE FAGMGGJEEDO)
		: this()
	{
		OMAJMNCHCPC = FAGMGGJEEDO.OMAJMNCHCPC;
		JOMCOELLJGI = ((FAGMGGJEEDO.ILBHMMKKOAE != null) ? FAGMGGJEEDO.JOMCOELLJGI.Clone() : null);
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
				ONDJFLLNLHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (ILBHMMKKOAE == null)
				{
					ILBHMMKKOAE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ILBHMMKKOAE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MABCKDHCDFE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MABCKDHCDFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ONDJFLLNLHM != FAGMGGJEEDO.ONDJFLLNLHM)
		{
			return false;
		}
		if (!object.Equals(JOMCOELLJGI, FAGMGGJEEDO.JOMCOELLJGI))
		{
			return false;
		}
		return true;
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
		if (ONDJFLLNLHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONDJFLLNLHM);
		}
		if (ILBHMMKKOAE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JOMCOELLJGI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MABCKDHCDFE Clone()
	{
		return new MABCKDHCDFE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MABCKDHCDFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ONDJFLLNLHM != 0)
		{
			ONDJFLLNLHM = FAGMGGJEEDO.ONDJFLLNLHM;
		}
		if (FAGMGGJEEDO.ILBHMMKKOAE != null)
		{
			if (ILBHMMKKOAE == null)
			{
				ILBHMMKKOAE = new JPKBLHJDOAI();
			}
			JOMCOELLJGI.MergeFrom(FAGMGGJEEDO.JOMCOELLJGI);
		}
	}
}
