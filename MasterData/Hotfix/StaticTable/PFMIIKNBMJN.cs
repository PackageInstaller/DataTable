using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PFMIIKNBMJN : global::LINLNMOMNGG<PICDFLDFDMD>, IMessage<PFMIIKNBMJN>, IMessage, IEquatable<PFMIIKNBMJN>, IDeepCloneable<PFMIIKNBMJN>
{
	private static readonly MessageParser<PFMIIKNBMJN> MMNJJHHIGGP = new MessageParser<PFMIIKNBMJN>(() => new PFMIIKNBMJN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PICDFLDFDMD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PICDFLDFDMD.IDHIIDONIOL);

	private readonly RepeatedField<PICDFLDFDMD> LOMMLHFDEBO = new RepeatedField<PICDFLDFDMD>();

	[DebuggerNonUserCode]
	public static MessageParser<PFMIIKNBMJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMapV2Reflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PICDFLDFDMD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PFMIIKNBMJN Clone()
	{
		return new PFMIIKNBMJN(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(PFMIIKNBMJN FAGMGGJEEDO)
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
	public PFMIIKNBMJN(PFMIIKNBMJN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFMIIKNBMJN);
	}

	[DebuggerNonUserCode]
	public PFMIIKNBMJN()
	{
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
	public void MergeFrom(PFMIIKNBMJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<PICDFLDFDMD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
