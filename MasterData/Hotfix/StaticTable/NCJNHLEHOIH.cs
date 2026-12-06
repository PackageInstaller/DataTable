using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCJNHLEHOIH : FNJFJGIKAEC, IMessage<NCJNHLEHOIH>, IMessage, IEquatable<NCJNHLEHOIH>, IDeepCloneable<NCJNHLEHOIH>
{
	private static readonly MessageParser<NCJNHLEHOIH> MMNJJHHIGGP = new MessageParser<NCJNHLEHOIH>(() => new NCJNHLEHOIH());

	public const int IGBOPAOFCDF = 1;

	private uint BMJHDPNBAFN;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NCJNHLEHOIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FestivalCareGunGroupCareIdReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OLOJKOEMGAK
	{
		get
		{
			return BMJHDPNBAFN;
		}
		set
		{
			BMJHDPNBAFN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public NCJNHLEHOIH()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OLOJKOEMGAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OLOJKOEMGAK);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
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
				OLOJKOEMGAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NCJNHLEHOIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OLOJKOEMGAK != FAGMGGJEEDO.OLOJKOEMGAK)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NCJNHLEHOIH(NCJNHLEHOIH FAGMGGJEEDO)
		: this()
	{
		BMJHDPNBAFN = FAGMGGJEEDO.BMJHDPNBAFN;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return OLOJKOEMGAK;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCJNHLEHOIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OLOJKOEMGAK != 0)
			{
				OLOJKOEMGAK = FAGMGGJEEDO.OLOJKOEMGAK;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OLOJKOEMGAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLOJKOEMGAK);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OLOJKOEMGAK != 0)
		{
			num ^= OLOJKOEMGAK.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCJNHLEHOIH);
	}

	[DebuggerNonUserCode]
	public NCJNHLEHOIH Clone()
	{
		return new NCJNHLEHOIH(this);
	}
}
