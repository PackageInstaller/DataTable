using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NNCBAFBAFMB : IMessage<NNCBAFBAFMB>, IMessage, IEquatable<NNCBAFBAFMB>, IDeepCloneable<NNCBAFBAFMB>, IBufferMessage
{
	private static readonly MessageParser<NNCBAFBAFMB> MMNJJHHIGGP = new MessageParser<NNCBAFBAFMB>(() => new NNCBAFBAFMB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MJCJGJOMKKM = 1;

	private uint KKBONFOLMDJ;

	public const int BNPMIKNOMOO = 2;

	private static readonly FieldCodec<uint> FAEKDCBJGOD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JKJNACFOMCH = new RepeatedField<uint>();

	public const int NPKAJJOFGMC = 3;

	private static readonly FieldCodec<uint> JEPPIMANDCB = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DOIFLMFAFNM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NNCBAFBAFMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ODMAPFKNDAO
	{
		get
		{
			return KKBONFOLMDJ;
		}
		set
		{
			KKBONFOLMDJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ELJOPMMGKAH => JKJNACFOMCH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> KBOAENIGFPA => DOIFLMFAFNM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ODMAPFKNDAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODMAPFKNDAO);
		}
		num += JKJNACFOMCH.CalculateSize(FAEKDCBJGOD);
		num += DOIFLMFAFNM.CalculateSize(JEPPIMANDCB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNCBAFBAFMB(NNCBAFBAFMB FAGMGGJEEDO)
		: this()
	{
		KKBONFOLMDJ = FAGMGGJEEDO.KKBONFOLMDJ;
		JKJNACFOMCH = FAGMGGJEEDO.JKJNACFOMCH.Clone();
		DOIFLMFAFNM = FAGMGGJEEDO.DOIFLMFAFNM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NNCBAFBAFMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ODMAPFKNDAO != 0)
			{
				ODMAPFKNDAO = FAGMGGJEEDO.ODMAPFKNDAO;
			}
			JKJNACFOMCH.Add(FAGMGGJEEDO.JKJNACFOMCH);
			DOIFLMFAFNM.Add(FAGMGGJEEDO.DOIFLMFAFNM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNCBAFBAFMB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ODMAPFKNDAO != 0)
		{
			num ^= ODMAPFKNDAO.GetHashCode();
		}
		num ^= JKJNACFOMCH.GetHashCode();
		num ^= DOIFLMFAFNM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ODMAPFKNDAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ODMAPFKNDAO);
		}
		JKJNACFOMCH.WriteTo(ref PIDKCNDGKEF, FAEKDCBJGOD);
		DOIFLMFAFNM.WriteTo(ref PIDKCNDGKEF, JEPPIMANDCB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NNCBAFBAFMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ODMAPFKNDAO != FAGMGGJEEDO.ODMAPFKNDAO)
		{
			return false;
		}
		if (!JKJNACFOMCH.Equals(FAGMGGJEEDO.JKJNACFOMCH))
		{
			return false;
		}
		if (!DOIFLMFAFNM.Equals(FAGMGGJEEDO.DOIFLMFAFNM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNCBAFBAFMB Clone()
	{
		return new NNCBAFBAFMB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNCBAFBAFMB()
	{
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
				ODMAPFKNDAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JKJNACFOMCH.AddEntriesFrom(ref NJLELAOLJLP, FAEKDCBJGOD);
				break;
			case 24u:
			case 26u:
				DOIFLMFAFNM.AddEntriesFrom(ref NJLELAOLJLP, JEPPIMANDCB);
				break;
			}
		}
	}
}
