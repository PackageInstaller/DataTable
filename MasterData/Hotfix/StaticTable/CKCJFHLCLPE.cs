using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CKCJFHLCLPE : FNJFJGIKAEC, IMessage<CKCJFHLCLPE>, IMessage, IEquatable<CKCJFHLCLPE>, IDeepCloneable<CKCJFHLCLPE>
{
	private static readonly MessageParser<CKCJFHLCLPE> MMNJJHHIGGP = new MessageParser<CKCJFHLCLPE>(() => new CKCJFHLCLPE());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int BBOJJKPBAPP = 2;

	private static readonly FieldCodec<int> GMCCKENHMDO = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> JCNIDOEEEAM = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CKCJFHLCLPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ProfessionPropertyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public RepeatedField<int> GGNDOLPGIAM => JCNIDOEEEAM;

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<int> PCCHAGIOCMD => GGNDOLPGIAM;

	[DebuggerNonUserCode]
	public void MergeFrom(CKCJFHLCLPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			JCNIDOEEEAM.Add(FAGMGGJEEDO.JCNIDOEEEAM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		return num + JCNIDOEEEAM.CalculateSize(GMCCKENHMDO);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
			case 18u:
				JCNIDOEEEAM.AddEntriesFrom(NJLELAOLJLP, GMCCKENHMDO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CKCJFHLCLPE FAGMGGJEEDO)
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
		if (!JCNIDOEEEAM.Equals(FAGMGGJEEDO.JCNIDOEEEAM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CKCJFHLCLPE(CKCJFHLCLPE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCNIDOEEEAM = FAGMGGJEEDO.JCNIDOEEEAM.Clone();
	}

	[DebuggerNonUserCode]
	public CKCJFHLCLPE()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKCJFHLCLPE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		JCNIDOEEEAM.WriteTo(PIDKCNDGKEF, GMCCKENHMDO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ JCNIDOEEEAM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CKCJFHLCLPE Clone()
	{
		return new CKCJFHLCLPE(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
