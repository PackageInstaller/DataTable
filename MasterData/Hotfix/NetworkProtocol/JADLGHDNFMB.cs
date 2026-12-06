using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JADLGHDNFMB : IMessage<JADLGHDNFMB>, IMessage, IEquatable<JADLGHDNFMB>, IDeepCloneable<JADLGHDNFMB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JADLGHDNFMB> MMNJJHHIGGP = new MessageParser<JADLGHDNFMB>(() => new JADLGHDNFMB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ILAOPHKIGHF = 1;

	private uint BNIKBKNGJNJ;

	public const int KNPLGCJIAMO = 2;

	private uint FNBDIEJNGMI;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int KILFAIDKEDG = 4;

	private ByteString HHLLIADFNCP = ByteString.Empty;

	public const int EGBJCDFMHGB = 5;

	private DKBLEJMPCPE PNILCIBEBOB;

	public const int MEGBOHEJIID = 6;

	private bool EKOCMADHFGN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JADLGHDNFMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(30);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString GNLIGLGICJE
	{
		get
		{
			return HHLLIADFNCP;
		}
		set
		{
			HHLLIADFNCP = ProtoPreconditions.CheckNotNull(value, "value");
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
	public bool PIMLJOBOJCL
	{
		get
		{
			return EKOCMADHFGN;
		}
		set
		{
			EKOCMADHFGN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMKJECNDEND != 0)
		{
			num ^= PMKJECNDEND.GetHashCode();
		}
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GNLIGLGICJE.Length != 0)
		{
			num ^= GNLIGLGICJE.GetHashCode();
		}
		if (PNILCIBEBOB != null)
		{
			num ^= NHEALLGIAOD.GetHashCode();
		}
		if (PIMLJOBOJCL)
		{
			num ^= PIMLJOBOJCL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JADLGHDNFMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PMKJECNDEND != 0)
		{
			PMKJECNDEND = FAGMGGJEEDO.PMKJECNDEND;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
		}
		if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
		{
			MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
		}
		if (FAGMGGJEEDO.GNLIGLGICJE.Length != 0)
		{
			GNLIGLGICJE = FAGMGGJEEDO.GNLIGLGICJE;
		}
		if (FAGMGGJEEDO.PNILCIBEBOB != null)
		{
			if (PNILCIBEBOB == null)
			{
				NHEALLGIAOD = new DKBLEJMPCPE();
			}
			NHEALLGIAOD.MergeFrom(FAGMGGJEEDO.NHEALLGIAOD);
		}
		if (FAGMGGJEEDO.PIMLJOBOJCL)
		{
			PIMLJOBOJCL = FAGMGGJEEDO.PIMLJOBOJCL;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PMKJECNDEND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMKJECNDEND);
		}
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (GNLIGLGICJE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(GNLIGLGICJE);
		}
		if (PNILCIBEBOB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NHEALLGIAOD);
		}
		if (PIMLJOBOJCL)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29467u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JADLGHDNFMB(JADLGHDNFMB FAGMGGJEEDO)
		: this()
	{
		BNIKBKNGJNJ = FAGMGGJEEDO.BNIKBKNGJNJ;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		HHLLIADFNCP = FAGMGGJEEDO.HHLLIADFNCP;
		PNILCIBEBOB = ((FAGMGGJEEDO.PNILCIBEBOB != null) ? FAGMGGJEEDO.PNILCIBEBOB.Clone() : null);
		EKOCMADHFGN = FAGMGGJEEDO.EKOCMADHFGN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JADLGHDNFMB Clone()
	{
		return new JADLGHDNFMB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JADLGHDNFMB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JADLGHDNFMB);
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
				PMKJECNDEND = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GNLIGLGICJE = NJLELAOLJLP.ReadBytes();
				break;
			case 42u:
				if (PNILCIBEBOB == null)
				{
					NHEALLGIAOD = new DKBLEJMPCPE();
				}
				NJLELAOLJLP.ReadMessage(NHEALLGIAOD);
				break;
			case 48u:
				PIMLJOBOJCL = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JADLGHDNFMB FAGMGGJEEDO)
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
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (GNLIGLGICJE != FAGMGGJEEDO.GNLIGLGICJE)
		{
			return false;
		}
		if (!object.Equals(NHEALLGIAOD, FAGMGGJEEDO.NHEALLGIAOD))
		{
			return false;
		}
		if (PIMLJOBOJCL != FAGMGGJEEDO.PIMLJOBOJCL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (GNLIGLGICJE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteBytes(GNLIGLGICJE);
		}
		if (PNILCIBEBOB != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NHEALLGIAOD);
		}
		if (PIMLJOBOJCL)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(PIMLJOBOJCL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
