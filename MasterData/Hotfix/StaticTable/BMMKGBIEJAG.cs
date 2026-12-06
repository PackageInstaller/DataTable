using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BMMKGBIEJAG : global::LINLNMOMNGG<CDMBGJLAJPK>, IMessage<BMMKGBIEJAG>, IMessage, IEquatable<BMMKGBIEJAG>, IDeepCloneable<BMMKGBIEJAG>
{
	private static readonly MessageParser<BMMKGBIEJAG> MMNJJHHIGGP = new MessageParser<BMMKGBIEJAG>(() => new BMMKGBIEJAG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CDMBGJLAJPK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CDMBGJLAJPK.IDHIIDONIOL);

	private readonly RepeatedField<CDMBGJLAJPK> LOMMLHFDEBO = new RepeatedField<CDMBGJLAJPK>();

	[DebuggerNonUserCode]
	public static MessageParser<BMMKGBIEJAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CDMBGJLAJPK> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMMKGBIEJAG);
	}

	[DebuggerNonUserCode]
	public bool Equals(BMMKGBIEJAG FAGMGGJEEDO)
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
	public BMMKGBIEJAG(BMMKGBIEJAG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BMMKGBIEJAG()
	{
	}

	[DebuggerNonUserCode]
	public BMMKGBIEJAG Clone()
	{
		return new BMMKGBIEJAG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BMMKGBIEJAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<CDMBGJLAJPK> GHMPEKMPECH()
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
}
