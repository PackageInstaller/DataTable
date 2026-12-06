using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NPAMBGJHEHE : global::LINLNMOMNGG<DKPMHDFGJFF>, IMessage<NPAMBGJHEHE>, IMessage, IEquatable<NPAMBGJHEHE>, IDeepCloneable<NPAMBGJHEHE>
{
	private static readonly MessageParser<NPAMBGJHEHE> MMNJJHHIGGP = new MessageParser<NPAMBGJHEHE>(() => new NPAMBGJHEHE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DKPMHDFGJFF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DKPMHDFGJFF.IDHIIDONIOL);

	private readonly RepeatedField<DKPMHDFGJFF> LOMMLHFDEBO = new RepeatedField<DKPMHDFGJFF>();

	[DebuggerNonUserCode]
	public static MessageParser<NPAMBGJHEHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunRedoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DKPMHDFGJFF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(NPAMBGJHEHE FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPAMBGJHEHE);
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
	public NPAMBGJHEHE()
	{
	}

	public override RepeatedField<DKPMHDFGJFF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NPAMBGJHEHE Clone()
	{
		return new NPAMBGJHEHE(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NPAMBGJHEHE(NPAMBGJHEHE FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPAMBGJHEHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
