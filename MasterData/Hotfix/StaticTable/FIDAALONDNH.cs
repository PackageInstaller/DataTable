using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FIDAALONDNH : FNJFJGIKAEC, IMessage<FIDAALONDNH>, IMessage, IEquatable<FIDAALONDNH>, IDeepCloneable<FIDAALONDNH>
{
	private static readonly MessageParser<FIDAALONDNH> MMNJJHHIGGP = new MessageParser<FIDAALONDNH>(() => new FIDAALONDNH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int INDKMAADMAF = 2;

	private string DOKADKJLIEI = "";

	[DebuggerNonUserCode]
	public static MessageParser<FIDAALONDNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootBuffTargetReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BNDNGALMDAB
	{
		get
		{
			return DOKADKJLIEI;
		}
		set
		{
			DOKADKJLIEI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PDJBJHIDAON => BNDNGALMDAB;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BNDNGALMDAB.Length != 0)
		{
			num ^= BNDNGALMDAB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FIDAALONDNH FAGMGGJEEDO)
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
		if (BNDNGALMDAB != FAGMGGJEEDO.BNDNGALMDAB)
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
				BNDNGALMDAB = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FIDAALONDNH Clone()
	{
		return new FIDAALONDNH(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FIDAALONDNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BNDNGALMDAB.Length != 0)
			{
				BNDNGALMDAB = FAGMGGJEEDO.BNDNGALMDAB;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIDAALONDNH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BNDNGALMDAB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BNDNGALMDAB);
		}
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
		if (BNDNGALMDAB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BNDNGALMDAB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FIDAALONDNH()
	{
	}

	[DebuggerNonUserCode]
	public FIDAALONDNH(FIDAALONDNH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DOKADKJLIEI = FAGMGGJEEDO.DOKADKJLIEI;
	}
}
