using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KGJJDHJHAJI : FNJFJGIKAEC, IMessage<KGJJDHJHAJI>, IMessage, IEquatable<KGJJDHJHAJI>, IDeepCloneable<KGJJDHJHAJI>
{
	private static readonly MessageParser<KGJJDHJHAJI> MMNJJHHIGGP = new MessageParser<KGJJDHJHAJI>(() => new KGJJDHJHAJI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JFPHNDEMIEK = 2;

	private uint KLGHJGADNKC;

	public const int GOBJMDBJLFH = 3;

	private double MLPCAFJGDCJ;

	[DebuggerNonUserCode]
	public static MessageParser<KGJJDHJHAJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioFurnitureReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PFMGBJIDGNE
	{
		get
		{
			return KLGHJGADNKC;
		}
		set
		{
			KLGHJGADNKC = value;
		}
	}

	[DebuggerNonUserCode]
	public double CBMMNJHIOLH
	{
		get
		{
			return MLPCAFJGDCJ;
		}
		set
		{
			MLPCAFJGDCJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GAOLLCBEAPP => PFMGBJIDGNE;

	public double MEEPBPJJGMN => CBMMNJHIOLH;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGJJDHJHAJI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PFMGBJIDGNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PFMGBJIDGNE);
		}
		if (CBMMNJHIOLH != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(CBMMNJHIOLH);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KGJJDHJHAJI()
	{
	}

	[DebuggerNonUserCode]
	public KGJJDHJHAJI(KGJJDHJHAJI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KLGHJGADNKC = FAGMGGJEEDO.KLGHJGADNKC;
		MLPCAFJGDCJ = FAGMGGJEEDO.MLPCAFJGDCJ;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PFMGBJIDGNE != 0)
		{
			num ^= PFMGBJIDGNE.GetHashCode();
		}
		if (CBMMNJHIOLH != 0.0)
		{
			num ^= CBMMNJHIOLH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KGJJDHJHAJI FAGMGGJEEDO)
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
		if (PFMGBJIDGNE != FAGMGGJEEDO.PFMGBJIDGNE)
		{
			return false;
		}
		if (CBMMNJHIOLH != FAGMGGJEEDO.CBMMNJHIOLH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KGJJDHJHAJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PFMGBJIDGNE != 0)
			{
				PFMGBJIDGNE = FAGMGGJEEDO.PFMGBJIDGNE;
			}
			if (FAGMGGJEEDO.CBMMNJHIOLH != 0.0)
			{
				CBMMNJHIOLH = FAGMGGJEEDO.CBMMNJHIOLH;
			}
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
			case 16u:
				PFMGBJIDGNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 25u:
				CBMMNJHIOLH = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KGJJDHJHAJI Clone()
	{
		return new KGJJDHJHAJI(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PFMGBJIDGNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFMGBJIDGNE);
		}
		if (CBMMNJHIOLH != 0.0)
		{
			num += 9;
		}
		return num;
	}
}
