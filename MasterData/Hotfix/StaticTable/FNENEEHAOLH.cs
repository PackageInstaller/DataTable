using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FNENEEHAOLH : global::LINLNMOMNGG<FHBBKBEFOKC>, IMessage<FNENEEHAOLH>, IMessage, IEquatable<FNENEEHAOLH>, IDeepCloneable<FNENEEHAOLH>
{
	private static readonly MessageParser<FNENEEHAOLH> MMNJJHHIGGP = new MessageParser<FNENEEHAOLH>(() => new FNENEEHAOLH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FHBBKBEFOKC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FHBBKBEFOKC.IDHIIDONIOL);

	private readonly RepeatedField<FHBBKBEFOKC> LOMMLHFDEBO = new RepeatedField<FHBBKBEFOKC>();

	[DebuggerNonUserCode]
	public static MessageParser<FNENEEHAOLH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TargetPracticeStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FHBBKBEFOKC> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNENEEHAOLH);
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

	public override RepeatedField<FHBBKBEFOKC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FNENEEHAOLH(FNENEEHAOLH FAGMGGJEEDO)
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
	public bool Equals(FNENEEHAOLH FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public FNENEEHAOLH Clone()
	{
		return new FNENEEHAOLH(this);
	}

	[DebuggerNonUserCode]
	public FNENEEHAOLH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FNENEEHAOLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
