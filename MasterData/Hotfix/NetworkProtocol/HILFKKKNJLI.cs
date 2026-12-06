using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HILFKKKNJLI : IMessage<HILFKKKNJLI>, IMessage, IEquatable<HILFKKKNJLI>, IDeepCloneable<HILFKKKNJLI>, IBufferMessage
{
	private static readonly MessageParser<HILFKKKNJLI> MMNJJHHIGGP = new MessageParser<HILFKKKNJLI>(() => new HILFKKKNJLI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LAJALFJENKH = 1;

	private uint PIHDDFKBLJN;

	public const int JHNFLJGMLJN = 2;

	private uint OCCELBOOKHD;

	public const int IIKELDLOOFM = 3;

	private bool IHHBEMMENOH;

	public const int LEBGMIDHPCK = 4;

	private bool KJDAGIOCGEO;

	public const int NMGBEEMODMI = 5;

	private uint AKHNBMJPGCE;

	public const int PEIIKENJKFB = 6;

	private uint DHJHBOOKGGJ;

	public const int LGJGEALGIBK = 7;

	private uint JCGGNJMJEHE;

	public const int OBGIGJFKJFK = 8;

	private bool MNEEJJCPHGG;

	public const int PLDGNHNFPEH = 9;

	private uint APHNKKEKDEO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HILFKKKNJLI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint MMEEKIOMPOL
	{
		get
		{
			return DHJHBOOKGGJ;
		}
		set
		{
			DHJHBOOKGGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GIMLNLPPEGE
	{
		get
		{
			return MNEEJJCPHGG;
		}
		set
		{
			MNEEJJCPHGG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NENFJMJLMHJ
	{
		get
		{
			return APHNKKEKDEO;
		}
		set
		{
			APHNKKEKDEO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HILFKKKNJLI);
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
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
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
			case 48u:
				MMEEKIOMPOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				GIMLNLPPEGE = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				NENFJMJLMHJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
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
		if (MMEEKIOMPOL != 0)
		{
			num ^= MMEEKIOMPOL.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (GIMLNLPPEGE)
		{
			num ^= GIMLNLPPEGE.GetHashCode();
		}
		if (NENFJMJLMHJ != 0)
		{
			num ^= NENFJMJLMHJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HILFKKKNJLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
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
		if (MMEEKIOMPOL != FAGMGGJEEDO.MMEEKIOMPOL)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (GIMLNLPPEGE != FAGMGGJEEDO.GIMLNLPPEGE)
		{
			return false;
		}
		if (NENFJMJLMHJ != FAGMGGJEEDO.NENFJMJLMHJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HILFKKKNJLI Clone()
	{
		return new HILFKKKNJLI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HILFKKKNJLI(HILFKKKNJLI FAGMGGJEEDO)
		: this()
	{
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		KJDAGIOCGEO = FAGMGGJEEDO.KJDAGIOCGEO;
		AKHNBMJPGCE = FAGMGGJEEDO.AKHNBMJPGCE;
		DHJHBOOKGGJ = FAGMGGJEEDO.DHJHBOOKGGJ;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		MNEEJJCPHGG = FAGMGGJEEDO.MNEEJJCPHGG;
		APHNKKEKDEO = FAGMGGJEEDO.APHNKKEKDEO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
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
		if (MMEEKIOMPOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MMEEKIOMPOL);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (GIMLNLPPEGE)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(GIMLNLPPEGE);
		}
		if (NENFJMJLMHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NENFJMJLMHJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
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
		if (MMEEKIOMPOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMEEKIOMPOL);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (GIMLNLPPEGE)
		{
			num += 2;
		}
		if (NENFJMJLMHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NENFJMJLMHJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HILFKKKNJLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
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
			if (FAGMGGJEEDO.MMEEKIOMPOL != 0)
			{
				MMEEKIOMPOL = FAGMGGJEEDO.MMEEKIOMPOL;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.GIMLNLPPEGE)
			{
				GIMLNLPPEGE = FAGMGGJEEDO.GIMLNLPPEGE;
			}
			if (FAGMGGJEEDO.NENFJMJLMHJ != 0)
			{
				NENFJMJLMHJ = FAGMGGJEEDO.NENFJMJLMHJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public HILFKKKNJLI()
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
}
