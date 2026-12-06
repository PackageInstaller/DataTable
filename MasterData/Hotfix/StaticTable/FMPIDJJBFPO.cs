using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMPIDJJBFPO : FNJFJGIKAEC, IMessage<FMPIDJJBFPO>, IMessage, IEquatable<FMPIDJJBFPO>, IDeepCloneable<FMPIDJJBFPO>
{
	private static readonly MessageParser<FMPIDJJBFPO> MMNJJHHIGGP = new MessageParser<FMPIDJJBFPO>(() => new FMPIDJJBFPO());

	public const int KMNKGNGMELK = 1;

	private uint KMKGOMGFNCI;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FMPIDJJBFPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityBingoRewardReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KHFIFEMKFPK
	{
		get
		{
			return KMKGOMGFNCI;
		}
		set
		{
			KMKGOMGFNCI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	public override long GetID()
	{
		return KHFIFEMKFPK;
	}

	[DebuggerNonUserCode]
	public FMPIDJJBFPO(FMPIDJJBFPO FAGMGGJEEDO)
		: this()
	{
		KMKGOMGFNCI = FAGMGGJEEDO.KMKGOMGFNCI;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KHFIFEMKFPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KHFIFEMKFPK);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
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
				KHFIFEMKFPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FMPIDJJBFPO Clone()
	{
		return new FMPIDJJBFPO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMPIDJJBFPO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KHFIFEMKFPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHFIFEMKFPK);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMPIDJJBFPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KHFIFEMKFPK != 0)
			{
				KHFIFEMKFPK = FAGMGGJEEDO.KHFIFEMKFPK;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public FMPIDJJBFPO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FMPIDJJBFPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KHFIFEMKFPK != FAGMGGJEEDO.KHFIFEMKFPK)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (KHFIFEMKFPK != 0)
		{
			num ^= KHFIFEMKFPK.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
