using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JOMGLNKKGBO : FNJFJGIKAEC, IMessage<JOMGLNKKGBO>, IMessage, IEquatable<JOMGLNKKGBO>, IDeepCloneable<JOMGLNKKGBO>
{
	private static readonly MessageParser<JOMGLNKKGBO> MMNJJHHIGGP = new MessageParser<JOMGLNKKGBO>(() => new JOMGLNKKGBO());

	public const int HFDLKKPBGMD = 1;

	private uint FBAJIIGFCDL;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JOMGLNKKGBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportSkillGroupReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NFNADNDJAHI
	{
		get
		{
			return FBAJIIGFCDL;
		}
		set
		{
			FBAJIIGFCDL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NFNADNDJAHI != 0)
		{
			num ^= NFNADNDJAHI.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(JOMGLNKKGBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NFNADNDJAHI != FAGMGGJEEDO.NFNADNDJAHI)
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
				NFNADNDJAHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JOMGLNKKGBO(JOMGLNKKGBO FAGMGGJEEDO)
		: this()
	{
		FBAJIIGFCDL = FAGMGGJEEDO.FBAJIIGFCDL;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NFNADNDJAHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NFNADNDJAHI);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JOMGLNKKGBO Clone()
	{
		return new JOMGLNKKGBO(this);
	}

	public override long GetID()
	{
		return NFNADNDJAHI;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOMGLNKKGBO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NFNADNDJAHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFNADNDJAHI);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public JOMGLNKKGBO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JOMGLNKKGBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NFNADNDJAHI != 0)
			{
				NFNADNDJAHI = FAGMGGJEEDO.NFNADNDJAHI;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}
}
