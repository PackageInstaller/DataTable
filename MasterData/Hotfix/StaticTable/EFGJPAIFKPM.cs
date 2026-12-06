using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EFGJPAIFKPM : FNJFJGIKAEC, IMessage<EFGJPAIFKPM>, IMessage, IEquatable<EFGJPAIFKPM>, IDeepCloneable<EFGJPAIFKPM>
{
	private static readonly MessageParser<EFGJPAIFKPM> MMNJJHHIGGP = new MessageParser<EFGJPAIFKPM>(() => new EFGJPAIFKPM());

	public const int FMGHIKFGDFI = 1;

	private uint JIPPHHAKLNE;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EFGJPAIFKPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RepositoryTagReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint AABJCILCDJO
	{
		get
		{
			return JIPPHHAKLNE;
		}
		set
		{
			JIPPHHAKLNE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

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
				AABJCILCDJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AABJCILCDJO != 0)
		{
			num ^= AABJCILCDJO.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EFGJPAIFKPM(EFGJPAIFKPM FAGMGGJEEDO)
		: this()
	{
		JIPPHHAKLNE = FAGMGGJEEDO.JIPPHHAKLNE;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EFGJPAIFKPM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EFGJPAIFKPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AABJCILCDJO != 0)
			{
				AABJCILCDJO = FAGMGGJEEDO.AABJCILCDJO;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EFGJPAIFKPM()
	{
	}

	[DebuggerNonUserCode]
	public EFGJPAIFKPM Clone()
	{
		return new EFGJPAIFKPM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EFGJPAIFKPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AABJCILCDJO != FAGMGGJEEDO.AABJCILCDJO)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return AABJCILCDJO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (AABJCILCDJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AABJCILCDJO);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AABJCILCDJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AABJCILCDJO);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
