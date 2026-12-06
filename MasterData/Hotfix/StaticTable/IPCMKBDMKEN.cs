using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPCMKBDMKEN : global::LINLNMOMNGG<BEGBBDHHCDF>, IMessage<IPCMKBDMKEN>, IMessage, IEquatable<IPCMKBDMKEN>, IDeepCloneable<IPCMKBDMKEN>
{
	private static readonly MessageParser<IPCMKBDMKEN> MMNJJHHIGGP = new MessageParser<IPCMKBDMKEN>(() => new IPCMKBDMKEN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BEGBBDHHCDF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BEGBBDHHCDF.IDHIIDONIOL);

	private readonly RepeatedField<BEGBBDHHCDF> LOMMLHFDEBO = new RepeatedField<BEGBBDHHCDF>();

	[DebuggerNonUserCode]
	public static MessageParser<IPCMKBDMKEN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeAvatarPathReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BEGBBDHHCDF> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPCMKBDMKEN);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IPCMKBDMKEN(IPCMKBDMKEN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPCMKBDMKEN FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IPCMKBDMKEN()
	{
	}

	public override RepeatedField<BEGBBDHHCDF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public IPCMKBDMKEN Clone()
	{
		return new IPCMKBDMKEN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IPCMKBDMKEN FAGMGGJEEDO)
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
}
