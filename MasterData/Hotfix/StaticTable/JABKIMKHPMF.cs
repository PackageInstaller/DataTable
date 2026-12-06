using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JABKIMKHPMF : global::LINLNMOMNGG<FCDKLFMKIDL>, IMessage<JABKIMKHPMF>, IMessage, IEquatable<JABKIMKHPMF>, IDeepCloneable<JABKIMKHPMF>
{
	private static readonly MessageParser<JABKIMKHPMF> MMNJJHHIGGP = new MessageParser<JABKIMKHPMF>(() => new JABKIMKHPMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FCDKLFMKIDL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FCDKLFMKIDL.IDHIIDONIOL);

	private readonly RepeatedField<FCDKLFMKIDL> LOMMLHFDEBO = new RepeatedField<FCDKLFMKIDL>();

	[DebuggerNonUserCode]
	public static MessageParser<JABKIMKHPMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FCDKLFMKIDL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JABKIMKHPMF);
	}

	[DebuggerNonUserCode]
	public JABKIMKHPMF(JABKIMKHPMF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public JABKIMKHPMF Clone()
	{
		return new JABKIMKHPMF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JABKIMKHPMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JABKIMKHPMF FAGMGGJEEDO)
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

	public override RepeatedField<FCDKLFMKIDL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JABKIMKHPMF()
	{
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
}
