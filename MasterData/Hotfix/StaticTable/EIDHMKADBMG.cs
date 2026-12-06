using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EIDHMKADBMG : FNJFJGIKAEC, IMessage<EIDHMKADBMG>, IMessage, IEquatable<EIDHMKADBMG>, IDeepCloneable<EIDHMKADBMG>
{
	private static readonly MessageParser<EIDHMKADBMG> MMNJJHHIGGP = new MessageParser<EIDHMKADBMG>(() => new EIDHMKADBMG());

	public const int BANFGNNJHPC = 1;

	private uint IIFEOLOMCAJ;

	public const int LCCPONNLFDL = 2;

	private static readonly FieldCodec<uint> DKBFFHNJCEB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GGFGHKEDIDM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EIDHMKADBMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimRecipeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GCKODEEJDMP
	{
		get
		{
			return IIFEOLOMCAJ;
		}
		set
		{
			IIFEOLOMCAJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PJANDAKLMFD => GGFGHKEDIDM;

	public override long GetID()
	{
		return GCKODEEJDMP;
	}

	[DebuggerNonUserCode]
	public bool Equals(EIDHMKADBMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GCKODEEJDMP != FAGMGGJEEDO.GCKODEEJDMP)
		{
			return false;
		}
		if (!GGFGHKEDIDM.Equals(FAGMGGJEEDO.GGFGHKEDIDM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EIDHMKADBMG Clone()
	{
		return new EIDHMKADBMG(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GCKODEEJDMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCKODEEJDMP);
		}
		return num + GGFGHKEDIDM.CalculateSize(DKBFFHNJCEB);
	}

	[DebuggerNonUserCode]
	public EIDHMKADBMG(EIDHMKADBMG FAGMGGJEEDO)
		: this()
	{
		IIFEOLOMCAJ = FAGMGGJEEDO.IIFEOLOMCAJ;
		GGFGHKEDIDM = FAGMGGJEEDO.GGFGHKEDIDM.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GCKODEEJDMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GCKODEEJDMP);
		}
		GGFGHKEDIDM.WriteTo(PIDKCNDGKEF, DKBFFHNJCEB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GCKODEEJDMP != 0)
		{
			num ^= GCKODEEJDMP.GetHashCode();
		}
		return num ^ GGFGHKEDIDM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EIDHMKADBMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GCKODEEJDMP != 0)
			{
				GCKODEEJDMP = FAGMGGJEEDO.GCKODEEJDMP;
			}
			GGFGHKEDIDM.Add(FAGMGGJEEDO.GGFGHKEDIDM);
		}
	}

	[DebuggerNonUserCode]
	public EIDHMKADBMG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIDHMKADBMG);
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
				GCKODEEJDMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				GGFGHKEDIDM.AddEntriesFrom(NJLELAOLJLP, DKBFFHNJCEB);
				break;
			}
		}
	}
}
