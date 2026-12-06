using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class POJJAPLJFGN : FNJFJGIKAEC, IMessage<POJJAPLJFGN>, IMessage, IEquatable<POJJAPLJFGN>, IDeepCloneable<POJJAPLJFGN>
{
	private static readonly MessageParser<POJJAPLJFGN> MMNJJHHIGGP = new MessageParser<POJJAPLJFGN>(() => new POJJAPLJFGN());

	public const int NFDGHOCKOKC = 1;

	private uint NPNBILLABOL;

	public const int OJHLCIJBAKP = 2;

	private static readonly FieldCodec<uint> DAPBABCFBJO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> ADEEBBNAEJE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<POJJAPLJFGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2ArticleReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OGBHEEJGMBK
	{
		get
		{
			return NPNBILLABOL;
		}
		set
		{
			NPNBILLABOL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KJDGFOJPJCL => ADEEBBNAEJE;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OGBHEEJGMBK != 0)
		{
			num ^= OGBHEEJGMBK.GetHashCode();
		}
		return num ^ ADEEBBNAEJE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(POJJAPLJFGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OGBHEEJGMBK != FAGMGGJEEDO.OGBHEEJGMBK)
		{
			return false;
		}
		if (!ADEEBBNAEJE.Equals(FAGMGGJEEDO.ADEEBBNAEJE))
		{
			return false;
		}
		return true;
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
				OGBHEEJGMBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				ADEEBBNAEJE.AddEntriesFrom(NJLELAOLJLP, DAPBABCFBJO);
				break;
			}
		}
	}

	public override long GetID()
	{
		return OGBHEEJGMBK;
	}

	[DebuggerNonUserCode]
	public POJJAPLJFGN(POJJAPLJFGN FAGMGGJEEDO)
		: this()
	{
		NPNBILLABOL = FAGMGGJEEDO.NPNBILLABOL;
		ADEEBBNAEJE = FAGMGGJEEDO.ADEEBBNAEJE.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(POJJAPLJFGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OGBHEEJGMBK != 0)
			{
				OGBHEEJGMBK = FAGMGGJEEDO.OGBHEEJGMBK;
			}
			ADEEBBNAEJE.Add(FAGMGGJEEDO.ADEEBBNAEJE);
		}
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
		if (OGBHEEJGMBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGBHEEJGMBK);
		}
		return num + ADEEBBNAEJE.CalculateSize(DAPBABCFBJO);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POJJAPLJFGN);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OGBHEEJGMBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OGBHEEJGMBK);
		}
		ADEEBBNAEJE.WriteTo(PIDKCNDGKEF, DAPBABCFBJO);
	}

	[DebuggerNonUserCode]
	public POJJAPLJFGN Clone()
	{
		return new POJJAPLJFGN(this);
	}

	[DebuggerNonUserCode]
	public POJJAPLJFGN()
	{
	}
}
