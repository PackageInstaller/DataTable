using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KEGNMFOBOKH : IMessage<KEGNMFOBOKH>, IMessage, IEquatable<KEGNMFOBOKH>, IDeepCloneable<KEGNMFOBOKH>, IBufferMessage
{
	private static readonly MessageParser<KEGNMFOBOKH> MMNJJHHIGGP = new MessageParser<KEGNMFOBOKH>(() => new KEGNMFOBOKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CJNPCJIFLCG = 1;

	private uint PADHONHDOJO;

	public const int NBLEOLBNFKJ = 2;

	private uint BALMBFGHHHK;

	public const int KHNKGAIBBEF = 3;

	private static readonly FieldCodec<uint> EKCMHFFEMKL = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FPAFEEAPIID = new RepeatedField<uint>();

	public const int HEPGOBNOPLL = 4;

	private static readonly FieldCodec<uint> BBJIHPPJDID = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> JOMDFDENHHH = new RepeatedField<uint>();

	public const int CNJNPKHOHEL = 5;

	private bool EIMAJCDDLOB;

	public const int NOONJKCDODL = 6;

	private static readonly FieldCodec<uint> IEAIBOLNHKO = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> MBFANLNGPLL = new RepeatedField<uint>();

	public const int PHEAKBMKAII = 7;

	private uint HNNNJHBEOPO;

	public const int ADIPJLHCLDP = 8;

	private uint ALANJMPLKDG;

	public const int LPDMKABEHLJ = 9;

	private uint PPEKMLDDNND;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KEGNMFOBOKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CDKBAECEPIN
	{
		get
		{
			return PADHONHDOJO;
		}
		set
		{
			PADHONHDOJO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PPELAJBDGDG
	{
		get
		{
			return BALMBFGHHHK;
		}
		set
		{
			BALMBFGHHHK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PPBLDKLONID => FPAFEEAPIID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NDKENKKMGNK => JOMDFDENHHH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KMNBBJDOEHN
	{
		get
		{
			return EIMAJCDDLOB;
		}
		set
		{
			EIMAJCDDLOB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BKKNLGFFHJB => MBFANLNGPLL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AJBKNKILCPL
	{
		get
		{
			return HNNNJHBEOPO;
		}
		set
		{
			HNNNJHBEOPO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HOCDBFJEJJO
	{
		get
		{
			return ALANJMPLKDG;
		}
		set
		{
			ALANJMPLKDG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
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
		if (CDKBAECEPIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDKBAECEPIN);
		}
		if (PPELAJBDGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPELAJBDGDG);
		}
		num += FPAFEEAPIID.CalculateSize(EKCMHFFEMKL);
		num += JOMDFDENHHH.CalculateSize(BBJIHPPJDID);
		if (KMNBBJDOEHN)
		{
			num += 2;
		}
		num += MBFANLNGPLL.CalculateSize(IEAIBOLNHKO);
		if (AJBKNKILCPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJBKNKILCPL);
		}
		if (HOCDBFJEJJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOCDBFJEJJO);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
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
		if (CDKBAECEPIN != 0)
		{
			num ^= CDKBAECEPIN.GetHashCode();
		}
		if (PPELAJBDGDG != 0)
		{
			num ^= PPELAJBDGDG.GetHashCode();
		}
		num ^= FPAFEEAPIID.GetHashCode();
		num ^= JOMDFDENHHH.GetHashCode();
		if (KMNBBJDOEHN)
		{
			num ^= KMNBBJDOEHN.GetHashCode();
		}
		num ^= MBFANLNGPLL.GetHashCode();
		if (AJBKNKILCPL != 0)
		{
			num ^= AJBKNKILCPL.GetHashCode();
		}
		if (HOCDBFJEJJO != 0)
		{
			num ^= HOCDBFJEJJO.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KEGNMFOBOKH(KEGNMFOBOKH FAGMGGJEEDO)
		: this()
	{
		PADHONHDOJO = FAGMGGJEEDO.PADHONHDOJO;
		BALMBFGHHHK = FAGMGGJEEDO.BALMBFGHHHK;
		FPAFEEAPIID = FAGMGGJEEDO.FPAFEEAPIID.Clone();
		JOMDFDENHHH = FAGMGGJEEDO.JOMDFDENHHH.Clone();
		EIMAJCDDLOB = FAGMGGJEEDO.EIMAJCDDLOB;
		MBFANLNGPLL = FAGMGGJEEDO.MBFANLNGPLL.Clone();
		HNNNJHBEOPO = FAGMGGJEEDO.HNNNJHBEOPO;
		ALANJMPLKDG = FAGMGGJEEDO.ALANJMPLKDG;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CDKBAECEPIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CDKBAECEPIN);
		}
		if (PPELAJBDGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PPELAJBDGDG);
		}
		FPAFEEAPIID.WriteTo(ref PIDKCNDGKEF, EKCMHFFEMKL);
		JOMDFDENHHH.WriteTo(ref PIDKCNDGKEF, BBJIHPPJDID);
		if (KMNBBJDOEHN)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(KMNBBJDOEHN);
		}
		MBFANLNGPLL.WriteTo(ref PIDKCNDGKEF, IEAIBOLNHKO);
		if (AJBKNKILCPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AJBKNKILCPL);
		}
		if (HOCDBFJEJJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HOCDBFJEJJO);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEGNMFOBOKH Clone()
	{
		return new KEGNMFOBOKH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEGNMFOBOKH);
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
				CDKBAECEPIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PPELAJBDGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				FPAFEEAPIID.AddEntriesFrom(ref NJLELAOLJLP, EKCMHFFEMKL);
				break;
			case 32u:
			case 34u:
				JOMDFDENHHH.AddEntriesFrom(ref NJLELAOLJLP, BBJIHPPJDID);
				break;
			case 40u:
				KMNBBJDOEHN = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
			case 50u:
				MBFANLNGPLL.AddEntriesFrom(ref NJLELAOLJLP, IEAIBOLNHKO);
				break;
			case 56u:
				AJBKNKILCPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HOCDBFJEJJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEGNMFOBOKH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KEGNMFOBOKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CDKBAECEPIN != 0)
			{
				CDKBAECEPIN = FAGMGGJEEDO.CDKBAECEPIN;
			}
			if (FAGMGGJEEDO.PPELAJBDGDG != 0)
			{
				PPELAJBDGDG = FAGMGGJEEDO.PPELAJBDGDG;
			}
			FPAFEEAPIID.Add(FAGMGGJEEDO.FPAFEEAPIID);
			JOMDFDENHHH.Add(FAGMGGJEEDO.JOMDFDENHHH);
			if (FAGMGGJEEDO.KMNBBJDOEHN)
			{
				KMNBBJDOEHN = FAGMGGJEEDO.KMNBBJDOEHN;
			}
			MBFANLNGPLL.Add(FAGMGGJEEDO.MBFANLNGPLL);
			if (FAGMGGJEEDO.AJBKNKILCPL != 0)
			{
				AJBKNKILCPL = FAGMGGJEEDO.AJBKNKILCPL;
			}
			if (FAGMGGJEEDO.HOCDBFJEJJO != 0)
			{
				HOCDBFJEJJO = FAGMGGJEEDO.HOCDBFJEJJO;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KEGNMFOBOKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CDKBAECEPIN != FAGMGGJEEDO.CDKBAECEPIN)
		{
			return false;
		}
		if (PPELAJBDGDG != FAGMGGJEEDO.PPELAJBDGDG)
		{
			return false;
		}
		if (!FPAFEEAPIID.Equals(FAGMGGJEEDO.FPAFEEAPIID))
		{
			return false;
		}
		if (!JOMDFDENHHH.Equals(FAGMGGJEEDO.JOMDFDENHHH))
		{
			return false;
		}
		if (KMNBBJDOEHN != FAGMGGJEEDO.KMNBBJDOEHN)
		{
			return false;
		}
		if (!MBFANLNGPLL.Equals(FAGMGGJEEDO.MBFANLNGPLL))
		{
			return false;
		}
		if (AJBKNKILCPL != FAGMGGJEEDO.AJBKNKILCPL)
		{
			return false;
		}
		if (HOCDBFJEJJO != FAGMGGJEEDO.HOCDBFJEJJO)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
