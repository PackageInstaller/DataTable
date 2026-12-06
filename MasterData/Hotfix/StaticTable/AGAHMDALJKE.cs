using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AGAHMDALJKE : FNJFJGIKAEC, IMessage<AGAHMDALJKE>, IMessage, IEquatable<AGAHMDALJKE>, IDeepCloneable<AGAHMDALJKE>
{
	private static readonly MessageParser<AGAHMDALJKE> MMNJJHHIGGP = new MessageParser<AGAHMDALJKE>(() => new AGAHMDALJKE());

	public const int PNFCLNOFEFE = 1;

	private uint LCIIEOMKFBK;

	public const int KOKDELKPCPH = 2;

	private static readonly FieldCodec<uint> OMGCDONEGJC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FMGABIGFDCE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<AGAHMDALJKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFurnitureReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EIOGAFCGGAF
	{
		get
		{
			return LCIIEOMKFBK;
		}
		set
		{
			LCIIEOMKFBK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HGDCIDANMCL => FMGABIGFDCE;

	[DebuggerNonUserCode]
	public AGAHMDALJKE Clone()
	{
		return new AGAHMDALJKE(this);
	}

	[DebuggerNonUserCode]
	public AGAHMDALJKE()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EIOGAFCGGAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIOGAFCGGAF);
		}
		return num + FMGABIGFDCE.CalculateSize(OMGCDONEGJC);
	}

	public override long GetID()
	{
		return EIOGAFCGGAF;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EIOGAFCGGAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EIOGAFCGGAF);
		}
		FMGABIGFDCE.WriteTo(PIDKCNDGKEF, OMGCDONEGJC);
	}

	[DebuggerNonUserCode]
	public bool Equals(AGAHMDALJKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EIOGAFCGGAF != FAGMGGJEEDO.EIOGAFCGGAF)
		{
			return false;
		}
		if (!FMGABIGFDCE.Equals(FAGMGGJEEDO.FMGABIGFDCE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGAHMDALJKE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EIOGAFCGGAF != 0)
		{
			num ^= EIOGAFCGGAF.GetHashCode();
		}
		return num ^ FMGABIGFDCE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AGAHMDALJKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EIOGAFCGGAF != 0)
			{
				EIOGAFCGGAF = FAGMGGJEEDO.EIOGAFCGGAF;
			}
			FMGABIGFDCE.Add(FAGMGGJEEDO.FMGABIGFDCE);
		}
	}

	[DebuggerNonUserCode]
	public AGAHMDALJKE(AGAHMDALJKE FAGMGGJEEDO)
		: this()
	{
		LCIIEOMKFBK = FAGMGGJEEDO.LCIIEOMKFBK;
		FMGABIGFDCE = FAGMGGJEEDO.FMGABIGFDCE.Clone();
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
				EIOGAFCGGAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FMGABIGFDCE.AddEntriesFrom(NJLELAOLJLP, OMGCDONEGJC);
				break;
			}
		}
	}
}
