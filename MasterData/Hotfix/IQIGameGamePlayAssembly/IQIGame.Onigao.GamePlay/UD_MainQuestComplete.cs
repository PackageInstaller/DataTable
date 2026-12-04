using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class UD_MainQuestComplete : UIBaseData
{
	public int questCid;

	public List<ItemShowPOD> awards = new List<ItemShowPOD>();

	public override void OnPoolReset()
	{
		questCid = 0;
		awards.Clear();
	}

	public static UD_MainQuestComplete Create(int questCid, List<ItemShowPOD> awards)
	{
		UD_MainQuestComplete uD_MainQuestComplete = ClassPool<UD_MainQuestComplete>.Get();
		uD_MainQuestComplete.questCid = questCid;
		uD_MainQuestComplete.awards.AddRange(awards);
		return uD_MainQuestComplete;
	}
}
