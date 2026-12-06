using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AKFNCLDMCCN : IMessage<AKFNCLDMCCN>, IMessage, IEquatable<AKFNCLDMCCN>, IDeepCloneable<AKFNCLDMCCN>, IBufferMessage
{
	private static readonly MessageParser<AKFNCLDMCCN> MMNJJHHIGGP = new MessageParser<AKFNCLDMCCN>(() => new AKFNCLDMCCN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BBGHBODGCEN = 1;

	private uint MPHKNCJIKIE;

	public const int CLCNCIJILLL = 2;

	private static readonly FieldCodec<HBOBPFFKFAM> JAHDEKGOLIA = FieldCodec.ForMessage(18u, HBOBPFFKFAM.IDHIIDONIOL);

	private readonly RepeatedField<HBOBPFFKFAM> JAHCAJPGKKC = new RepeatedField<HBOBPFFKFAM>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AKFNCLDMCCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ECMLJLBICPK.AJBGJDMNCDO.MessageTypes.get_Item(21);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HBOBPFFKFAM> CGEIPFNNNGC => JAHCAJPGKKC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKFNCLDMCCN()
	{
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
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKFNCLDMCCN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKFNCLDMCCN Clone()
	{
		return new AKFNCLDMCCN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AKFNCLDMCCN FAGMGGJEEDO)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AKFNCLDMCCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NGLEMGIDJMF != 0)
			{
				NGLEMGIDJMF = FAGMGGJEEDO.NGLEMGIDJMF;
			}
			JAHCAJPGKKC.Add(FAGMGGJEEDO.JAHCAJPGKKC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKFNCLDMCCN(AKFNCLDMCCN FAGMGGJEEDO)
		: this()
	{
		MPHKNCJIKIE = FAGMGGJEEDO.MPHKNCJIKIE;
		JAHCAJPGKKC = FAGMGGJEEDO.JAHCAJPGKKC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NGLEMGIDJMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLEMGIDJMF);
		}
		num += JAHCAJPGKKC.CalculateSize(JAHDEKGOLIA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
