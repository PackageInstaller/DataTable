using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APDFKFLCDLL : global::LINLNMOMNGG<MLHMJKAIMIH>, IMessage<APDFKFLCDLL>, IMessage, IEquatable<APDFKFLCDLL>, IDeepCloneable<APDFKFLCDLL>
{
	private static readonly MessageParser<APDFKFLCDLL> MMNJJHHIGGP = new MessageParser<APDFKFLCDLL>(() => new APDFKFLCDLL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MLHMJKAIMIH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MLHMJKAIMIH.IDHIIDONIOL);

	private readonly RepeatedField<MLHMJKAIMIH> LOMMLHFDEBO = new RepeatedField<MLHMJKAIMIH>();

	[DebuggerNonUserCode]
	public static MessageParser<APDFKFLCDLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneHiddenStageBaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MLHMJKAIMIH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<MLHMJKAIMIH> GHMPEKMPECH()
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
	public APDFKFLCDLL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(APDFKFLCDLL FAGMGGJEEDO)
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
	public void MergeFrom(APDFKFLCDLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public APDFKFLCDLL(APDFKFLCDLL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public APDFKFLCDLL Clone()
	{
		return new APDFKFLCDLL(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APDFKFLCDLL);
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
}
