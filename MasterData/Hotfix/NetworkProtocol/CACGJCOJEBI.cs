using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CACGJCOJEBI : IMessage<CACGJCOJEBI>, IMessage, IEquatable<CACGJCOJEBI>, IDeepCloneable<CACGJCOJEBI>, IBufferMessage
{
	private static readonly MessageParser<CACGJCOJEBI> MMNJJHHIGGP = new MessageParser<CACGJCOJEBI>(() => new CACGJCOJEBI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int IOACPGGBLHF = 2;

	private static readonly FieldCodec<uint> JHBLMIFFJLP = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LLBJGCMHGNB = new RepeatedField<uint>();

	public const int NMKOGHOCEHL = 3;

	private static readonly FieldCodec<uint> EBFJDJNKLKJ = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DPJCEFBNKIO = new RepeatedField<uint>();

	public const int JCPFIHABGJF = 4;

	private int EBCFFIJJPBG;

	public const int GMIJBHMMJPH = 5;

	private int JCBGFDPAJJD;

	public const int DLBPNPLAJJP = 6;

	private int OFCCMBHIMEE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CACGJCOJEBI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> ECFHAPCIIDG => LLBJGCMHGNB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DJGHNDKLBGN => DPJCEFBNKIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JPHLHPBOONC
	{
		get
		{
			return OFCCMBHIMEE;
		}
		set
		{
			OFCCMBHIMEE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CACGJCOJEBI()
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
	public int CalculateSize()
	{
		int num = 0;
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += LLBJGCMHGNB.CalculateSize(JHBLMIFFJLP);
		num += DPJCEFBNKIO.CalculateSize(EBFJDJNKLKJ);
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FMGBEOFMIDM);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DLNMMODBIIJ);
		}
		if (JPHLHPBOONC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JPHLHPBOONC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		LLBJGCMHGNB.WriteTo(ref PIDKCNDGKEF, JHBLMIFFJLP);
		DPJCEFBNKIO.WriteTo(ref PIDKCNDGKEF, EBFJDJNKLKJ);
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(FMGBEOFMIDM);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(DLNMMODBIIJ);
		}
		if (JPHLHPBOONC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(JPHLHPBOONC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= LLBJGCMHGNB.GetHashCode();
		num ^= DPJCEFBNKIO.GetHashCode();
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (JPHLHPBOONC != 0)
		{
			num ^= JPHLHPBOONC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CACGJCOJEBI(CACGJCOJEBI FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		LLBJGCMHGNB = FAGMGGJEEDO.LLBJGCMHGNB.Clone();
		DPJCEFBNKIO = FAGMGGJEEDO.DPJCEFBNKIO.Clone();
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		OFCCMBHIMEE = FAGMGGJEEDO.OFCCMBHIMEE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CACGJCOJEBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!LLBJGCMHGNB.Equals(FAGMGGJEEDO.LLBJGCMHGNB))
		{
			return false;
		}
		if (!DPJCEFBNKIO.Equals(FAGMGGJEEDO.DPJCEFBNKIO))
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (JPHLHPBOONC != FAGMGGJEEDO.JPHLHPBOONC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LLBJGCMHGNB.AddEntriesFrom(ref NJLELAOLJLP, JHBLMIFFJLP);
				break;
			case 24u:
			case 26u:
				DPJCEFBNKIO.AddEntriesFrom(ref NJLELAOLJLP, EBFJDJNKLKJ);
				break;
			case 32u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				JPHLHPBOONC = NJLELAOLJLP.ReadInt32();
				break;
			}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CACGJCOJEBI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CACGJCOJEBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			LLBJGCMHGNB.Add(FAGMGGJEEDO.LLBJGCMHGNB);
			DPJCEFBNKIO.Add(FAGMGGJEEDO.DPJCEFBNKIO);
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
			{
				DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
			}
			if (FAGMGGJEEDO.JPHLHPBOONC != 0)
			{
				JPHLHPBOONC = FAGMGGJEEDO.JPHLHPBOONC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CACGJCOJEBI Clone()
	{
		return new CACGJCOJEBI(this);
	}
}
