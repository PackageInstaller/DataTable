using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GJOMMALKMOM : FNJFJGIKAEC, IMessage<GJOMMALKMOM>, IMessage, IEquatable<GJOMMALKMOM>, IDeepCloneable<GJOMMALKMOM>
{
	private static readonly MessageParser<GJOMMALKMOM> MMNJJHHIGGP = new MessageParser<GJOMMALKMOM>(() => new GJOMMALKMOM());

	public const int NNMLIOFLFJP = 1;

	private uint LFKCBPHLJPC;

	public const int OJHLCIJBAKP = 2;

	private static readonly FieldCodec<uint> DAPBABCFBJO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> ADEEBBNAEJE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GJOMMALKMOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2ArticleTypeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EBBMKNMKILA
	{
		get
		{
			return LFKCBPHLJPC;
		}
		set
		{
			LFKCBPHLJPC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KJDGFOJPJCL => ADEEBBNAEJE;

	public override long GetID()
	{
		return EBBMKNMKILA;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EBBMKNMKILA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EBBMKNMKILA);
		}
		ADEEBBNAEJE.WriteTo(PIDKCNDGKEF, DAPBABCFBJO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJOMMALKMOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EBBMKNMKILA != 0)
			{
				EBBMKNMKILA = FAGMGGJEEDO.EBBMKNMKILA;
			}
			ADEEBBNAEJE.Add(FAGMGGJEEDO.ADEEBBNAEJE);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EBBMKNMKILA != 0)
		{
			num ^= EBBMKNMKILA.GetHashCode();
		}
		return num ^ ADEEBBNAEJE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(GJOMMALKMOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EBBMKNMKILA != FAGMGGJEEDO.EBBMKNMKILA)
		{
			return false;
		}
		if (!ADEEBBNAEJE.Equals(FAGMGGJEEDO.ADEEBBNAEJE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GJOMMALKMOM()
	{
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
				EBBMKNMKILA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				ADEEBBNAEJE.AddEntriesFrom(NJLELAOLJLP, DAPBABCFBJO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GJOMMALKMOM Clone()
	{
		return new GJOMMALKMOM(this);
	}

	[DebuggerNonUserCode]
	public GJOMMALKMOM(GJOMMALKMOM FAGMGGJEEDO)
		: this()
	{
		LFKCBPHLJPC = FAGMGGJEEDO.LFKCBPHLJPC;
		ADEEBBNAEJE = FAGMGGJEEDO.ADEEBBNAEJE.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EBBMKNMKILA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBBMKNMKILA);
		}
		return num + ADEEBBNAEJE.CalculateSize(DAPBABCFBJO);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJOMMALKMOM);
	}
}
