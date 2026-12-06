using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBIIGAGKOEL : global::LINLNMOMNGG<PPGKHPHIMED>, IMessage<HBIIGAGKOEL>, IMessage, IEquatable<HBIIGAGKOEL>, IDeepCloneable<HBIIGAGKOEL>
{
	private static readonly MessageParser<HBIIGAGKOEL> MMNJJHHIGGP = new MessageParser<HBIIGAGKOEL>(() => new HBIIGAGKOEL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PPGKHPHIMED> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PPGKHPHIMED.IDHIIDONIOL);

	private readonly RepeatedField<PPGKHPHIMED> LOMMLHFDEBO = new RepeatedField<PPGKHPHIMED>();

	[DebuggerNonUserCode]
	public static MessageParser<HBIIGAGKOEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackTaskListReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PPGKHPHIMED> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HBIIGAGKOEL(HBIIGAGKOEL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<PPGKHPHIMED> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBIIGAGKOEL FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public HBIIGAGKOEL()
	{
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
	public bool Equals(HBIIGAGKOEL FAGMGGJEEDO)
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
	public HBIIGAGKOEL Clone()
	{
		return new HBIIGAGKOEL(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBIIGAGKOEL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
