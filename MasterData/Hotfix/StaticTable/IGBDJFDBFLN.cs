using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IGBDJFDBFLN : FNJFJGIKAEC, IMessage<IGBDJFDBFLN>, IMessage, IEquatable<IGBDJFDBFLN>, IDeepCloneable<IGBDJFDBFLN>
{
	private static readonly MessageParser<IGBDJFDBFLN> MMNJJHHIGGP = new MessageParser<IGBDJFDBFLN>(() => new IGBDJFDBFLN());

	public const int EBGIPAHNIKB = 1;

	private uint DFKCGGKLBGL;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IGBDJFDBFLN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsQuestMainReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KAEHEKEHHOM
	{
		get
		{
			return DFKCGGKLBGL;
		}
		set
		{
			DFKCGGKLBGL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public IGBDJFDBFLN(IGBDJFDBFLN FAGMGGJEEDO)
		: this()
	{
		DFKCGGKLBGL = FAGMGGJEEDO.DFKCGGKLBGL;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IGBDJFDBFLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KAEHEKEHHOM != 0)
			{
				KAEHEKEHHOM = FAGMGGJEEDO.KAEHEKEHHOM;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IGBDJFDBFLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KAEHEKEHHOM != FAGMGGJEEDO.KAEHEKEHHOM)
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
		if (KAEHEKEHHOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KAEHEKEHHOM);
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
				KAEHEKEHHOM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IGBDJFDBFLN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGBDJFDBFLN);
	}

	public override long GetID()
	{
		return KAEHEKEHHOM;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KAEHEKEHHOM != 0)
		{
			num ^= KAEHEKEHHOM.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IGBDJFDBFLN Clone()
	{
		return new IGBDJFDBFLN(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KAEHEKEHHOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAEHEKEHHOM);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
