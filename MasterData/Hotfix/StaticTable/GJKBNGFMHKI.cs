using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GJKBNGFMHKI : global::LINLNMOMNGG<CMLHOIOJBHA>, IMessage<GJKBNGFMHKI>, IMessage, IEquatable<GJKBNGFMHKI>, IDeepCloneable<GJKBNGFMHKI>
{
	private static readonly MessageParser<GJKBNGFMHKI> MMNJJHHIGGP = new MessageParser<GJKBNGFMHKI>(() => new GJKBNGFMHKI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CMLHOIOJBHA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CMLHOIOJBHA.IDHIIDONIOL);

	private readonly RepeatedField<CMLHOIOJBHA> LOMMLHFDEBO = new RepeatedField<CMLHOIOJBHA>();

	[DebuggerNonUserCode]
	public static MessageParser<GJKBNGFMHKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CMLHOIOJBHA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GJKBNGFMHKI(GJKBNGFMHKI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public GJKBNGFMHKI()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public bool Equals(GJKBNGFMHKI FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJKBNGFMHKI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJKBNGFMHKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<CMLHOIOJBHA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GJKBNGFMHKI Clone()
	{
		return new GJKBNGFMHKI(this);
	}
}
