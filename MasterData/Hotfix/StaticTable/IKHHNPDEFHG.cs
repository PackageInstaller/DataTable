using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IKHHNPDEFHG : FNJFJGIKAEC, IMessage<IKHHNPDEFHG>, IMessage, IEquatable<IKHHNPDEFHG>, IDeepCloneable<IKHHNPDEFHG>
{
	private static readonly MessageParser<IKHHNPDEFHG> MMNJJHHIGGP = new MessageParser<IKHHNPDEFHG>(() => new IKHHNPDEFHG());

	public const int HNABEOHBLKM = 1;

	private uint KAJJICOFJNF;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IKHHNPDEFHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => JigsawFragReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BKGMKBNHMKE
	{
		get
		{
			return KAJJICOFJNF;
		}
		set
		{
			KAJJICOFJNF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKHHNPDEFHG);
	}

	[DebuggerNonUserCode]
	public IKHHNPDEFHG(IKHHNPDEFHG FAGMGGJEEDO)
		: this()
	{
		KAJJICOFJNF = FAGMGGJEEDO.KAJJICOFJNF;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
				BKGMKBNHMKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BKGMKBNHMKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKGMKBNHMKE);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IKHHNPDEFHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BKGMKBNHMKE != 0)
			{
				BKGMKBNHMKE = FAGMGGJEEDO.BKGMKBNHMKE;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	public override long GetID()
	{
		return BKGMKBNHMKE;
	}

	[DebuggerNonUserCode]
	public IKHHNPDEFHG()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BKGMKBNHMKE != 0)
		{
			num ^= BKGMKBNHMKE.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(IKHHNPDEFHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BKGMKBNHMKE != FAGMGGJEEDO.BKGMKBNHMKE)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BKGMKBNHMKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BKGMKBNHMKE);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public IKHHNPDEFHG Clone()
	{
		return new IKHHNPDEFHG(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
