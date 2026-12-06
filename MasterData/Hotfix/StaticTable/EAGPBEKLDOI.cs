using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EAGPBEKLDOI : FNJFJGIKAEC, IMessage<EAGPBEKLDOI>, IMessage, IEquatable<EAGPBEKLDOI>, IDeepCloneable<EAGPBEKLDOI>
{
	private static readonly MessageParser<EAGPBEKLDOI> MMNJJHHIGGP = new MessageParser<EAGPBEKLDOI>(() => new EAGPBEKLDOI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int NIAKKBABJOA = 3;

	private uint BPLJHPOJCEC;

	public const int JEDCPLNCKBD = 4;

	private string NHEALOHNLMB = "";

	public const int HCDMMAEKANO = 5;

	private uint HOLHEMMCMHG;

	public const int AJDBNMPDDCG = 6;

	private uint LLIFIGKDJMK;

	[DebuggerNonUserCode]
	public static MessageParser<EAGPBEKLDOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleShieldReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJNGAECHFDO
	{
		get
		{
			return BPLJHPOJCEC;
		}
		set
		{
			BPLJHPOJCEC = value;
		}
	}

	[DebuggerNonUserCode]
	public string KMHFFMGDLDG
	{
		get
		{
			return NHEALOHNLMB;
		}
		set
		{
			NHEALOHNLMB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CKCOMCCMDFH
	{
		get
		{
			return HOLHEMMCMHG;
		}
		set
		{
			HOLHEMMCMHG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KMEMMIIABOE
	{
		get
		{
			return LLIFIGKDJMK;
		}
		set
		{
			LLIFIGKDJMK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint CGDEJEMAGKM => KJNGAECHFDO;

	public string CFDFGBPFOFF => KMHFFMGDLDG;

	public uint HPBCKGMABMJ => CKCOMCCMDFH;

	public uint EBDOKPNIJKA => KMEMMIIABOE;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (KJNGAECHFDO != 0)
		{
			num ^= KJNGAECHFDO.GetHashCode();
		}
		if (KMHFFMGDLDG.Length != 0)
		{
			num ^= KMHFFMGDLDG.GetHashCode();
		}
		if (CKCOMCCMDFH != 0)
		{
			num ^= CKCOMCCMDFH.GetHashCode();
		}
		if (KMEMMIIABOE != 0)
		{
			num ^= KMEMMIIABOE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (KJNGAECHFDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJNGAECHFDO);
		}
		if (KMHFFMGDLDG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KMHFFMGDLDG);
		}
		if (CKCOMCCMDFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKCOMCCMDFH);
		}
		if (KMEMMIIABOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMEMMIIABOE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EAGPBEKLDOI()
	{
	}

	[DebuggerNonUserCode]
	public EAGPBEKLDOI Clone()
	{
		return new EAGPBEKLDOI(this);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KJNGAECHFDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				KMHFFMGDLDG = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				CKCOMCCMDFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KMEMMIIABOE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAGPBEKLDOI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EAGPBEKLDOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.KJNGAECHFDO != 0)
			{
				KJNGAECHFDO = FAGMGGJEEDO.KJNGAECHFDO;
			}
			if (FAGMGGJEEDO.KMHFFMGDLDG.Length != 0)
			{
				KMHFFMGDLDG = FAGMGGJEEDO.KMHFFMGDLDG;
			}
			if (FAGMGGJEEDO.CKCOMCCMDFH != 0)
			{
				CKCOMCCMDFH = FAGMGGJEEDO.CKCOMCCMDFH;
			}
			if (FAGMGGJEEDO.KMEMMIIABOE != 0)
			{
				KMEMMIIABOE = FAGMGGJEEDO.KMEMMIIABOE;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (KJNGAECHFDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KJNGAECHFDO);
		}
		if (KMHFFMGDLDG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(KMHFFMGDLDG);
		}
		if (CKCOMCCMDFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CKCOMCCMDFH);
		}
		if (KMEMMIIABOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KMEMMIIABOE);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EAGPBEKLDOI FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (KJNGAECHFDO != FAGMGGJEEDO.KJNGAECHFDO)
		{
			return false;
		}
		if (KMHFFMGDLDG != FAGMGGJEEDO.KMHFFMGDLDG)
		{
			return false;
		}
		if (CKCOMCCMDFH != FAGMGGJEEDO.CKCOMCCMDFH)
		{
			return false;
		}
		if (KMEMMIIABOE != FAGMGGJEEDO.KMEMMIIABOE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EAGPBEKLDOI(EAGPBEKLDOI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BPLJHPOJCEC = FAGMGGJEEDO.BPLJHPOJCEC;
		NHEALOHNLMB = FAGMGGJEEDO.NHEALOHNLMB;
		HOLHEMMCMHG = FAGMGGJEEDO.HOLHEMMCMHG;
		LLIFIGKDJMK = FAGMGGJEEDO.LLIFIGKDJMK;
	}
}
