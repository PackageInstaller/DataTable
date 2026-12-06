using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JGBOIBFNNLF : global::LINLNMOMNGG<MJABPNIMNFJ>, IMessage<JGBOIBFNNLF>, IMessage, IEquatable<JGBOIBFNNLF>, IDeepCloneable<JGBOIBFNNLF>
{
	private static readonly MessageParser<JGBOIBFNNLF> MMNJJHHIGGP = new MessageParser<JGBOIBFNNLF>(() => new JGBOIBFNNLF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MJABPNIMNFJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MJABPNIMNFJ.IDHIIDONIOL);

	private readonly RepeatedField<MJABPNIMNFJ> LOMMLHFDEBO = new RepeatedField<MJABPNIMNFJ>();

	[DebuggerNonUserCode]
	public static MessageParser<JGBOIBFNNLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2DifficultyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MJABPNIMNFJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(JGBOIBFNNLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGBOIBFNNLF);
	}

	public override RepeatedField<MJABPNIMNFJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JGBOIBFNNLF Clone()
	{
		return new JGBOIBFNNLF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JGBOIBFNNLF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JGBOIBFNNLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JGBOIBFNNLF(JGBOIBFNNLF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
