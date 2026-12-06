using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ELOPIOJIODF : IMessage<ELOPIOJIODF>, IMessage, IEquatable<ELOPIOJIODF>, IDeepCloneable<ELOPIOJIODF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ELOPIOJIODF> MMNJJHHIGGP = new MessageParser<ELOPIOJIODF>(() => new ELOPIOJIODF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAJJIIPBFLH = 1;

	private string HPHPGEKAAEL = "";

	public const int OOHHPNGMAJH = 2;

	private string EKCPKCLHPOP = "";

	public const int CONOKBOEMOK = 10;

	private bool DIOGOPJBMHN;

	public const int LIBANPBHOCE = 11;

	private string JAJJKNBLKKM = "";

	public const int GHLPGLMLKEG = 20;

	private uint AFIEKLAFENK;

	public const int PDDLFJOCOMB = 30;

	private PECFAIPNLMA IOMECPGFDJO;

	public const int DCAMFHAMIIB = 40;

	private string JLKEDIJPEMH = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ELOPIOJIODF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JDONFFFMKPM
	{
		get
		{
			return HPHPGEKAAEL;
		}
		set
		{
			HPHPGEKAAEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string OCNCJAOJOKJ
	{
		get
		{
			return EKCPKCLHPOP;
		}
		set
		{
			EKCPKCLHPOP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CCGEGHCPBML
	{
		get
		{
			return DIOGOPJBMHN;
		}
		set
		{
			DIOGOPJBMHN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PIAIAMFOEND
	{
		get
		{
			return JAJJKNBLKKM;
		}
		set
		{
			JAJJKNBLKKM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint APCHGALNNDA
	{
		get
		{
			return AFIEKLAFENK;
		}
		set
		{
			AFIEKLAFENK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PECFAIPNLMA DPFDLMLLFFN
	{
		get
		{
			return IOMECPGFDJO;
		}
		set
		{
			IOMECPGFDJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string FJBDNEFBFDJ
	{
		get
		{
			return JLKEDIJPEMH;
		}
		set
		{
			JLKEDIJPEMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ELOPIOJIODF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JDONFFFMKPM.Length != 0)
		{
			JDONFFFMKPM = FAGMGGJEEDO.JDONFFFMKPM;
		}
		if (FAGMGGJEEDO.OCNCJAOJOKJ.Length != 0)
		{
			OCNCJAOJOKJ = FAGMGGJEEDO.OCNCJAOJOKJ;
		}
		if (FAGMGGJEEDO.CCGEGHCPBML)
		{
			CCGEGHCPBML = FAGMGGJEEDO.CCGEGHCPBML;
		}
		if (FAGMGGJEEDO.PIAIAMFOEND.Length != 0)
		{
			PIAIAMFOEND = FAGMGGJEEDO.PIAIAMFOEND;
		}
		if (FAGMGGJEEDO.APCHGALNNDA != 0)
		{
			APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
		}
		if (FAGMGGJEEDO.IOMECPGFDJO != null)
		{
			if (IOMECPGFDJO == null)
			{
				DPFDLMLLFFN = new PECFAIPNLMA();
			}
			DPFDLMLLFFN.MergeFrom(FAGMGGJEEDO.DPFDLMLLFFN);
		}
		if (FAGMGGJEEDO.FJBDNEFBFDJ.Length != 0)
		{
			FJBDNEFBFDJ = FAGMGGJEEDO.FJBDNEFBFDJ;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ELOPIOJIODF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ELOPIOJIODF Clone()
	{
		return new ELOPIOJIODF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JDONFFFMKPM.Length != 0)
		{
			num ^= JDONFFFMKPM.GetHashCode();
		}
		if (OCNCJAOJOKJ.Length != 0)
		{
			num ^= OCNCJAOJOKJ.GetHashCode();
		}
		if (CCGEGHCPBML)
		{
			num ^= CCGEGHCPBML.GetHashCode();
		}
		if (PIAIAMFOEND.Length != 0)
		{
			num ^= PIAIAMFOEND.GetHashCode();
		}
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		if (IOMECPGFDJO != null)
		{
			num ^= DPFDLMLLFFN.GetHashCode();
		}
		if (FJBDNEFBFDJ.Length != 0)
		{
			num ^= FJBDNEFBFDJ.GetHashCode();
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
			case 10u:
				JDONFFFMKPM = NJLELAOLJLP.ReadString();
				break;
			case 18u:
				OCNCJAOJOKJ = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				CCGEGHCPBML = NJLELAOLJLP.ReadBool();
				break;
			case 90u:
				PIAIAMFOEND = NJLELAOLJLP.ReadString();
				break;
			case 160u:
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 242u:
				if (IOMECPGFDJO == null)
				{
					DPFDLMLLFFN = new PECFAIPNLMA();
				}
				NJLELAOLJLP.ReadMessage(DPFDLMLLFFN);
				break;
			case 322u:
				FJBDNEFBFDJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ELOPIOJIODF(ELOPIOJIODF FAGMGGJEEDO)
		: this()
	{
		HPHPGEKAAEL = FAGMGGJEEDO.HPHPGEKAAEL;
		EKCPKCLHPOP = FAGMGGJEEDO.EKCPKCLHPOP;
		DIOGOPJBMHN = FAGMGGJEEDO.DIOGOPJBMHN;
		JAJJKNBLKKM = FAGMGGJEEDO.JAJJKNBLKKM;
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		IOMECPGFDJO = ((FAGMGGJEEDO.IOMECPGFDJO != null) ? FAGMGGJEEDO.IOMECPGFDJO.Clone() : null);
		JLKEDIJPEMH = FAGMGGJEEDO.JLKEDIJPEMH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10001u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JDONFFFMKPM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(JDONFFFMKPM);
		}
		if (OCNCJAOJOKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OCNCJAOJOKJ);
		}
		if (CCGEGHCPBML)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(CCGEGHCPBML);
		}
		if (PIAIAMFOEND.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(PIAIAMFOEND);
		}
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		if (IOMECPGFDJO != null)
		{
			PIDKCNDGKEF.WriteRawTag(242, 1);
			PIDKCNDGKEF.WriteMessage(DPFDLMLLFFN);
		}
		if (FJBDNEFBFDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(194, 2);
			PIDKCNDGKEF.WriteString(FJBDNEFBFDJ);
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
		if (JDONFFFMKPM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JDONFFFMKPM);
		}
		if (OCNCJAOJOKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OCNCJAOJOKJ);
		}
		if (CCGEGHCPBML)
		{
			num += 2;
		}
		if (PIAIAMFOEND.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PIAIAMFOEND);
		}
		if (APCHGALNNDA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		if (IOMECPGFDJO != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DPFDLMLLFFN);
		}
		if (FJBDNEFBFDJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FJBDNEFBFDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ELOPIOJIODF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JDONFFFMKPM != FAGMGGJEEDO.JDONFFFMKPM)
		{
			return false;
		}
		if (OCNCJAOJOKJ != FAGMGGJEEDO.OCNCJAOJOKJ)
		{
			return false;
		}
		if (CCGEGHCPBML != FAGMGGJEEDO.CCGEGHCPBML)
		{
			return false;
		}
		if (PIAIAMFOEND != FAGMGGJEEDO.PIAIAMFOEND)
		{
			return false;
		}
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (!object.Equals(DPFDLMLLFFN, FAGMGGJEEDO.DPFDLMLLFFN))
		{
			return false;
		}
		if (FJBDNEFBFDJ != FAGMGGJEEDO.FJBDNEFBFDJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ELOPIOJIODF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
