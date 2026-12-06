using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NIPFOFIJEMN : global::LINLNMOMNGG<FIAGIGPBJDM>, IMessage<NIPFOFIJEMN>, IMessage, IEquatable<NIPFOFIJEMN>, IDeepCloneable<NIPFOFIJEMN>
{
	private static readonly MessageParser<NIPFOFIJEMN> MMNJJHHIGGP = new MessageParser<NIPFOFIJEMN>(() => new NIPFOFIJEMN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FIAGIGPBJDM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FIAGIGPBJDM.IDHIIDONIOL);

	private readonly RepeatedField<FIAGIGPBJDM> LOMMLHFDEBO = new RepeatedField<FIAGIGPBJDM>();

	[DebuggerNonUserCode]
	public static MessageParser<NIPFOFIJEMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeSceneReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FIAGIGPBJDM> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public void MergeFrom(NIPFOFIJEMN FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIPFOFIJEMN);
	}

	[DebuggerNonUserCode]
	public NIPFOFIJEMN(NIPFOFIJEMN FAGMGGJEEDO)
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
	public NIPFOFIJEMN()
	{
	}

	[DebuggerNonUserCode]
	public NIPFOFIJEMN Clone()
	{
		return new NIPFOFIJEMN(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(NIPFOFIJEMN FAGMGGJEEDO)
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

	public override RepeatedField<FIAGIGPBJDM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
