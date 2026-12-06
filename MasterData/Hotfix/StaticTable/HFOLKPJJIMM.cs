using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HFOLKPJJIMM : FNJFJGIKAEC, IMessage<HFOLKPJJIMM>, IMessage, IEquatable<HFOLKPJJIMM>, IDeepCloneable<HFOLKPJJIMM>
{
	private static readonly MessageParser<HFOLKPJJIMM> MMNJJHHIGGP = new MessageParser<HFOLKPJJIMM>(() => new HFOLKPJJIMM());

	public const int MIEOHHEGMIH = 1;

	private uint NHAPGKCAHED;

	public const int PIJKEPAOJEA = 2;

	private string APPNJKHJIBP = "";

	public const int EOONIDLKKKI = 3;

	private static readonly FieldCodec<string> OLHJLPONLFM = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> COLABIBCIOP = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<HFOLKPJJIMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioQuoteCommonReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NHAPGKCAHED;
		}
		set
		{
			NHAPGKCAHED = value;
		}
	}

	[DebuggerNonUserCode]
	public string CDMENPMEJKC
	{
		get
		{
			return APPNJKHJIBP;
		}
		set
		{
			APPNJKHJIBP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> CHEAELPIOAD => COLABIBCIOP;

	public uint FFEKBIMOLKK => BJHIGAPDGBP;

	public string CEICEILDIAL => CDMENPMEJKC;

	public RepeatedField<string> DNKFFIHDCNP => CHEAELPIOAD;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (CDMENPMEJKC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(CDMENPMEJKC);
		}
		COLABIBCIOP.WriteTo(PIDKCNDGKEF, OLHJLPONLFM);
	}

	[DebuggerNonUserCode]
	public bool Equals(HFOLKPJJIMM FAGMGGJEEDO)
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
		if (CDMENPMEJKC != FAGMGGJEEDO.CDMENPMEJKC)
		{
			return false;
		}
		if (!COLABIBCIOP.Equals(FAGMGGJEEDO.COLABIBCIOP))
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				CDMENPMEJKC = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				COLABIBCIOP.AddEntriesFrom(NJLELAOLJLP, OLHJLPONLFM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CDMENPMEJKC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CDMENPMEJKC);
		}
		return num + COLABIBCIOP.CalculateSize(OLHJLPONLFM);
	}

	[DebuggerNonUserCode]
	public HFOLKPJJIMM()
	{
	}

	[DebuggerNonUserCode]
	public HFOLKPJJIMM(HFOLKPJJIMM FAGMGGJEEDO)
		: this()
	{
		NHAPGKCAHED = FAGMGGJEEDO.NHAPGKCAHED;
		APPNJKHJIBP = FAGMGGJEEDO.APPNJKHJIBP;
		COLABIBCIOP = FAGMGGJEEDO.COLABIBCIOP.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFOLKPJJIMM);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CDMENPMEJKC.Length != 0)
		{
			num ^= CDMENPMEJKC.GetHashCode();
		}
		return num ^ COLABIBCIOP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HFOLKPJJIMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CDMENPMEJKC.Length != 0)
			{
				CDMENPMEJKC = FAGMGGJEEDO.CDMENPMEJKC;
			}
			COLABIBCIOP.Add(FAGMGGJEEDO.COLABIBCIOP);
		}
	}

	[DebuggerNonUserCode]
	public HFOLKPJJIMM Clone()
	{
		return new HFOLKPJJIMM(this);
	}
}
