using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CFCBGOBFPFN : FNJFJGIKAEC, IMessage<CFCBGOBFPFN>, IMessage, IEquatable<CFCBGOBFPFN>, IDeepCloneable<CFCBGOBFPFN>
{
	private static readonly MessageParser<CFCBGOBFPFN> MMNJJHHIGGP = new MessageParser<CFCBGOBFPFN>(() => new CFCBGOBFPFN());

	public const int NKEPCFJAMND = 1;

	private uint OKCHCNNDCKI;

	public const int DACPKBFJEJK = 2;

	private static readonly FieldCodec<uint> IGJGAJNDEKL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BFPKBMJMIMO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CFCBGOBFPFN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackUpBaseReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JMGNAHEIBLN
	{
		get
		{
			return OKCHCNNDCKI;
		}
		set
		{
			OKCHCNNDCKI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JOFKANPGNHN => BFPKBMJMIMO;

	public uint NHEMKDMMPNI => JMGNAHEIBLN;

	public RepeatedField<uint> BHOIKAIOJIH => JOFKANPGNHN;

	public override long GetID()
	{
		return JMGNAHEIBLN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JMGNAHEIBLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JMGNAHEIBLN);
		}
		BFPKBMJMIMO.WriteTo(PIDKCNDGKEF, IGJGAJNDEKL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CFCBGOBFPFN()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JMGNAHEIBLN != 0)
		{
			num ^= JMGNAHEIBLN.GetHashCode();
		}
		return num ^ BFPKBMJMIMO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(CFCBGOBFPFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JMGNAHEIBLN != FAGMGGJEEDO.JMGNAHEIBLN)
		{
			return false;
		}
		if (!BFPKBMJMIMO.Equals(FAGMGGJEEDO.BFPKBMJMIMO))
		{
			return false;
		}
		return true;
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
				JMGNAHEIBLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BFPKBMJMIMO.AddEntriesFrom(NJLELAOLJLP, IGJGAJNDEKL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CFCBGOBFPFN(CFCBGOBFPFN FAGMGGJEEDO)
		: this()
	{
		OKCHCNNDCKI = FAGMGGJEEDO.OKCHCNNDCKI;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO.Clone();
	}

	[DebuggerNonUserCode]
	public CFCBGOBFPFN Clone()
	{
		return new CFCBGOBFPFN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFCBGOBFPFN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JMGNAHEIBLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMGNAHEIBLN);
		}
		return num + BFPKBMJMIMO.CalculateSize(IGJGAJNDEKL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CFCBGOBFPFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JMGNAHEIBLN != 0)
			{
				JMGNAHEIBLN = FAGMGGJEEDO.JMGNAHEIBLN;
			}
			BFPKBMJMIMO.Add(FAGMGGJEEDO.BFPKBMJMIMO);
		}
	}
}
