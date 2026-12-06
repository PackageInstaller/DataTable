using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IGOICEPOFHK : global::LINLNMOMNGG<MFFFPIPMPIO>, IMessage<IGOICEPOFHK>, IMessage, IEquatable<IGOICEPOFHK>, IDeepCloneable<IGOICEPOFHK>
{
	private static readonly MessageParser<IGOICEPOFHK> MMNJJHHIGGP = new MessageParser<IGOICEPOFHK>(() => new IGOICEPOFHK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MFFFPIPMPIO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MFFFPIPMPIO.IDHIIDONIOL);

	private readonly RepeatedField<MFFFPIPMPIO> LOMMLHFDEBO = new RepeatedField<MFFFPIPMPIO>();

	[DebuggerNonUserCode]
	public static MessageParser<IGOICEPOFHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UavArmLevelCostReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MFFFPIPMPIO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IGOICEPOFHK Clone()
	{
		return new IGOICEPOFHK(this);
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
	public void MergeFrom(IGOICEPOFHK FAGMGGJEEDO)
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
	public IGOICEPOFHK(IGOICEPOFHK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<MFFFPIPMPIO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGOICEPOFHK);
	}

	[DebuggerNonUserCode]
	public IGOICEPOFHK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(IGOICEPOFHK FAGMGGJEEDO)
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
}
