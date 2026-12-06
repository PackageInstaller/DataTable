using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PEJLPFMCKHN : global::LINLNMOMNGG<GJOMMAPEEJA>, IMessage<PEJLPFMCKHN>, IMessage, IEquatable<PEJLPFMCKHN>, IDeepCloneable<PEJLPFMCKHN>
{
	private static readonly MessageParser<PEJLPFMCKHN> MMNJJHHIGGP = new MessageParser<PEJLPFMCKHN>(() => new PEJLPFMCKHN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GJOMMAPEEJA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GJOMMAPEEJA.IDHIIDONIOL);

	private readonly RepeatedField<GJOMMAPEEJA> LOMMLHFDEBO = new RepeatedField<GJOMMAPEEJA>();

	[DebuggerNonUserCode]
	public static MessageParser<PEJLPFMCKHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AppearanceLobbyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GJOMMAPEEJA> MDOEPDEILIN => LOMMLHFDEBO;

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
	public PEJLPFMCKHN Clone()
	{
		return new PEJLPFMCKHN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PEJLPFMCKHN FAGMGGJEEDO)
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
	public void MergeFrom(PEJLPFMCKHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PEJLPFMCKHN()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEJLPFMCKHN);
	}

	[DebuggerNonUserCode]
	public PEJLPFMCKHN(PEJLPFMCKHN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<GJOMMAPEEJA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
