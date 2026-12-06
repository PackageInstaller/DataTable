using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DKBLEJMPCPE : IMessage<DKBLEJMPCPE>, IMessage, IEquatable<DKBLEJMPCPE>, IDeepCloneable<DKBLEJMPCPE>, IBufferMessage
{
	private static readonly MessageParser<DKBLEJMPCPE> MMNJJHHIGGP = new MessageParser<DKBLEJMPCPE>(() => new DKBLEJMPCPE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IHILEHLCADF = 1;

	private int AALNFNGBMLP;

	public const int AONOAIBODND = 2;

	private static readonly FieldCodec<string> AAGFHNIIIEF = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> HFIHPKENMCJ = new RepeatedField<string>();

	public const int MDFKNMELKPJ = 3;

	private string DOAIPJOLGCB = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DKBLEJMPCPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SensitiveWordInjectionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> HDHMIKAJJJD => HFIHPKENMCJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EPAKOPAEEKK
	{
		get
		{
			return DOAIPJOLGCB;
		}
		set
		{
			DOAIPJOLGCB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKBLEJMPCPE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DKBLEJMPCPE(DKBLEJMPCPE FAGMGGJEEDO)
		: this()
	{
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		HFIHPKENMCJ = FAGMGGJEEDO.HFIHPKENMCJ.Clone();
		DOAIPJOLGCB = FAGMGGJEEDO.DOAIPJOLGCB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DKBLEJMPCPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		if (!HFIHPKENMCJ.Equals(FAGMGGJEEDO.HFIHPKENMCJ))
		{
			return false;
		}
		if (EPAKOPAEEKK != FAGMGGJEEDO.EPAKOPAEEKK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FKDGELDHGHP != 0)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		num ^= HFIHPKENMCJ.GetHashCode();
		if (EPAKOPAEEKK.Length != 0)
		{
			num ^= EPAKOPAEEKK.GetHashCode();
		}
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
		if (FKDGELDHGHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FKDGELDHGHP);
		}
		num += HFIHPKENMCJ.CalculateSize(AAGFHNIIIEF);
		if (EPAKOPAEEKK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EPAKOPAEEKK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKBLEJMPCPE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKBLEJMPCPE Clone()
	{
		return new DKBLEJMPCPE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FKDGELDHGHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(FKDGELDHGHP);
		}
		HFIHPKENMCJ.WriteTo(ref PIDKCNDGKEF, AAGFHNIIIEF);
		if (EPAKOPAEEKK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EPAKOPAEEKK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DKBLEJMPCPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FKDGELDHGHP != 0)
			{
				FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
			}
			HFIHPKENMCJ.Add(FAGMGGJEEDO.HFIHPKENMCJ);
			if (FAGMGGJEEDO.EPAKOPAEEKK.Length != 0)
			{
				EPAKOPAEEKK = FAGMGGJEEDO.EPAKOPAEEKK;
			}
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
			case 8u:
				FKDGELDHGHP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				HFIHPKENMCJ.AddEntriesFrom(ref NJLELAOLJLP, AAGFHNIIIEF);
				break;
			case 26u:
				EPAKOPAEEKK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
