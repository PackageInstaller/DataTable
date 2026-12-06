using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OOBEECMNJOO : IMessage<OOBEECMNJOO>, IMessage, IEquatable<OOBEECMNJOO>, IDeepCloneable<OOBEECMNJOO>
{
	private static readonly MessageParser<OOBEECMNJOO> MMNJJHHIGGP = new MessageParser<OOBEECMNJOO>(() => new OOBEECMNJOO());

	public const int ABJGNGOIEFJ = 1;

	private static readonly MapField<ulong, MNMMEGENCKD>.Codec LAMHBNJDKHN = new MapField<ulong, MNMMEGENCKD>.Codec(FieldCodec.ForUInt64(8u), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, MNMMEGENCKD> EGGHNOJLLKI = new MapField<ulong, MNMMEGENCKD>();

	public const int GMOGJHPDPNN = 3;

	private static readonly MapField<uint, bool>.Codec GHFBFCNGPPF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForBool(16u), 26u);

	private readonly MapField<uint, bool> AOKGECFNLAC = new MapField<uint, bool>();

	public const int OIKAELJJEAD = 4;

	private static readonly MapField<uint, bool>.Codec FJADAKNGMOD = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForBool(16u), 34u);

	private readonly MapField<uint, bool> BOEIODODGGF = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	public static MessageParser<OOBEECMNJOO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchievementReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public MapField<ulong, MNMMEGENCKD> GDDFMAMBAFM => EGGHNOJLLKI;

	[DebuggerNonUserCode]
	public MapField<uint, bool> BDHKMKNGFMN => AOKGECFNLAC;

	[DebuggerNonUserCode]
	public MapField<uint, bool> DCDAKBIFHNI => BOEIODODGGF;

	[DebuggerNonUserCode]
	public OOBEECMNJOO(OOBEECMNJOO FAGMGGJEEDO)
		: this()
	{
		EGGHNOJLLKI = FAGMGGJEEDO.EGGHNOJLLKI.Clone();
		AOKGECFNLAC = FAGMGGJEEDO.AOKGECFNLAC.Clone();
		BOEIODODGGF = FAGMGGJEEDO.BOEIODODGGF.Clone();
	}

	[DebuggerNonUserCode]
	public OOBEECMNJOO()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		EGGHNOJLLKI.WriteTo(PIDKCNDGKEF, LAMHBNJDKHN);
		AOKGECFNLAC.WriteTo(PIDKCNDGKEF, GHFBFCNGPPF);
		BOEIODODGGF.WriteTo(PIDKCNDGKEF, FJADAKNGMOD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + EGGHNOJLLKI.CalculateSize(LAMHBNJDKHN) + AOKGECFNLAC.CalculateSize(GHFBFCNGPPF) + BOEIODODGGF.CalculateSize(FJADAKNGMOD);
	}

	[DebuggerNonUserCode]
	public OOBEECMNJOO Clone()
	{
		return new OOBEECMNJOO(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OOBEECMNJOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GDDFMAMBAFM.Equals(FAGMGGJEEDO.GDDFMAMBAFM))
		{
			return false;
		}
		if (!BDHKMKNGFMN.Equals(FAGMGGJEEDO.BDHKMKNGFMN))
		{
			return false;
		}
		if (!DCDAKBIFHNI.Equals(FAGMGGJEEDO.DCDAKBIFHNI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OOBEECMNJOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EGGHNOJLLKI.Add(FAGMGGJEEDO.EGGHNOJLLKI);
			AOKGECFNLAC.Add(FAGMGGJEEDO.AOKGECFNLAC);
			BOEIODODGGF.Add(FAGMGGJEEDO.BOEIODODGGF);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOBEECMNJOO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ GDDFMAMBAFM.GetHashCode() ^ BDHKMKNGFMN.GetHashCode() ^ DCDAKBIFHNI.GetHashCode();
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
			case 10u:
				EGGHNOJLLKI.AddEntriesFrom(NJLELAOLJLP, LAMHBNJDKHN);
				break;
			case 26u:
				AOKGECFNLAC.AddEntriesFrom(NJLELAOLJLP, GHFBFCNGPPF);
				break;
			case 34u:
				BOEIODODGGF.AddEntriesFrom(NJLELAOLJLP, FJADAKNGMOD);
				break;
			}
		}
	}
}
