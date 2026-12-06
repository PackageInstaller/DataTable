using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CKIPKDBGHPH : FNJFJGIKAEC, IMessage<CKIPKDBGHPH>, IMessage, IEquatable<CKIPKDBGHPH>, IDeepCloneable<CKIPKDBGHPH>
{
	private static readonly MessageParser<CKIPKDBGHPH> MMNJJHHIGGP = new MessageParser<CKIPKDBGHPH>(() => new CKIPKDBGHPH());

	public const int KFMBMDDLIFG = 1;

	private uint LIIDHDOPCFF;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CKIPKDBGHPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimWeeklyAReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MGDMLAGADBO
	{
		get
		{
			return LIIDHDOPCFF;
		}
		set
		{
			LIIDHDOPCFF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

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
				MGDMLAGADBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	public override long GetID()
	{
		return MGDMLAGADBO;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MGDMLAGADBO != 0)
		{
			num ^= MGDMLAGADBO.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CKIPKDBGHPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MGDMLAGADBO != 0)
			{
				MGDMLAGADBO = FAGMGGJEEDO.MGDMLAGADBO;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public CKIPKDBGHPH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CKIPKDBGHPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MGDMLAGADBO != FAGMGGJEEDO.MGDMLAGADBO)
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
	public CKIPKDBGHPH Clone()
	{
		return new CKIPKDBGHPH(this);
	}

	[DebuggerNonUserCode]
	public CKIPKDBGHPH(CKIPKDBGHPH FAGMGGJEEDO)
		: this()
	{
		LIIDHDOPCFF = FAGMGGJEEDO.LIIDHDOPCFF;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MGDMLAGADBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGDMLAGADBO);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MGDMLAGADBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MGDMLAGADBO);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKIPKDBGHPH);
	}
}
