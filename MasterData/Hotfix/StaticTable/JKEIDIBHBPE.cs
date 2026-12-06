using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JKEIDIBHBPE : global::LINLNMOMNGG<AKHBHEAOCBC>, IMessage<JKEIDIBHBPE>, IMessage, IEquatable<JKEIDIBHBPE>, IDeepCloneable<JKEIDIBHBPE>
{
	private static readonly MessageParser<JKEIDIBHBPE> MMNJJHHIGGP = new MessageParser<JKEIDIBHBPE>(() => new JKEIDIBHBPE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AKHBHEAOCBC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AKHBHEAOCBC.IDHIIDONIOL);

	private readonly RepeatedField<AKHBHEAOCBC> LOMMLHFDEBO = new RepeatedField<AKHBHEAOCBC>();

	[DebuggerNonUserCode]
	public static MessageParser<JKEIDIBHBPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsCatalogueSubReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AKHBHEAOCBC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JKEIDIBHBPE Clone()
	{
		return new JKEIDIBHBPE(this);
	}

	public override RepeatedField<AKHBHEAOCBC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JKEIDIBHBPE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKEIDIBHBPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKEIDIBHBPE);
	}

	[DebuggerNonUserCode]
	public bool Equals(JKEIDIBHBPE FAGMGGJEEDO)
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
	public JKEIDIBHBPE(JKEIDIBHBPE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
