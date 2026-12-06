using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AJEKMOBGMKF : FNJFJGIKAEC, IMessage<AJEKMOBGMKF>, IMessage, IEquatable<AJEKMOBGMKF>, IDeepCloneable<AJEKMOBGMKF>
{
	private static readonly MessageParser<AJEKMOBGMKF> MMNJJHHIGGP = new MessageParser<AJEKMOBGMKF>(() => new AJEKMOBGMKF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private string GCMIOPOCHGH = "";

	public const int KPKNHBOFNKJ = 3;

	private string ICBMAKDANBF = "";

	[DebuggerNonUserCode]
	public static MessageParser<AJEKMOBGMKF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TimelineConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PAPJDGEPNMB => NLCEOGLCJCH;

	public string FJOHFBDLKDH => JJJJFNFNCAI;

	[DebuggerNonUserCode]
	public bool Equals(AJEKMOBGMKF FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AJEKMOBGMKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH.Length != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.JJJJFNFNCAI.Length != 0)
			{
				JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
			}
		}
	}

	[DebuggerNonUserCode]
	public AJEKMOBGMKF Clone()
	{
		return new AJEKMOBGMKF(this);
	}

	[DebuggerNonUserCode]
	public AJEKMOBGMKF()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NLCEOGLCJCH);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JJJJFNFNCAI);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AJEKMOBGMKF(AJEKMOBGMKF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJEKMOBGMKF);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLCEOGLCJCH);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJJJFNFNCAI);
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
}
