using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OJOMBBPEAGF : FNJFJGIKAEC, IMessage<OJOMBBPEAGF>, IMessage, IEquatable<OJOMBBPEAGF>, IDeepCloneable<OJOMBBPEAGF>
{
	private static readonly MessageParser<OJOMBBPEAGF> MMNJJHHIGGP = new MessageParser<OJOMBBPEAGF>(() => new OJOMBBPEAGF());

	public const int CJHHJHPEPHH = 1;

	private uint FLFKPGGMLOK;

	public const int MOLBNAGPLNN = 2;

	private JPKBLHJDOAI EKJNIONNAMG;

	public const int LGLBKFJPBAP = 3;

	private string GLNJPLCDJGA = "";

	public const int NECOHIHKLPN = 4;

	private string IHFHJDBLLJM = "";

	public const int HPGJEJADBNM = 5;

	private string MJOMCJHDBNM = "";

	public const int OLFJFEPIEDJ = 6;

	private static readonly FieldCodec<uint> KMHKJILKGAG = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> ACJEFEGGNED = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OJOMBBPEAGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyAsmrSceneReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EJOEJOKBFHH
	{
		get
		{
			return FLFKPGGMLOK;
		}
		set
		{
			FLFKPGGMLOK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DMMMCJNEBOB
	{
		get
		{
			return EKJNIONNAMG;
		}
		set
		{
			EKJNIONNAMG = value;
		}
	}

	[DebuggerNonUserCode]
	public string HGJHAIHFNCG
	{
		get
		{
			return GLNJPLCDJGA;
		}
		set
		{
			GLNJPLCDJGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NBGMNECEFKH
	{
		get
		{
			return IHFHJDBLLJM;
		}
		set
		{
			IHFHJDBLLJM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CDEKPGKJMJK
	{
		get
		{
			return MJOMCJHDBNM;
		}
		set
		{
			MJOMCJHDBNM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AIHNOHMJAKL => ACJEFEGGNED;

	public uint FDKMFJFIDEI => EJOEJOKBFHH;

	public JPKBLHJDOAI IIJBODGJBOG => DMMMCJNEBOB;

	public string PHEBPOJAIEO => HGJHAIHFNCG;

	public string LPDIIJKMKCB => NBGMNECEFKH;

	public string LPONCKMKGJO => CDEKPGKJMJK;

	public RepeatedField<uint> GHCJAJHFNLD => AIHNOHMJAKL;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EJOEJOKBFHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EJOEJOKBFHH);
		}
		if (EKJNIONNAMG != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DMMMCJNEBOB);
		}
		if (HGJHAIHFNCG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HGJHAIHFNCG);
		}
		if (NBGMNECEFKH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(NBGMNECEFKH);
		}
		if (CDEKPGKJMJK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(CDEKPGKJMJK);
		}
		ACJEFEGGNED.WriteTo(PIDKCNDGKEF, KMHKJILKGAG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OJOMBBPEAGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EJOEJOKBFHH != FAGMGGJEEDO.EJOEJOKBFHH)
		{
			return false;
		}
		if (!object.Equals(DMMMCJNEBOB, FAGMGGJEEDO.DMMMCJNEBOB))
		{
			return false;
		}
		if (HGJHAIHFNCG != FAGMGGJEEDO.HGJHAIHFNCG)
		{
			return false;
		}
		if (NBGMNECEFKH != FAGMGGJEEDO.NBGMNECEFKH)
		{
			return false;
		}
		if (CDEKPGKJMJK != FAGMGGJEEDO.CDEKPGKJMJK)
		{
			return false;
		}
		if (!ACJEFEGGNED.Equals(FAGMGGJEEDO.ACJEFEGGNED))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EJOEJOKBFHH != 0)
		{
			num ^= EJOEJOKBFHH.GetHashCode();
		}
		if (EKJNIONNAMG != null)
		{
			num ^= DMMMCJNEBOB.GetHashCode();
		}
		if (HGJHAIHFNCG.Length != 0)
		{
			num ^= HGJHAIHFNCG.GetHashCode();
		}
		if (NBGMNECEFKH.Length != 0)
		{
			num ^= NBGMNECEFKH.GetHashCode();
		}
		if (CDEKPGKJMJK.Length != 0)
		{
			num ^= CDEKPGKJMJK.GetHashCode();
		}
		return num ^ ACJEFEGGNED.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OJOMBBPEAGF()
	{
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
				EJOEJOKBFHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (EKJNIONNAMG == null)
				{
					EKJNIONNAMG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EKJNIONNAMG);
				break;
			case 26u:
				HGJHAIHFNCG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				NBGMNECEFKH = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				CDEKPGKJMJK = NJLELAOLJLP.ReadString();
				break;
			case 48u:
			case 50u:
				ACJEFEGGNED.AddEntriesFrom(NJLELAOLJLP, KMHKJILKGAG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OJOMBBPEAGF Clone()
	{
		return new OJOMBBPEAGF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJOMBBPEAGF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OJOMBBPEAGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EJOEJOKBFHH != 0)
		{
			EJOEJOKBFHH = FAGMGGJEEDO.EJOEJOKBFHH;
		}
		if (FAGMGGJEEDO.EKJNIONNAMG != null)
		{
			if (EKJNIONNAMG == null)
			{
				EKJNIONNAMG = new JPKBLHJDOAI();
			}
			DMMMCJNEBOB.MergeFrom(FAGMGGJEEDO.DMMMCJNEBOB);
		}
		if (FAGMGGJEEDO.HGJHAIHFNCG.Length != 0)
		{
			HGJHAIHFNCG = FAGMGGJEEDO.HGJHAIHFNCG;
		}
		if (FAGMGGJEEDO.NBGMNECEFKH.Length != 0)
		{
			NBGMNECEFKH = FAGMGGJEEDO.NBGMNECEFKH;
		}
		if (FAGMGGJEEDO.CDEKPGKJMJK.Length != 0)
		{
			CDEKPGKJMJK = FAGMGGJEEDO.CDEKPGKJMJK;
		}
		ACJEFEGGNED.Add(FAGMGGJEEDO.ACJEFEGGNED);
	}

	public override long GetID()
	{
		return EJOEJOKBFHH;
	}

	[DebuggerNonUserCode]
	public OJOMBBPEAGF(OJOMBBPEAGF FAGMGGJEEDO)
		: this()
	{
		FLFKPGGMLOK = FAGMGGJEEDO.FLFKPGGMLOK;
		DMMMCJNEBOB = ((FAGMGGJEEDO.EKJNIONNAMG != null) ? FAGMGGJEEDO.DMMMCJNEBOB.Clone() : null);
		GLNJPLCDJGA = FAGMGGJEEDO.GLNJPLCDJGA;
		IHFHJDBLLJM = FAGMGGJEEDO.IHFHJDBLLJM;
		MJOMCJHDBNM = FAGMGGJEEDO.MJOMCJHDBNM;
		ACJEFEGGNED = FAGMGGJEEDO.ACJEFEGGNED.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EJOEJOKBFHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJOEJOKBFHH);
		}
		if (EKJNIONNAMG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DMMMCJNEBOB);
		}
		if (HGJHAIHFNCG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HGJHAIHFNCG);
		}
		if (NBGMNECEFKH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBGMNECEFKH);
		}
		if (CDEKPGKJMJK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CDEKPGKJMJK);
		}
		return num + ACJEFEGGNED.CalculateSize(KMHKJILKGAG);
	}
}
