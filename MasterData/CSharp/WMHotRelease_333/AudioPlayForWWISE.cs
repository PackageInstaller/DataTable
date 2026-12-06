using UnityEngine;

public class AudioPlayForWWISE
{
	public static void Play(string audioParam, BaseUnitCtrl _unit)
	{
		UnitAudioForAnimator unitAudioForAnimator = new UnitAudioForAnimator();
		GameObject gameObject = _unit.gameObject;
		if (string.IsNullOrEmpty(audioParam))
		{
			Debug.LogWarning("AudioPlayForWWISE.Play 传入的音效名为空!");
			return;
		}
		if (gameObject == null)
		{
			Debug.LogWarning("AudioPlayForWWISE.Play 传入的obj为空!");
			return;
		}
		WwiseAudioMgr wwiseAudioMgr = new WwiseAudioMgr();
		string[] array = audioParam.Split('_');
		int cardId = int.Parse(array[0]);
		int skinId = int.Parse(array[1]);
		string extraParam = array[2];
		string text = AudioDefine.GetAudioName(cardId, skinId, extraParam);
		if (text == "PLAYER")
		{
			string armysoldier = _unit.model.ArmySoldier.ToString();
			string armyspecify = _unit.model.ArmySpecify.ToString();
			text = AudioDefine.GetPlayerGeneralAudioName(armysoldier, armyspecify, extraParam);
		}
		if (text == "ENEMY")
		{
			string armysoldier2 = _unit.model.ArmySoldier.ToString();
			string armyspecify2 = _unit.model.ArmySpecify.ToString();
			text = AudioDefine.GetEnemyGeneralAudioName(armysoldier2, armyspecify2, extraParam);
		}
		if (text == null)
		{
			Debug.LogFormat("AudioAnimator: 音效获取失败");
			return;
		}
		wwiseAudioMgr.wPlaySoundEvent(text, gameObject);
		Debug.Log("TimelineAudioInfo: " + text + " + " + gameObject);
	}

	public static void SoundAndVoicePlay(string param, BaseUnitCtrl _actor)
	{
		string text = "NULL";
		string text2 = "NULL";
		string text3 = "NULL";
		string text4 = "NULL";
		string[] array = param.Split('_');
		text = array[0];
		text2 = array[1];
		text3 = array[2];
		string audioParam = text + "_" + text2 + "_" + text3;
		if (array.Length == 4)
		{
			text4 = array[3];
		}
		Play(audioParam, _actor);
		bool flag = int.TryParse(text4, out var _);
		bool flag2 = int.TryParse(text, out var result2);
		if (flag && flag2)
		{
			GameAudioManger.Inst.PlayVoice(_actor.model.cardId, text4, null, _actor.model.skinId);
			Debug.Log("TimelineAudioVoiceInfo: " + result2 + " + " + text4);
			return;
		}
		switch (text4)
		{
		case "ATK":
			PlayVoiceUtil.PlayVoiceOnUnitAttack(_actor.model.cardId, _actor.model.skinId);
			break;
		case "SKILL":
			PlayVoiceUtil.PlayVoiceOnUnitIssueSkill(_actor.model.cardId, _actor.model.skinId);
			break;
		default:
			Debug.Log("AUDIOVOICE NOTHING");
			break;
		}
	}
}
