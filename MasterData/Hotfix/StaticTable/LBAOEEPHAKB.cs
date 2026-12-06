using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LBAOEEPHAKB : FNJFJGIKAEC, IMessage<LBAOEEPHAKB>, IMessage, IEquatable<LBAOEEPHAKB>, IDeepCloneable<LBAOEEPHAKB>
{
	private static readonly MessageParser<LBAOEEPHAKB> MMNJJHHIGGP = new MessageParser<LBAOEEPHAKB>(() => new LBAOEEPHAKB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int HCADNPFCBOA = 3;

	private uint KJHDPMEKIEL;

	public const int PJFOHDHJMMF = 4;

	private uint IGBFMNIOPAP;

	public const int OBOBHAPNCDG = 5;

	private JPKBLHJDOAI IJGLAKFFAKN;

	public const int FFMAOBHGNEL = 6;

	private JPKBLHJDOAI GLLGGLKAMGF;

	public const int LCPCPGGAFNB = 7;

	private string BAJPAHJOIMI = "";

	[DebuggerNonUserCode]
	public static MessageParser<LBAOEEPHAKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CombatEventChatReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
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

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHPBMHOLNIJ
	{
		get
		{
			return KJHDPMEKIEL;
		}
		set
		{
			KJHDPMEKIEL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKJNAAJKLAO
	{
		get
		{
			return IGBFMNIOPAP;
		}
		set
		{
			IGBFMNIOPAP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BJNPHOGKPJD
	{
		get
		{
			return IJGLAKFFAKN;
		}
		set
		{
			IJGLAKFFAKN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFBPPPOBPNJ
	{
		get
		{
			return GLLGGLKAMGF;
		}
		set
		{
			GLLGGLKAMGF = value;
		}
	}

	[DebuggerNonUserCode]
	public string KPONGBFAFDP
	{
		get
		{
			return BAJPAHJOIMI;
		}
		set
		{
			BAJPAHJOIMI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint CJNEODFGAGP => NHPBMHOLNIJ;

	public uint HEDECECIIOM => KKJNAAJKLAO;

	public JPKBLHJDOAI LOKJKDJOHNB => BJNPHOGKPJD;

	public JPKBLHJDOAI BJJGAOECIMD => LFBPPPOBPNJ;

	public string EBDKFFGHJOI => KPONGBFAFDP;

	[DebuggerNonUserCode]
	public LBAOEEPHAKB Clone()
	{
		return new LBAOEEPHAKB(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LBAOEEPHAKB FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
		{
			return false;
		}
		if (KKJNAAJKLAO != FAGMGGJEEDO.KKJNAAJKLAO)
		{
			return false;
		}
		if (!object.Equals(BJNPHOGKPJD, FAGMGGJEEDO.BJNPHOGKPJD))
		{
			return false;
		}
		if (!object.Equals(LFBPPPOBPNJ, FAGMGGJEEDO.LFBPPPOBPNJ))
		{
			return false;
		}
		if (KPONGBFAFDP != FAGMGGJEEDO.KPONGBFAFDP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LBAOEEPHAKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
		{
			NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
		}
		if (FAGMGGJEEDO.KKJNAAJKLAO != 0)
		{
			KKJNAAJKLAO = FAGMGGJEEDO.KKJNAAJKLAO;
		}
		if (FAGMGGJEEDO.IJGLAKFFAKN != null)
		{
			if (IJGLAKFFAKN == null)
			{
				IJGLAKFFAKN = new JPKBLHJDOAI();
			}
			BJNPHOGKPJD.MergeFrom(FAGMGGJEEDO.BJNPHOGKPJD);
		}
		if (FAGMGGJEEDO.GLLGGLKAMGF != null)
		{
			if (GLLGGLKAMGF == null)
			{
				GLLGGLKAMGF = new JPKBLHJDOAI();
			}
			LFBPPPOBPNJ.MergeFrom(FAGMGGJEEDO.LFBPPPOBPNJ);
		}
		if (FAGMGGJEEDO.KPONGBFAFDP.Length != 0)
		{
			KPONGBFAFDP = FAGMGGJEEDO.KPONGBFAFDP;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHPBMHOLNIJ);
		}
		if (KKJNAAJKLAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKJNAAJKLAO);
		}
		if (IJGLAKFFAKN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BJNPHOGKPJD);
		}
		if (GLLGGLKAMGF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFBPPPOBPNJ);
		}
		if (KPONGBFAFDP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KPONGBFAFDP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		if (KKJNAAJKLAO != 0)
		{
			num ^= KKJNAAJKLAO.GetHashCode();
		}
		if (IJGLAKFFAKN != null)
		{
			num ^= BJNPHOGKPJD.GetHashCode();
		}
		if (GLLGGLKAMGF != null)
		{
			num ^= LFBPPPOBPNJ.GetHashCode();
		}
		if (KPONGBFAFDP.Length != 0)
		{
			num ^= KPONGBFAFDP.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBAOEEPHAKB);
	}

	[DebuggerNonUserCode]
	public LBAOEEPHAKB(LBAOEEPHAKB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
		IGBFMNIOPAP = FAGMGGJEEDO.IGBFMNIOPAP;
		BJNPHOGKPJD = ((FAGMGGJEEDO.IJGLAKFFAKN != null) ? FAGMGGJEEDO.BJNPHOGKPJD.Clone() : null);
		LFBPPPOBPNJ = ((FAGMGGJEEDO.GLLGGLKAMGF != null) ? FAGMGGJEEDO.LFBPPPOBPNJ.Clone() : null);
		BAJPAHJOIMI = FAGMGGJEEDO.BAJPAHJOIMI;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NHPBMHOLNIJ);
		}
		if (KKJNAAJKLAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KKJNAAJKLAO);
		}
		if (IJGLAKFFAKN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(BJNPHOGKPJD);
		}
		if (GLLGGLKAMGF != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(LFBPPPOBPNJ);
		}
		if (KPONGBFAFDP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(KPONGBFAFDP);
		}
	}

	[DebuggerNonUserCode]
	public LBAOEEPHAKB()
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NHPBMHOLNIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KKJNAAJKLAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (IJGLAKFFAKN == null)
				{
					IJGLAKFFAKN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IJGLAKFFAKN);
				break;
			case 50u:
				if (GLLGGLKAMGF == null)
				{
					GLLGGLKAMGF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GLLGGLKAMGF);
				break;
			case 58u:
				KPONGBFAFDP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
