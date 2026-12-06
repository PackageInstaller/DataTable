using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LOEHPIGPJOM : global::LINLNMOMNGG<EGOFILAPJBI>, IMessage<LOEHPIGPJOM>, IMessage, IEquatable<LOEHPIGPJOM>, IDeepCloneable<LOEHPIGPJOM>
{
	private static readonly MessageParser<LOEHPIGPJOM> MMNJJHHIGGP = new MessageParser<LOEHPIGPJOM>(() => new LOEHPIGPJOM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EGOFILAPJBI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EGOFILAPJBI.IDHIIDONIOL);

	private readonly RepeatedField<EGOFILAPJBI> LOMMLHFDEBO = new RepeatedField<EGOFILAPJBI>();

	[DebuggerNonUserCode]
	public static MessageParser<LOEHPIGPJOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunClassReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EGOFILAPJBI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LOEHPIGPJOM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<EGOFILAPJBI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public LOEHPIGPJOM(LOEHPIGPJOM FAGMGGJEEDO)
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
	public void MergeFrom(LOEHPIGPJOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LOEHPIGPJOM FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as LOEHPIGPJOM);
	}

	[DebuggerNonUserCode]
	public LOEHPIGPJOM Clone()
	{
		return new LOEHPIGPJOM(this);
	}
}
