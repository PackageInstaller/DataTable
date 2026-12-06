using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LECMOHKHKBD : global::LINLNMOMNGG<DNACKGMEPDH>, IMessage<LECMOHKHKBD>, IMessage, IEquatable<LECMOHKHKBD>, IDeepCloneable<LECMOHKHKBD>
{
	private static readonly MessageParser<LECMOHKHKBD> MMNJJHHIGGP = new MessageParser<LECMOHKHKBD>(() => new LECMOHKHKBD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DNACKGMEPDH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DNACKGMEPDH.IDHIIDONIOL);

	private readonly RepeatedField<DNACKGMEPDH> LOMMLHFDEBO = new RepeatedField<DNACKGMEPDH>();

	[DebuggerNonUserCode]
	public static MessageParser<LECMOHKHKBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponPartTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DNACKGMEPDH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(LECMOHKHKBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LECMOHKHKBD Clone()
	{
		return new LECMOHKHKBD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LECMOHKHKBD FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LECMOHKHKBD(LECMOHKHKBD FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LECMOHKHKBD);
	}

	[DebuggerNonUserCode]
	public LECMOHKHKBD()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<DNACKGMEPDH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
