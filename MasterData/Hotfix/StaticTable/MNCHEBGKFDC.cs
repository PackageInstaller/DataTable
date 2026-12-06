using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNCHEBGKFDC : FNJFJGIKAEC, IMessage<MNCHEBGKFDC>, IMessage, IEquatable<MNCHEBGKFDC>, IDeepCloneable<MNCHEBGKFDC>
{
	private static readonly MessageParser<MNCHEBGKFDC> MMNJJHHIGGP = new MessageParser<MNCHEBGKFDC>(() => new MNCHEBGKFDC());

	public const int CAJGLKKHDML = 1;

	private uint BGFGBHLGICN;

	public const int EAJAAJCJIPE = 2;

	private static readonly FieldCodec<uint> IJOKKJOMCBD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JAGCAKOHMGF = new RepeatedField<uint>();

	public const int MPLAOOLHAPE = 3;

	private string KMGMHCOOGPF = "";

	[DebuggerNonUserCode]
	public static MessageParser<MNCHEBGKFDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PazzleStarRewardReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FGCEIMGPMMK
	{
		get
		{
			return BGFGBHLGICN;
		}
		set
		{
			BGFGBHLGICN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BMEIDPOBFAE => JAGCAKOHMGF;

	[DebuggerNonUserCode]
	public string JABHDJIOGKD
	{
		get
		{
			return KMGMHCOOGPF;
		}
		set
		{
			KMGMHCOOGPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHHCGFHDAOF => FGCEIMGPMMK;

	public RepeatedField<uint> CJMOHNKPPKA => BMEIDPOBFAE;

	public string FEJHPDMBNJH => JABHDJIOGKD;

	[DebuggerNonUserCode]
	public MNCHEBGKFDC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNCHEBGKFDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FGCEIMGPMMK != 0)
			{
				FGCEIMGPMMK = FAGMGGJEEDO.FGCEIMGPMMK;
			}
			JAGCAKOHMGF.Add(FAGMGGJEEDO.JAGCAKOHMGF);
			if (FAGMGGJEEDO.JABHDJIOGKD.Length != 0)
			{
				JABHDJIOGKD = FAGMGGJEEDO.JABHDJIOGKD;
			}
		}
	}

	[DebuggerNonUserCode]
	public MNCHEBGKFDC Clone()
	{
		return new MNCHEBGKFDC(this);
	}

	public override long GetID()
	{
		return FGCEIMGPMMK;
	}

	[DebuggerNonUserCode]
	public bool Equals(MNCHEBGKFDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FGCEIMGPMMK != FAGMGGJEEDO.FGCEIMGPMMK)
		{
			return false;
		}
		if (!JAGCAKOHMGF.Equals(FAGMGGJEEDO.JAGCAKOHMGF))
		{
			return false;
		}
		if (JABHDJIOGKD != FAGMGGJEEDO.JABHDJIOGKD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				FGCEIMGPMMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JAGCAKOHMGF.AddEntriesFrom(NJLELAOLJLP, IJOKKJOMCBD);
				break;
			case 26u:
				JABHDJIOGKD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FGCEIMGPMMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FGCEIMGPMMK);
		}
		JAGCAKOHMGF.WriteTo(PIDKCNDGKEF, IJOKKJOMCBD);
		if (JABHDJIOGKD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JABHDJIOGKD);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FGCEIMGPMMK != 0)
		{
			num ^= FGCEIMGPMMK.GetHashCode();
		}
		num ^= JAGCAKOHMGF.GetHashCode();
		if (JABHDJIOGKD.Length != 0)
		{
			num ^= JABHDJIOGKD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FGCEIMGPMMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGCEIMGPMMK);
		}
		num += JAGCAKOHMGF.CalculateSize(IJOKKJOMCBD);
		if (JABHDJIOGKD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JABHDJIOGKD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MNCHEBGKFDC(MNCHEBGKFDC FAGMGGJEEDO)
		: this()
	{
		BGFGBHLGICN = FAGMGGJEEDO.BGFGBHLGICN;
		JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF.Clone();
		KMGMHCOOGPF = FAGMGGJEEDO.KMGMHCOOGPF;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNCHEBGKFDC);
	}
}
