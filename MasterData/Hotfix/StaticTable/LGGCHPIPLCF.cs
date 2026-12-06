using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LGGCHPIPLCF : FNJFJGIKAEC, IMessage<LGGCHPIPLCF>, IMessage, IEquatable<LGGCHPIPLCF>, IDeepCloneable<LGGCHPIPLCF>
{
	private static readonly MessageParser<LGGCHPIPLCF> MMNJJHHIGGP = new MessageParser<LGGCHPIPLCF>(() => new LGGCHPIPLCF());

	public const int CGNNEPFCHOO = 1;

	private uint KCLFNBNBGPJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LGGCHPIPLCF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeItemReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NKFCJKEFDIC
	{
		get
		{
			return KCLFNBNBGPJ;
		}
		set
		{
			KCLFNBNBGPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGGCHPIPLCF);
	}

	[DebuggerNonUserCode]
	public LGGCHPIPLCF()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NKFCJKEFDIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKFCJKEFDIC);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(LGGCHPIPLCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NKFCJKEFDIC != FAGMGGJEEDO.NKFCJKEFDIC)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return NKFCJKEFDIC;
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
				NKFCJKEFDIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NKFCJKEFDIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NKFCJKEFDIC);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LGGCHPIPLCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NKFCJKEFDIC != 0)
			{
				NKFCJKEFDIC = FAGMGGJEEDO.NKFCJKEFDIC;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public LGGCHPIPLCF(LGGCHPIPLCF FAGMGGJEEDO)
		: this()
	{
		KCLFNBNBGPJ = FAGMGGJEEDO.KCLFNBNBGPJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public LGGCHPIPLCF Clone()
	{
		return new LGGCHPIPLCF(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NKFCJKEFDIC != 0)
		{
			num ^= NKFCJKEFDIC.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}
}
