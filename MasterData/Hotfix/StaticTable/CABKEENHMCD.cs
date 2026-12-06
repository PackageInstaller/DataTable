using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CABKEENHMCD : FNJFJGIKAEC, IMessage<CABKEENHMCD>, IMessage, IEquatable<CABKEENHMCD>, IDeepCloneable<CABKEENHMCD>
{
	private static readonly MessageParser<CABKEENHMCD> MMNJJHHIGGP = new MessageParser<CABKEENHMCD>(() => new CABKEENHMCD());

	public const int KNPLGCJIAMO = 1;

	private uint FNBDIEJNGMI;

	public const int HFKIDKMCJMG = 2;

	private static readonly FieldCodec<uint> DJELBMFMGAB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LIMACCIAOCK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CABKEENHMCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyInterLimitedReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OOHGMMINDGJ => LIMACCIAOCK;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		return num + LIMACCIAOCK.CalculateSize(DJELBMFMGAB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CABKEENHMCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			LIMACCIAOCK.Add(FAGMGGJEEDO.LIMACCIAOCK);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CABKEENHMCD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CABKEENHMCD Clone()
	{
		return new CABKEENHMCD(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		return num ^ LIMACCIAOCK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		LIMACCIAOCK.WriteTo(PIDKCNDGKEF, DJELBMFMGAB);
	}

	[DebuggerNonUserCode]
	public bool Equals(CABKEENHMCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (!LIMACCIAOCK.Equals(FAGMGGJEEDO.LIMACCIAOCK))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return IDCDOBMGOKG;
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LIMACCIAOCK.AddEntriesFrom(NJLELAOLJLP, DJELBMFMGAB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CABKEENHMCD(CABKEENHMCD FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		LIMACCIAOCK = FAGMGGJEEDO.LIMACCIAOCK.Clone();
	}

	[DebuggerNonUserCode]
	public CABKEENHMCD()
	{
	}
}
