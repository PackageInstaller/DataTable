using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APNGBKIIAJG : IMessage<APNGBKIIAJG>, IMessage, IEquatable<APNGBKIIAJG>, IDeepCloneable<APNGBKIIAJG>, IBufferMessage
{
	private static readonly MessageParser<APNGBKIIAJG> MMNJJHHIGGP = new MessageParser<APNGBKIIAJG>(() => new APNGBKIIAJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int COEEICPBIID = 2;

	private static readonly FieldCodec<uint> ENPAJNOHFAI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LMNBEJEBEOE = new RepeatedField<uint>();

	public const int FCGAMPBBNOL = 3;

	private int DLJDEEMDEBK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<APNGBKIIAJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MPBGKOFLLMF.AJBGJDMNCDO.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PPGIAPCPFCP => LMNBEJEBEOE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ECPHDCOPOIK
	{
		get
		{
			return DLJDEEMDEBK;
		}
		set
		{
			DLJDEEMDEBK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public APNGBKIIAJG(APNGBKIIAJG FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		LMNBEJEBEOE = FAGMGGJEEDO.LMNBEJEBEOE.Clone();
		DLJDEEMDEBK = FAGMGGJEEDO.DLJDEEMDEBK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(APNGBKIIAJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (!LMNBEJEBEOE.Equals(FAGMGGJEEDO.LMNBEJEBEOE))
		{
			return false;
		}
		if (ECPHDCOPOIK != FAGMGGJEEDO.ECPHDCOPOIK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public APNGBKIIAJG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		num += LMNBEJEBEOE.CalculateSize(ENPAJNOHFAI);
		if (ECPHDCOPOIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ECPHDCOPOIK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APNGBKIIAJG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(APNGBKIIAJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			LMNBEJEBEOE.Add(FAGMGGJEEDO.LMNBEJEBEOE);
			if (FAGMGGJEEDO.ECPHDCOPOIK != 0)
			{
				ECPHDCOPOIK = FAGMGGJEEDO.ECPHDCOPOIK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
			case 18u:
				LMNBEJEBEOE.AddEntriesFrom(ref NJLELAOLJLP, ENPAJNOHFAI);
				break;
			case 24u:
				ECPHDCOPOIK = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		LMNBEJEBEOE.WriteTo(ref PIDKCNDGKEF, ENPAJNOHFAI);
		if (ECPHDCOPOIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(ECPHDCOPOIK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public APNGBKIIAJG Clone()
	{
		return new APNGBKIIAJG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		num ^= LMNBEJEBEOE.GetHashCode();
		if (ECPHDCOPOIK != 0)
		{
			num ^= ECPHDCOPOIK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
