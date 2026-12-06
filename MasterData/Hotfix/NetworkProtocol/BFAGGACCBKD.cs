using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BFAGGACCBKD : IMessage<BFAGGACCBKD>, IMessage, IEquatable<BFAGGACCBKD>, IDeepCloneable<BFAGGACCBKD>, IBufferMessage
{
	private static readonly MessageParser<BFAGGACCBKD> MMNJJHHIGGP = new MessageParser<BFAGGACCBKD>(() => new BFAGGACCBKD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CJHHJHPEPHH = 1;

	private uint FLFKPGGMLOK;

	public const int HPDBOADJBPJ = 2;

	private static readonly FieldCodec<uint> OGNOBAGLGII = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> DKDJNLGHECK = new RepeatedField<uint>();

	public const int LNMNMNAJBEC = 3;

	private static readonly FieldCodec<uint> ENEEBJMAKFF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GHBIEAPLBOP = new RepeatedField<uint>();

	public const int HPCMGNIMFCG = 4;

	private static readonly FieldCodec<uint> JJJCABPJMEO = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PJLEDIGFLON = new RepeatedField<uint>();

	public const int AIHHJGIAFOF = 5;

	private uint JEOFIJPOKJM;

	public const int IHGPGFAAKBO = 6;

	private uint BLPGGPBDCBL;

	public const int PNJPEAACMLP = 7;

	private static readonly FieldCodec<uint> GIOLKDJFJAB = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> EALJGCGDMFH = new RepeatedField<uint>();

	public const int GEMDMDFIGDL = 8;

	private uint HFJHAEILPDK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BFAGGACCBKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(181);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EJOEJOKBFHH
	{
		get
		{
			return FLFKPGGMLOK;
		}
		set
		{
			FLFKPGGMLOK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BNAHHOMDMLA => DKDJNLGHECK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JGFKFBCOLMN => GHBIEAPLBOP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GFNILMDGIGL => PJLEDIGFLON;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KHPABNFINBJ
	{
		get
		{
			return JEOFIJPOKJM;
		}
		set
		{
			JEOFIJPOKJM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ECAAPKLFDJD
	{
		get
		{
			return BLPGGPBDCBL;
		}
		set
		{
			BLPGGPBDCBL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> KHELIPKCHMB => EALJGCGDMFH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JJIICKHBOAI
	{
		get
		{
			return HFJHAEILPDK;
		}
		set
		{
			HFJHAEILPDK = value;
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
				EJOEJOKBFHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				DKDJNLGHECK.AddEntriesFrom(ref NJLELAOLJLP, OGNOBAGLGII);
				break;
			case 24u:
			case 26u:
				GHBIEAPLBOP.AddEntriesFrom(ref NJLELAOLJLP, ENEEBJMAKFF);
				break;
			case 32u:
			case 34u:
				PJLEDIGFLON.AddEntriesFrom(ref NJLELAOLJLP, JJJCABPJMEO);
				break;
			case 40u:
				KHPABNFINBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ECAAPKLFDJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				EALJGCGDMFH.AddEntriesFrom(ref NJLELAOLJLP, GIOLKDJFJAB);
				break;
			case 64u:
				JJIICKHBOAI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFAGGACCBKD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EJOEJOKBFHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EJOEJOKBFHH);
		}
		DKDJNLGHECK.WriteTo(ref PIDKCNDGKEF, OGNOBAGLGII);
		GHBIEAPLBOP.WriteTo(ref PIDKCNDGKEF, ENEEBJMAKFF);
		PJLEDIGFLON.WriteTo(ref PIDKCNDGKEF, JJJCABPJMEO);
		if (KHPABNFINBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KHPABNFINBJ);
		}
		if (ECAAPKLFDJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ECAAPKLFDJD);
		}
		EALJGCGDMFH.WriteTo(ref PIDKCNDGKEF, GIOLKDJFJAB);
		if (JJIICKHBOAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JJIICKHBOAI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFAGGACCBKD(BFAGGACCBKD FAGMGGJEEDO)
		: this()
	{
		FLFKPGGMLOK = FAGMGGJEEDO.FLFKPGGMLOK;
		DKDJNLGHECK = FAGMGGJEEDO.DKDJNLGHECK.Clone();
		GHBIEAPLBOP = FAGMGGJEEDO.GHBIEAPLBOP.Clone();
		PJLEDIGFLON = FAGMGGJEEDO.PJLEDIGFLON.Clone();
		JEOFIJPOKJM = FAGMGGJEEDO.JEOFIJPOKJM;
		BLPGGPBDCBL = FAGMGGJEEDO.BLPGGPBDCBL;
		EALJGCGDMFH = FAGMGGJEEDO.EALJGCGDMFH.Clone();
		HFJHAEILPDK = FAGMGGJEEDO.HFJHAEILPDK;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFAGGACCBKD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EJOEJOKBFHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJOEJOKBFHH);
		}
		num += DKDJNLGHECK.CalculateSize(OGNOBAGLGII);
		num += GHBIEAPLBOP.CalculateSize(ENEEBJMAKFF);
		num += PJLEDIGFLON.CalculateSize(JJJCABPJMEO);
		if (KHPABNFINBJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHPABNFINBJ);
		}
		if (ECAAPKLFDJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECAAPKLFDJD);
		}
		num += EALJGCGDMFH.CalculateSize(GIOLKDJFJAB);
		if (JJIICKHBOAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJIICKHBOAI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BFAGGACCBKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EJOEJOKBFHH != 0)
			{
				EJOEJOKBFHH = FAGMGGJEEDO.EJOEJOKBFHH;
			}
			DKDJNLGHECK.Add(FAGMGGJEEDO.DKDJNLGHECK);
			GHBIEAPLBOP.Add(FAGMGGJEEDO.GHBIEAPLBOP);
			PJLEDIGFLON.Add(FAGMGGJEEDO.PJLEDIGFLON);
			if (FAGMGGJEEDO.KHPABNFINBJ != 0)
			{
				KHPABNFINBJ = FAGMGGJEEDO.KHPABNFINBJ;
			}
			if (FAGMGGJEEDO.ECAAPKLFDJD != 0)
			{
				ECAAPKLFDJD = FAGMGGJEEDO.ECAAPKLFDJD;
			}
			EALJGCGDMFH.Add(FAGMGGJEEDO.EALJGCGDMFH);
			if (FAGMGGJEEDO.JJIICKHBOAI != 0)
			{
				JJIICKHBOAI = FAGMGGJEEDO.JJIICKHBOAI;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BFAGGACCBKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EJOEJOKBFHH != FAGMGGJEEDO.EJOEJOKBFHH)
		{
			return false;
		}
		if (!DKDJNLGHECK.Equals(FAGMGGJEEDO.DKDJNLGHECK))
		{
			return false;
		}
		if (!GHBIEAPLBOP.Equals(FAGMGGJEEDO.GHBIEAPLBOP))
		{
			return false;
		}
		if (!PJLEDIGFLON.Equals(FAGMGGJEEDO.PJLEDIGFLON))
		{
			return false;
		}
		if (KHPABNFINBJ != FAGMGGJEEDO.KHPABNFINBJ)
		{
			return false;
		}
		if (ECAAPKLFDJD != FAGMGGJEEDO.ECAAPKLFDJD)
		{
			return false;
		}
		if (!EALJGCGDMFH.Equals(FAGMGGJEEDO.EALJGCGDMFH))
		{
			return false;
		}
		if (JJIICKHBOAI != FAGMGGJEEDO.JJIICKHBOAI)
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
		if (EJOEJOKBFHH != 0)
		{
			num ^= EJOEJOKBFHH.GetHashCode();
		}
		num ^= DKDJNLGHECK.GetHashCode();
		num ^= GHBIEAPLBOP.GetHashCode();
		num ^= PJLEDIGFLON.GetHashCode();
		if (KHPABNFINBJ != 0)
		{
			num ^= KHPABNFINBJ.GetHashCode();
		}
		if (ECAAPKLFDJD != 0)
		{
			num ^= ECAAPKLFDJD.GetHashCode();
		}
		num ^= EALJGCGDMFH.GetHashCode();
		if (JJIICKHBOAI != 0)
		{
			num ^= JJIICKHBOAI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BFAGGACCBKD Clone()
	{
		return new BFAGGACCBKD(this);
	}
}
