using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using StaticTable;

public sealed class JPKBLHJDOAI : IMessage<JPKBLHJDOAI>, IMessage, IEquatable<JPKBLHJDOAI>, IDeepCloneable<JPKBLHJDOAI>
{
	private string NBOCFJLAGBL;

	private static readonly MessageParser<JPKBLHJDOAI> MMNJJHHIGGP = new MessageParser<JPKBLHJDOAI>(() => new JPKBLHJDOAI());

	public const int MIEOHHEGMIH = 1;

	private long NAJBBPEDLOM;

	public string EFBNCCHMFCE
	{
		get
		{
			if (NBOCFJLAGBL == null)
			{
				NBOCFJLAGBL = LanguageDataManager.Instance.GetLanguageStringContent(BJHIGAPDGBP);
			}
			return NBOCFJLAGBL;
		}
	}

	[DebuggerNonUserCode]
	public static MessageParser<JPKBLHJDOAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LanguageStringReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public long BJHIGAPDGBP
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt64();
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JPKBLHJDOAI FAGMGGJEEDO)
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
		return true;
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI Clone()
	{
		return new JPKBLHJDOAI(this);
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
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JPKBLHJDOAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null && FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI()
	{
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI(JPKBLHJDOAI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPKBLHJDOAI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(BJHIGAPDGBP);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BJHIGAPDGBP);
		}
		return num;
	}

	[SpecialName]
	public static string MEKONCAOKFG(JPKBLHJDOAI GCHCHHOLLNH)
	{
		return GCHCHHOLLNH.EFBNCCHMFCE;
	}
}
