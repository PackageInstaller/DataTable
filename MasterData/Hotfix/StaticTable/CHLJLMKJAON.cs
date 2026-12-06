using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CHLJLMKJAON : FNJFJGIKAEC, IMessage<CHLJLMKJAON>, IMessage, IEquatable<CHLJLMKJAON>, IDeepCloneable<CHLJLMKJAON>
{
	private static readonly MessageParser<CHLJLMKJAON> MMNJJHHIGGP = new MessageParser<CHLJLMKJAON>(() => new CHLJLMKJAON());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FNKDDKGPJEL = 2;

	private uint AKBIGCNELEF;

	public const int LKGPCBMECIK = 3;

	private string BCFMFJBJENC = "";

	[DebuggerNonUserCode]
	public static MessageParser<CHLJLMKJAON> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DialogueGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MEMPOFNAOKJ
	{
		get
		{
			return AKBIGCNELEF;
		}
		set
		{
			AKBIGCNELEF = value;
		}
	}

	[DebuggerNonUserCode]
	public string KBOHHHCGPCA
	{
		get
		{
			return BCFMFJBJENC;
		}
		set
		{
			BCFMFJBJENC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BENJNNMJKNG => MEMPOFNAOKJ;

	public string FALLDMFEAMH => KBOHHHCGPCA;

	[DebuggerNonUserCode]
	public void MergeFrom(CHLJLMKJAON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MEMPOFNAOKJ != 0)
			{
				MEMPOFNAOKJ = FAGMGGJEEDO.MEMPOFNAOKJ;
			}
			if (FAGMGGJEEDO.KBOHHHCGPCA.Length != 0)
			{
				KBOHHHCGPCA = FAGMGGJEEDO.KBOHHHCGPCA;
			}
		}
	}

	[DebuggerNonUserCode]
	public CHLJLMKJAON Clone()
	{
		return new CHLJLMKJAON(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MEMPOFNAOKJ != 0)
		{
			num ^= MEMPOFNAOKJ.GetHashCode();
		}
		if (KBOHHHCGPCA.Length != 0)
		{
			num ^= KBOHHHCGPCA.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(CHLJLMKJAON FAGMGGJEEDO)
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
		if (MEMPOFNAOKJ != FAGMGGJEEDO.MEMPOFNAOKJ)
		{
			return false;
		}
		if (KBOHHHCGPCA != FAGMGGJEEDO.KBOHHHCGPCA)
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
				MEMPOFNAOKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				KBOHHHCGPCA = NJLELAOLJLP.ReadString();
				break;
			}
		}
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MEMPOFNAOKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEMPOFNAOKJ);
		}
		if (KBOHHHCGPCA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KBOHHHCGPCA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CHLJLMKJAON(CHLJLMKJAON FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AKBIGCNELEF = FAGMGGJEEDO.AKBIGCNELEF;
		BCFMFJBJENC = FAGMGGJEEDO.BCFMFJBJENC;
	}

	[DebuggerNonUserCode]
	public CHLJLMKJAON()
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
		if (MEMPOFNAOKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MEMPOFNAOKJ);
		}
		if (KBOHHHCGPCA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KBOHHHCGPCA);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHLJLMKJAON);
	}
}
