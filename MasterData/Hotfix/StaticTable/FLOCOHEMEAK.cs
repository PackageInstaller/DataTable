using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FLOCOHEMEAK : global::LINLNMOMNGG<ABFHMCKGGAH>, IMessage<FLOCOHEMEAK>, IMessage, IEquatable<FLOCOHEMEAK>, IDeepCloneable<FLOCOHEMEAK>
{
	private static readonly MessageParser<FLOCOHEMEAK> MMNJJHHIGGP = new MessageParser<FLOCOHEMEAK>(() => new FLOCOHEMEAK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ABFHMCKGGAH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ABFHMCKGGAH.IDHIIDONIOL);

	private readonly RepeatedField<ABFHMCKGGAH> LOMMLHFDEBO = new RepeatedField<ABFHMCKGGAH>();

	[DebuggerNonUserCode]
	public static MessageParser<FLOCOHEMEAK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageTypeClassReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ABFHMCKGGAH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<ABFHMCKGGAH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLOCOHEMEAK);
	}

	[DebuggerNonUserCode]
	public FLOCOHEMEAK(FLOCOHEMEAK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public FLOCOHEMEAK()
	{
	}

	[DebuggerNonUserCode]
	public FLOCOHEMEAK Clone()
	{
		return new FLOCOHEMEAK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FLOCOHEMEAK FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FLOCOHEMEAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
