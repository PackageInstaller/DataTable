using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFDCPAIHJLI : FNJFJGIKAEC, IMessage<DFDCPAIHJLI>, IMessage, IEquatable<DFDCPAIHJLI>, IDeepCloneable<DFDCPAIHJLI>
{
	private static readonly MessageParser<DFDCPAIHJLI> MMNJJHHIGGP = new MessageParser<DFDCPAIHJLI>(() => new DFDCPAIHJLI());

	public const int IDDCCEEDIKK = 1;

	private uint JMGDKMOLFMP;

	public const int OAGMJJIGLHF = 2;

	private static readonly FieldCodec<uint> HCEKGPLPKOF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> EMPOALIKOMG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DFDCPAIHJLI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureBuffReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BNNPIGHEGDI
	{
		get
		{
			return JMGDKMOLFMP;
		}
		set
		{
			JMGDKMOLFMP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MCECGOJNAPA => EMPOALIKOMG;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BNNPIGHEGDI;
	}

	[DebuggerNonUserCode]
	public DFDCPAIHJLI(DFDCPAIHJLI FAGMGGJEEDO)
		: this()
	{
		JMGDKMOLFMP = FAGMGGJEEDO.JMGDKMOLFMP;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BNNPIGHEGDI != 0)
		{
			num ^= BNNPIGHEGDI.GetHashCode();
		}
		return num ^ EMPOALIKOMG.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BNNPIGHEGDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNNPIGHEGDI);
		}
		return num + EMPOALIKOMG.CalculateSize(HCEKGPLPKOF);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFDCPAIHJLI);
	}

	[DebuggerNonUserCode]
	public bool Equals(DFDCPAIHJLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BNNPIGHEGDI != FAGMGGJEEDO.BNNPIGHEGDI)
		{
			return false;
		}
		if (!EMPOALIKOMG.Equals(FAGMGGJEEDO.EMPOALIKOMG))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DFDCPAIHJLI()
	{
	}

	[DebuggerNonUserCode]
	public DFDCPAIHJLI Clone()
	{
		return new DFDCPAIHJLI(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BNNPIGHEGDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BNNPIGHEGDI);
		}
		EMPOALIKOMG.WriteTo(PIDKCNDGKEF, HCEKGPLPKOF);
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
				BNNPIGHEGDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				EMPOALIKOMG.AddEntriesFrom(NJLELAOLJLP, HCEKGPLPKOF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFDCPAIHJLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BNNPIGHEGDI != 0)
			{
				BNNPIGHEGDI = FAGMGGJEEDO.BNNPIGHEGDI;
			}
			EMPOALIKOMG.Add(FAGMGGJEEDO.EMPOALIKOMG);
		}
	}
}
