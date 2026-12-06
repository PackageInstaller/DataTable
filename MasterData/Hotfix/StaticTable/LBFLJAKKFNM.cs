using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LBFLJAKKFNM : FNJFJGIKAEC, IMessage<LBFLJAKKFNM>, IMessage, IEquatable<LBFLJAKKFNM>, IDeepCloneable<LBFLJAKKFNM>
{
	private static readonly MessageParser<LBFLJAKKFNM> MMNJJHHIGGP = new MessageParser<LBFLJAKKFNM>(() => new LBFLJAKKFNM());

	public const int JBNHEGEGKGP = 1;

	private uint DGKHAIJBDPH;

	public const int JJPCGMOCPEN = 2;

	private static readonly FieldCodec<uint> EDIEHOJIECM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HHBILMIFPBH = new RepeatedField<uint>();

	public const int NLNBOEIHJIF = 3;

	private static readonly FieldCodec<uint> BNJIBKFDHNE = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> LGJDDGMNIOL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LBFLJAKKFNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitModuleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KEGLGAPEGLD
	{
		get
		{
			return DGKHAIJBDPH;
		}
		set
		{
			DGKHAIJBDPH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PPGDKONNEKJ => HHBILMIFPBH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> INDFOCENJNH => LGJDDGMNIOL;

	public uint BDNMOJECJNO => KEGLGAPEGLD;

	public RepeatedField<uint> NKLOIHCAJOG => PPGDKONNEKJ;

	public RepeatedField<uint> ANIKJFPGFHO => INDFOCENJNH;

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
				KEGLGAPEGLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				HHBILMIFPBH.AddEntriesFrom(NJLELAOLJLP, EDIEHOJIECM);
				break;
			case 24u:
			case 26u:
				LGJDDGMNIOL.AddEntriesFrom(NJLELAOLJLP, BNJIBKFDHNE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBFLJAKKFNM);
	}

	[DebuggerNonUserCode]
	public LBFLJAKKFNM(LBFLJAKKFNM FAGMGGJEEDO)
		: this()
	{
		DGKHAIJBDPH = FAGMGGJEEDO.DGKHAIJBDPH;
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH.Clone();
		LGJDDGMNIOL = FAGMGGJEEDO.LGJDDGMNIOL.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KEGLGAPEGLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KEGLGAPEGLD);
		}
		HHBILMIFPBH.WriteTo(PIDKCNDGKEF, EDIEHOJIECM);
		LGJDDGMNIOL.WriteTo(PIDKCNDGKEF, BNJIBKFDHNE);
	}

	[DebuggerNonUserCode]
	public LBFLJAKKFNM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LBFLJAKKFNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KEGLGAPEGLD != FAGMGGJEEDO.KEGLGAPEGLD)
		{
			return false;
		}
		if (!HHBILMIFPBH.Equals(FAGMGGJEEDO.HHBILMIFPBH))
		{
			return false;
		}
		if (!LGJDDGMNIOL.Equals(FAGMGGJEEDO.LGJDDGMNIOL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KEGLGAPEGLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEGLGAPEGLD);
		}
		num += HHBILMIFPBH.CalculateSize(EDIEHOJIECM);
		return num + LGJDDGMNIOL.CalculateSize(BNJIBKFDHNE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LBFLJAKKFNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KEGLGAPEGLD != 0)
			{
				KEGLGAPEGLD = FAGMGGJEEDO.KEGLGAPEGLD;
			}
			HHBILMIFPBH.Add(FAGMGGJEEDO.HHBILMIFPBH);
			LGJDDGMNIOL.Add(FAGMGGJEEDO.LGJDDGMNIOL);
		}
	}

	public override long GetID()
	{
		return KEGLGAPEGLD;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KEGLGAPEGLD != 0)
		{
			num ^= KEGLGAPEGLD.GetHashCode();
		}
		num ^= HHBILMIFPBH.GetHashCode();
		return num ^ LGJDDGMNIOL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LBFLJAKKFNM Clone()
	{
		return new LBFLJAKKFNM(this);
	}
}
