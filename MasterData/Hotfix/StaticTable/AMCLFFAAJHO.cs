using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AMCLFFAAJHO : FNJFJGIKAEC, IMessage<AMCLFFAAJHO>, IMessage, IEquatable<AMCLFFAAJHO>, IDeepCloneable<AMCLFFAAJHO>
{
	private static readonly MessageParser<AMCLFFAAJHO> MMNJJHHIGGP = new MessageParser<AMCLFFAAJHO>(() => new AMCLFFAAJHO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DOBONPOHPKE = 2;

	private long OLGEKMIJDJJ;

	public const int JCNLAJELEIA = 3;

	private string GAOGFOMMBDA = "";

	[DebuggerNonUserCode]
	public static MessageParser<AMCLFFAAJHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsDifficultyUnlockReflection.Descriptor.MessageTypes.get_Item(0);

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
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ODFNNDKHJOC
	{
		get
		{
			return GAOGFOMMBDA;
		}
		set
		{
			GAOGFOMMBDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public string AJKJLCIDBCL => ODFNNDKHJOC;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (ODFNNDKHJOC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ODFNNDKHJOC);
		}
		return num;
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
	public AMCLFFAAJHO()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (ODFNNDKHJOC.Length != 0)
		{
			num ^= ODFNNDKHJOC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (ODFNNDKHJOC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(ODFNNDKHJOC);
		}
	}

	[DebuggerNonUserCode]
	public AMCLFFAAJHO(AMCLFFAAJHO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		GAOGFOMMBDA = FAGMGGJEEDO.GAOGFOMMBDA;
	}

	[DebuggerNonUserCode]
	public bool Equals(AMCLFFAAJHO FAGMGGJEEDO)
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
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (ODFNNDKHJOC != FAGMGGJEEDO.ODFNNDKHJOC)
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
			case 16u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				ODFNNDKHJOC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMCLFFAAJHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
			if (FAGMGGJEEDO.ODFNNDKHJOC.Length != 0)
			{
				ODFNNDKHJOC = FAGMGGJEEDO.ODFNNDKHJOC;
			}
		}
	}

	[DebuggerNonUserCode]
	public AMCLFFAAJHO Clone()
	{
		return new AMCLFFAAJHO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMCLFFAAJHO);
	}
}
