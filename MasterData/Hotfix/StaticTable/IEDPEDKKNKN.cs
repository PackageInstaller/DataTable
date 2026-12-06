using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IEDPEDKKNKN : FNJFJGIKAEC, IMessage<IEDPEDKKNKN>, IMessage, IEquatable<IEDPEDKKNKN>, IDeepCloneable<IEDPEDKKNKN>
{
	private static readonly MessageParser<IEDPEDKKNKN> MMNJJHHIGGP = new MessageParser<IEDPEDKKNKN>(() => new IEDPEDKKNKN());

	public const int LKONAHJKMJB = 1;

	private uint AIPDAJBHIMC;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IEDPEDKKNKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponSkinReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GCJAINHDNIO
	{
		get
		{
			return AIPDAJBHIMC;
		}
		set
		{
			AIPDAJBHIMC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public IEDPEDKKNKN()
	{
	}

	public override long GetID()
	{
		return GCJAINHDNIO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GCJAINHDNIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GCJAINHDNIO);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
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
		if (GCJAINHDNIO != 0)
		{
			num ^= GCJAINHDNIO.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IEDPEDKKNKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GCJAINHDNIO != 0)
			{
				GCJAINHDNIO = FAGMGGJEEDO.GCJAINHDNIO;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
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
				GCJAINHDNIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEDPEDKKNKN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GCJAINHDNIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCJAINHDNIO);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public IEDPEDKKNKN(IEDPEDKKNKN FAGMGGJEEDO)
		: this()
	{
		AIPDAJBHIMC = FAGMGGJEEDO.AIPDAJBHIMC;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public IEDPEDKKNKN Clone()
	{
		return new IEDPEDKKNKN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IEDPEDKKNKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GCJAINHDNIO != FAGMGGJEEDO.GCJAINHDNIO)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}
}
