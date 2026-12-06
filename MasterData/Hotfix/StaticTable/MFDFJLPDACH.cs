using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MFDFJLPDACH : global::LINLNMOMNGG<OJBJMDFMIPH>, IMessage<MFDFJLPDACH>, IMessage, IEquatable<MFDFJLPDACH>, IDeepCloneable<MFDFJLPDACH>
{
	private static readonly MessageParser<MFDFJLPDACH> MMNJJHHIGGP = new MessageParser<MFDFJLPDACH>(() => new MFDFJLPDACH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OJBJMDFMIPH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OJBJMDFMIPH.IDHIIDONIOL);

	private readonly RepeatedField<OJBJMDFMIPH> LOMMLHFDEBO = new RepeatedField<OJBJMDFMIPH>();

	[DebuggerNonUserCode]
	public static MessageParser<MFDFJLPDACH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventRewardTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OJBJMDFMIPH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MFDFJLPDACH(MFDFJLPDACH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MFDFJLPDACH()
	{
	}

	public override RepeatedField<OJBJMDFMIPH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MFDFJLPDACH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MFDFJLPDACH FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFDFJLPDACH);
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
	public MFDFJLPDACH Clone()
	{
		return new MFDFJLPDACH(this);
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
}
