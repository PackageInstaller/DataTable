using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PKJECEPEIKC : IMessage<PKJECEPEIKC>, IMessage, IEquatable<PKJECEPEIKC>, IDeepCloneable<PKJECEPEIKC>, IBufferMessage
{
	private static readonly MessageParser<PKJECEPEIKC> MMNJJHHIGGP = new MessageParser<PKJECEPEIKC>(() => new PKJECEPEIKC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BBGHBODGCEN = 1;

	private uint MPHKNCJIKIE;

	public const int CLCNCIJILLL = 2;

	private static readonly FieldCodec<HBOBPFFKFAM> JAHDEKGOLIA = FieldCodec.ForMessage(18u, HBOBPFFKFAM.IDHIIDONIOL);

	private readonly RepeatedField<HBOBPFFKFAM> JAHCAJPGKKC = new RepeatedField<HBOBPFFKFAM>();

	public const int PJFOJPFPACA = 3;

	private uint CNMFGFIBJJE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PKJECEPEIKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NGLEMGIDJMF
	{
		get
		{
			return MPHKNCJIKIE;
		}
		set
		{
			MPHKNCJIKIE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HBOBPFFKFAM> CGEIPFNNNGC => JAHCAJPGKKC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BNFMIPDHKBK
	{
		get
		{
			return CNMFGFIBJJE;
		}
		set
		{
			CNMFGFIBJJE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PKJECEPEIKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NGLEMGIDJMF != 0)
			{
				NGLEMGIDJMF = FAGMGGJEEDO.NGLEMGIDJMF;
			}
			JAHCAJPGKKC.Add(FAGMGGJEEDO.JAHCAJPGKKC);
			if (FAGMGGJEEDO.BNFMIPDHKBK != 0)
			{
				BNFMIPDHKBK = FAGMGGJEEDO.BNFMIPDHKBK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
			case 8u:
				NGLEMGIDJMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				JAHCAJPGKKC.AddEntriesFrom(ref NJLELAOLJLP, JAHDEKGOLIA);
				break;
			case 24u:
				BNFMIPDHKBK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NGLEMGIDJMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NGLEMGIDJMF);
		}
		JAHCAJPGKKC.WriteTo(ref PIDKCNDGKEF, JAHDEKGOLIA);
		if (BNFMIPDHKBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BNFMIPDHKBK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PKJECEPEIKC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PKJECEPEIKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NGLEMGIDJMF != FAGMGGJEEDO.NGLEMGIDJMF)
		{
			return false;
		}
		if (!JAHCAJPGKKC.Equals(FAGMGGJEEDO.JAHCAJPGKKC))
		{
			return false;
		}
		if (BNFMIPDHKBK != FAGMGGJEEDO.BNFMIPDHKBK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKJECEPEIKC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKJECEPEIKC(PKJECEPEIKC FAGMGGJEEDO)
		: this()
	{
		MPHKNCJIKIE = FAGMGGJEEDO.MPHKNCJIKIE;
		JAHCAJPGKKC = FAGMGGJEEDO.JAHCAJPGKKC.Clone();
		CNMFGFIBJJE = FAGMGGJEEDO.CNMFGFIBJJE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PKJECEPEIKC Clone()
	{
		return new PKJECEPEIKC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NGLEMGIDJMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLEMGIDJMF);
		}
		num += JAHCAJPGKKC.CalculateSize(JAHDEKGOLIA);
		if (BNFMIPDHKBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNFMIPDHKBK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NGLEMGIDJMF != 0)
		{
			num ^= NGLEMGIDJMF.GetHashCode();
		}
		num ^= JAHCAJPGKKC.GetHashCode();
		if (BNFMIPDHKBK != 0)
		{
			num ^= BNFMIPDHKBK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
