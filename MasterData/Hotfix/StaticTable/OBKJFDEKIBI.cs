using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBKJFDEKIBI : global::LINLNMOMNGG<CDENMALGDOE>, IMessage<OBKJFDEKIBI>, IMessage, IEquatable<OBKJFDEKIBI>, IDeepCloneable<OBKJFDEKIBI>
{
	private static readonly MessageParser<OBKJFDEKIBI> MMNJJHHIGGP = new MessageParser<OBKJFDEKIBI>(() => new OBKJFDEKIBI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CDENMALGDOE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CDENMALGDOE.IDHIIDONIOL);

	private readonly RepeatedField<CDENMALGDOE> LOMMLHFDEBO = new RepeatedField<CDENMALGDOE>();

	[DebuggerNonUserCode]
	public static MessageParser<OBKJFDEKIBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AvgReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CDENMALGDOE> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<CDENMALGDOE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OBKJFDEKIBI FAGMGGJEEDO)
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
	public OBKJFDEKIBI(OBKJFDEKIBI FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBKJFDEKIBI);
	}

	[DebuggerNonUserCode]
	public OBKJFDEKIBI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBKJFDEKIBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OBKJFDEKIBI Clone()
	{
		return new OBKJFDEKIBI(this);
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
