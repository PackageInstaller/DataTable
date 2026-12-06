using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OEFDHCPLIAI : global::LINLNMOMNGG<PIDNCFFGPAH>, IMessage<OEFDHCPLIAI>, IMessage, IEquatable<OEFDHCPLIAI>, IDeepCloneable<OEFDHCPLIAI>
{
	private static readonly MessageParser<OEFDHCPLIAI> MMNJJHHIGGP = new MessageParser<OEFDHCPLIAI>(() => new OEFDHCPLIAI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PIDNCFFGPAH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PIDNCFFGPAH.IDHIIDONIOL);

	private readonly RepeatedField<PIDNCFFGPAH> LOMMLHFDEBO = new RepeatedField<PIDNCFFGPAH>();

	[DebuggerNonUserCode]
	public static MessageParser<OEFDHCPLIAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PIDNCFFGPAH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(OEFDHCPLIAI FAGMGGJEEDO)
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
	public OEFDHCPLIAI(OEFDHCPLIAI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<PIDNCFFGPAH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEFDHCPLIAI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OEFDHCPLIAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public OEFDHCPLIAI Clone()
	{
		return new OEFDHCPLIAI(this);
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
	public OEFDHCPLIAI()
	{
	}
}
