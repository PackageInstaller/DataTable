using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_Bgm : SerializeCustomConfig
{
	public enum EStoryBgmType
	{
		Add = 0,
		Stop = 2
	}

	public int bgm;

	public EStoryBgmType bgmType;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(bgm);
		_buf.WriteInt((int)bgmType);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		bgm = _buf.ReadInt();
		bgmType = (EStoryBgmType)_buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
