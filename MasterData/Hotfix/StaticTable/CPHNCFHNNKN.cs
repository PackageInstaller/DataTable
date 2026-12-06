using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CPHNCFHNNKN : FNJFJGIKAEC, IMessage<CPHNCFHNNKN>, IMessage, IEquatable<CPHNCFHNNKN>, IDeepCloneable<CPHNCFHNNKN>
{
	private static readonly MessageParser<CPHNCFHNNKN> MMNJJHHIGGP = new MessageParser<CPHNCFHNNKN>(() => new CPHNCFHNNKN());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int OAMONOLMDFI = 2;

	private static readonly FieldCodec<uint> HINIOOJKILN = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LDNEKPAJKEI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CPHNCFHNNKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunTransformReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BGLHGHHPAHL => LDNEKPAJKEI;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public RepeatedField<uint> FJEFNAJICFB => BGLHGHHPAHL;

	[DebuggerNonUserCode]
	public bool Equals(CPHNCFHNNKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!LDNEKPAJKEI.Equals(FAGMGGJEEDO.LDNEKPAJKEI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CPHNCFHNNKN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPHNCFHNNKN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		return num ^ LDNEKPAJKEI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		return num + LDNEKPAJKEI.CalculateSize(HINIOOJKILN);
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		LDNEKPAJKEI.WriteTo(PIDKCNDGKEF, HINIOOJKILN);
	}

	[DebuggerNonUserCode]
	public CPHNCFHNNKN Clone()
	{
		return new CPHNCFHNNKN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CPHNCFHNNKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			LDNEKPAJKEI.Add(FAGMGGJEEDO.LDNEKPAJKEI);
		}
	}

	[DebuggerNonUserCode]
	public CPHNCFHNNKN(CPHNCFHNNKN FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LDNEKPAJKEI = FAGMGGJEEDO.LDNEKPAJKEI.Clone();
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LDNEKPAJKEI.AddEntriesFrom(NJLELAOLJLP, HINIOOJKILN);
				break;
			}
		}
	}
}
