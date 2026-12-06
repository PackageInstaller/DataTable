using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MFFFPIPMPIO : FNJFJGIKAEC, IMessage<MFFFPIPMPIO>, IMessage, IEquatable<MFFFPIPMPIO>, IDeepCloneable<MFFFPIPMPIO>
{
	private static readonly MessageParser<MFFFPIPMPIO> MMNJJHHIGGP = new MessageParser<MFFFPIPMPIO>(() => new MFFFPIPMPIO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AMMFGHJBPKF = 2;

	private uint NLCNAJOLDNP;

	public const int ACJOIOJCNFI = 3;

	private static readonly FieldCodec<uint> MJCLNCBJLLA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> OHHNPFCDMGA = new RepeatedField<uint>();

	public const int JHEAFBPIOGF = 4;

	private uint ANLEBDLNHEF;

	[DebuggerNonUserCode]
	public static MessageParser<MFFFPIPMPIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UavArmLevelCostReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GFJKKHNMCLK
	{
		get
		{
			return NLCNAJOLDNP;
		}
		set
		{
			NLCNAJOLDNP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JINKPHMFNAN => OHHNPFCDMGA;

	[DebuggerNonUserCode]
	public uint JOMEGHDCMFF
	{
		get
		{
			return ANLEBDLNHEF;
		}
		set
		{
			ANLEBDLNHEF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KGEHLFHAECM => GFJKKHNMCLK;

	public RepeatedField<uint> HJIEKEMOAPE => JINKPHMFNAN;

	public uint PEOPPCIPEDO => JOMEGHDCMFF;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GFJKKHNMCLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFJKKHNMCLK);
		}
		num += OHHNPFCDMGA.CalculateSize(MJCLNCBJLLA);
		if (JOMEGHDCMFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOMEGHDCMFF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MFFFPIPMPIO()
	{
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
		if (GFJKKHNMCLK != 0)
		{
			num ^= GFJKKHNMCLK.GetHashCode();
		}
		num ^= OHHNPFCDMGA.GetHashCode();
		if (JOMEGHDCMFF != 0)
		{
			num ^= JOMEGHDCMFF.GetHashCode();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GFJKKHNMCLK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				OHHNPFCDMGA.AddEntriesFrom(NJLELAOLJLP, MJCLNCBJLLA);
				break;
			case 32u:
				JOMEGHDCMFF = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (GFJKKHNMCLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GFJKKHNMCLK);
		}
		OHHNPFCDMGA.WriteTo(PIDKCNDGKEF, MJCLNCBJLLA);
		if (JOMEGHDCMFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JOMEGHDCMFF);
		}
	}

	[DebuggerNonUserCode]
	public MFFFPIPMPIO Clone()
	{
		return new MFFFPIPMPIO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MFFFPIPMPIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GFJKKHNMCLK != 0)
			{
				GFJKKHNMCLK = FAGMGGJEEDO.GFJKKHNMCLK;
			}
			OHHNPFCDMGA.Add(FAGMGGJEEDO.OHHNPFCDMGA);
			if (FAGMGGJEEDO.JOMEGHDCMFF != 0)
			{
				JOMEGHDCMFF = FAGMGGJEEDO.JOMEGHDCMFF;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MFFFPIPMPIO FAGMGGJEEDO)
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
		if (GFJKKHNMCLK != FAGMGGJEEDO.GFJKKHNMCLK)
		{
			return false;
		}
		if (!OHHNPFCDMGA.Equals(FAGMGGJEEDO.OHHNPFCDMGA))
		{
			return false;
		}
		if (JOMEGHDCMFF != FAGMGGJEEDO.JOMEGHDCMFF)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MFFFPIPMPIO(MFFFPIPMPIO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NLCNAJOLDNP = FAGMGGJEEDO.NLCNAJOLDNP;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA.Clone();
		ANLEBDLNHEF = FAGMGGJEEDO.ANLEBDLNHEF;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFFFPIPMPIO);
	}
}
