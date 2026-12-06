using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MLDCJEPAAOI : global::LINLNMOMNGG<PBBJJBLMJEA>, IMessage<MLDCJEPAAOI>, IMessage, IEquatable<MLDCJEPAAOI>, IDeepCloneable<MLDCJEPAAOI>
{
	private static readonly MessageParser<MLDCJEPAAOI> MMNJJHHIGGP = new MessageParser<MLDCJEPAAOI>(() => new MLDCJEPAAOI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PBBJJBLMJEA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PBBJJBLMJEA.IDHIIDONIOL);

	private readonly RepeatedField<PBBJJBLMJEA> LOMMLHFDEBO = new RepeatedField<PBBJJBLMJEA>();

	[DebuggerNonUserCode]
	public static MessageParser<MLDCJEPAAOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleTacticSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PBBJJBLMJEA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MLDCJEPAAOI()
	{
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
	public MLDCJEPAAOI(MLDCJEPAAOI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MLDCJEPAAOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLDCJEPAAOI);
	}

	[DebuggerNonUserCode]
	public bool Equals(MLDCJEPAAOI FAGMGGJEEDO)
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
	public MLDCJEPAAOI Clone()
	{
		return new MLDCJEPAAOI(this);
	}

	public override RepeatedField<PBBJJBLMJEA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
