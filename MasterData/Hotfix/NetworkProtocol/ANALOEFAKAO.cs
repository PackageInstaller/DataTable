using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class ANALOEFAKAO : IMessage<ANALOEFAKAO>, IMessage, IEquatable<ANALOEFAKAO>, IDeepCloneable<ANALOEFAKAO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ANALOEFAKAO> MMNJJHHIGGP = new MessageParser<ANALOEFAKAO>(() => new ANALOEFAKAO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ILAOPHKIGHF = 1;

	private uint BNIKBKNGJNJ;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int FEAPLEEHGGN = 3;

	private ByteString EMEMEMEEJEO = ByteString.Empty;

	public const int EGBJCDFMHGB = 4;

	private DKBLEJMPCPE PNILCIBEBOB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ANALOEFAKAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PMKJECNDEND
	{
		get
		{
			return BNIKBKNGJNJ;
		}
		set
		{
			BNIKBKNGJNJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString ICGDDBANGMJ
	{
		get
		{
			return EMEMEMEEJEO;
		}
		set
		{
			EMEMEMEEJEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKBLEJMPCPE NHEALLGIAOD
	{
		get
		{
			return PNILCIBEBOB;
		}
		set
		{
			PNILCIBEBOB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ANALOEFAKAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMKJECNDEND != FAGMGGJEEDO.PMKJECNDEND)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (ICGDDBANGMJ != FAGMGGJEEDO.ICGDDBANGMJ)
		{
			return false;
		}
		if (!object.Equals(NHEALLGIAOD, FAGMGGJEEDO.NHEALLGIAOD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				PMKJECNDEND = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				ICGDDBANGMJ = NJLELAOLJLP.ReadBytes();
				break;
			case 34u:
				if (PNILCIBEBOB == null)
				{
					NHEALLGIAOD = new DKBLEJMPCPE();
				}
				NJLELAOLJLP.ReadMessage(NHEALLGIAOD);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PMKJECNDEND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PMKJECNDEND);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (ICGDDBANGMJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteBytes(ICGDDBANGMJ);
		}
		if (PNILCIBEBOB != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NHEALLGIAOD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PMKJECNDEND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMKJECNDEND);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (ICGDDBANGMJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(ICGDDBANGMJ);
		}
		if (PNILCIBEBOB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NHEALLGIAOD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ANALOEFAKAO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANALOEFAKAO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANALOEFAKAO Clone()
	{
		return new ANALOEFAKAO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ANALOEFAKAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PMKJECNDEND != 0)
		{
			PMKJECNDEND = FAGMGGJEEDO.PMKJECNDEND;
		}
		if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
		{
			MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
		}
		if (FAGMGGJEEDO.ICGDDBANGMJ.Length != 0)
		{
			ICGDDBANGMJ = FAGMGGJEEDO.ICGDDBANGMJ;
		}
		if (FAGMGGJEEDO.PNILCIBEBOB != null)
		{
			if (PNILCIBEBOB == null)
			{
				NHEALLGIAOD = new DKBLEJMPCPE();
			}
			NHEALLGIAOD.MergeFrom(FAGMGGJEEDO.NHEALLGIAOD);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMKJECNDEND != 0)
		{
			num ^= PMKJECNDEND.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (ICGDDBANGMJ.Length != 0)
		{
			num ^= ICGDDBANGMJ.GetHashCode();
		}
		if (PNILCIBEBOB != null)
		{
			num ^= NHEALLGIAOD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 29406u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANALOEFAKAO(ANALOEFAKAO FAGMGGJEEDO)
		: this()
	{
		BNIKBKNGJNJ = FAGMGGJEEDO.BNIKBKNGJNJ;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		EMEMEMEEJEO = FAGMGGJEEDO.EMEMEMEEJEO;
		PNILCIBEBOB = ((FAGMGGJEEDO.PNILCIBEBOB != null) ? FAGMGGJEEDO.PNILCIBEBOB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
