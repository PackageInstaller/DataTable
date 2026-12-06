using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFMBMHFHABN : global::LINLNMOMNGG<PGGOGJLNCOD>, IMessage<DFMBMHFHABN>, IMessage, IEquatable<DFMBMHFHABN>, IDeepCloneable<DFMBMHFHABN>
{
	private static readonly MessageParser<DFMBMHFHABN> MMNJJHHIGGP = new MessageParser<DFMBMHFHABN>(() => new DFMBMHFHABN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PGGOGJLNCOD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PGGOGJLNCOD.IDHIIDONIOL);

	private readonly RepeatedField<PGGOGJLNCOD> LOMMLHFDEBO = new RepeatedField<PGGOGJLNCOD>();

	[DebuggerNonUserCode]
	public static MessageParser<DFMBMHFHABN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipCoreSlotReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PGGOGJLNCOD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFMBMHFHABN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public DFMBMHFHABN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFMBMHFHABN);
	}

	[DebuggerNonUserCode]
	public DFMBMHFHABN Clone()
	{
		return new DFMBMHFHABN(this);
	}

	[DebuggerNonUserCode]
	public DFMBMHFHABN(DFMBMHFHABN FAGMGGJEEDO)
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
	public bool Equals(DFMBMHFHABN FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<PGGOGJLNCOD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
