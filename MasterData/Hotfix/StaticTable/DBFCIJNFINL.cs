using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DBFCIJNFINL : FNJFJGIKAEC, IMessage<DBFCIJNFINL>, IMessage, IEquatable<DBFCIJNFINL>, IDeepCloneable<DBFCIJNFINL>
{
	private static readonly MessageParser<DBFCIJNFINL> MMNJJHHIGGP = new MessageParser<DBFCIJNFINL>(() => new DBFCIJNFINL());

	public const int NCEGFJIFKAK = 1;

	private uint ABOGEHNEPOL;

	public const int EJHIGEIJKDK = 2;

	private static readonly FieldCodec<uint> JIMPDFFCLDC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BOLKGHMIINA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DBFCIJNFINL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitThemeSubReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CKLACOGPBOM
	{
		get
		{
			return ABOGEHNEPOL;
		}
		set
		{
			ABOGEHNEPOL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GLDNBCBEKBC => BOLKGHMIINA;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CKLACOGPBOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CKLACOGPBOM);
		}
		BOLKGHMIINA.WriteTo(PIDKCNDGKEF, JIMPDFFCLDC);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBFCIJNFINL);
	}

	[DebuggerNonUserCode]
	public DBFCIJNFINL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DBFCIJNFINL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CKLACOGPBOM != FAGMGGJEEDO.CKLACOGPBOM)
		{
			return false;
		}
		if (!BOLKGHMIINA.Equals(FAGMGGJEEDO.BOLKGHMIINA))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CKLACOGPBOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKLACOGPBOM);
		}
		return num + BOLKGHMIINA.CalculateSize(JIMPDFFCLDC);
	}

	[DebuggerNonUserCode]
	public DBFCIJNFINL Clone()
	{
		return new DBFCIJNFINL(this);
	}

	[DebuggerNonUserCode]
	public DBFCIJNFINL(DBFCIJNFINL FAGMGGJEEDO)
		: this()
	{
		ABOGEHNEPOL = FAGMGGJEEDO.ABOGEHNEPOL;
		BOLKGHMIINA = FAGMGGJEEDO.BOLKGHMIINA.Clone();
	}

	public override long GetID()
	{
		return CKLACOGPBOM;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CKLACOGPBOM != 0)
		{
			num ^= CKLACOGPBOM.GetHashCode();
		}
		return num ^ BOLKGHMIINA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				CKLACOGPBOM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BOLKGHMIINA.AddEntriesFrom(NJLELAOLJLP, JIMPDFFCLDC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DBFCIJNFINL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CKLACOGPBOM != 0)
			{
				CKLACOGPBOM = FAGMGGJEEDO.CKLACOGPBOM;
			}
			BOLKGHMIINA.Add(FAGMGGJEEDO.BOLKGHMIINA);
		}
	}
}
