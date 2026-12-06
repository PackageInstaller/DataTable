using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ODFDLHLOOGC : global::LINLNMOMNGG<EMIGFJBGDAO>, IMessage<ODFDLHLOOGC>, IMessage, IEquatable<ODFDLHLOOGC>, IDeepCloneable<ODFDLHLOOGC>
{
	private static readonly MessageParser<ODFDLHLOOGC> MMNJJHHIGGP = new MessageParser<ODFDLHLOOGC>(() => new ODFDLHLOOGC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EMIGFJBGDAO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EMIGFJBGDAO.IDHIIDONIOL);

	private readonly RepeatedField<EMIGFJBGDAO> LOMMLHFDEBO = new RepeatedField<EMIGFJBGDAO>();

	[DebuggerNonUserCode]
	public static MessageParser<ODFDLHLOOGC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioWeaponPartReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EMIGFJBGDAO> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void MergeFrom(ODFDLHLOOGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODFDLHLOOGC);
	}

	[DebuggerNonUserCode]
	public bool Equals(ODFDLHLOOGC FAGMGGJEEDO)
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
	public ODFDLHLOOGC()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ODFDLHLOOGC Clone()
	{
		return new ODFDLHLOOGC(this);
	}

	[DebuggerNonUserCode]
	public ODFDLHLOOGC(ODFDLHLOOGC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<EMIGFJBGDAO> GHMPEKMPECH()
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
}
