using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PNNDDICJGGK : global::LINLNMOMNGG<JKBDAIJNCII>, IMessage<PNNDDICJGGK>, IMessage, IEquatable<PNNDDICJGGK>, IDeepCloneable<PNNDDICJGGK>
{
	private static readonly MessageParser<PNNDDICJGGK> MMNJJHHIGGP = new MessageParser<PNNDDICJGGK>(() => new PNNDDICJGGK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JKBDAIJNCII> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JKBDAIJNCII.IDHIIDONIOL);

	private readonly RepeatedField<JKBDAIJNCII> LOMMLHFDEBO = new RepeatedField<JKBDAIJNCII>();

	[DebuggerNonUserCode]
	public static MessageParser<PNNDDICJGGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMagnetObjectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JKBDAIJNCII> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PNNDDICJGGK()
	{
	}

	public override RepeatedField<JKBDAIJNCII> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PNNDDICJGGK(PNNDDICJGGK FAGMGGJEEDO)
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
	public PNNDDICJGGK Clone()
	{
		return new PNNDDICJGGK(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNNDDICJGGK);
	}

	[DebuggerNonUserCode]
	public bool Equals(PNNDDICJGGK FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PNNDDICJGGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
