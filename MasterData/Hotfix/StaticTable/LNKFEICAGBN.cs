using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LNKFEICAGBN : FNJFJGIKAEC, IMessage<LNKFEICAGBN>, IMessage, IEquatable<LNKFEICAGBN>, IDeepCloneable<LNKFEICAGBN>
{
	private static readonly MessageParser<LNKFEICAGBN> MMNJJHHIGGP = new MessageParser<LNKFEICAGBN>(() => new LNKFEICAGBN());

	public const int POMDEBMIKJI = 1;

	private uint NKLKEKAAOHG;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LNKFEICAGBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeBuildSkillReflection.Descriptor.MessageTypes.get_Item(2);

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
	public LNKFEICAGBN Clone()
	{
		return new LNKFEICAGBN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNKFEICAGBN FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public bool Equals(LNKFEICAGBN FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public LNKFEICAGBN()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNKFEICAGBN);
	}

	[DebuggerNonUserCode]
	public LNKFEICAGBN(LNKFEICAGBN FAGMGGJEEDO)
		: this()
	{
		NKLKEKAAOHG = FAGMGGJEEDO.NKLKEKAAOHG;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return CGKEMBLGKIA;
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
}
