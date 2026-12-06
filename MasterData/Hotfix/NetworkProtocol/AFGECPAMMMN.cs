using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AFGECPAMMMN : IMessage<AFGECPAMMMN>, IMessage, IEquatable<AFGECPAMMMN>, IDeepCloneable<AFGECPAMMMN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AFGECPAMMMN> MMNJJHHIGGP = new MessageParser<AFGECPAMMMN>(() => new AFGECPAMMMN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int AOFJAJIIAPO = 2;

	private bool KBLJCFIMKPJ;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AFGECPAMMMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GateReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KOPEFMIMJMK
	{
		get
		{
			return KBLJCFIMKPJ;
		}
		set
		{
			KBLJCFIMKPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (KOPEFMIMJMK)
		{
			num += 2;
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
	public bool Equals(AFGECPAMMMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (KOPEFMIMJMK != FAGMGGJEEDO.KOPEFMIMJMK)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (KOPEFMIMJMK)
		{
			num ^= KOPEFMIMJMK.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFGECPAMMMN Clone()
	{
		return new AFGECPAMMMN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFGECPAMMMN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (KOPEFMIMJMK)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(KOPEFMIMJMK);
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
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 10000u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFGECPAMMMN(AFGECPAMMMN FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		KBLJCFIMKPJ = FAGMGGJEEDO.KBLJCFIMKPJ;
		DIOGOPJBMHN = FAGMGGJEEDO.DIOGOPJBMHN;
		JAJJKNBLKKM = FAGMGGJEEDO.JAJJKNBLKKM;
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		IOMECPGFDJO = ((FAGMGGJEEDO.IOMECPGFDJO != null) ? FAGMGGJEEDO.IOMECPGFDJO.Clone() : null);
		JLKEDIJPEMH = FAGMGGJEEDO.JLKEDIJPEMH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFGECPAMMMN()
	{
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				KOPEFMIMJMK = NJLELAOLJLP.ReadBool();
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
	public void MergeFrom(AFGECPAMMMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.KOPEFMIMJMK)
		{
			KOPEFMIMJMK = FAGMGGJEEDO.KOPEFMIMJMK;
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
}
