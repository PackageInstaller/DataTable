using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BFDLEAABDCK : global::LINLNMOMNGG<PPNMFLLBIEI>, IMessage<BFDLEAABDCK>, IMessage, IEquatable<BFDLEAABDCK>, IDeepCloneable<BFDLEAABDCK>
{
	private static readonly MessageParser<BFDLEAABDCK> MMNJJHHIGGP = new MessageParser<BFDLEAABDCK>(() => new BFDLEAABDCK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PPNMFLLBIEI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PPNMFLLBIEI.IDHIIDONIOL);

	private readonly RepeatedField<PPNMFLLBIEI> LOMMLHFDEBO = new RepeatedField<PPNMFLLBIEI>();

	[DebuggerNonUserCode]
	public static MessageParser<BFDLEAABDCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpLevelReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PPNMFLLBIEI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(BFDLEAABDCK FAGMGGJEEDO)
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
	public BFDLEAABDCK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BFDLEAABDCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BFDLEAABDCK(BFDLEAABDCK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFDLEAABDCK);
	}

	[DebuggerNonUserCode]
	public BFDLEAABDCK Clone()
	{
		return new BFDLEAABDCK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<PPNMFLLBIEI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
