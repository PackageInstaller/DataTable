using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PKAKOFIJFBG : global::LINLNMOMNGG<ALAAMOLAEOP>, IMessage<PKAKOFIJFBG>, IMessage, IEquatable<PKAKOFIJFBG>, IDeepCloneable<PKAKOFIJFBG>
{
	private static readonly MessageParser<PKAKOFIJFBG> MMNJJHHIGGP = new MessageParser<PKAKOFIJFBG>(() => new PKAKOFIJFBG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ALAAMOLAEOP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ALAAMOLAEOP.IDHIIDONIOL);

	private readonly RepeatedField<ALAAMOLAEOP> LOMMLHFDEBO = new RepeatedField<ALAAMOLAEOP>();

	[DebuggerNonUserCode]
	public static MessageParser<PKAKOFIJFBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DialogNodeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ALAAMOLAEOP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PKAKOFIJFBG(PKAKOFIJFBG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKAKOFIJFBG);
	}

	[DebuggerNonUserCode]
	public PKAKOFIJFBG()
	{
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

	public override RepeatedField<ALAAMOLAEOP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKAKOFIJFBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PKAKOFIJFBG Clone()
	{
		return new PKAKOFIJFBG(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public bool Equals(PKAKOFIJFBG FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
