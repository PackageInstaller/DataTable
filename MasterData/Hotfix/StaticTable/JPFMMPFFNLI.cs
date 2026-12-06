using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JPFMMPFFNLI : global::LINLNMOMNGG<AMHPCAFPHAO>, IMessage<JPFMMPFFNLI>, IMessage, IEquatable<JPFMMPFFNLI>, IDeepCloneable<JPFMMPFFNLI>
{
	private static readonly MessageParser<JPFMMPFFNLI> MMNJJHHIGGP = new MessageParser<JPFMMPFFNLI>(() => new JPFMMPFFNLI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AMHPCAFPHAO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AMHPCAFPHAO.IDHIIDONIOL);

	private readonly RepeatedField<AMHPCAFPHAO> LOMMLHFDEBO = new RepeatedField<AMHPCAFPHAO>();

	[DebuggerNonUserCode]
	public static MessageParser<JPFMMPFFNLI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimTaskConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AMHPCAFPHAO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(JPFMMPFFNLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JPFMMPFFNLI()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPFMMPFFNLI);
	}

	[DebuggerNonUserCode]
	public JPFMMPFFNLI Clone()
	{
		return new JPFMMPFFNLI(this);
	}

	[DebuggerNonUserCode]
	public JPFMMPFFNLI(JPFMMPFFNLI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JPFMMPFFNLI FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<AMHPCAFPHAO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
}
