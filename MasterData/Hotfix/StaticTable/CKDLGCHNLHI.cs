using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CKDLGCHNLHI : FNJFJGIKAEC, IMessage<CKDLGCHNLHI>, IMessage, IEquatable<CKDLGCHNLHI>, IDeepCloneable<CKDLGCHNLHI>
{
	private static readonly MessageParser<CKDLGCHNLHI> MMNJJHHIGGP = new MessageParser<CKDLGCHNLHI>(() => new CKDLGCHNLHI());

	public const int CCBNAFCODNB = 1;

	private uint EAGHOAJIIFB;

	public const int IKMAALEJAJO = 2;

	private static readonly FieldCodec<uint> LAEGAEBALGE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FHNHHMKHFDL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CKDLGCHNLHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartyTaskReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NCJEBBJBGDG => FHNHHMKHFDL;

	[DebuggerNonUserCode]
	public CKDLGCHNLHI Clone()
	{
		return new CKDLGCHNLHI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		return num + FHNHHMKHFDL.CalculateSize(LAEGAEBALGE);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKDLGCHNLHI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		return num ^ FHNHHMKHFDL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		FHNHHMKHFDL.WriteTo(PIDKCNDGKEF, LAEGAEBALGE);
	}

	[DebuggerNonUserCode]
	public CKDLGCHNLHI(CKDLGCHNLHI FAGMGGJEEDO)
		: this()
	{
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL.Clone();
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
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FHNHHMKHFDL.AddEntriesFrom(NJLELAOLJLP, LAEGAEBALGE);
				break;
			}
		}
	}

	public override long GetID()
	{
		return ACHCCCDNPPM;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CKDLGCHNLHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
			{
				ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
			}
			FHNHHMKHFDL.Add(FAGMGGJEEDO.FHNHHMKHFDL);
		}
	}

	[DebuggerNonUserCode]
	public CKDLGCHNLHI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CKDLGCHNLHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (!FHNHHMKHFDL.Equals(FAGMGGJEEDO.FHNHHMKHFDL))
		{
			return false;
		}
		return true;
	}
}
