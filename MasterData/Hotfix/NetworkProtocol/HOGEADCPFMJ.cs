using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HOGEADCPFMJ : IMessage<HOGEADCPFMJ>, IMessage, IEquatable<HOGEADCPFMJ>, IDeepCloneable<HOGEADCPFMJ>, IBufferMessage
{
	private static readonly MessageParser<HOGEADCPFMJ> MMNJJHHIGGP = new MessageParser<HOGEADCPFMJ>(() => new HOGEADCPFMJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BCBLOBGAODH = 2;

	private uint IMLDNLIBBHC;

	public const int IICHPLCHFMO = 3;

	private static readonly FieldCodec<uint> MCOJBMAKHAD = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ICCOJKAPDMJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HOGEADCPFMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CLNNKKGPLNE
	{
		get
		{
			return IMLDNLIBBHC;
		}
		set
		{
			IMLDNLIBBHC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MFGJLCBHDMG => ICCOJKAPDMJ;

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
			case 16u:
				CLNNKKGPLNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				ICCOJKAPDMJ.AddEntriesFrom(ref NJLELAOLJLP, MCOJBMAKHAD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOGEADCPFMJ Clone()
	{
		return new HOGEADCPFMJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOGEADCPFMJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CLNNKKGPLNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CLNNKKGPLNE);
		}
		ICCOJKAPDMJ.WriteTo(ref PIDKCNDGKEF, MCOJBMAKHAD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CLNNKKGPLNE != 0)
		{
			num ^= CLNNKKGPLNE.GetHashCode();
		}
		num ^= ICCOJKAPDMJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOGEADCPFMJ(HOGEADCPFMJ FAGMGGJEEDO)
		: this()
	{
		IMLDNLIBBHC = FAGMGGJEEDO.IMLDNLIBBHC;
		ICCOJKAPDMJ = FAGMGGJEEDO.ICCOJKAPDMJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CLNNKKGPLNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CLNNKKGPLNE);
		}
		num += ICCOJKAPDMJ.CalculateSize(MCOJBMAKHAD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HOGEADCPFMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CLNNKKGPLNE != 0)
			{
				CLNNKKGPLNE = FAGMGGJEEDO.CLNNKKGPLNE;
			}
			ICCOJKAPDMJ.Add(FAGMGGJEEDO.ICCOJKAPDMJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public HOGEADCPFMJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HOGEADCPFMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CLNNKKGPLNE != FAGMGGJEEDO.CLNNKKGPLNE)
		{
			return false;
		}
		if (!ICCOJKAPDMJ.Equals(FAGMGGJEEDO.ICCOJKAPDMJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
