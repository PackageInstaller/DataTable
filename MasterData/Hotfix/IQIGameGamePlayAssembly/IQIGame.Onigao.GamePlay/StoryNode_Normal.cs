using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_Normal : SerializeCustomConfig
{
	public string contents;

	public EStoryBackGroundType backgroundType;

	public string background;

	public int backgroundResId;

	public int speakerID;

	public string speaker;

	public bool showHead;

	public StorySpeakerConfig.EStorySpeakerType speakerType;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(contents);
		_buf.WriteInt((int)backgroundType);
		_buf.WriteString(background);
		_buf.WriteInt(backgroundResId);
		_buf.WriteInt(speakerID);
		_buf.WriteString(speaker);
		_buf.WriteBool(showHead);
		_buf.WriteInt((int)speakerType);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		contents = _buf.ReadString();
		backgroundType = (EStoryBackGroundType)_buf.ReadInt();
		background = _buf.ReadString();
		backgroundResId = _buf.ReadInt();
		speakerID = _buf.ReadInt();
		speaker = _buf.ReadString();
		showHead = _buf.ReadBool();
		speakerType = (StorySpeakerConfig.EStorySpeakerType)_buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
