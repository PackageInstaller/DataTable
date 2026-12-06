using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FKJAIIFJMPI : global::LINLNMOMNGG<MNPMFFFKHLP>, IMessage<FKJAIIFJMPI>, IMessage, IEquatable<FKJAIIFJMPI>, IDeepCloneable<FKJAIIFJMPI>
{
	private static readonly MessageParser<FKJAIIFJMPI> MMNJJHHIGGP = new MessageParser<FKJAIIFJMPI>(() => new FKJAIIFJMPI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MNPMFFFKHLP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MNPMFFFKHLP.IDHIIDONIOL);

	private readonly RepeatedField<MNPMFFFKHLP> LOMMLHFDEBO = new RepeatedField<MNPMFFFKHLP>();

	[DebuggerNonUserCode]
	public static MessageParser<FKJAIIFJMPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SettingConfigGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MNPMFFFKHLP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(FKJAIIFJMPI FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKJAIIFJMPI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FKJAIIFJMPI Clone()
	{
		return new FKJAIIFJMPI(this);
	}

	[DebuggerNonUserCode]
	public FKJAIIFJMPI(FKJAIIFJMPI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FKJAIIFJMPI FAGMGGJEEDO)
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
	public FKJAIIFJMPI()
	{
	}

	public override RepeatedField<MNPMFFFKHLP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
