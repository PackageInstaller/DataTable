using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CJBDFIBMIHK : global::LINLNMOMNGG<IOOOKKIPOLA>, IMessage<CJBDFIBMIHK>, IMessage, IEquatable<CJBDFIBMIHK>, IDeepCloneable<CJBDFIBMIHK>
{
	private static readonly MessageParser<CJBDFIBMIHK> MMNJJHHIGGP = new MessageParser<CJBDFIBMIHK>(() => new CJBDFIBMIHK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IOOOKKIPOLA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IOOOKKIPOLA.IDHIIDONIOL);

	private readonly RepeatedField<IOOOKKIPOLA> LOMMLHFDEBO = new RepeatedField<IOOOKKIPOLA>();

	[DebuggerNonUserCode]
	public static MessageParser<CJBDFIBMIHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackTaskListV3Reflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IOOOKKIPOLA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CJBDFIBMIHK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CJBDFIBMIHK FAGMGGJEEDO)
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
	public bool Equals(CJBDFIBMIHK FAGMGGJEEDO)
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
	public CJBDFIBMIHK Clone()
	{
		return new CJBDFIBMIHK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJBDFIBMIHK);
	}

	public override RepeatedField<IOOOKKIPOLA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CJBDFIBMIHK(CJBDFIBMIHK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
