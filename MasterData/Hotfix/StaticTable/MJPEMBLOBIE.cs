using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MJPEMBLOBIE : global::LINLNMOMNGG<EEFFEJFMIHH>, IMessage<MJPEMBLOBIE>, IMessage, IEquatable<MJPEMBLOBIE>, IDeepCloneable<MJPEMBLOBIE>
{
	private static readonly MessageParser<MJPEMBLOBIE> MMNJJHHIGGP = new MessageParser<MJPEMBLOBIE>(() => new MJPEMBLOBIE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EEFFEJFMIHH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EEFFEJFMIHH.IDHIIDONIOL);

	private readonly RepeatedField<EEFFEJFMIHH> LOMMLHFDEBO = new RepeatedField<EEFFEJFMIHH>();

	[DebuggerNonUserCode]
	public static MessageParser<MJPEMBLOBIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2GradeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EEFFEJFMIHH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MJPEMBLOBIE(MJPEMBLOBIE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(MJPEMBLOBIE FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<EEFFEJFMIHH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJPEMBLOBIE FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public MJPEMBLOBIE Clone()
	{
		return new MJPEMBLOBIE(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJPEMBLOBIE);
	}

	[DebuggerNonUserCode]
	public MJPEMBLOBIE()
	{
	}
}
