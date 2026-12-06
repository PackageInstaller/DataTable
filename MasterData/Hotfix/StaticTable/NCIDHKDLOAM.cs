using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCIDHKDLOAM : global::LINLNMOMNGG<NDIBAADCHIL>, IMessage<NCIDHKDLOAM>, IMessage, IEquatable<NCIDHKDLOAM>, IDeepCloneable<NCIDHKDLOAM>
{
	private static readonly MessageParser<NCIDHKDLOAM> MMNJJHHIGGP = new MessageParser<NCIDHKDLOAM>(() => new NCIDHKDLOAM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NDIBAADCHIL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NDIBAADCHIL.IDHIIDONIOL);

	private readonly RepeatedField<NDIBAADCHIL> LOMMLHFDEBO = new RepeatedField<NDIBAADCHIL>();

	[DebuggerNonUserCode]
	public static MessageParser<NCIDHKDLOAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiChatReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NDIBAADCHIL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NCIDHKDLOAM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NCIDHKDLOAM Clone()
	{
		return new NCIDHKDLOAM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCIDHKDLOAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(NCIDHKDLOAM FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<NDIBAADCHIL> GHMPEKMPECH()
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
	public NCIDHKDLOAM(NCIDHKDLOAM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCIDHKDLOAM);
	}
}
