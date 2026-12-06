using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PLAEIHKBBMJ : FNJFJGIKAEC, IMessage<PLAEIHKBBMJ>, IMessage, IEquatable<PLAEIHKBBMJ>, IDeepCloneable<PLAEIHKBBMJ>
{
	private static readonly MessageParser<PLAEIHKBBMJ> MMNJJHHIGGP = new MessageParser<PLAEIHKBBMJ>(() => new PLAEIHKBBMJ());

	public const int BIDPJDLEPGD = 1;

	private uint NGFFPLMCNAA;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PLAEIHKBBMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovHeroGradeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IPPIIGEJLDF
	{
		get
		{
			return NGFFPLMCNAA;
		}
		set
		{
			NGFFPLMCNAA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public PLAEIHKBBMJ Clone()
	{
		return new PLAEIHKBBMJ(this);
	}

	[DebuggerNonUserCode]
	public PLAEIHKBBMJ(PLAEIHKBBMJ FAGMGGJEEDO)
		: this()
	{
		NGFFPLMCNAA = FAGMGGJEEDO.NGFFPLMCNAA;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IPPIIGEJLDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IPPIIGEJLDF);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IPPIIGEJLDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPPIIGEJLDF);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IPPIIGEJLDF != 0)
		{
			num ^= IPPIIGEJLDF.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(PLAEIHKBBMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IPPIIGEJLDF != FAGMGGJEEDO.IPPIIGEJLDF)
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
	public void MergeFrom(PLAEIHKBBMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IPPIIGEJLDF != 0)
			{
				IPPIIGEJLDF = FAGMGGJEEDO.IPPIIGEJLDF;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	public override long GetID()
	{
		return IPPIIGEJLDF;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLAEIHKBBMJ);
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
				IPPIIGEJLDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PLAEIHKBBMJ()
	{
	}
}
