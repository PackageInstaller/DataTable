using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class HMEKHPMMHJP : IMessage<HMEKHPMMHJP>, IMessage, IEquatable<HMEKHPMMHJP>, IDeepCloneable<HMEKHPMMHJP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HMEKHPMMHJP> MMNJJHHIGGP = new MessageParser<HMEKHPMMHJP>(() => new HMEKHPMMHJP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PDHELLECKCD = 1;

	private uint HLOGBEGPADH;

	public const int OGCACODIJDP = 2;

	private IMNMPNCHLBG KCMMCIAIJLP;

	public const int IEFJDFIPEJE = 3;

	private static readonly FieldCodec<IMNMPNCHLBG> CAMAIAFEJCJ = FieldCodec.ForMessage(26u, IMNMPNCHLBG.IDHIIDONIOL);

	private readonly RepeatedField<IMNMPNCHLBG> MIPHPFNMFPF = new RepeatedField<IMNMPNCHLBG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HMEKHPMMHJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpHighReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FANFLJACHHG
	{
		get
		{
			return HLOGBEGPADH;
		}
		set
		{
			HLOGBEGPADH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IMNMPNCHLBG CBCONHANHBF
	{
		get
		{
			return KCMMCIAIJLP;
		}
		set
		{
			KCMMCIAIJLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<IMNMPNCHLBG> LBPOADKAFHA => MIPHPFNMFPF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HMEKHPMMHJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FANFLJACHHG != 0)
		{
			FANFLJACHHG = FAGMGGJEEDO.FANFLJACHHG;
		}
		if (FAGMGGJEEDO.KCMMCIAIJLP != null)
		{
			if (KCMMCIAIJLP == null)
			{
				CBCONHANHBF = new IMNMPNCHLBG();
			}
			CBCONHANHBF.MergeFrom(FAGMGGJEEDO.CBCONHANHBF);
		}
		MIPHPFNMFPF.Add(FAGMGGJEEDO.MIPHPFNMFPF);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 20119u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMEKHPMMHJP Clone()
	{
		return new HMEKHPMMHJP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				FANFLJACHHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (KCMMCIAIJLP == null)
				{
					CBCONHANHBF = new IMNMPNCHLBG();
				}
				NJLELAOLJLP.ReadMessage(CBCONHANHBF);
				break;
			case 26u:
				MIPHPFNMFPF.AddEntriesFrom(ref NJLELAOLJLP, CAMAIAFEJCJ);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FANFLJACHHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FANFLJACHHG);
		}
		if (KCMMCIAIJLP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CBCONHANHBF);
		}
		MIPHPFNMFPF.WriteTo(ref PIDKCNDGKEF, CAMAIAFEJCJ);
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
		if (FANFLJACHHG != 0)
		{
			num ^= FANFLJACHHG.GetHashCode();
		}
		if (KCMMCIAIJLP != null)
		{
			num ^= CBCONHANHBF.GetHashCode();
		}
		num ^= MIPHPFNMFPF.GetHashCode();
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
		if (FANFLJACHHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FANFLJACHHG);
		}
		if (KCMMCIAIJLP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBCONHANHBF);
		}
		num += MIPHPFNMFPF.CalculateSize(CAMAIAFEJCJ);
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
		return Equals(FAGMGGJEEDO as HMEKHPMMHJP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMEKHPMMHJP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMEKHPMMHJP(HMEKHPMMHJP FAGMGGJEEDO)
		: this()
	{
		HLOGBEGPADH = FAGMGGJEEDO.HLOGBEGPADH;
		KCMMCIAIJLP = ((FAGMGGJEEDO.KCMMCIAIJLP != null) ? FAGMGGJEEDO.KCMMCIAIJLP.Clone() : null);
		MIPHPFNMFPF = FAGMGGJEEDO.MIPHPFNMFPF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HMEKHPMMHJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FANFLJACHHG != FAGMGGJEEDO.FANFLJACHHG)
		{
			return false;
		}
		if (!object.Equals(CBCONHANHBF, FAGMGGJEEDO.CBCONHANHBF))
		{
			return false;
		}
		if (!MIPHPFNMFPF.Equals(FAGMGGJEEDO.MIPHPFNMFPF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
