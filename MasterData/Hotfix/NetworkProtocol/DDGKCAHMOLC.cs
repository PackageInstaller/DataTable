using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DDGKCAHMOLC : IMessage<DDGKCAHMOLC>, IMessage, IEquatable<DDGKCAHMOLC>, IDeepCloneable<DDGKCAHMOLC>, IBufferMessage
{
	private static readonly MessageParser<DDGKCAHMOLC> MMNJJHHIGGP = new MessageParser<DDGKCAHMOLC>(() => new DDGKCAHMOLC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int GNHKHDNEKNN = 2;

	private ulong BHIGFEAFKFD;

	public const int LHKLDBNLLLE = 3;

	private ulong DPHGLKBDMHP;

	public const int DLBKJPPCCOB = 4;

	private ByteString LOMMLHFDEBO = ByteString.Empty;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DDGKCAHMOLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SocialReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong KOEOBEBOPBC
	{
		get
		{
			return BHIGFEAFKFD;
		}
		set
		{
			BHIGFEAFKFD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong DGPNKCGNOFK
	{
		get
		{
			return DPHGLKBDMHP;
		}
		set
		{
			DPHGLKBDMHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString MDOEPDEILIN
	{
		get
		{
			return LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDGKCAHMOLC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDGKCAHMOLC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (KOEOBEBOPBC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(KOEOBEBOPBC);
		}
		if (DGPNKCGNOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(DGPNKCGNOFK);
		}
		if (MDOEPDEILIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(MDOEPDEILIN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DDGKCAHMOLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KOEOBEBOPBC != 0L)
			{
				KOEOBEBOPBC = FAGMGGJEEDO.KOEOBEBOPBC;
			}
			if (FAGMGGJEEDO.DGPNKCGNOFK != 0L)
			{
				DGPNKCGNOFK = FAGMGGJEEDO.DGPNKCGNOFK;
			}
			if (FAGMGGJEEDO.MDOEPDEILIN.Length != 0)
			{
				MDOEPDEILIN = FAGMGGJEEDO.MDOEPDEILIN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDGKCAHMOLC Clone()
	{
		return new DDGKCAHMOLC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DDGKCAHMOLC(DDGKCAHMOLC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BHIGFEAFKFD = FAGMGGJEEDO.BHIGFEAFKFD;
		DPHGLKBDMHP = FAGMGGJEEDO.DPHGLKBDMHP;
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DDGKCAHMOLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (KOEOBEBOPBC != FAGMGGJEEDO.KOEOBEBOPBC)
		{
			return false;
		}
		if (DGPNKCGNOFK != FAGMGGJEEDO.DGPNKCGNOFK)
		{
			return false;
		}
		if (MDOEPDEILIN != FAGMGGJEEDO.MDOEPDEILIN)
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
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KOEOBEBOPBC != 0L)
		{
			num ^= KOEOBEBOPBC.GetHashCode();
		}
		if (DGPNKCGNOFK != 0L)
		{
			num ^= DGPNKCGNOFK.GetHashCode();
		}
		if (MDOEPDEILIN.Length != 0)
		{
			num ^= MDOEPDEILIN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				KOEOBEBOPBC = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				DGPNKCGNOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 34u:
				MDOEPDEILIN = NJLELAOLJLP.ReadBytes();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (KOEOBEBOPBC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(KOEOBEBOPBC);
		}
		if (DGPNKCGNOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(DGPNKCGNOFK);
		}
		if (MDOEPDEILIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteBytes(MDOEPDEILIN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
