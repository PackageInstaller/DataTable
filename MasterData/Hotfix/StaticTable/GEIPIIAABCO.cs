using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GEIPIIAABCO : FNJFJGIKAEC, IMessage<GEIPIIAABCO>, IMessage, IEquatable<GEIPIIAABCO>, IDeepCloneable<GEIPIIAABCO>
{
	private static readonly MessageParser<GEIPIIAABCO> MMNJJHHIGGP = new MessageParser<GEIPIIAABCO>(() => new GEIPIIAABCO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KLKKDEJDHJN = 2;

	private uint PENPNMBMIPM;

	public const int DMNLHNDMPEE = 3;

	private uint OBEHFIEPMOH;

	[DebuggerNonUserCode]
	public static MessageParser<GEIPIIAABCO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ShapeConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HFMEINEPBBE
	{
		get
		{
			return PENPNMBMIPM;
		}
		set
		{
			PENPNMBMIPM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCMPOAKJKEI
	{
		get
		{
			return OBEHFIEPMOH;
		}
		set
		{
			OBEHFIEPMOH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FJGNLLKNIHD => HFMEINEPBBE;

	public uint AKBCMAECIMG => GCMPOAKJKEI;

	[DebuggerNonUserCode]
	public GEIPIIAABCO Clone()
	{
		return new GEIPIIAABCO(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HFMEINEPBBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GCMPOAKJKEI);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GEIPIIAABCO FAGMGGJEEDO)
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
		if (HFMEINEPBBE != FAGMGGJEEDO.HFMEINEPBBE)
		{
			return false;
		}
		if (GCMPOAKJKEI != FAGMGGJEEDO.GCMPOAKJKEI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GEIPIIAABCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HFMEINEPBBE != 0)
			{
				HFMEINEPBBE = FAGMGGJEEDO.HFMEINEPBBE;
			}
			if (FAGMGGJEEDO.GCMPOAKJKEI != 0)
			{
				GCMPOAKJKEI = FAGMGGJEEDO.GCMPOAKJKEI;
			}
		}
	}

	[DebuggerNonUserCode]
	public GEIPIIAABCO()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GEIPIIAABCO);
	}

	[DebuggerNonUserCode]
	public GEIPIIAABCO(GEIPIIAABCO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PENPNMBMIPM = FAGMGGJEEDO.PENPNMBMIPM;
		OBEHFIEPMOH = FAGMGGJEEDO.OBEHFIEPMOH;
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
				HFMEINEPBBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GCMPOAKJKEI = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (HFMEINEPBBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCMPOAKJKEI);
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
		if (HFMEINEPBBE != 0)
		{
			num ^= HFMEINEPBBE.GetHashCode();
		}
		if (GCMPOAKJKEI != 0)
		{
			num ^= GCMPOAKJKEI.GetHashCode();
		}
		return num;
	}
}
