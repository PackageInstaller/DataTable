using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMBLEKLMPNA : IMessage<FMBLEKLMPNA>, IMessage, IEquatable<FMBLEKLMPNA>, IDeepCloneable<FMBLEKLMPNA>, IBufferMessage
{
	private static readonly MessageParser<FMBLEKLMPNA> MMNJJHHIGGP = new MessageParser<FMBLEKLMPNA>(() => new FMBLEKLMPNA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HFAAAKJGJOP = 1;

	private uint JKCFEFNGCEE;

	public const int JNCGCLLOKFA = 2;

	private static readonly FieldCodec<uint> FDLDIJGAAKG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> AJLNFGKAMLA = new RepeatedField<uint>();

	public const int PCJFOOPADHE = 3;

	private bool BFLELCOAHJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FMBLEKLMPNA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CKOIJDCICBH
	{
		get
		{
			return JKCFEFNGCEE;
		}
		set
		{
			JKCFEFNGCEE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> CLBEPHNHPGJ => AJLNFGKAMLA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool BDMMJIDLNFC
	{
		get
		{
			return BFLELCOAHJI;
		}
		set
		{
			BFLELCOAHJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CKOIJDCICBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CKOIJDCICBH);
		}
		AJLNFGKAMLA.WriteTo(ref PIDKCNDGKEF, FDLDIJGAAKG);
		if (BDMMJIDLNFC)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(BDMMJIDLNFC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FMBLEKLMPNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CKOIJDCICBH != 0)
			{
				CKOIJDCICBH = FAGMGGJEEDO.CKOIJDCICBH;
			}
			AJLNFGKAMLA.Add(FAGMGGJEEDO.AJLNFGKAMLA);
			if (FAGMGGJEEDO.BDMMJIDLNFC)
			{
				BDMMJIDLNFC = FAGMGGJEEDO.BDMMJIDLNFC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMBLEKLMPNA(FMBLEKLMPNA FAGMGGJEEDO)
		: this()
	{
		JKCFEFNGCEE = FAGMGGJEEDO.JKCFEFNGCEE;
		AJLNFGKAMLA = FAGMGGJEEDO.AJLNFGKAMLA.Clone();
		BFLELCOAHJI = FAGMGGJEEDO.BFLELCOAHJI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMBLEKLMPNA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FMBLEKLMPNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CKOIJDCICBH != FAGMGGJEEDO.CKOIJDCICBH)
		{
			return false;
		}
		if (!AJLNFGKAMLA.Equals(FAGMGGJEEDO.AJLNFGKAMLA))
		{
			return false;
		}
		if (BDMMJIDLNFC != FAGMGGJEEDO.BDMMJIDLNFC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FMBLEKLMPNA Clone()
	{
		return new FMBLEKLMPNA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CKOIJDCICBH != 0)
		{
			num ^= CKOIJDCICBH.GetHashCode();
		}
		num ^= AJLNFGKAMLA.GetHashCode();
		if (BDMMJIDLNFC)
		{
			num ^= BDMMJIDLNFC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMBLEKLMPNA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CKOIJDCICBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKOIJDCICBH);
		}
		num += AJLNFGKAMLA.CalculateSize(FDLDIJGAAKG);
		if (BDMMJIDLNFC)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				CKOIJDCICBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				AJLNFGKAMLA.AddEntriesFrom(ref NJLELAOLJLP, FDLDIJGAAKG);
				break;
			case 24u:
				BDMMJIDLNFC = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
