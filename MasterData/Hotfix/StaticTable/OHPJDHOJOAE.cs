using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OHPJDHOJOAE : global::LINLNMOMNGG<ALDMKCAPGHO>, IMessage<OHPJDHOJOAE>, IMessage, IEquatable<OHPJDHOJOAE>, IDeepCloneable<OHPJDHOJOAE>
{
	private static readonly MessageParser<OHPJDHOJOAE> MMNJJHHIGGP = new MessageParser<OHPJDHOJOAE>(() => new OHPJDHOJOAE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ALDMKCAPGHO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ALDMKCAPGHO.IDHIIDONIOL);

	private readonly RepeatedField<ALDMKCAPGHO> LOMMLHFDEBO = new RepeatedField<ALDMKCAPGHO>();

	[DebuggerNonUserCode]
	public static MessageParser<OHPJDHOJOAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiInfoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ALDMKCAPGHO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<ALDMKCAPGHO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHPJDHOJOAE);
	}

	[DebuggerNonUserCode]
	public OHPJDHOJOAE Clone()
	{
		return new OHPJDHOJOAE(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OHPJDHOJOAE FAGMGGJEEDO)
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
	public OHPJDHOJOAE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OHPJDHOJOAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public OHPJDHOJOAE(OHPJDHOJOAE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
