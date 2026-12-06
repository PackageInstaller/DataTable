using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CPGDOJEFKCM : FNJFJGIKAEC, IMessage<CPGDOJEFKCM>, IMessage, IEquatable<CPGDOJEFKCM>, IDeepCloneable<CPGDOJEFKCM>
{
	private static readonly MessageParser<CPGDOJEFKCM> MMNJJHHIGGP = new MessageParser<CPGDOJEFKCM>(() => new CPGDOJEFKCM());

	public const int CGDDCGPLKOD = 1;

	private uint AMCDDDJBMLH;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CPGDOJEFKCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BasicAffixIdReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MLAMNJDJEGI
	{
		get
		{
			return AMCDDDJBMLH;
		}
		set
		{
			AMCDDDJBMLH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	public override long GetID()
	{
		return MLAMNJDJEGI;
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
				MLAMNJDJEGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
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
		if (MLAMNJDJEGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLAMNJDJEGI);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPGDOJEFKCM);
	}

	[DebuggerNonUserCode]
	public bool Equals(CPGDOJEFKCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MLAMNJDJEGI != FAGMGGJEEDO.MLAMNJDJEGI)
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
		if (MLAMNJDJEGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MLAMNJDJEGI);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CPGDOJEFKCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MLAMNJDJEGI != 0)
			{
				MLAMNJDJEGI = FAGMGGJEEDO.MLAMNJDJEGI;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MLAMNJDJEGI != 0)
		{
			num ^= MLAMNJDJEGI.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CPGDOJEFKCM()
	{
	}

	[DebuggerNonUserCode]
	public CPGDOJEFKCM Clone()
	{
		return new CPGDOJEFKCM(this);
	}

	[DebuggerNonUserCode]
	public CPGDOJEFKCM(CPGDOJEFKCM FAGMGGJEEDO)
		: this()
	{
		AMCDDDJBMLH = FAGMGGJEEDO.AMCDDDJBMLH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}
}
