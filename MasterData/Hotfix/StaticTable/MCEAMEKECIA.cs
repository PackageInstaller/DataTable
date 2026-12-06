using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MCEAMEKECIA : FNJFJGIKAEC, IMessage<MCEAMEKECIA>, IMessage, IEquatable<MCEAMEKECIA>, IDeepCloneable<MCEAMEKECIA>
{
	private static readonly MessageParser<MCEAMEKECIA> MMNJJHHIGGP = new MessageParser<MCEAMEKECIA>(() => new MCEAMEKECIA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BEHFBBDLAHP = 2;

	private string KLILILLGPCF = "";

	public const int BMBIEJIBNKC = 3;

	private JPKBLHJDOAI DHBIPMKBCNP;

	public const int NNJMGFMLKKH = 4;

	private uint EBIOFFMOHOG;

	[DebuggerNonUserCode]
	public static MessageParser<MCEAMEKECIA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEmojiReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string LMDHLPEIGKJ
	{
		get
		{
			return KLILILLGPCF;
		}
		set
		{
			KLILILLGPCF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BKEOFPFKBEM
	{
		get
		{
			return DHBIPMKBCNP;
		}
		set
		{
			DHBIPMKBCNP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMCFNDJELDN
	{
		get
		{
			return EBIOFFMOHOG;
		}
		set
		{
			EBIOFFMOHOG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OIBAEONJIAM => LMDHLPEIGKJ;

	public JPKBLHJDOAI LGJAIJGEABC => BKEOFPFKBEM;

	public uint GDGOIGINGIB => OMCFNDJELDN;

	[DebuggerNonUserCode]
	public void MergeFrom(MCEAMEKECIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LMDHLPEIGKJ.Length != 0)
		{
			LMDHLPEIGKJ = FAGMGGJEEDO.LMDHLPEIGKJ;
		}
		if (FAGMGGJEEDO.DHBIPMKBCNP != null)
		{
			if (DHBIPMKBCNP == null)
			{
				DHBIPMKBCNP = new JPKBLHJDOAI();
			}
			BKEOFPFKBEM.MergeFrom(FAGMGGJEEDO.BKEOFPFKBEM);
		}
		if (FAGMGGJEEDO.OMCFNDJELDN != 0)
		{
			OMCFNDJELDN = FAGMGGJEEDO.OMCFNDJELDN;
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
		if (LMDHLPEIGKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LMDHLPEIGKJ);
		}
		if (DHBIPMKBCNP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKEOFPFKBEM);
		}
		if (OMCFNDJELDN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMCFNDJELDN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MCEAMEKECIA(MCEAMEKECIA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KLILILLGPCF = FAGMGGJEEDO.KLILILLGPCF;
		BKEOFPFKBEM = ((FAGMGGJEEDO.DHBIPMKBCNP != null) ? FAGMGGJEEDO.BKEOFPFKBEM.Clone() : null);
		EBIOFFMOHOG = FAGMGGJEEDO.EBIOFFMOHOG;
	}

	[DebuggerNonUserCode]
	public MCEAMEKECIA Clone()
	{
		return new MCEAMEKECIA(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(MCEAMEKECIA FAGMGGJEEDO)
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
		if (LMDHLPEIGKJ != FAGMGGJEEDO.LMDHLPEIGKJ)
		{
			return false;
		}
		if (!object.Equals(BKEOFPFKBEM, FAGMGGJEEDO.BKEOFPFKBEM))
		{
			return false;
		}
		if (OMCFNDJELDN != FAGMGGJEEDO.OMCFNDJELDN)
		{
			return false;
		}
		return true;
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
			case 18u:
				LMDHLPEIGKJ = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (DHBIPMKBCNP == null)
				{
					DHBIPMKBCNP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DHBIPMKBCNP);
				break;
			case 32u:
				OMCFNDJELDN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCEAMEKECIA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LMDHLPEIGKJ.Length != 0)
		{
			num ^= LMDHLPEIGKJ.GetHashCode();
		}
		if (DHBIPMKBCNP != null)
		{
			num ^= BKEOFPFKBEM.GetHashCode();
		}
		if (OMCFNDJELDN != 0)
		{
			num ^= OMCFNDJELDN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LMDHLPEIGKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LMDHLPEIGKJ);
		}
		if (DHBIPMKBCNP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BKEOFPFKBEM);
		}
		if (OMCFNDJELDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OMCFNDJELDN);
		}
	}

	[DebuggerNonUserCode]
	public MCEAMEKECIA()
	{
	}
}
