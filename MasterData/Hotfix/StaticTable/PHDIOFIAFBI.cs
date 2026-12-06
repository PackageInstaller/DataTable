using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PHDIOFIAFBI : global::LINLNMOMNGG<NGDAFIBMDGF>, IMessage<PHDIOFIAFBI>, IMessage, IEquatable<PHDIOFIAFBI>, IDeepCloneable<PHDIOFIAFBI>
{
	private static readonly MessageParser<PHDIOFIAFBI> MMNJJHHIGGP = new MessageParser<PHDIOFIAFBI>(() => new PHDIOFIAFBI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NGDAFIBMDGF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NGDAFIBMDGF.IDHIIDONIOL);

	private readonly RepeatedField<NGDAFIBMDGF> LOMMLHFDEBO = new RepeatedField<NGDAFIBMDGF>();

	[DebuggerNonUserCode]
	public static MessageParser<PHDIOFIAFBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonMissionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NGDAFIBMDGF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PHDIOFIAFBI Clone()
	{
		return new PHDIOFIAFBI(this);
	}

	[DebuggerNonUserCode]
	public PHDIOFIAFBI()
	{
	}

	public override RepeatedField<NGDAFIBMDGF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(PHDIOFIAFBI FAGMGGJEEDO)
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
	public PHDIOFIAFBI(PHDIOFIAFBI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHDIOFIAFBI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PHDIOFIAFBI FAGMGGJEEDO)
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
}
