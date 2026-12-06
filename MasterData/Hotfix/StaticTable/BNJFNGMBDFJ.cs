using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNJFNGMBDFJ : global::LINLNMOMNGG<GPAKKFDFFEB>, IMessage<BNJFNGMBDFJ>, IMessage, IEquatable<BNJFNGMBDFJ>, IDeepCloneable<BNJFNGMBDFJ>
{
	private static readonly MessageParser<BNJFNGMBDFJ> MMNJJHHIGGP = new MessageParser<BNJFNGMBDFJ>(() => new BNJFNGMBDFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GPAKKFDFFEB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GPAKKFDFFEB.IDHIIDONIOL);

	private readonly RepeatedField<GPAKKFDFFEB> LOMMLHFDEBO = new RepeatedField<GPAKKFDFFEB>();

	[DebuggerNonUserCode]
	public static MessageParser<BNJFNGMBDFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MissionAffixReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GPAKKFDFFEB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<GPAKKFDFFEB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BNJFNGMBDFJ(BNJFNGMBDFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNJFNGMBDFJ);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNJFNGMBDFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BNJFNGMBDFJ FAGMGGJEEDO)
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
	public BNJFNGMBDFJ Clone()
	{
		return new BNJFNGMBDFJ(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BNJFNGMBDFJ()
	{
	}
}
