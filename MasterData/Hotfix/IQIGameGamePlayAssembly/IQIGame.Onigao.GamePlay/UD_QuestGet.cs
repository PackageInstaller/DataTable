using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class UD_QuestGet : UIBaseData
{
	public int cid { get; private set; }

	public List<ItemShowPOD> rewards { get; private set; }

	public static UD_QuestGet Create(int cid, List<ItemShowPOD> awards)
	{
		UD_QuestGet uD_QuestGet = ClassPool<UD_QuestGet>.Get();
		uD_QuestGet.cid = cid;
		uD_QuestGet.rewards = awards;
		return uD_QuestGet;
	}

	public override void OnPoolReset()
	{
		cid = 0;
		rewards = null;
	}
}
