using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PECFAIPNLMA : IMessage<PECFAIPNLMA>, IMessage, IEquatable<PECFAIPNLMA>, IDeepCloneable<PECFAIPNLMA>, IBufferMessage
{
	private static readonly MessageParser<PECFAIPNLMA> MMNJJHHIGGP = new MessageParser<PECFAIPNLMA>(() => new PECFAIPNLMA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LEIELNEENLP = 1;

	private string PPGHJIPJJCG = "";

	public const int DONENAMGJOF = 2;

	private string OKAHPFHGICI = "";

	public const int JHIGGKGDABI = 3;

	private string BABGACACLHI = "";

	public const int LFCNFINBELN = 4;

	private string MJNGCJFFEKE = "";

	public const int EGMMAFAEJOB = 5;

	private string FNJAFDIBDLK = "";

	public const int OPBPPJFNPGH = 6;

	private string MFKKGAJNKAO = "";

	public const int IMOICILEGFM = 7;

	private string LGEIONNGANC = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PECFAIPNLMA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GateReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string NBKKKJBMHMI
	{
		get
		{
			return PPGHJIPJJCG;
		}
		set
		{
			PPGHJIPJJCG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string NBPPJHMEIBG
	{
		get
		{
			return OKAHPFHGICI;
		}
		set
		{
			OKAHPFHGICI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OKAALDIBBNG
	{
		get
		{
			return BABGACACLHI;
		}
		set
		{
			BABGACACLHI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EENNFMCDAIE
	{
		get
		{
			return MJNGCJFFEKE;
		}
		set
		{
			MJNGCJFFEKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string HBGMBEPNEAE
	{
		get
		{
			return FNJAFDIBDLK;
		}
		set
		{
			FNJAFDIBDLK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string BDCOFLLBAJC
	{
		get
		{
			return MFKKGAJNKAO;
		}
		set
		{
			MFKKGAJNKAO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AFKKIOHODHE
	{
		get
		{
			return LGEIONNGANC;
		}
		set
		{
			LGEIONNGANC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NBKKKJBMHMI.Length != 0)
		{
			num ^= NBKKKJBMHMI.GetHashCode();
		}
		if (NBPPJHMEIBG.Length != 0)
		{
			num ^= NBPPJHMEIBG.GetHashCode();
		}
		if (OKAALDIBBNG.Length != 0)
		{
			num ^= OKAALDIBBNG.GetHashCode();
		}
		if (EENNFMCDAIE.Length != 0)
		{
			num ^= EENNFMCDAIE.GetHashCode();
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			num ^= HBGMBEPNEAE.GetHashCode();
		}
		if (BDCOFLLBAJC.Length != 0)
		{
			num ^= BDCOFLLBAJC.GetHashCode();
		}
		if (AFKKIOHODHE.Length != 0)
		{
			num ^= AFKKIOHODHE.GetHashCode();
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
				NBKKKJBMHMI = NJLELAOLJLP.ReadString();
				break;
			case 18u:
				NBPPJHMEIBG = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OKAALDIBBNG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				EENNFMCDAIE = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				HBGMBEPNEAE = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				BDCOFLLBAJC = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				AFKKIOHODHE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PECFAIPNLMA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PECFAIPNLMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NBKKKJBMHMI != FAGMGGJEEDO.NBKKKJBMHMI)
		{
			return false;
		}
		if (NBPPJHMEIBG != FAGMGGJEEDO.NBPPJHMEIBG)
		{
			return false;
		}
		if (OKAALDIBBNG != FAGMGGJEEDO.OKAALDIBBNG)
		{
			return false;
		}
		if (EENNFMCDAIE != FAGMGGJEEDO.EENNFMCDAIE)
		{
			return false;
		}
		if (HBGMBEPNEAE != FAGMGGJEEDO.HBGMBEPNEAE)
		{
			return false;
		}
		if (BDCOFLLBAJC != FAGMGGJEEDO.BDCOFLLBAJC)
		{
			return false;
		}
		if (AFKKIOHODHE != FAGMGGJEEDO.AFKKIOHODHE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PECFAIPNLMA Clone()
	{
		return new PECFAIPNLMA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NBKKKJBMHMI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(NBKKKJBMHMI);
		}
		if (NBPPJHMEIBG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NBPPJHMEIBG);
		}
		if (OKAALDIBBNG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OKAALDIBBNG);
		}
		if (EENNFMCDAIE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EENNFMCDAIE);
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(HBGMBEPNEAE);
		}
		if (BDCOFLLBAJC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BDCOFLLBAJC);
		}
		if (AFKKIOHODHE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AFKKIOHODHE);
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
		return Equals(FAGMGGJEEDO as PECFAIPNLMA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PECFAIPNLMA(PECFAIPNLMA FAGMGGJEEDO)
		: this()
	{
		PPGHJIPJJCG = FAGMGGJEEDO.PPGHJIPJJCG;
		OKAHPFHGICI = FAGMGGJEEDO.OKAHPFHGICI;
		BABGACACLHI = FAGMGGJEEDO.BABGACACLHI;
		MJNGCJFFEKE = FAGMGGJEEDO.MJNGCJFFEKE;
		FNJAFDIBDLK = FAGMGGJEEDO.FNJAFDIBDLK;
		MFKKGAJNKAO = FAGMGGJEEDO.MFKKGAJNKAO;
		LGEIONNGANC = FAGMGGJEEDO.LGEIONNGANC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PECFAIPNLMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NBKKKJBMHMI.Length != 0)
			{
				NBKKKJBMHMI = FAGMGGJEEDO.NBKKKJBMHMI;
			}
			if (FAGMGGJEEDO.NBPPJHMEIBG.Length != 0)
			{
				NBPPJHMEIBG = FAGMGGJEEDO.NBPPJHMEIBG;
			}
			if (FAGMGGJEEDO.OKAALDIBBNG.Length != 0)
			{
				OKAALDIBBNG = FAGMGGJEEDO.OKAALDIBBNG;
			}
			if (FAGMGGJEEDO.EENNFMCDAIE.Length != 0)
			{
				EENNFMCDAIE = FAGMGGJEEDO.EENNFMCDAIE;
			}
			if (FAGMGGJEEDO.HBGMBEPNEAE.Length != 0)
			{
				HBGMBEPNEAE = FAGMGGJEEDO.HBGMBEPNEAE;
			}
			if (FAGMGGJEEDO.BDCOFLLBAJC.Length != 0)
			{
				BDCOFLLBAJC = FAGMGGJEEDO.BDCOFLLBAJC;
			}
			if (FAGMGGJEEDO.AFKKIOHODHE.Length != 0)
			{
				AFKKIOHODHE = FAGMGGJEEDO.AFKKIOHODHE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NBKKKJBMHMI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBKKKJBMHMI);
		}
		if (NBPPJHMEIBG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBPPJHMEIBG);
		}
		if (OKAALDIBBNG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKAALDIBBNG);
		}
		if (EENNFMCDAIE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EENNFMCDAIE);
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HBGMBEPNEAE);
		}
		if (BDCOFLLBAJC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BDCOFLLBAJC);
		}
		if (AFKKIOHODHE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AFKKIOHODHE);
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
}
