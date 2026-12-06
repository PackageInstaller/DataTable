using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JFCBHDFDPPC : FNJFJGIKAEC, IMessage<JFCBHDFDPPC>, IMessage, IEquatable<JFCBHDFDPPC>, IDeepCloneable<JFCBHDFDPPC>
{
	private static readonly MessageParser<JFCBHDFDPPC> MMNJJHHIGGP = new MessageParser<JFCBHDFDPPC>(() => new JFCBHDFDPPC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OMGIHBDPKLA = 2;

	private string HNJNDOOFJEO = "";

	public const int GBDHDCOKKAH = 3;

	private static readonly MapField<string, uint>.Codec LDGGEPKJMBN = new MapField<string, uint>.Codec(FieldCodec.ForString(10u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<string, uint> HCOJDKJBFPP = new MapField<string, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JFCBHDFDPPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioQuoteSpineReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PEJHJCMIFHL
	{
		get
		{
			return HNJNDOOFJEO;
		}
		set
		{
			HNJNDOOFJEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, uint> EGMMPPMFOHG => HCOJDKJBFPP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string ENLMGGLOEFO => PEJHJCMIFHL;

	public MapField<string, uint> HDHHLCDLDGK => EGMMPPMFOHG;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PEJHJCMIFHL);
		}
		return num + HCOJDKJBFPP.CalculateSize(LDGGEPKJMBN);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PEJHJCMIFHL);
		}
		HCOJDKJBFPP.WriteTo(PIDKCNDGKEF, LDGGEPKJMBN);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JFCBHDFDPPC(JFCBHDFDPPC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HNJNDOOFJEO = FAGMGGJEEDO.HNJNDOOFJEO;
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP.Clone();
	}

	[DebuggerNonUserCode]
	public JFCBHDFDPPC Clone()
	{
		return new JFCBHDFDPPC(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num ^= PEJHJCMIFHL.GetHashCode();
		}
		return num ^ EGMMPPMFOHG.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JFCBHDFDPPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PEJHJCMIFHL.Length != 0)
			{
				PEJHJCMIFHL = FAGMGGJEEDO.PEJHJCMIFHL;
			}
			HCOJDKJBFPP.Add(FAGMGGJEEDO.HCOJDKJBFPP);
		}
	}

	[DebuggerNonUserCode]
	public JFCBHDFDPPC()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFCBHDFDPPC);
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
			case 18u:
				PEJHJCMIFHL = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				HCOJDKJBFPP.AddEntriesFrom(NJLELAOLJLP, LDGGEPKJMBN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JFCBHDFDPPC FAGMGGJEEDO)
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
		if (PEJHJCMIFHL != FAGMGGJEEDO.PEJHJCMIFHL)
		{
			return false;
		}
		if (!EGMMPPMFOHG.Equals(FAGMGGJEEDO.EGMMPPMFOHG))
		{
			return false;
		}
		return true;
	}
}
