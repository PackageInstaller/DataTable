using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NAJJEDJCNIP : IMessage<NAJJEDJCNIP>, IMessage, IEquatable<NAJJEDJCNIP>, IDeepCloneable<NAJJEDJCNIP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NAJJEDJCNIP> MMNJJHHIGGP = new MessageParser<NAJJEDJCNIP>(() => new NAJJEDJCNIP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FNODPMBBJFL = 2;

	private static readonly FieldCodec<HDOGMOGJNHB> LNKNAKKBGCM = FieldCodec.ForMessage(18u, HDOGMOGJNHB.IDHIIDONIOL);

	private readonly RepeatedField<HDOGMOGJNHB> CJIANMPGLNO = new RepeatedField<HDOGMOGJNHB>();

	public const int EDCAOKIPNIF = 3;

	private static readonly FieldCodec<NANLLPPKPBO> LNFOFPGFDDE = FieldCodec.ForMessage(26u, NANLLPPKPBO.IDHIIDONIOL);

	private readonly RepeatedField<NANLLPPKPBO> FJJOOEBBFGH = new RepeatedField<NANLLPPKPBO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NAJJEDJCNIP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HDOGMOGJNHB> KKCNHFMMJPK => CJIANMPGLNO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NANLLPPKPBO> FAHLBOIGAKA => FJJOOEBBFGH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NAJJEDJCNIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CJIANMPGLNO.Equals(FAGMGGJEEDO.CJIANMPGLNO))
		{
			return false;
		}
		if (!FJJOOEBBFGH.Equals(FAGMGGJEEDO.FJJOOEBBFGH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 18u:
				CJIANMPGLNO.AddEntriesFrom(ref NJLELAOLJLP, LNKNAKKBGCM);
				break;
			case 26u:
				FJJOOEBBFGH.AddEntriesFrom(ref NJLELAOLJLP, LNFOFPGFDDE);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11512u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAJJEDJCNIP(NAJJEDJCNIP FAGMGGJEEDO)
		: this()
	{
		CJIANMPGLNO = FAGMGGJEEDO.CJIANMPGLNO.Clone();
		FJJOOEBBFGH = FAGMGGJEEDO.FJJOOEBBFGH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAJJEDJCNIP Clone()
	{
		return new NAJJEDJCNIP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NAJJEDJCNIP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NAJJEDJCNIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJIANMPGLNO.Add(FAGMGGJEEDO.CJIANMPGLNO);
			FJJOOEBBFGH.Add(FAGMGGJEEDO.FJJOOEBBFGH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CJIANMPGLNO.GetHashCode();
		num ^= FJJOOEBBFGH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public NAJJEDJCNIP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJIANMPGLNO.WriteTo(ref PIDKCNDGKEF, LNKNAKKBGCM);
		FJJOOEBBFGH.WriteTo(ref PIDKCNDGKEF, LNFOFPGFDDE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CJIANMPGLNO.CalculateSize(LNKNAKKBGCM);
		num += FJJOOEBBFGH.CalculateSize(LNFOFPGFDDE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
