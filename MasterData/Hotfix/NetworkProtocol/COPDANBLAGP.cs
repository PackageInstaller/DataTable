using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class COPDANBLAGP : IMessage<COPDANBLAGP>, IMessage, IEquatable<COPDANBLAGP>, IDeepCloneable<COPDANBLAGP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<COPDANBLAGP> MMNJJHHIGGP = new MessageParser<COPDANBLAGP>(() => new COPDANBLAGP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OACLHDKMCDJ = 1;

	private static readonly FieldCodec<uint> FKFBHKMOJOK = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> HJJNPMCDJCE = new RepeatedField<uint>();

	public const int JHLDCMFAEAO = 2;

	private uint ENNPOHBJMLH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<COPDANBLAGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(80);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DMBONGBCKOO => HJJNPMCDJCE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OHNDMNKIOLK
	{
		get
		{
			return ENNPOHBJMLH;
		}
		set
		{
			ENNPOHBJMLH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as COPDANBLAGP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public COPDANBLAGP(COPDANBLAGP FAGMGGJEEDO)
		: this()
	{
		HJJNPMCDJCE = FAGMGGJEEDO.HJJNPMCDJCE.Clone();
		ENNPOHBJMLH = FAGMGGJEEDO.ENNPOHBJMLH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public COPDANBLAGP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(COPDANBLAGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HJJNPMCDJCE.Add(FAGMGGJEEDO.HJJNPMCDJCE);
			if (FAGMGGJEEDO.OHNDMNKIOLK != 0)
			{
				OHNDMNKIOLK = FAGMGGJEEDO.OHNDMNKIOLK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 29029u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += HJJNPMCDJCE.CalculateSize(FKFBHKMOJOK);
		if (OHNDMNKIOLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHNDMNKIOLK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HJJNPMCDJCE.GetHashCode();
		if (OHNDMNKIOLK != 0)
		{
			num ^= OHNDMNKIOLK.GetHashCode();
		}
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
	public COPDANBLAGP Clone()
	{
		return new COPDANBLAGP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(COPDANBLAGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HJJNPMCDJCE.Equals(FAGMGGJEEDO.HJJNPMCDJCE))
		{
			return false;
		}
		if (OHNDMNKIOLK != FAGMGGJEEDO.OHNDMNKIOLK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HJJNPMCDJCE.WriteTo(ref PIDKCNDGKEF, FKFBHKMOJOK);
		if (OHNDMNKIOLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OHNDMNKIOLK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			case 10u:
				HJJNPMCDJCE.AddEntriesFrom(ref NJLELAOLJLP, FKFBHKMOJOK);
				break;
			case 16u:
				OHNDMNKIOLK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
