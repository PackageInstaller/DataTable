using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FDFNCKAOFJI : IMessage<FDFNCKAOFJI>, IMessage, IEquatable<FDFNCKAOFJI>, IDeepCloneable<FDFNCKAOFJI>, IBufferMessage
{
	private static readonly MessageParser<FDFNCKAOFJI> MMNJJHHIGGP = new MessageParser<FDFNCKAOFJI>(() => new FDFNCKAOFJI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAHOEIPAONE = 1;

	private static readonly FieldCodec<FBOJCHMIDBN> BIDFDCHFHDP = FieldCodec.ForMessage(10u, FBOJCHMIDBN.IDHIIDONIOL);

	private readonly RepeatedField<FBOJCHMIDBN> NHJMHOBNBMB = new RepeatedField<FBOJCHMIDBN>();

	public const int FOABDKGFPAI = 2;

	private static readonly FieldCodec<OACJHIJLPLI> NLNPAFLBJKK = FieldCodec.ForMessage(18u, OACJHIJLPLI.IDHIIDONIOL);

	private readonly RepeatedField<OACJHIJLPLI> JKLLAPJKENE = new RepeatedField<OACJHIJLPLI>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FDFNCKAOFJI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FBOJCHMIDBN> NBEKOOOAADI => NHJMHOBNBMB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OACJHIJLPLI> BDCPKEKDOPH => JKLLAPJKENE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDFNCKAOFJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FDFNCKAOFJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NHJMHOBNBMB.Equals(FAGMGGJEEDO.NHJMHOBNBMB))
		{
			return false;
		}
		if (!JKLLAPJKENE.Equals(FAGMGGJEEDO.JKLLAPJKENE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NHJMHOBNBMB.CalculateSize(BIDFDCHFHDP);
		num += JKLLAPJKENE.CalculateSize(NLNPAFLBJKK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NHJMHOBNBMB.GetHashCode();
		num ^= JKLLAPJKENE.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDFNCKAOFJI Clone()
	{
		return new FDFNCKAOFJI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDFNCKAOFJI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDFNCKAOFJI(FDFNCKAOFJI FAGMGGJEEDO)
		: this()
	{
		NHJMHOBNBMB = FAGMGGJEEDO.NHJMHOBNBMB.Clone();
		JKLLAPJKENE = FAGMGGJEEDO.JKLLAPJKENE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NHJMHOBNBMB.WriteTo(ref PIDKCNDGKEF, BIDFDCHFHDP);
		JKLLAPJKENE.WriteTo(ref PIDKCNDGKEF, NLNPAFLBJKK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FDFNCKAOFJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NHJMHOBNBMB.Add(FAGMGGJEEDO.NHJMHOBNBMB);
			JKLLAPJKENE.Add(FAGMGGJEEDO.JKLLAPJKENE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
			case 10u:
				NHJMHOBNBMB.AddEntriesFrom(ref NJLELAOLJLP, BIDFDCHFHDP);
				break;
			case 18u:
				JKLLAPJKENE.AddEntriesFrom(ref NJLELAOLJLP, NLNPAFLBJKK);
				break;
			}
		}
	}
}
