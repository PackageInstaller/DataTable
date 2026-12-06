using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FAANBJDGPAJ : global::LINLNMOMNGG<EPEBLDJKHPH>, IMessage<FAANBJDGPAJ>, IMessage, IEquatable<FAANBJDGPAJ>, IDeepCloneable<FAANBJDGPAJ>
{
	private static readonly MessageParser<FAANBJDGPAJ> MMNJJHHIGGP = new MessageParser<FAANBJDGPAJ>(() => new FAANBJDGPAJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EPEBLDJKHPH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EPEBLDJKHPH.IDHIIDONIOL);

	private readonly RepeatedField<EPEBLDJKHPH> LOMMLHFDEBO = new RepeatedField<EPEBLDJKHPH>();

	[DebuggerNonUserCode]
	public static MessageParser<FAANBJDGPAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueLevelCofigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EPEBLDJKHPH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FAANBJDGPAJ Clone()
	{
		return new FAANBJDGPAJ(this);
	}

	[DebuggerNonUserCode]
	public FAANBJDGPAJ(FAANBJDGPAJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(FAANBJDGPAJ FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAANBJDGPAJ);
	}

	[DebuggerNonUserCode]
	public FAANBJDGPAJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FAANBJDGPAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<EPEBLDJKHPH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
