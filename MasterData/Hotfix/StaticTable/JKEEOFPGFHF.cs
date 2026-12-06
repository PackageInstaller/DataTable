using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JKEEOFPGFHF : global::LINLNMOMNGG<ILPGEDGCJEI>, IMessage<JKEEOFPGFHF>, IMessage, IEquatable<JKEEOFPGFHF>, IDeepCloneable<JKEEOFPGFHF>
{
	private static readonly MessageParser<JKEEOFPGFHF> MMNJJHHIGGP = new MessageParser<JKEEOFPGFHF>(() => new JKEEOFPGFHF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ILPGEDGCJEI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ILPGEDGCJEI.IDHIIDONIOL);

	private readonly RepeatedField<ILPGEDGCJEI> LOMMLHFDEBO = new RepeatedField<ILPGEDGCJEI>();

	[DebuggerNonUserCode]
	public static MessageParser<JKEEOFPGFHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LovePropertyGroupReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ILPGEDGCJEI> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<ILPGEDGCJEI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKEEOFPGFHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKEEOFPGFHF);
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
	public JKEEOFPGFHF Clone()
	{
		return new JKEEOFPGFHF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JKEEOFPGFHF FAGMGGJEEDO)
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
	public JKEEOFPGFHF()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JKEEOFPGFHF(JKEEOFPGFHF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
