using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BPAMBIBGKEM : global::LINLNMOMNGG<IFHGDIKDEGJ>, IMessage<BPAMBIBGKEM>, IMessage, IEquatable<BPAMBIBGKEM>, IDeepCloneable<BPAMBIBGKEM>
{
	private static readonly MessageParser<BPAMBIBGKEM> MMNJJHHIGGP = new MessageParser<BPAMBIBGKEM>(() => new BPAMBIBGKEM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IFHGDIKDEGJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IFHGDIKDEGJ.IDHIIDONIOL);

	private readonly RepeatedField<IFHGDIKDEGJ> LOMMLHFDEBO = new RepeatedField<IFHGDIKDEGJ>();

	[DebuggerNonUserCode]
	public static MessageParser<BPAMBIBGKEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleBaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IFHGDIKDEGJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BPAMBIBGKEM(BPAMBIBGKEM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<IFHGDIKDEGJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(BPAMBIBGKEM FAGMGGJEEDO)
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
	public void MergeFrom(BPAMBIBGKEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BPAMBIBGKEM Clone()
	{
		return new BPAMBIBGKEM(this);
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
		return Equals(FAGMGGJEEDO as BPAMBIBGKEM);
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
	public BPAMBIBGKEM()
	{
	}
}
