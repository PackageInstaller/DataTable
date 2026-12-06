using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HEFDBDCKJOA : global::LINLNMOMNGG<GJIINNKMKIG>, IMessage<HEFDBDCKJOA>, IMessage, IEquatable<HEFDBDCKJOA>, IDeepCloneable<HEFDBDCKJOA>
{
	private static readonly MessageParser<HEFDBDCKJOA> MMNJJHHIGGP = new MessageParser<HEFDBDCKJOA>(() => new HEFDBDCKJOA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GJIINNKMKIG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GJIINNKMKIG.IDHIIDONIOL);

	private readonly RepeatedField<GJIINNKMKIG> LOMMLHFDEBO = new RepeatedField<GJIINNKMKIG>();

	[DebuggerNonUserCode]
	public static MessageParser<HEFDBDCKJOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageAdditionalGridReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GJIINNKMKIG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HEFDBDCKJOA Clone()
	{
		return new HEFDBDCKJOA(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HEFDBDCKJOA FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HEFDBDCKJOA(HEFDBDCKJOA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEFDBDCKJOA);
	}

	public override RepeatedField<GJIINNKMKIG> GHMPEKMPECH()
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HEFDBDCKJOA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HEFDBDCKJOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
