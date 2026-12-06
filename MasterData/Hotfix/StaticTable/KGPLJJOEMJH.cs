using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KGPLJJOEMJH : FNJFJGIKAEC, IMessage<KGPLJJOEMJH>, IMessage, IEquatable<KGPLJJOEMJH>, IDeepCloneable<KGPLJJOEMJH>
{
	private static readonly MessageParser<KGPLJJOEMJH> MMNJJHHIGGP = new MessageParser<KGPLJJOEMJH>(() => new KGPLJJOEMJH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FHJKBCIEDLG = 2;

	private string CJHDCGMEFHH = "";

	[DebuggerNonUserCode]
	public static MessageParser<KGPLJJOEMJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleUiConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MCEJNNKAPCH
	{
		get
		{
			return CJHDCGMEFHH;
		}
		set
		{
			CJHDCGMEFHH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PKEGLMIMGBJ => MCEJNNKAPCH;

	[DebuggerNonUserCode]
	public KGPLJJOEMJH(KGPLJJOEMJH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CJHDCGMEFHH = FAGMGGJEEDO.CJHDCGMEFHH;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCEJNNKAPCH.Length != 0)
		{
			num ^= MCEJNNKAPCH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KGPLJJOEMJH FAGMGGJEEDO)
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
		if (MCEJNNKAPCH != FAGMGGJEEDO.MCEJNNKAPCH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KGPLJJOEMJH()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGPLJJOEMJH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MCEJNNKAPCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MCEJNNKAPCH);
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
			case 18u:
				MCEJNNKAPCH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KGPLJJOEMJH Clone()
	{
		return new KGPLJJOEMJH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MCEJNNKAPCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MCEJNNKAPCH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KGPLJJOEMJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MCEJNNKAPCH.Length != 0)
			{
				MCEJNNKAPCH = FAGMGGJEEDO.MCEJNNKAPCH;
			}
		}
	}
}
