using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PGDIPDFFPOM : global::LINLNMOMNGG<CNCLCIBMKHN>, IMessage<PGDIPDFFPOM>, IMessage, IEquatable<PGDIPDFFPOM>, IDeepCloneable<PGDIPDFFPOM>
{
	private static readonly MessageParser<PGDIPDFFPOM> MMNJJHHIGGP = new MessageParser<PGDIPDFFPOM>(() => new PGDIPDFFPOM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CNCLCIBMKHN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CNCLCIBMKHN.IDHIIDONIOL);

	private readonly RepeatedField<CNCLCIBMKHN> LOMMLHFDEBO = new RepeatedField<CNCLCIBMKHN>();

	[DebuggerNonUserCode]
	public static MessageParser<PGDIPDFFPOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneHiddenStageLoseTextReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CNCLCIBMKHN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PGDIPDFFPOM Clone()
	{
		return new PGDIPDFFPOM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PGDIPDFFPOM FAGMGGJEEDO)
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
	public void MergeFrom(PGDIPDFFPOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<CNCLCIBMKHN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGDIPDFFPOM);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PGDIPDFFPOM(PGDIPDFFPOM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PGDIPDFFPOM()
	{
	}
}
