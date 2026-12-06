using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EFMNBKOPFBF : FNJFJGIKAEC, IMessage<EFMNBKOPFBF>, IMessage, IEquatable<EFMNBKOPFBF>, IDeepCloneable<EFMNBKOPFBF>
{
	private static readonly MessageParser<EFMNBKOPFBF> MMNJJHHIGGP = new MessageParser<EFMNBKOPFBF>(() => new EFMNBKOPFBF());

	public const int DGOOMCBIMKG = 1;

	private uint JNFMEJGKGBE;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EFMNBKOPFBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDualInterReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CCDBPPIJCDF
	{
		get
		{
			return JNFMEJGKGBE;
		}
		set
		{
			JNFMEJGKGBE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public EFMNBKOPFBF Clone()
	{
		return new EFMNBKOPFBF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EFMNBKOPFBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CCDBPPIJCDF != FAGMGGJEEDO.CCDBPPIJCDF)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EFMNBKOPFBF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CCDBPPIJCDF != 0)
		{
			num ^= CCDBPPIJCDF.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return CCDBPPIJCDF;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CCDBPPIJCDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CCDBPPIJCDF);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public EFMNBKOPFBF()
	{
	}

	[DebuggerNonUserCode]
	public EFMNBKOPFBF(EFMNBKOPFBF FAGMGGJEEDO)
		: this()
	{
		JNFMEJGKGBE = FAGMGGJEEDO.JNFMEJGKGBE;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
				CCDBPPIJCDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CCDBPPIJCDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCDBPPIJCDF);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EFMNBKOPFBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CCDBPPIJCDF != 0)
			{
				CCDBPPIJCDF = FAGMGGJEEDO.CCDBPPIJCDF;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}
}
