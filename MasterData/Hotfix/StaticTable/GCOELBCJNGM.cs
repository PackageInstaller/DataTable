using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GCOELBCJNGM : FNJFJGIKAEC, IMessage<GCOELBCJNGM>, IMessage, IEquatable<GCOELBCJNGM>, IDeepCloneable<GCOELBCJNGM>
{
	private static readonly MessageParser<GCOELBCJNGM> MMNJJHHIGGP = new MessageParser<GCOELBCJNGM>(() => new GCOELBCJNGM());

	public const int EKLKIBNMHBJ = 1;

	private uint PJFGFFECMGP;

	public const int KBEBMPLKOLO = 2;

	private uint ENBPGFMOOCK;

	public const int PKEHOALPFKL = 3;

	private static readonly FieldCodec<uint> MBNJMNJCJPJ = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DIHCPINBALL = new RepeatedField<uint>();

	public const int BHCKJLILJOH = 4;

	private BAPGNKBOKFI LCEPNBKHNNL;

	public const int DAJLFKIBKPK = 5;

	private JPKBLHJDOAI HIADGKGLEAK;

	public const int KIFIKMCGHCP = 6;

	private JPKBLHJDOAI KNJBKHNFAHP;

	[DebuggerNonUserCode]
	public static MessageParser<GCOELBCJNGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneDialogueReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JODGEBBLBDG
	{
		get
		{
			return PJFGFFECMGP;
		}
		set
		{
			PJFGFFECMGP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NEBFMEDGJEL
	{
		get
		{
			return ENBPGFMOOCK;
		}
		set
		{
			ENBPGFMOOCK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MPEGPMCKCGB => DIHCPINBALL;

	[DebuggerNonUserCode]
	public BAPGNKBOKFI KAGLPGPKCOF
	{
		get
		{
			return LCEPNBKHNNL;
		}
		set
		{
			LCEPNBKHNNL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HLEDPDKCLHA
	{
		get
		{
			return HIADGKGLEAK;
		}
		set
		{
			HIADGKGLEAK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NOCHBLGHJJB
	{
		get
		{
			return KNJBKHNFAHP;
		}
		set
		{
			KNJBKHNFAHP = value;
		}
	}

	public uint LHNBEILAOCK => JODGEBBLBDG;

	public uint AGKGBKLHOMA => NEBFMEDGJEL;

	public RepeatedField<uint> FDPGFFOPHJM => MPEGPMCKCGB;

	public BAPGNKBOKFI NDAFGFIJEDL => KAGLPGPKCOF;

	public JPKBLHJDOAI JFGPEPOBNGC => HLEDPDKCLHA;

	public JPKBLHJDOAI IDNELOLFJGB => NOCHBLGHJJB;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCOELBCJNGM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCOELBCJNGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JODGEBBLBDG != 0)
		{
			JODGEBBLBDG = FAGMGGJEEDO.JODGEBBLBDG;
		}
		if (FAGMGGJEEDO.NEBFMEDGJEL != 0)
		{
			NEBFMEDGJEL = FAGMGGJEEDO.NEBFMEDGJEL;
		}
		DIHCPINBALL.Add(FAGMGGJEEDO.DIHCPINBALL);
		if (FAGMGGJEEDO.KAGLPGPKCOF != BAPGNKBOKFI.None)
		{
			KAGLPGPKCOF = FAGMGGJEEDO.KAGLPGPKCOF;
		}
		if (FAGMGGJEEDO.HIADGKGLEAK != null)
		{
			if (HIADGKGLEAK == null)
			{
				HIADGKGLEAK = new JPKBLHJDOAI();
			}
			HLEDPDKCLHA.MergeFrom(FAGMGGJEEDO.HLEDPDKCLHA);
		}
		if (FAGMGGJEEDO.KNJBKHNFAHP != null)
		{
			if (KNJBKHNFAHP == null)
			{
				KNJBKHNFAHP = new JPKBLHJDOAI();
			}
			NOCHBLGHJJB.MergeFrom(FAGMGGJEEDO.NOCHBLGHJJB);
		}
	}

	[DebuggerNonUserCode]
	public GCOELBCJNGM()
	{
	}

	[DebuggerNonUserCode]
	public GCOELBCJNGM(GCOELBCJNGM FAGMGGJEEDO)
		: this()
	{
		PJFGFFECMGP = FAGMGGJEEDO.PJFGFFECMGP;
		ENBPGFMOOCK = FAGMGGJEEDO.ENBPGFMOOCK;
		DIHCPINBALL = FAGMGGJEEDO.DIHCPINBALL.Clone();
		LCEPNBKHNNL = FAGMGGJEEDO.LCEPNBKHNNL;
		HLEDPDKCLHA = ((FAGMGGJEEDO.HIADGKGLEAK != null) ? FAGMGGJEEDO.HLEDPDKCLHA.Clone() : null);
		NOCHBLGHJJB = ((FAGMGGJEEDO.KNJBKHNFAHP != null) ? FAGMGGJEEDO.NOCHBLGHJJB.Clone() : null);
	}

	[DebuggerNonUserCode]
	public GCOELBCJNGM Clone()
	{
		return new GCOELBCJNGM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JODGEBBLBDG != 0)
		{
			num ^= JODGEBBLBDG.GetHashCode();
		}
		if (NEBFMEDGJEL != 0)
		{
			num ^= NEBFMEDGJEL.GetHashCode();
		}
		num ^= DIHCPINBALL.GetHashCode();
		if (KAGLPGPKCOF != BAPGNKBOKFI.None)
		{
			num ^= KAGLPGPKCOF.GetHashCode();
		}
		if (HIADGKGLEAK != null)
		{
			num ^= HLEDPDKCLHA.GetHashCode();
		}
		if (KNJBKHNFAHP != null)
		{
			num ^= NOCHBLGHJJB.GetHashCode();
		}
		return num;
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
				JODGEBBLBDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NEBFMEDGJEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				DIHCPINBALL.AddEntriesFrom(NJLELAOLJLP, MBNJMNJCJPJ);
				break;
			case 32u:
				LCEPNBKHNNL = (BAPGNKBOKFI)NJLELAOLJLP.ReadEnum();
				break;
			case 42u:
				if (HIADGKGLEAK == null)
				{
					HIADGKGLEAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HIADGKGLEAK);
				break;
			case 50u:
				if (KNJBKHNFAHP == null)
				{
					KNJBKHNFAHP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KNJBKHNFAHP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JODGEBBLBDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JODGEBBLBDG);
		}
		if (NEBFMEDGJEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEBFMEDGJEL);
		}
		DIHCPINBALL.WriteTo(PIDKCNDGKEF, MBNJMNJCJPJ);
		if (KAGLPGPKCOF != BAPGNKBOKFI.None)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)KAGLPGPKCOF);
		}
		if (HIADGKGLEAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(HLEDPDKCLHA);
		}
		if (KNJBKHNFAHP != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NOCHBLGHJJB);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JODGEBBLBDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JODGEBBLBDG);
		}
		if (NEBFMEDGJEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEBFMEDGJEL);
		}
		num += DIHCPINBALL.CalculateSize(MBNJMNJCJPJ);
		if (KAGLPGPKCOF != BAPGNKBOKFI.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KAGLPGPKCOF);
		}
		if (HIADGKGLEAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HLEDPDKCLHA);
		}
		if (KNJBKHNFAHP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NOCHBLGHJJB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GCOELBCJNGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JODGEBBLBDG != FAGMGGJEEDO.JODGEBBLBDG)
		{
			return false;
		}
		if (NEBFMEDGJEL != FAGMGGJEEDO.NEBFMEDGJEL)
		{
			return false;
		}
		if (!DIHCPINBALL.Equals(FAGMGGJEEDO.DIHCPINBALL))
		{
			return false;
		}
		if (KAGLPGPKCOF != FAGMGGJEEDO.KAGLPGPKCOF)
		{
			return false;
		}
		if (!object.Equals(HLEDPDKCLHA, FAGMGGJEEDO.HLEDPDKCLHA))
		{
			return false;
		}
		if (!object.Equals(NOCHBLGHJJB, FAGMGGJEEDO.NOCHBLGHJJB))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return JODGEBBLBDG;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
