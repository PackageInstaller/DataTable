using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KFMOPJKFOCG : IMessage<KFMOPJKFOCG>, IMessage, IEquatable<KFMOPJKFOCG>, IDeepCloneable<KFMOPJKFOCG>, IBufferMessage
{
	private static readonly MessageParser<KFMOPJKFOCG> MMNJJHHIGGP = new MessageParser<KFMOPJKFOCG>(() => new KFMOPJKFOCG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int COEEICPBIID = 2;

	private static readonly FieldCodec<uint> ENPAJNOHFAI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LMNBEJEBEOE = new RepeatedField<uint>();

	public const int EBLMBHEPKHH = 3;

	private int OCGMNMPONOL;

	public const int JJOPEMAPEIE = 4;

	private int JEGJFCJIDPJ;

	public const int DCLLDCMHPNA = 5;

	private int GEHJBBKIMIE;

	public const int CFHHGIJBMLF = 6;

	private int BPLNAJNHKCF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KFMOPJKFOCG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(31);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PPGIAPCPFCP => LMNBEJEBEOE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PBJEEHCPPDJ
	{
		get
		{
			return OCGMNMPONOL;
		}
		set
		{
			OCGMNMPONOL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AFPCDFBNIMF
	{
		get
		{
			return JEGJFCJIDPJ;
		}
		set
		{
			JEGJFCJIDPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ILMNBOKEIIO
	{
		get
		{
			return GEHJBBKIMIE;
		}
		set
		{
			GEHJBBKIMIE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CBECDDGNJBP
	{
		get
		{
			return BPLNAJNHKCF;
		}
		set
		{
			BPLNAJNHKCF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KFMOPJKFOCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			LMNBEJEBEOE.Add(FAGMGGJEEDO.LMNBEJEBEOE);
			if (FAGMGGJEEDO.PBJEEHCPPDJ != 0)
			{
				PBJEEHCPPDJ = FAGMGGJEEDO.PBJEEHCPPDJ;
			}
			if (FAGMGGJEEDO.AFPCDFBNIMF != 0)
			{
				AFPCDFBNIMF = FAGMGGJEEDO.AFPCDFBNIMF;
			}
			if (FAGMGGJEEDO.ILMNBOKEIIO != 0)
			{
				ILMNBOKEIIO = FAGMGGJEEDO.ILMNBOKEIIO;
			}
			if (FAGMGGJEEDO.CBECDDGNJBP != 0)
			{
				CBECDDGNJBP = FAGMGGJEEDO.CBECDDGNJBP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMOPJKFOCG(KFMOPJKFOCG FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		LMNBEJEBEOE = FAGMGGJEEDO.LMNBEJEBEOE.Clone();
		OCGMNMPONOL = FAGMGGJEEDO.OCGMNMPONOL;
		JEGJFCJIDPJ = FAGMGGJEEDO.JEGJFCJIDPJ;
		GEHJBBKIMIE = FAGMGGJEEDO.GEHJBBKIMIE;
		BPLNAJNHKCF = FAGMGGJEEDO.BPLNAJNHKCF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
			case 18u:
				LMNBEJEBEOE.AddEntriesFrom(ref NJLELAOLJLP, ENPAJNOHFAI);
				break;
			case 24u:
				PBJEEHCPPDJ = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				AFPCDFBNIMF = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				ILMNBOKEIIO = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				CBECDDGNJBP = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFMOPJKFOCG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMOPJKFOCG Clone()
	{
		return new KFMOPJKFOCG(this);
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
		if (PBJEEHCPPDJ != 0)
		{
			num ^= PBJEEHCPPDJ.GetHashCode();
		}
		if (AFPCDFBNIMF != 0)
		{
			num ^= AFPCDFBNIMF.GetHashCode();
		}
		if (ILMNBOKEIIO != 0)
		{
			num ^= ILMNBOKEIIO.GetHashCode();
		}
		if (CBECDDGNJBP != 0)
		{
			num ^= CBECDDGNJBP.GetHashCode();
		}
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
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		LMNBEJEBEOE.WriteTo(ref PIDKCNDGKEF, ENPAJNOHFAI);
		if (PBJEEHCPPDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(PBJEEHCPPDJ);
		}
		if (AFPCDFBNIMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(AFPCDFBNIMF);
		}
		if (ILMNBOKEIIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(ILMNBOKEIIO);
		}
		if (CBECDDGNJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(CBECDDGNJBP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMOPJKFOCG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KFMOPJKFOCG FAGMGGJEEDO)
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
		if (PBJEEHCPPDJ != FAGMGGJEEDO.PBJEEHCPPDJ)
		{
			return false;
		}
		if (AFPCDFBNIMF != FAGMGGJEEDO.AFPCDFBNIMF)
		{
			return false;
		}
		if (ILMNBOKEIIO != FAGMGGJEEDO.ILMNBOKEIIO)
		{
			return false;
		}
		if (CBECDDGNJBP != FAGMGGJEEDO.CBECDDGNJBP)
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
		if (PBJEEHCPPDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PBJEEHCPPDJ);
		}
		if (AFPCDFBNIMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AFPCDFBNIMF);
		}
		if (ILMNBOKEIIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ILMNBOKEIIO);
		}
		if (CBECDDGNJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CBECDDGNJBP);
		}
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
}
