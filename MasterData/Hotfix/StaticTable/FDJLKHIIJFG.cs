using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FDJLKHIIJFG : FNJFJGIKAEC, IMessage<FDJLKHIIJFG>, IMessage, IEquatable<FDJLKHIIJFG>, IDeepCloneable<FDJLKHIIJFG>
{
	private static readonly MessageParser<FDJLKHIIJFG> MMNJJHHIGGP = new MessageParser<FDJLKHIIJFG>(() => new FDJLKHIIJFG());

	public const int POMDEBMIKJI = 1;

	private uint NKLKEKAAOHG;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FDJLKHIIJFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2BuildSkillReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CGKEMBLGKIA
	{
		get
		{
			return NKLKEKAAOHG;
		}
		set
		{
			NKLKEKAAOHG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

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
				CGKEMBLGKIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CGKEMBLGKIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CGKEMBLGKIA);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDJLKHIIJFG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CGKEMBLGKIA != 0)
		{
			num ^= CGKEMBLGKIA.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FDJLKHIIJFG(FDJLKHIIJFG FAGMGGJEEDO)
		: this()
	{
		NKLKEKAAOHG = FAGMGGJEEDO.NKLKEKAAOHG;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FDJLKHIIJFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CGKEMBLGKIA != FAGMGGJEEDO.CGKEMBLGKIA)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return CGKEMBLGKIA;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FDJLKHIIJFG()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CGKEMBLGKIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGKEMBLGKIA);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public FDJLKHIIJFG Clone()
	{
		return new FDJLKHIIJFG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FDJLKHIIJFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CGKEMBLGKIA != 0)
			{
				CGKEMBLGKIA = FAGMGGJEEDO.CGKEMBLGKIA;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}
}
