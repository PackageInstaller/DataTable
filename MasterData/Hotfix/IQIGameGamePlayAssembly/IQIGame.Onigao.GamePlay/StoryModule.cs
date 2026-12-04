using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class StoryModule : Singleton<StoryModule>, CNetStory, INetClientModule
{
	public static CNetStory NetCore => Singleton<StoryModule>.Instance;

	private StoryModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
	}

	public void ClearModule()
	{
	}

	void CNetStory.SC_notifyStartStory(ISession session, StoryPOD story)
	{
		Singleton<StoryManager>.Instance.StartPlayStoryById(story.storyCid, 0, null, EStoryMode.System).Forget();
	}

	public async UniTask StoryEnd(int storyCid, List<int> selectionIndexes)
	{
		await NetCore.CS_storyEnd(storyCid, selectionIndexes);
	}

	public ISession GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}
}
