using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFLFBPIGEMH : FNJFJGIKAEC, IMessage<DFLFBPIGEMH>, IMessage, IEquatable<DFLFBPIGEMH>, IDeepCloneable<DFLFBPIGEMH>
{
	private static readonly MessageParser<DFLFBPIGEMH> MMNJJHHIGGP = new MessageParser<DFLFBPIGEMH>(() => new DFLFBPIGEMH());

	public const int GKENLLFCAKE = 1;

	private uint FPLMBOGHIBO;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DFLFBPIGEMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeMapLayerReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LAGMHNMEDPF
	{
		get
		{
			return FPLMBOGHIBO;
		}
		set
		{
			FPLMBOGHIBO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LAGMHNMEDPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LAGMHNMEDPF);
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
				LAGMHNMEDPF = NJLELAOLJLP.ReadUInt32();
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
		if (LAGMHNMEDPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAGMHNMEDPF);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DFLFBPIGEMH(DFLFBPIGEMH FAGMGGJEEDO)
		: this()
	{
		FPLMBOGHIBO = FAGMGGJEEDO.FPLMBOGHIBO;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return LAGMHNMEDPF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFLFBPIGEMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LAGMHNMEDPF != 0)
			{
				LAGMHNMEDPF = FAGMGGJEEDO.LAGMHNMEDPF;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFLFBPIGEMH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LAGMHNMEDPF != 0)
		{
			num ^= LAGMHNMEDPF.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(DFLFBPIGEMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LAGMHNMEDPF != FAGMGGJEEDO.LAGMHNMEDPF)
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
	public DFLFBPIGEMH()
	{
	}

	[DebuggerNonUserCode]
	public DFLFBPIGEMH Clone()
	{
		return new DFLFBPIGEMH(this);
	}
}
