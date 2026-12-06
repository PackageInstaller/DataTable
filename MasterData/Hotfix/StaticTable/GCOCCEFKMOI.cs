using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GCOCCEFKMOI : FNJFJGIKAEC, IMessage<GCOCCEFKMOI>, IMessage, IEquatable<GCOCCEFKMOI>, IDeepCloneable<GCOCCEFKMOI>, OCKHJIPBLAO
{
	private static readonly MessageParser<GCOCCEFKMOI> MMNJJHHIGGP = new MessageParser<GCOCCEFKMOI>(() => new GCOCCEFKMOI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CKKJNFPOIEF = 2;

	private string DEMNKNDBLGH = "";

	public const int PHNCBOKILEF = 3;

	private static readonly FieldCodec<int> AMPCMKGFACD = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> ICEJGMCDNAD = new RepeatedField<int>();

	public MADPBOMAJEK EFCKECFGBJO;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public RepeatedField<int> FPGEFLMBLHH => AEMIODFJKKJ;

	[DebuggerNonUserCode]
	public static MessageParser<GCOCCEFKMOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SubConditionGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AEMIODFJKKJ => ICEJGMCDNAD;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GCOCCEFKMOI Clone()
	{
		return new GCOCCEFKMOI(this);
	}

	public void Init()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		return num + ICEJGMCDNAD.CalculateSize(AMPCMKGFACD);
	}

	[DebuggerNonUserCode]
	public bool Equals(GCOCCEFKMOI FAGMGGJEEDO)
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
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (!ICEJGMCDNAD.Equals(FAGMGGJEEDO.ICEJGMCDNAD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GCOCCEFKMOI()
	{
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
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				ICEJGMCDNAD.AddEntriesFrom(NJLELAOLJLP, AMPCMKGFACD);
				break;
			}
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
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		return num ^ ICEJGMCDNAD.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCOCCEFKMOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
			{
				AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
			}
			ICEJGMCDNAD.Add(FAGMGGJEEDO.ICEJGMCDNAD);
		}
	}

	[DebuggerNonUserCode]
	public GCOCCEFKMOI(GCOCCEFKMOI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		ICEJGMCDNAD.WriteTo(PIDKCNDGKEF, AMPCMKGFACD);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCOCCEFKMOI);
	}
}
