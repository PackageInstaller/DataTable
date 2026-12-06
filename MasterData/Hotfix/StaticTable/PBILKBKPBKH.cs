using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PBILKBKPBKH : FNJFJGIKAEC, IMessage<PBILKBKPBKH>, IMessage, IEquatable<PBILKBKPBKH>, IDeepCloneable<PBILKBKPBKH>
{
	private static readonly MessageParser<PBILKBKPBKH> MMNJJHHIGGP = new MessageParser<PBILKBKPBKH>(() => new PBILKBKPBKH());

	public const int JKDIFLCEFCE = 1;

	private uint AJCAOLCPKLJ;

	public const int EJHIGEIJKDK = 2;

	private static readonly FieldCodec<uint> JIMPDFFCLDC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BOLKGHMIINA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PBILKBKPBKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitThemeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GLDNBCBEKBC => BOLKGHMIINA;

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
				BDFOCHGIHLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BOLKGHMIINA.AddEntriesFrom(NJLELAOLJLP, JIMPDFFCLDC);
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
	public PBILKBKPBKH(PBILKBKPBKH FAGMGGJEEDO)
		: this()
	{
		AJCAOLCPKLJ = FAGMGGJEEDO.AJCAOLCPKLJ;
		BOLKGHMIINA = FAGMGGJEEDO.BOLKGHMIINA.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BDFOCHGIHLA != 0)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		return num ^ BOLKGHMIINA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PBILKBKPBKH()
	{
	}

	[DebuggerNonUserCode]
	public PBILKBKPBKH Clone()
	{
		return new PBILKBKPBKH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PBILKBKPBKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BDFOCHGIHLA != 0)
			{
				BDFOCHGIHLA = FAGMGGJEEDO.BDFOCHGIHLA;
			}
			BOLKGHMIINA.Add(FAGMGGJEEDO.BOLKGHMIINA);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PBILKBKPBKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BDFOCHGIHLA != FAGMGGJEEDO.BDFOCHGIHLA)
		{
			return false;
		}
		if (!BOLKGHMIINA.Equals(FAGMGGJEEDO.BOLKGHMIINA))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBILKBKPBKH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BDFOCHGIHLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BDFOCHGIHLA);
		}
		BOLKGHMIINA.WriteTo(PIDKCNDGKEF, JIMPDFFCLDC);
	}

	public override long GetID()
	{
		return BDFOCHGIHLA;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BDFOCHGIHLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDFOCHGIHLA);
		}
		return num + BOLKGHMIINA.CalculateSize(JIMPDFFCLDC);
	}
}
