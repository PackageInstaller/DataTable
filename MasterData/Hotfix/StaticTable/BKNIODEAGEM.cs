using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BKNIODEAGEM : global::LINLNMOMNGG<PGLCMBEFDHM>, IMessage<BKNIODEAGEM>, IMessage, IEquatable<BKNIODEAGEM>, IDeepCloneable<BKNIODEAGEM>
{
	private static readonly MessageParser<BKNIODEAGEM> MMNJJHHIGGP = new MessageParser<BKNIODEAGEM>(() => new BKNIODEAGEM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PGLCMBEFDHM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PGLCMBEFDHM.IDHIIDONIOL);

	private readonly RepeatedField<PGLCMBEFDHM> LOMMLHFDEBO = new RepeatedField<PGLCMBEFDHM>();

	[DebuggerNonUserCode]
	public static MessageParser<BKNIODEAGEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivitySigninBpMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PGLCMBEFDHM> MDOEPDEILIN => LOMMLHFDEBO;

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
	public BKNIODEAGEM Clone()
	{
		return new BKNIODEAGEM(this);
	}

	[DebuggerNonUserCode]
	public BKNIODEAGEM(BKNIODEAGEM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(BKNIODEAGEM FAGMGGJEEDO)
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

	public override RepeatedField<PGLCMBEFDHM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKNIODEAGEM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BKNIODEAGEM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BKNIODEAGEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
