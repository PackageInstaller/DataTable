using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class PLMLDLBNPGJ : IMessage<PLMLDLBNPGJ>, IMessage, IEquatable<PLMLDLBNPGJ>, IDeepCloneable<PLMLDLBNPGJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PLMLDLBNPGJ> MMNJJHHIGGP = new MessageParser<PLMLDLBNPGJ>(() => new PLMLDLBNPGJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FNODPMBBJFL = 2;

	private static readonly FieldCodec<FGNGPEKGNJE> LNKNAKKBGCM = FieldCodec.ForMessage(18u, FGNGPEKGNJE.IDHIIDONIOL);

	private readonly RepeatedField<FGNGPEKGNJE> CJIANMPGLNO = new RepeatedField<FGNGPEKGNJE>();

	public const int EDCAOKIPNIF = 3;

	private static readonly FieldCodec<NANLLPPKPBO> LNFOFPGFDDE = FieldCodec.ForMessage(26u, NANLLPPKPBO.IDHIIDONIOL);

	private readonly RepeatedField<NANLLPPKPBO> FJJOOEBBFGH = new RepeatedField<NANLLPPKPBO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PLMLDLBNPGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpHighReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FGNGPEKGNJE> KKCNHFMMJPK => CJIANMPGLNO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NANLLPPKPBO> FAHLBOIGAKA => FJJOOEBBFGH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PLMLDLBNPGJ FAGMGGJEEDO)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLMLDLBNPGJ);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PLMLDLBNPGJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLMLDLBNPGJ Clone()
	{
		return new PLMLDLBNPGJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PLMLDLBNPGJ(PLMLDLBNPGJ FAGMGGJEEDO)
		: this()
	{
		CJIANMPGLNO = FAGMGGJEEDO.CJIANMPGLNO.Clone();
		FJJOOEBBFGH = FAGMGGJEEDO.FJJOOEBBFGH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PLMLDLBNPGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJIANMPGLNO.Add(FAGMGGJEEDO.CJIANMPGLNO);
			FJJOOEBBFGH.Add(FAGMGGJEEDO.FJJOOEBBFGH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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

	public uint KGGCAEPMFHB()
	{
		return 20110u;
	}
}
