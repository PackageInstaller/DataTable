using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AGBKCNCFBLL : FNJFJGIKAEC, IMessage<AGBKCNCFBLL>, IMessage, IEquatable<AGBKCNCFBLL>, IDeepCloneable<AGBKCNCFBLL>
{
	private static readonly MessageParser<AGBKCNCFBLL> MMNJJHHIGGP = new MessageParser<AGBKCNCFBLL>(() => new AGBKCNCFBLL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BDCAHBFMHFC = 2;

	private static readonly FieldCodec<uint> OJPMBLEKLLG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BJJHMLENIPI = new RepeatedField<uint>();

	public const int NBPDAODHMOL = 3;

	private JPKBLHJDOAI LLEPKJCIFOL;

	public const int LDDHLNFFKJE = 4;

	private string PIIEBCNACBJ = "";

	[DebuggerNonUserCode]
	public static MessageParser<AGBKCNCFBLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SpBuffTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OBADNIKPGMD => BJJHMLENIPI;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MIHAPKELLIE
	{
		get
		{
			return LLEPKJCIFOL;
		}
		set
		{
			LLEPKJCIFOL = value;
		}
	}

	[DebuggerNonUserCode]
	public string EKLCJLPPFLD
	{
		get
		{
			return PIIEBCNACBJ;
		}
		set
		{
			PIIEBCNACBJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> BNGPICBAHID => OBADNIKPGMD;

	public JPKBLHJDOAI HPHPGMCGKAH => MIHAPKELLIE;

	public string BJOBIPGAPOE => EKLCJLPPFLD;

	[DebuggerNonUserCode]
	public void MergeFrom(AGBKCNCFBLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		BJJHMLENIPI.Add(FAGMGGJEEDO.BJJHMLENIPI);
		if (FAGMGGJEEDO.LLEPKJCIFOL != null)
		{
			if (LLEPKJCIFOL == null)
			{
				LLEPKJCIFOL = new JPKBLHJDOAI();
			}
			MIHAPKELLIE.MergeFrom(FAGMGGJEEDO.MIHAPKELLIE);
		}
		if (FAGMGGJEEDO.EKLCJLPPFLD.Length != 0)
		{
			EKLCJLPPFLD = FAGMGGJEEDO.EKLCJLPPFLD;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGBKCNCFBLL);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += BJJHMLENIPI.CalculateSize(OJPMBLEKLLG);
		if (LLEPKJCIFOL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MIHAPKELLIE);
		}
		if (EKLCJLPPFLD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EKLCJLPPFLD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		BJJHMLENIPI.WriteTo(PIDKCNDGKEF, OJPMBLEKLLG);
		if (LLEPKJCIFOL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MIHAPKELLIE);
		}
		if (EKLCJLPPFLD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EKLCJLPPFLD);
		}
	}

	[DebuggerNonUserCode]
	public AGBKCNCFBLL(AGBKCNCFBLL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BJJHMLENIPI = FAGMGGJEEDO.BJJHMLENIPI.Clone();
		MIHAPKELLIE = ((FAGMGGJEEDO.LLEPKJCIFOL != null) ? FAGMGGJEEDO.MIHAPKELLIE.Clone() : null);
		PIIEBCNACBJ = FAGMGGJEEDO.PIIEBCNACBJ;
	}

	[DebuggerNonUserCode]
	public AGBKCNCFBLL Clone()
	{
		return new AGBKCNCFBLL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(AGBKCNCFBLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!BJJHMLENIPI.Equals(FAGMGGJEEDO.BJJHMLENIPI))
		{
			return false;
		}
		if (!object.Equals(MIHAPKELLIE, FAGMGGJEEDO.MIHAPKELLIE))
		{
			return false;
		}
		if (EKLCJLPPFLD != FAGMGGJEEDO.EKLCJLPPFLD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= BJJHMLENIPI.GetHashCode();
		if (LLEPKJCIFOL != null)
		{
			num ^= MIHAPKELLIE.GetHashCode();
		}
		if (EKLCJLPPFLD.Length != 0)
		{
			num ^= EKLCJLPPFLD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BJJHMLENIPI.AddEntriesFrom(NJLELAOLJLP, OJPMBLEKLLG);
				break;
			case 26u:
				if (LLEPKJCIFOL == null)
				{
					LLEPKJCIFOL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LLEPKJCIFOL);
				break;
			case 34u:
				EKLCJLPPFLD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AGBKCNCFBLL()
	{
	}
}
