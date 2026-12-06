using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EFLBAPIGOED : global::LINLNMOMNGG<EKJCPJOEHML>, IMessage<EFLBAPIGOED>, IMessage, IEquatable<EFLBAPIGOED>, IDeepCloneable<EFLBAPIGOED>
{
	private static readonly MessageParser<EFLBAPIGOED> MMNJJHHIGGP = new MessageParser<EFLBAPIGOED>(() => new EFLBAPIGOED());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EKJCPJOEHML> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EKJCPJOEHML.IDHIIDONIOL);

	private readonly RepeatedField<EKJCPJOEHML> LOMMLHFDEBO = new RepeatedField<EKJCPJOEHML>();

	[DebuggerNonUserCode]
	public static MessageParser<EFLBAPIGOED> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsGalleryItemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EKJCPJOEHML> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EFLBAPIGOED Clone()
	{
		return new EFLBAPIGOED(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EFLBAPIGOED FAGMGGJEEDO)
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
	public EFLBAPIGOED()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EFLBAPIGOED(EFLBAPIGOED FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EFLBAPIGOED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EFLBAPIGOED);
	}

	public override RepeatedField<EKJCPJOEHML> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
