using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OAKGNJBBAIM : global::LINLNMOMNGG<FJDOOCKADHB>, IMessage<OAKGNJBBAIM>, IMessage, IEquatable<OAKGNJBBAIM>, IDeepCloneable<OAKGNJBBAIM>
{
	private static readonly MessageParser<OAKGNJBBAIM> MMNJJHHIGGP = new MessageParser<OAKGNJBBAIM>(() => new OAKGNJBBAIM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FJDOOCKADHB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FJDOOCKADHB.IDHIIDONIOL);

	private readonly RepeatedField<FJDOOCKADHB> LOMMLHFDEBO = new RepeatedField<FJDOOCKADHB>();

	[DebuggerNonUserCode]
	public static MessageParser<OAKGNJBBAIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2SceneReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FJDOOCKADHB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OAKGNJBBAIM Clone()
	{
		return new OAKGNJBBAIM(this);
	}

	public override RepeatedField<FJDOOCKADHB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OAKGNJBBAIM FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as OAKGNJBBAIM);
	}

	[DebuggerNonUserCode]
	public OAKGNJBBAIM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OAKGNJBBAIM FAGMGGJEEDO)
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
	public OAKGNJBBAIM(OAKGNJBBAIM FAGMGGJEEDO)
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
}
