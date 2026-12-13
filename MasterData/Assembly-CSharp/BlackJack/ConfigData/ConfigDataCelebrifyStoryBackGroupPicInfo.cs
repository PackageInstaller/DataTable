using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCelebrifyStoryBackGroupPicInfo : IMessage<ConfigDataCelebrifyStoryBackGroupPicInfo>, IMessage, IEquatable<ConfigDataCelebrifyStoryBackGroupPicInfo>, IDeepCloneable<ConfigDataCelebrifyStoryBackGroupPicInfo>
{
	private static readonly MessageParser<ConfigDataCelebrifyStoryBackGroupPicInfo> _parser = new MessageParser<ConfigDataCelebrifyStoryBackGroupPicInfo>(() => new ConfigDataCelebrifyStoryBackGroupPicInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PicturePathFieldNumber = 3;

	private string PicturePath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCelebrifyStoryBackGroupPicInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCelebrifyStoryBackGroupPicInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PicturePath
	{
		get
		{
			return PicturePath_;
		}
		set
		{
			PicturePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryBackGroupPicInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryBackGroupPicInfo(ConfigDataCelebrifyStoryBackGroupPicInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PicturePath_ = _1.PicturePath_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryBackGroupPicInfo Clone()
	{
		return new ConfigDataCelebrifyStoryBackGroupPicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCelebrifyStoryBackGroupPicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStoryBackGroupPicInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (PicturePath != _1.PicturePath)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (PicturePath.Length != 0)
		{
			num ^= PicturePath.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (PicturePath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(PicturePath);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (PicturePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PicturePath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCelebrifyStoryBackGroupPicInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.PicturePath.Length != 0)
			{
				PicturePath = _1.PicturePath;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				PicturePath = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
