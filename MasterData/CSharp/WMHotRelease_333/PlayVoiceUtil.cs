using UnityEngine;

public class PlayVoiceUtil
{
	private static int[] _selectUnitInBattleVoiceId = new int[2] { 24, 25 };

	private static int[] _unitAttackVoiceId = new int[2] { 30, 31 };

	private static int[] _unitAttackBackVoiceId = new int[2] { 32, 33 };

	private static int[] _unitDodgeVoiceId = new int[2] { 34, 35 };

	private static int[] _unitIssueSkillVoiceId = new int[3] { 38, 39, 40 };

	public static void PlayVoiceOnSelectUnitInBattle(int cardId, int skin = 1)
	{
		string playingVoice = GameAudioManger.Inst.GetPlayingVoice();
		int num = Random.Range(0, _selectUnitInBattleVoiceId.Length);
		GameAudioManger.Inst.PlayVoice(cardId, _selectUnitInBattleVoiceId[num].ToString(), null, skin);
	}

	public static void PlayVoiceOnClickSubstitudeUnit(int cardId, int skin = 1)
	{
		GameAudioManger.Inst.PlayVoice(cardId, "26", null, skin);
	}

	public static void PlaySubstituteSuccessVoice(int cardId, int skin = 1)
	{
		GameAudioManger.Inst.PlayVoice(cardId, "28", null, skin);
	}

	public static void PlayVoiceOnUnitAttack(int cardId, int skin = 1)
	{
		int num = Random.Range(0, _unitAttackVoiceId.Length);
		GameAudioManger.Inst.PlayVoice(cardId, _unitAttackVoiceId[num].ToString(), null, skin);
	}

	public static void PlayVoiceOnUnitAttackBack(int cardId, int skin = 1)
	{
		int num = Random.Range(0, _unitAttackBackVoiceId.Length);
		GameAudioManger.Inst.PlayVoice(cardId, _unitAttackBackVoiceId[num].ToString(), null, skin);
	}

	public static void PlayVoiceOnUnitDodge(int cardId, int skin = 1)
	{
		int num = Random.Range(0, _unitDodgeVoiceId.Length);
		GameAudioManger.Inst.PlayVoice(cardId, _unitDodgeVoiceId[num].ToString(), null, skin);
	}

	public static void PlayVoiceOnUnitIssueSkill(int cardId, int skin = 1)
	{
		int num = Random.Range(0, _unitIssueSkillVoiceId.Length);
		GameAudioManger.Inst.PlayVoice(cardId, _unitIssueSkillVoiceId[num].ToString(), null, skin);
	}

	public static int TranslateId(int cardId)
	{
		if (LogicCache.DicCardAudioIdTranslateConfig.ContainsKey(cardId))
		{
			return int.Parse(LogicCache.DicCardAudioIdTranslateConfig.get_Item(cardId).get_Item("target_id").ToString());
		}
		return cardId;
	}
}
