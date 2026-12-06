using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HAOGGJJGNEM : global::LINLNMOMNGG<DGKGGJCCNMH>, IMessage<HAOGGJJGNEM>, IMessage, IEquatable<HAOGGJJGNEM>, IDeepCloneable<HAOGGJJGNEM>
{
	private static readonly MessageParser<HAOGGJJGNEM> MMNJJHHIGGP = new MessageParser<HAOGGJJGNEM>(() => new HAOGGJJGNEM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DGKGGJCCNMH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DGKGGJCCNMH.IDHIIDONIOL);

	private readonly RepeatedField<DGKGGJCCNMH> LOMMLHFDEBO = new RepeatedField<DGKGGJCCNMH>();

	[DebuggerNonUserCode]
	public static MessageParser<HAOGGJJGNEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentBonusReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DGKGGJCCNMH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HAOGGJJGNEM Clone()
	{
		return new HAOGGJJGNEM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<DGKGGJCCNMH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HAOGGJJGNEM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HAOGGJJGNEM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HAOGGJJGNEM FAGMGGJEEDO)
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
	public void MergeFrom(HAOGGJJGNEM FAGMGGJEEDO)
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
	public HAOGGJJGNEM(HAOGGJJGNEM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
