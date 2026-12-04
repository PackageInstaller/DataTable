using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public static class StoryFactory
{
	public static StoryConfig Create(byte[] bytes)
	{
		ByteBuf byteBuf = ThreadLocalTemporalByteBufPool.Alloc(bytes.Length);
		byteBuf.Replace(bytes);
		StoryConfig storyConfig = null;
		try
		{
			storyConfig = byteBuf.DeSerializeObject<StoryConfig>();
		}
		catch (Exception ex)
		{
			LogGame.LogError("解析剧情配置失败, 请重新导出.");
			throw ex;
		}
		ThreadLocalTemporalByteBufPool.Free(byteBuf);
		return storyConfig;
	}

	public static SerializeCustomConfig CreateNodeConfig(this EStoryNodeType type)
	{
		return type switch
		{
			EStoryNodeType.Normal => new StoryNode_Normal(), 
			EStoryNodeType.Option => new StoryNode_Option(), 
			EStoryNodeType.End => new StoryNode_End(), 
			EStoryNodeType.Timeline => new StoryNode_Timeline(), 
			EStoryNodeType.RemoveSpeaker => new StoryNode_Remove3DNpc(), 
			EStoryNodeType.Effect => new StoryNode_Effect(), 
			EStoryNodeType.CenterContents => new StoryNode_CenterContents(), 
			EStoryNodeType.Speaker => new StoryNode_Speaker(), 
			EStoryNodeType.Bgm => new StoryNode_Bgm(), 
			EStoryNodeType.Video => new StoryNode_Video(), 
			EStoryNodeType.BackgroundAction => new StoryNode_BackgroundAction(), 
			EStoryNodeType.Scene => new StoryNode_Scene(), 
			EStoryNodeType.TimelineContents => new StoryNode_TimelineContents(), 
			EStoryNodeType.IconWithDesc => new StoryNode_IconWithDesc(), 
			EStoryNodeType.TimelineEnd => new StoryNode_TimelineEnd(), 
			EStoryNodeType.Audio => new StoryNode_Audio(), 
			EStoryNodeType.CameraInit => new StoryNode_CameraInit(), 
			EStoryNodeType.BlockNext => new StoryNode_BlockNext(), 
			EStoryNodeType.NpcAnimationIdleState => new StoryNode_NpcIdleState(), 
			EStoryNodeType.StopAudio => new StoryNode_StopAudio(), 
			_ => new SerializeCustomConfig(), 
		};
	}
}
