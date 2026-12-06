using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KBBPIFIDNJA : global::LINLNMOMNGG<OEOFILIOLAJ>, IMessage<KBBPIFIDNJA>, IMessage, IEquatable<KBBPIFIDNJA>, IDeepCloneable<KBBPIFIDNJA>
{
	private static readonly MessageParser<KBBPIFIDNJA> MMNJJHHIGGP = new MessageParser<KBBPIFIDNJA>(() => new KBBPIFIDNJA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OEOFILIOLAJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OEOFILIOLAJ.IDHIIDONIOL);

	private readonly RepeatedField<OEOFILIOLAJ> LOMMLHFDEBO = new RepeatedField<OEOFILIOLAJ>();

	[DebuggerNonUserCode]
	public static MessageParser<KBBPIFIDNJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SpawnCutsceneReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OEOFILIOLAJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(KBBPIFIDNJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBBPIFIDNJA);
	}

	[DebuggerNonUserCode]
	public KBBPIFIDNJA Clone()
	{
		return new KBBPIFIDNJA(this);
	}

	[DebuggerNonUserCode]
	public KBBPIFIDNJA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KBBPIFIDNJA FAGMGGJEEDO)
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

	public override RepeatedField<OEOFILIOLAJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KBBPIFIDNJA(KBBPIFIDNJA FAGMGGJEEDO)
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
}
