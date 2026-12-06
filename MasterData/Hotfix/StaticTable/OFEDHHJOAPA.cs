using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFEDHHJOAPA : FNJFJGIKAEC, IMessage<OFEDHHJOAPA>, IMessage, IEquatable<OFEDHHJOAPA>, IDeepCloneable<OFEDHHJOAPA>
{
	private static readonly MessageParser<OFEDHHJOAPA> MMNJJHHIGGP = new MessageParser<OFEDHHJOAPA>(() => new OFEDHHJOAPA());

	public const int NBFGKJIKNMN = 1;

	private uint OHLOCBFJNHA;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OFEDHHJOAPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponModSkinCollectionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GLGAOEHNDPB
	{
		get
		{
			return OHLOCBFJNHA;
		}
		set
		{
			OHLOCBFJNHA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void MergeFrom(OFEDHHJOAPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GLGAOEHNDPB != 0)
			{
				GLGAOEHNDPB = FAGMGGJEEDO.GLGAOEHNDPB;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public OFEDHHJOAPA()
	{
	}

	[DebuggerNonUserCode]
	public OFEDHHJOAPA(OFEDHHJOAPA FAGMGGJEEDO)
		: this()
	{
		OHLOCBFJNHA = FAGMGGJEEDO.OHLOCBFJNHA;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GLGAOEHNDPB != 0)
		{
			num ^= GLGAOEHNDPB.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(OFEDHHJOAPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GLGAOEHNDPB != FAGMGGJEEDO.GLGAOEHNDPB)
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
		return Equals(FAGMGGJEEDO as OFEDHHJOAPA);
	}

	public override long GetID()
	{
		return GLGAOEHNDPB;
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
				GLGAOEHNDPB = NJLELAOLJLP.ReadUInt32();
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
		if (GLGAOEHNDPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GLGAOEHNDPB);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public OFEDHHJOAPA Clone()
	{
		return new OFEDHHJOAPA(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GLGAOEHNDPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLGAOEHNDPB);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
