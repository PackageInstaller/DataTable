using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ILDCJLNHCAE : FNJFJGIKAEC, IMessage<ILDCJLNHCAE>, IMessage, IEquatable<ILDCJLNHCAE>, IDeepCloneable<ILDCJLNHCAE>
{
	private static readonly MessageParser<ILDCJLNHCAE> MMNJJHHIGGP = new MessageParser<ILDCJLNHCAE>(() => new ILDCJLNHCAE());

	public const int HPINMAHEBMN = 1;

	private uint HKJHCFCKHKP;

	public const int LGDNGHFBIHD = 2;

	private static readonly FieldCodec<uint> LHNOONABEED = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> DNBAINGLALP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ILDCJLNHCAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMapzoomReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IBFCOFNPBJI
	{
		get
		{
			return HKJHCFCKHKP;
		}
		set
		{
			HKJHCFCKHKP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KNIICPFEMII => DNBAINGLALP;

	public uint EGDAAMPIGMA => IBFCOFNPBJI;

	public RepeatedField<uint> AOMMLGOGGDM => KNIICPFEMII;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IBFCOFNPBJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IBFCOFNPBJI);
		}
		return num + DNBAINGLALP.CalculateSize(LHNOONABEED);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILDCJLNHCAE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILDCJLNHCAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IBFCOFNPBJI != 0)
			{
				IBFCOFNPBJI = FAGMGGJEEDO.IBFCOFNPBJI;
			}
			DNBAINGLALP.Add(FAGMGGJEEDO.DNBAINGLALP);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ILDCJLNHCAE()
	{
	}

	public override long GetID()
	{
		return IBFCOFNPBJI;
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
				IBFCOFNPBJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				DNBAINGLALP.AddEntriesFrom(NJLELAOLJLP, LHNOONABEED);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ILDCJLNHCAE Clone()
	{
		return new ILDCJLNHCAE(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IBFCOFNPBJI != 0)
		{
			num ^= IBFCOFNPBJI.GetHashCode();
		}
		return num ^ DNBAINGLALP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ILDCJLNHCAE(ILDCJLNHCAE FAGMGGJEEDO)
		: this()
	{
		HKJHCFCKHKP = FAGMGGJEEDO.HKJHCFCKHKP;
		DNBAINGLALP = FAGMGGJEEDO.DNBAINGLALP.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(ILDCJLNHCAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IBFCOFNPBJI != FAGMGGJEEDO.IBFCOFNPBJI)
		{
			return false;
		}
		if (!DNBAINGLALP.Equals(FAGMGGJEEDO.DNBAINGLALP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IBFCOFNPBJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IBFCOFNPBJI);
		}
		DNBAINGLALP.WriteTo(PIDKCNDGKEF, LHNOONABEED);
	}
}
