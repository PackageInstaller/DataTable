using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GFKHDDCHNGN : FNJFJGIKAEC, IMessage<GFKHDDCHNGN>, IMessage, IEquatable<GFKHDDCHNGN>, IDeepCloneable<GFKHDDCHNGN>
{
	private static readonly MessageParser<GFKHDDCHNGN> MMNJJHHIGGP = new MessageParser<GFKHDDCHNGN>(() => new GFKHDDCHNGN());

	public const int BCCKKCNKLEJ = 1;

	private uint ELANHFBIFIC;

	public const int AEIOEABIAFG = 2;

	private uint LDGFOMMGMGB;

	public const int FACANIHHCNO = 3;

	private uint MKELBKPAIBB;

	public const int NAJLKHBEIGC = 4;

	private JPKBLHJDOAI GIDBEBABPEI;

	public const int HCKBOPJJDFO = 5;

	private string GLFIODCCGHA = "";

	public const int FFADALLOPFH = 6;

	private string BFKIJFPFLLB = "";

	public const int GKLFCOPFMLB = 7;

	private uint MKEJEPJBACC;

	[DebuggerNonUserCode]
	public static MessageParser<GFKHDDCHNGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyHomescreenReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IOJCKLJKELE
	{
		get
		{
			return ELANHFBIFIC;
		}
		set
		{
			ELANHFBIFIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HDEAGINIOKD
	{
		get
		{
			return LDGFOMMGMGB;
		}
		set
		{
			LDGFOMMGMGB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KNELKKJBMKE
	{
		get
		{
			return MKELBKPAIBB;
		}
		set
		{
			MKELBKPAIBB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OJNEGKGBKCL
	{
		get
		{
			return GIDBEBABPEI;
		}
		set
		{
			GIDBEBABPEI = value;
		}
	}

	[DebuggerNonUserCode]
	public string LCDJFPCEHCD
	{
		get
		{
			return GLFIODCCGHA;
		}
		set
		{
			GLFIODCCGHA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FKDFJLILEJC
	{
		get
		{
			return BFKIJFPFLLB;
		}
		set
		{
			BFKIJFPFLLB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NKHPFEJAKMB
	{
		get
		{
			return MKEJEPJBACC;
		}
		set
		{
			MKEJEPJBACC = value;
		}
	}

	public uint OAOEAPIODIL => IOJCKLJKELE;

	public uint FMLDJEJEBAB => HDEAGINIOKD;

	public uint DJDKPCPGLBF => KNELKKJBMKE;

	public JPKBLHJDOAI PKDKLPFLBLP => OJNEGKGBKCL;

	public string HPPELDNGMHG => LCDJFPCEHCD;

	public string AFIFDOPFHNK => FKDFJLILEJC;

	public uint GKKNLGPLLKH => NKHPFEJAKMB;

	[DebuggerNonUserCode]
	public GFKHDDCHNGN()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				IOJCKLJKELE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HDEAGINIOKD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KNELKKJBMKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (GIDBEBABPEI == null)
				{
					GIDBEBABPEI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GIDBEBABPEI);
				break;
			case 42u:
				LCDJFPCEHCD = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				FKDFJLILEJC = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				NKHPFEJAKMB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GFKHDDCHNGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IOJCKLJKELE != FAGMGGJEEDO.IOJCKLJKELE)
		{
			return false;
		}
		if (HDEAGINIOKD != FAGMGGJEEDO.HDEAGINIOKD)
		{
			return false;
		}
		if (KNELKKJBMKE != FAGMGGJEEDO.KNELKKJBMKE)
		{
			return false;
		}
		if (!object.Equals(OJNEGKGBKCL, FAGMGGJEEDO.OJNEGKGBKCL))
		{
			return false;
		}
		if (LCDJFPCEHCD != FAGMGGJEEDO.LCDJFPCEHCD)
		{
			return false;
		}
		if (FKDFJLILEJC != FAGMGGJEEDO.FKDFJLILEJC)
		{
			return false;
		}
		if (NKHPFEJAKMB != FAGMGGJEEDO.NKHPFEJAKMB)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return IOJCKLJKELE;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GFKHDDCHNGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IOJCKLJKELE != 0)
		{
			IOJCKLJKELE = FAGMGGJEEDO.IOJCKLJKELE;
		}
		if (FAGMGGJEEDO.HDEAGINIOKD != 0)
		{
			HDEAGINIOKD = FAGMGGJEEDO.HDEAGINIOKD;
		}
		if (FAGMGGJEEDO.KNELKKJBMKE != 0)
		{
			KNELKKJBMKE = FAGMGGJEEDO.KNELKKJBMKE;
		}
		if (FAGMGGJEEDO.GIDBEBABPEI != null)
		{
			if (GIDBEBABPEI == null)
			{
				GIDBEBABPEI = new JPKBLHJDOAI();
			}
			OJNEGKGBKCL.MergeFrom(FAGMGGJEEDO.OJNEGKGBKCL);
		}
		if (FAGMGGJEEDO.LCDJFPCEHCD.Length != 0)
		{
			LCDJFPCEHCD = FAGMGGJEEDO.LCDJFPCEHCD;
		}
		if (FAGMGGJEEDO.FKDFJLILEJC.Length != 0)
		{
			FKDFJLILEJC = FAGMGGJEEDO.FKDFJLILEJC;
		}
		if (FAGMGGJEEDO.NKHPFEJAKMB != 0)
		{
			NKHPFEJAKMB = FAGMGGJEEDO.NKHPFEJAKMB;
		}
	}

	[DebuggerNonUserCode]
	public GFKHDDCHNGN(GFKHDDCHNGN FAGMGGJEEDO)
		: this()
	{
		ELANHFBIFIC = FAGMGGJEEDO.ELANHFBIFIC;
		LDGFOMMGMGB = FAGMGGJEEDO.LDGFOMMGMGB;
		MKELBKPAIBB = FAGMGGJEEDO.MKELBKPAIBB;
		OJNEGKGBKCL = ((FAGMGGJEEDO.GIDBEBABPEI != null) ? FAGMGGJEEDO.OJNEGKGBKCL.Clone() : null);
		GLFIODCCGHA = FAGMGGJEEDO.GLFIODCCGHA;
		BFKIJFPFLLB = FAGMGGJEEDO.BFKIJFPFLLB;
		MKEJEPJBACC = FAGMGGJEEDO.MKEJEPJBACC;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IOJCKLJKELE != 0)
		{
			num ^= IOJCKLJKELE.GetHashCode();
		}
		if (HDEAGINIOKD != 0)
		{
			num ^= HDEAGINIOKD.GetHashCode();
		}
		if (KNELKKJBMKE != 0)
		{
			num ^= KNELKKJBMKE.GetHashCode();
		}
		if (GIDBEBABPEI != null)
		{
			num ^= OJNEGKGBKCL.GetHashCode();
		}
		if (LCDJFPCEHCD.Length != 0)
		{
			num ^= LCDJFPCEHCD.GetHashCode();
		}
		if (FKDFJLILEJC.Length != 0)
		{
			num ^= FKDFJLILEJC.GetHashCode();
		}
		if (NKHPFEJAKMB != 0)
		{
			num ^= NKHPFEJAKMB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GFKHDDCHNGN);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IOJCKLJKELE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IOJCKLJKELE);
		}
		if (HDEAGINIOKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HDEAGINIOKD);
		}
		if (KNELKKJBMKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KNELKKJBMKE);
		}
		if (GIDBEBABPEI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OJNEGKGBKCL);
		}
		if (LCDJFPCEHCD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(LCDJFPCEHCD);
		}
		if (FKDFJLILEJC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(FKDFJLILEJC);
		}
		if (NKHPFEJAKMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NKHPFEJAKMB);
		}
	}

	[DebuggerNonUserCode]
	public GFKHDDCHNGN Clone()
	{
		return new GFKHDDCHNGN(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IOJCKLJKELE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOJCKLJKELE);
		}
		if (HDEAGINIOKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDEAGINIOKD);
		}
		if (KNELKKJBMKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNELKKJBMKE);
		}
		if (GIDBEBABPEI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OJNEGKGBKCL);
		}
		if (LCDJFPCEHCD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LCDJFPCEHCD);
		}
		if (FKDFJLILEJC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FKDFJLILEJC);
		}
		if (NKHPFEJAKMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKHPFEJAKMB);
		}
		return num;
	}
}
