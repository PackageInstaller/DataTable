using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HGMMDLKIBHD : FNJFJGIKAEC, IMessage<HGMMDLKIBHD>, IMessage, IEquatable<HGMMDLKIBHD>, IDeepCloneable<HGMMDLKIBHD>
{
	private static readonly MessageParser<HGMMDLKIBHD> MMNJJHHIGGP = new MessageParser<HGMMDLKIBHD>(() => new HGMMDLKIBHD());

	public const int IAFFMLBBAEC = 1;

	private uint KFCBPFLPOJO;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HGMMDLKIBHD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoresidetagReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JABNBEOGMJE
	{
		get
		{
			return KFCBPFLPOJO;
		}
		set
		{
			KFCBPFLPOJO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JABNBEOGMJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JABNBEOGMJE);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HGMMDLKIBHD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HGMMDLKIBHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JABNBEOGMJE != 0)
			{
				JABNBEOGMJE = FAGMGGJEEDO.JABNBEOGMJE;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HGMMDLKIBHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JABNBEOGMJE != FAGMGGJEEDO.JABNBEOGMJE)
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
		return JABNBEOGMJE;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JABNBEOGMJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JABNBEOGMJE);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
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
				JABNBEOGMJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HGMMDLKIBHD()
	{
	}

	[DebuggerNonUserCode]
	public HGMMDLKIBHD Clone()
	{
		return new HGMMDLKIBHD(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JABNBEOGMJE != 0)
		{
			num ^= JABNBEOGMJE.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HGMMDLKIBHD(HGMMDLKIBHD FAGMGGJEEDO)
		: this()
	{
		KFCBPFLPOJO = FAGMGGJEEDO.KFCBPFLPOJO;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}
}
