using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CAGJJEPHEDN : IMessage<CAGJJEPHEDN>, IMessage, IEquatable<CAGJJEPHEDN>, IDeepCloneable<CAGJJEPHEDN>, IBufferMessage
{
	private static readonly MessageParser<CAGJJEPHEDN> MMNJJHHIGGP = new MessageParser<CAGJJEPHEDN>(() => new CAGJJEPHEDN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NHBMOGAJCNI = 1;

	private uint DANKGOEODED;

	public const int LEPEBGPPIHA = 2;

	private uint PHGIBNINHOG;

	public const int IIKELDLOOFM = 3;

	private bool IHHBEMMENOH;

	public const int LEBGMIDHPCK = 4;

	private bool KJDAGIOCGEO;

	public const int NMGBEEMODMI = 5;

	private uint AKHNBMJPGCE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CAGJJEPHEDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DHJGDEJOFCP
	{
		get
		{
			return DANKGOEODED;
		}
		set
		{
			DANKGOEODED = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JPHBINHCMEL
	{
		get
		{
			return PHGIBNINHOG;
		}
		set
		{
			PHGIBNINHOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool DEKFDKHELHK
	{
		get
		{
			return KJDAGIOCGEO;
		}
		set
		{
			KJDAGIOCGEO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KBNHJKAEMIE
	{
		get
		{
			return AKHNBMJPGCE;
		}
		set
		{
			AKHNBMJPGCE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DHJGDEJOFCP != 0)
		{
			num ^= DHJGDEJOFCP.GetHashCode();
		}
		if (JPHBINHCMEL != 0)
		{
			num ^= JPHBINHCMEL.GetHashCode();
		}
		if (IDHNKHMOEHN)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (DEKFDKHELHK)
		{
			num ^= DEKFDKHELHK.GetHashCode();
		}
		if (KBNHJKAEMIE != 0)
		{
			num ^= KBNHJKAEMIE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CAGJJEPHEDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DHJGDEJOFCP != 0)
			{
				DHJGDEJOFCP = FAGMGGJEEDO.DHJGDEJOFCP;
			}
			if (FAGMGGJEEDO.JPHBINHCMEL != 0)
			{
				JPHBINHCMEL = FAGMGGJEEDO.JPHBINHCMEL;
			}
			if (FAGMGGJEEDO.IDHNKHMOEHN)
			{
				IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
			}
			if (FAGMGGJEEDO.DEKFDKHELHK)
			{
				DEKFDKHELHK = FAGMGGJEEDO.DEKFDKHELHK;
			}
			if (FAGMGGJEEDO.KBNHJKAEMIE != 0)
			{
				KBNHJKAEMIE = FAGMGGJEEDO.KBNHJKAEMIE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DHJGDEJOFCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DHJGDEJOFCP);
		}
		if (JPHBINHCMEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JPHBINHCMEL);
		}
		if (IDHNKHMOEHN)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(IDHNKHMOEHN);
		}
		if (DEKFDKHELHK)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(DEKFDKHELHK);
		}
		if (KBNHJKAEMIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KBNHJKAEMIE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAGJJEPHEDN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DHJGDEJOFCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHJGDEJOFCP);
		}
		if (JPHBINHCMEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPHBINHCMEL);
		}
		if (IDHNKHMOEHN)
		{
			num += 2;
		}
		if (DEKFDKHELHK)
		{
			num += 2;
		}
		if (KBNHJKAEMIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KBNHJKAEMIE);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAGJJEPHEDN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAGJJEPHEDN Clone()
	{
		return new CAGJJEPHEDN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CAGJJEPHEDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DHJGDEJOFCP != FAGMGGJEEDO.DHJGDEJOFCP)
		{
			return false;
		}
		if (JPHBINHCMEL != FAGMGGJEEDO.JPHBINHCMEL)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (DEKFDKHELHK != FAGMGGJEEDO.DEKFDKHELHK)
		{
			return false;
		}
		if (KBNHJKAEMIE != FAGMGGJEEDO.KBNHJKAEMIE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAGJJEPHEDN(CAGJJEPHEDN FAGMGGJEEDO)
		: this()
	{
		DANKGOEODED = FAGMGGJEEDO.DANKGOEODED;
		PHGIBNINHOG = FAGMGGJEEDO.PHGIBNINHOG;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		KJDAGIOCGEO = FAGMGGJEEDO.KJDAGIOCGEO;
		AKHNBMJPGCE = FAGMGGJEEDO.AKHNBMJPGCE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				DHJGDEJOFCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JPHBINHCMEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				DEKFDKHELHK = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				KBNHJKAEMIE = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
