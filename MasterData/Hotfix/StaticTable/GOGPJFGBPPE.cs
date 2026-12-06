using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GOGPJFGBPPE : global::LINLNMOMNGG<COLCDHCDNKK>, IMessage<GOGPJFGBPPE>, IMessage, IEquatable<GOGPJFGBPPE>, IDeepCloneable<GOGPJFGBPPE>
{
	private static readonly MessageParser<GOGPJFGBPPE> MMNJJHHIGGP = new MessageParser<GOGPJFGBPPE>(() => new GOGPJFGBPPE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<COLCDHCDNKK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, COLCDHCDNKK.IDHIIDONIOL);

	private readonly RepeatedField<COLCDHCDNKK> LOMMLHFDEBO = new RepeatedField<COLCDHCDNKK>();

	[DebuggerNonUserCode]
	public static MessageParser<GOGPJFGBPPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TimerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<COLCDHCDNKK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GOGPJFGBPPE()
	{
	}

	[DebuggerNonUserCode]
	public GOGPJFGBPPE Clone()
	{
		return new GOGPJFGBPPE(this);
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

	public override RepeatedField<COLCDHCDNKK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(GOGPJFGBPPE FAGMGGJEEDO)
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
	public void MergeFrom(GOGPJFGBPPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public GOGPJFGBPPE(GOGPJFGBPPE FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GOGPJFGBPPE);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
