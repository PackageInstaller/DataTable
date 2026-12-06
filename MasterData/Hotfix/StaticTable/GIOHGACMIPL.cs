using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GIOHGACMIPL : FNJFJGIKAEC, IMessage<GIOHGACMIPL>, IMessage, IEquatable<GIOHGACMIPL>, IDeepCloneable<GIOHGACMIPL>
{
	private static readonly MessageParser<GIOHGACMIPL> MMNJJHHIGGP = new MessageParser<GIOHGACMIPL>(() => new GIOHGACMIPL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private JPKBLHJDOAI GCMIOPOCHGH;

	[DebuggerNonUserCode]
	public static MessageParser<GIOHGACMIPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSeasonQuestTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI NLCEOGLCJCH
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI PAPJDGEPNMB => NLCEOGLCJCH;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GCMIOPOCHGH != null)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GIOHGACMIPL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GCMIOPOCHGH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLCEOGLCJCH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GIOHGACMIPL()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GIOHGACMIPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GCMIOPOCHGH != null)
		{
			if (GCMIOPOCHGH == null)
			{
				GCMIOPOCHGH = new JPKBLHJDOAI();
			}
			NLCEOGLCJCH.MergeFrom(FAGMGGJEEDO.NLCEOGLCJCH);
		}
	}

	[DebuggerNonUserCode]
	public GIOHGACMIPL Clone()
	{
		return new GIOHGACMIPL(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GIOHGACMIPL(GIOHGACMIPL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NLCEOGLCJCH = ((FAGMGGJEEDO.GCMIOPOCHGH != null) ? FAGMGGJEEDO.NLCEOGLCJCH.Clone() : null);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(GIOHGACMIPL FAGMGGJEEDO)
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
		if (!object.Equals(NLCEOGLCJCH, FAGMGGJEEDO.NLCEOGLCJCH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GCMIOPOCHGH != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NLCEOGLCJCH);
		}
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
				if (GCMIOPOCHGH == null)
				{
					GCMIOPOCHGH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GCMIOPOCHGH);
				break;
			}
		}
	}
}
