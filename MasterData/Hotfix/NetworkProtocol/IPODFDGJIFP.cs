using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IPODFDGJIFP : IMessage<IPODFDGJIFP>, IMessage, IEquatable<IPODFDGJIFP>, IDeepCloneable<IPODFDGJIFP>, IBufferMessage
{
	private static readonly MessageParser<IPODFDGJIFP> MMNJJHHIGGP = new MessageParser<IPODFDGJIFP>(() => new IPODFDGJIFP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NPLDAGIPMHO = 1;

	private ulong LOGJHFKHMBL;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int BIBOJALDHHK = 4;

	private uint IMKOFBAJBII;

	public const int JPKNPDLNHFP = 5;

	private uint MNCOAKOCBKF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IPODFDGJIFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JKGLMHDDPKA
	{
		get
		{
			return LOGJHFKHMBL;
		}
		set
		{
			LOGJHFKHMBL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IEPCNPBNCON
	{
		get
		{
			return IMKOFBAJBII;
		}
		set
		{
			IMKOFBAJBII = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FBNJHONFMOB
	{
		get
		{
			return MNCOAKOCBKF;
		}
		set
		{
			MNCOAKOCBKF = value;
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
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IEPCNPBNCON = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FBNJHONFMOB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IPODFDGJIFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (IEPCNPBNCON != FAGMGGJEEDO.IEPCNPBNCON)
		{
			return false;
		}
		if (FBNJHONFMOB != FAGMGGJEEDO.FBNJHONFMOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JKGLMHDDPKA != 0L)
		{
			num ^= JKGLMHDDPKA.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (IEPCNPBNCON != 0)
		{
			num ^= IEPCNPBNCON.GetHashCode();
		}
		if (FBNJHONFMOB != 0)
		{
			num ^= FBNJHONFMOB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPODFDGJIFP Clone()
	{
		return new IPODFDGJIFP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IPODFDGJIFP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPODFDGJIFP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IPODFDGJIFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
			{
				JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.IEPCNPBNCON != 0)
			{
				IEPCNPBNCON = FAGMGGJEEDO.IEPCNPBNCON;
			}
			if (FAGMGGJEEDO.FBNJHONFMOB != 0)
			{
				FBNJHONFMOB = FAGMGGJEEDO.FBNJHONFMOB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JKGLMHDDPKA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (IEPCNPBNCON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FBNJHONFMOB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IPODFDGJIFP(IPODFDGJIFP FAGMGGJEEDO)
		: this()
	{
		LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		IMKOFBAJBII = FAGMGGJEEDO.IMKOFBAJBII;
		MNCOAKOCBKF = FAGMGGJEEDO.MNCOAKOCBKF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JKGLMHDDPKA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (IEPCNPBNCON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBNJHONFMOB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
