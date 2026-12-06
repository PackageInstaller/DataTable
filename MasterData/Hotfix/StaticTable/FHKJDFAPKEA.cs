using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FHKJDFAPKEA : global::LINLNMOMNGG<HGJFMDGFAEN>, IMessage<FHKJDFAPKEA>, IMessage, IEquatable<FHKJDFAPKEA>, IDeepCloneable<FHKJDFAPKEA>
{
	private static readonly MessageParser<FHKJDFAPKEA> MMNJJHHIGGP = new MessageParser<FHKJDFAPKEA>(() => new FHKJDFAPKEA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HGJFMDGFAEN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HGJFMDGFAEN.IDHIIDONIOL);

	private readonly RepeatedField<HGJFMDGFAEN> LOMMLHFDEBO = new RepeatedField<HGJFMDGFAEN>();

	[DebuggerNonUserCode]
	public static MessageParser<FHKJDFAPKEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovBuffConditionConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HGJFMDGFAEN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHKJDFAPKEA);
	}

	public override RepeatedField<HGJFMDGFAEN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(FHKJDFAPKEA FAGMGGJEEDO)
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
	public FHKJDFAPKEA(FHKJDFAPKEA FAGMGGJEEDO)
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
	public FHKJDFAPKEA Clone()
	{
		return new FHKJDFAPKEA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FHKJDFAPKEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FHKJDFAPKEA()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
