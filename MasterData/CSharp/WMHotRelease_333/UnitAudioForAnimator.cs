using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class UnitAudioForAnimator : HotBehaviour
{
	private BaseUnitCtrl _unit;

	private BaseUnitModel _model;

	private int _cardId;

	public GameObject _spineGO;

	private WwiseAudioMgr wMgr = new WwiseAudioMgr();

	private GameObject _akUnitObj;

	public static Dictionary<GameObject, GameObject> unitSoundGameObjectsList = new Dictionary<GameObject, GameObject>();

	public static List<string> AudioEvents = new List<string>
	{
		"mov", "born", "dead", "movstop", "atkrdy", "sparty", "reset", "counter", "skillA", "skillB",
		"skillC", "skillD", "skillrdyA", "skillrdyB", "skillrdyC", "skillrdyD", "voice", "otherA", "otherB"
	};

	public void Init(BaseUnitCtrl unit)
	{
		_unit = unit;
		_model = _unit.model;
		_cardId = PlayVoiceUtil.TranslateId(_unit.model.cardId);
		_spineGO = unit.view.spine;
		GameObject gameObject;
		if (_unit.gameObject.name.Contains("_"))
		{
			string[] array = Regex.Split(_unit.gameObject.name, "_", RegexOptions.IgnoreCase);
			gameObject = new GameObject("AK_" + array[0]);
		}
		else
		{
			string name = _unit.gameObject.name;
			gameObject = new GameObject("AK_" + name);
		}
		Common.SetParent(gameObject.transform, GameObject.Find("Battle").transform);
		_akUnitObj = gameObject;
		unitSoundGameObjectsList.Add(_unit.gameObject, _akUnitObj);
	}

	public static void akGameObjectsClear()
	{
		foreach (KeyValuePair<GameObject, GameObject> unitSoundGameObjects in unitSoundGameObjectsList)
		{
			HotBehaviour.Destroy(unitSoundGameObjects.Value);
		}
		unitSoundGameObjectsList.Clear();
	}

	public void PlayAudio(string eventId, string eventParams, string extraParam)
	{
		if (!(_model.dynamicId + string.Empty != eventId))
		{
			string text = AudioDefine.GetAudioName(_cardId, _model.skinId, extraParam);
			if (text == "PLAYER")
			{
				string armysoldier = _model.ArmySoldier.ToString();
				string armyspecify = _model.ArmySpecify.ToString();
				text = AudioDefine.GetPlayerGeneralAudioName(armysoldier, armyspecify, extraParam);
			}
			if (text == "ENEMY")
			{
				string armysoldier2 = _model.ArmySoldier.ToString();
				string armyspecify2 = _model.ArmySpecify.ToString();
				text = AudioDefine.GetEnemyGeneralAudioName(armysoldier2, armyspecify2, extraParam);
			}
			if (text == null)
			{
				EditorDebug.LogFormat("AudioAnimator: 音效获取失败");
				return;
			}
			_akUnitObj.transform.position = _unit.gameObject.transform.position;
			GameObject akUnitObj = _akUnitObj;
			AkSoundEngine.PostEvent(text, akUnitObj);
		}
	}

	private void mov(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "mov");
	}

	private void movstop(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "movstop");
		EditorDebug.Log("PlaySpineMoveStop");
	}

	private void born(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "born");
	}

	private void dead(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "dead");
	}

	private void atkrdy(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "atkrdy");
	}

	private void sparty(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "sparty");
	}

	private void reset(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "reset");
	}

	private void counter(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "counter");
	}

	private void skillA(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "skillA");
	}

	private void skillB(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "skillB");
	}

	private void skillC(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "skillC");
	}

	private void skillD(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "skillD");
	}

	private void skillrdyA(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "skillrdyA");
	}

	private void skillrdyB(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "skillrdyB");
	}

	private void skillrdyC(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "skillrdyC");
	}

	private void skillrdyD(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "skillrdyD");
	}

	private void voice(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "voice");
	}

	private void otherA(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "otherA");
	}

	private void otherB(string eventId, string eventParams, string extraParam)
	{
		PlayAudio(eventId, eventParams, "otherB");
	}

	public void Play(string audioParam, BaseUnitCtrl _unit)
	{
		UnitAudioForAnimator unitAudioForAnimator = new UnitAudioForAnimator();
		if (!unitSoundGameObjectsList.TryGetValue(_unit.gameObject, out var value))
		{
			EditorDebug.LogWarning("AudioPlayForWWISE.Play 传入的obj为空!");
			return;
		}
		if (string.IsNullOrEmpty(audioParam))
		{
			EditorDebug.LogWarning("AudioPlayForWWISE.Play 传入的音效名为空!");
			return;
		}
		if (value == null)
		{
			EditorDebug.LogWarning("AudioPlayForWWISE.Play 传入的obj为空!");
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
			EditorDebug.LogFormat("AudioAnimator: 音效获取失败");
			return;
		}
		value.transform.position = _unit.gameObject.transform.position;
		wwiseAudioMgr.wPlaySoundEvent(text, value);
	}

	public void SoundAndVoicePlay(string param, BaseUnitCtrl _actor)
	{
		string text = "NULL";
		string text2 = "NULL";
		string text3 = "NULL";
		string text4 = "NULL";
		string[] array = param.Split('_');
		text = array[0];
		text = PlayVoiceUtil.TranslateId(int.Parse(text)).ToString();
		text2 = array[1];
		text3 = array[2];
		string audioParam = text + "_" + text2 + "_" + text3;
		if (array.Length == 4)
		{
			text4 = array[3];
		}
		Play(audioParam, _actor);
		bool flag = int.TryParse(text4, out var _);
		bool flag2 = int.TryParse(text, out var _);
		int cardId = int.Parse(text);
		if (flag && flag2)
		{
			GameAudioManger.Inst.PlayVoice(cardId, text4, null, _actor.model.skinId);
			return;
		}
		switch (text4)
		{
		case "ATK":
			PlayVoiceUtil.PlayVoiceOnUnitAttack(cardId, _actor.model.skinId);
			break;
		case "SKILL":
			PlayVoiceUtil.PlayVoiceOnUnitIssueSkill(cardId, _actor.model.skinId);
			break;
		default:
			EditorDebug.Log("AUDIOVOICE NOTHING");
			break;
		}
	}
}
