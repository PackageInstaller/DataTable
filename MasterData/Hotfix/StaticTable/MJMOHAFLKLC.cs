using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MJMOHAFLKLC : FNJFJGIKAEC, IMessage<MJMOHAFLKLC>, IMessage, IEquatable<MJMOHAFLKLC>, IDeepCloneable<MJMOHAFLKLC>
{
	private static readonly MessageParser<MJMOHAFLKLC> MMNJJHHIGGP = new MessageParser<MJMOHAFLKLC>(() => new MJMOHAFLKLC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private JPKBLHJDOAI GCMIOPOCHGH;

	public const int CBHALKBMFLA = 3;

	private JPKBLHJDOAI NPKHCCNHFHH;

	[DebuggerNonUserCode]
	public static MessageParser<MJMOHAFLKLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspItemTypeReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LNPEEOBKBIO
	{
		get
		{
			return NPKHCCNHFHH;
		}
		set
		{
			NPKHCCNHFHH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI CEKIOAFBJEC => LNPEEOBKBIO;

	[DebuggerNonUserCode]
	public MJMOHAFLKLC(MJMOHAFLKLC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NLCEOGLCJCH = ((FAGMGGJEEDO.GCMIOPOCHGH != null) ? FAGMGGJEEDO.NLCEOGLCJCH.Clone() : null);
		LNPEEOBKBIO = ((FAGMGGJEEDO.NPKHCCNHFHH != null) ? FAGMGGJEEDO.LNPEEOBKBIO.Clone() : null);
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
		if (NPKHCCNHFHH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LNPEEOBKBIO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(MJMOHAFLKLC FAGMGGJEEDO)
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
		if (!object.Equals(LNPEEOBKBIO, FAGMGGJEEDO.LNPEEOBKBIO))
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
				if (GCMIOPOCHGH == null)
				{
					GCMIOPOCHGH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GCMIOPOCHGH);
				break;
			case 26u:
				if (NPKHCCNHFHH == null)
				{
					NPKHCCNHFHH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NPKHCCNHFHH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJMOHAFLKLC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJMOHAFLKLC FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.NPKHCCNHFHH != null)
		{
			if (NPKHCCNHFHH == null)
			{
				NPKHCCNHFHH = new JPKBLHJDOAI();
			}
			LNPEEOBKBIO.MergeFrom(FAGMGGJEEDO.LNPEEOBKBIO);
		}
	}

	[DebuggerNonUserCode]
	public MJMOHAFLKLC Clone()
	{
		return new MJMOHAFLKLC(this);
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
		if (NPKHCCNHFHH != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LNPEEOBKBIO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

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
		if (NPKHCCNHFHH != null)
		{
			num ^= LNPEEOBKBIO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MJMOHAFLKLC()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
