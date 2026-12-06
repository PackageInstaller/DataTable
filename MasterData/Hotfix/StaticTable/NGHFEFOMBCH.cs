using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGHFEFOMBCH : FNJFJGIKAEC, IMessage<NGHFEFOMBCH>, IMessage, IEquatable<NGHFEFOMBCH>, IDeepCloneable<NGHFEFOMBCH>
{
	private static readonly MessageParser<NGHFEFOMBCH> MMNJJHHIGGP = new MessageParser<NGHFEFOMBCH>(() => new NGHFEFOMBCH());

	public const int DACPKBFJEJK = 1;

	private uint BFPKBMJMIMO;

	public const int OLPFPJJEJFB = 2;

	private static readonly FieldCodec<uint> HKDEBJFAEJM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> EMIGAAMDPJO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NGHFEFOMBCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EffectPptShowPlanReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> COAHHEFIFAA => EMIGAAMDPJO;

	public uint BHOIKAIOJIH => JOFKANPGNHN;

	public RepeatedField<uint> KCEPAOONDPK => COAHHEFIFAA;

	[DebuggerNonUserCode]
	public void MergeFrom(NGHFEFOMBCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			EMIGAAMDPJO.Add(FAGMGGJEEDO.EMIGAAMDPJO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NGHFEFOMBCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (!EMIGAAMDPJO.Equals(FAGMGGJEEDO.EMIGAAMDPJO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		EMIGAAMDPJO.WriteTo(PIDKCNDGKEF, HKDEBJFAEJM);
	}

	[DebuggerNonUserCode]
	public NGHFEFOMBCH()
	{
	}

	[DebuggerNonUserCode]
	public NGHFEFOMBCH Clone()
	{
		return new NGHFEFOMBCH(this);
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
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				EMIGAAMDPJO.AddEntriesFrom(NJLELAOLJLP, HKDEBJFAEJM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGHFEFOMBCH);
	}

	public override long GetID()
	{
		return JOFKANPGNHN;
	}

	[DebuggerNonUserCode]
	public NGHFEFOMBCH(NGHFEFOMBCH FAGMGGJEEDO)
		: this()
	{
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		EMIGAAMDPJO = FAGMGGJEEDO.EMIGAAMDPJO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		return num ^ EMIGAAMDPJO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		return num + EMIGAAMDPJO.CalculateSize(HKDEBJFAEJM);
	}
}
