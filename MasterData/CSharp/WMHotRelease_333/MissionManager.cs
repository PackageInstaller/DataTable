using System.Collections.Generic;

public class MissionManager
{
	private static MissionManager _inst;

	public static MissionManager Inst => _inst ?? (_inst = new MissionManager());

	public void OnBattleEnd(string battleId, int star, bool isWin, Dictionary<int, int> defeatEnemyCount, int getSixNum, Dictionary<int, int> enemyBeDefeated, Dictionary<int, int> playerCorpsNotDefeat, Dictionary<int, int> playerCorpsSufferAttackCount, Dictionary<int, int> playerCorpsUseActiveSkill, Dictionary<int, int> triggerExtraMove, int playerCorpsDefeatBlockCount, int triggerInterveneCount, int defeatEnemyCountByCombo, int maxDefeatInOneRound, int typeId, bool existSupportCard)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("battleId", (object)battleId);
		dictionary.set_Item("star", (object)star);
		dictionary.set_Item("isWin", (object)isWin);
		dictionary.set_Item("defeatEnemy", (object)defeatEnemyCount);
		dictionary.set_Item("getSixNum", (object)getSixNum);
		dictionary.set_Item("enemyBeDefeated", (object)enemyBeDefeated);
		dictionary.set_Item("playerCorpsNotDefeat", (object)playerCorpsNotDefeat);
		dictionary.set_Item("playerCorpsSufferAttackCount", (object)playerCorpsSufferAttackCount);
		dictionary.set_Item("playerCorpsUseActiveSkill", (object)playerCorpsUseActiveSkill);
		dictionary.set_Item("triggerExtraMove", (object)triggerExtraMove);
		dictionary.set_Item("playerCorpsDefeatBlockCount", (object)playerCorpsDefeatBlockCount);
		dictionary.set_Item("triggerInterveneCount", (object)triggerInterveneCount);
		dictionary.set_Item("defeatEnemyCountByCombo", (object)defeatEnemyCountByCombo);
		dictionary.set_Item("maxDefeatInOneRound", (object)maxDefeatInOneRound);
		dictionary.set_Item("typeId", (object)typeId);
		dictionary.set_Item("existSupportCard", (object)existSupportCard);
		RpcClient.inst.RpcWait("main.logic_mission.on_battleComplete", dictionary, null, null);
	}

	public void UseFunction(int functionId)
	{
	}
}
