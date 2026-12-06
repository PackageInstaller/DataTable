using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FIIOJIMHAEK : FNJFJGIKAEC, IMessage<FIIOJIMHAEK>, IMessage, IEquatable<FIIOJIMHAEK>, IDeepCloneable<FIIOJIMHAEK>
{
	private static readonly MessageParser<FIIOJIMHAEK> MMNJJHHIGGP = new MessageParser<FIIOJIMHAEK>(() => new FIIOJIMHAEK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LGDBBFAJKCP = 2;

	private string CENGFMBKGMO = "";

	[DebuggerNonUserCode]
	public static MessageParser<FIIOJIMHAEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PsAchievementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string HEALOOEPLLM
	{
		get
		{
			return CENGFMBKGMO;
		}
		set
		{
			CENGFMBKGMO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string BPKEFJPENKB => HEALOOEPLLM;

	[DebuggerNonUserCode]
	public FIIOJIMHAEK(FIIOJIMHAEK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CENGFMBKGMO = FAGMGGJEEDO.CENGFMBKGMO;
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
				HEALOOEPLLM = NJLELAOLJLP.ReadString();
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
		if (HEALOOEPLLM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HEALOOEPLLM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIIOJIMHAEK);
	}

	[DebuggerNonUserCode]
	public FIIOJIMHAEK Clone()
	{
		return new FIIOJIMHAEK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FIIOJIMHAEK FAGMGGJEEDO)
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
		if (HEALOOEPLLM != FAGMGGJEEDO.HEALOOEPLLM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FIIOJIMHAEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HEALOOEPLLM.Length != 0)
			{
				HEALOOEPLLM = FAGMGGJEEDO.HEALOOEPLLM;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HEALOOEPLLM.Length != 0)
		{
			num ^= HEALOOEPLLM.GetHashCode();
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
		if (HEALOOEPLLM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(HEALOOEPLLM);
		}
	}

	[DebuggerNonUserCode]
	public FIIOJIMHAEK()
	{
	}
}
