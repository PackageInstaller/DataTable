using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MELCILJEJDL : IMessage<MELCILJEJDL>, IMessage, IEquatable<MELCILJEJDL>, IDeepCloneable<MELCILJEJDL>, IBufferMessage
{
	private static readonly MessageParser<MELCILJEJDL> MMNJJHHIGGP = new MessageParser<MELCILJEJDL>(() => new MELCILJEJDL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IEBIMCJGOGB = 1;

	private ECPAPIINCNE LPMGHNMKHEN;

	public const int MIMJLPABBDG = 2;

	private ByteString EDOAFMKDFLI = ByteString.Empty;

	public const int EEIBCFJKIFN = 3;

	private static readonly FieldCodec<uint> GHHEGMNHIHB = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PEFCILIEBHM = new RepeatedField<uint>();

	public const int HHCEJBMCGII = 4;

	private EBEFEFHDHAB CNENAJGKAFI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MELCILJEJDL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(17);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ECPAPIINCNE BMIPDBFEGDB
	{
		get
		{
			return LPMGHNMKHEN;
		}
		set
		{
			LPMGHNMKHEN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString NKLBHFFCFNC
	{
		get
		{
			return EDOAFMKDFLI;
		}
		set
		{
			EDOAFMKDFLI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LNOCPGDDNMC => PEFCILIEBHM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBEFEFHDHAB FCHJBJPJHMK
	{
		get
		{
			return CNENAJGKAFI;
		}
		set
		{
			CNENAJGKAFI = value;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MELCILJEJDL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MELCILJEJDL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MELCILJEJDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LPMGHNMKHEN != null)
		{
			if (LPMGHNMKHEN == null)
			{
				BMIPDBFEGDB = new ECPAPIINCNE();
			}
			BMIPDBFEGDB.MergeFrom(FAGMGGJEEDO.BMIPDBFEGDB);
		}
		if (FAGMGGJEEDO.NKLBHFFCFNC.Length != 0)
		{
			NKLBHFFCFNC = FAGMGGJEEDO.NKLBHFFCFNC;
		}
		PEFCILIEBHM.Add(FAGMGGJEEDO.PEFCILIEBHM);
		if (FAGMGGJEEDO.CNENAJGKAFI != null)
		{
			if (CNENAJGKAFI == null)
			{
				FCHJBJPJHMK = new EBEFEFHDHAB();
			}
			FCHJBJPJHMK.MergeFrom(FAGMGGJEEDO.FCHJBJPJHMK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MELCILJEJDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BMIPDBFEGDB, FAGMGGJEEDO.BMIPDBFEGDB))
		{
			return false;
		}
		if (NKLBHFFCFNC != FAGMGGJEEDO.NKLBHFFCFNC)
		{
			return false;
		}
		if (!PEFCILIEBHM.Equals(FAGMGGJEEDO.PEFCILIEBHM))
		{
			return false;
		}
		if (!object.Equals(FCHJBJPJHMK, FAGMGGJEEDO.FCHJBJPJHMK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MELCILJEJDL(MELCILJEJDL FAGMGGJEEDO)
		: this()
	{
		LPMGHNMKHEN = ((FAGMGGJEEDO.LPMGHNMKHEN != null) ? FAGMGGJEEDO.LPMGHNMKHEN.Clone() : null);
		EDOAFMKDFLI = FAGMGGJEEDO.EDOAFMKDFLI;
		PEFCILIEBHM = FAGMGGJEEDO.PEFCILIEBHM.Clone();
		CNENAJGKAFI = ((FAGMGGJEEDO.CNENAJGKAFI != null) ? FAGMGGJEEDO.CNENAJGKAFI.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MELCILJEJDL Clone()
	{
		return new MELCILJEJDL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LPMGHNMKHEN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMIPDBFEGDB);
		}
		if (NKLBHFFCFNC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(NKLBHFFCFNC);
		}
		num += PEFCILIEBHM.CalculateSize(GHHEGMNHIHB);
		if (CNENAJGKAFI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FCHJBJPJHMK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
			case 10u:
				if (LPMGHNMKHEN == null)
				{
					BMIPDBFEGDB = new ECPAPIINCNE();
				}
				NJLELAOLJLP.ReadMessage(BMIPDBFEGDB);
				break;
			case 18u:
				NKLBHFFCFNC = NJLELAOLJLP.ReadBytes();
				break;
			case 24u:
			case 26u:
				PEFCILIEBHM.AddEntriesFrom(ref NJLELAOLJLP, GHHEGMNHIHB);
				break;
			case 34u:
				if (CNENAJGKAFI == null)
				{
					FCHJBJPJHMK = new EBEFEFHDHAB();
				}
				NJLELAOLJLP.ReadMessage(FCHJBJPJHMK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LPMGHNMKHEN != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BMIPDBFEGDB);
		}
		if (NKLBHFFCFNC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteBytes(NKLBHFFCFNC);
		}
		PEFCILIEBHM.WriteTo(ref PIDKCNDGKEF, GHHEGMNHIHB);
		if (CNENAJGKAFI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FCHJBJPJHMK);
		}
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
		if (LPMGHNMKHEN != null)
		{
			num ^= BMIPDBFEGDB.GetHashCode();
		}
		if (NKLBHFFCFNC.Length != 0)
		{
			num ^= NKLBHFFCFNC.GetHashCode();
		}
		num ^= PEFCILIEBHM.GetHashCode();
		if (CNENAJGKAFI != null)
		{
			num ^= FCHJBJPJHMK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
