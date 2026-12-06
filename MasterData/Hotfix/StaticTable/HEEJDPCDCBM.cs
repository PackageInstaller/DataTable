using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HEEJDPCDCBM : FNJFJGIKAEC, IMessage<HEEJDPCDCBM>, IMessage, IEquatable<HEEJDPCDCBM>, IDeepCloneable<HEEJDPCDCBM>
{
	private static readonly MessageParser<HEEJDPCDCBM> MMNJJHHIGGP = new MessageParser<HEEJDPCDCBM>(() => new HEEJDPCDCBM());

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int JEKHOIJPCPI = 2;

	private static readonly FieldCodec<uint> NACCDIKEICF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PJHMMDAFNKL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HEEJDPCDCBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimWeeklyRankingReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GEMNABNBKMI => PJHMMDAFNKL;

	[DebuggerNonUserCode]
	public HEEJDPCDCBM(HEEJDPCDCBM FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		PJHMMDAFNKL = FAGMGGJEEDO.PJHMMDAFNKL.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		return num + PJHMMDAFNKL.CalculateSize(NACCDIKEICF);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PJHMMDAFNKL.AddEntriesFrom(NJLELAOLJLP, NACCDIKEICF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HEEJDPCDCBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			PJHMMDAFNKL.Add(FAGMGGJEEDO.PJHMMDAFNKL);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		PJHMMDAFNKL.WriteTo(PIDKCNDGKEF, NACCDIKEICF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEEJDPCDCBM);
	}

	public override long GetID()
	{
		return NIGNAOPNOIE;
	}

	[DebuggerNonUserCode]
	public bool Equals(HEEJDPCDCBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (!PJHMMDAFNKL.Equals(FAGMGGJEEDO.PJHMMDAFNKL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		return num ^ PJHMMDAFNKL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HEEJDPCDCBM()
	{
	}

	[DebuggerNonUserCode]
	public HEEJDPCDCBM Clone()
	{
		return new HEEJDPCDCBM(this);
	}
}
