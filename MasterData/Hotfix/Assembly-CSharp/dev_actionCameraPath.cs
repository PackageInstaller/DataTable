using System.Collections.Generic;
using System.Linq;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

[ExecuteInEditMode]
public class dev_actionCameraPath : MonoBehaviour
{
	public static readonly string SAVE_PATH = "/GameData/Resources/" + ActionCameraPathMgr.PATH_RESOURCE_FOLDER;

	public float TimeLength = 1f;

	public AnimationCurve CurveLag;

	public AnimationCurve CurveSpeed;

	private float _posSmooth;

	private float _rotSmooth;

	[HideInInspector]
	public Transform uCameraCradle;

	[HideInInspector]
	public int CharId;

	[HideInInspector]
	public int SkillActionId;

	[HideInInspector]
	public CameraPath Path;

	[HideInInspector]
	public bool IsButtomPlay = true;

	[HideInInspector]
	public string ButtomPlayName = "";

	private DCombater _combater;

	private bool _inited;

	public float PosSmooth => _posSmooth;

	public float RotSmooth => _rotSmooth;

	public DCombater Combater => _combater;

	private void OnEnable()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_playActionCameraPath>(sig_ActionEvent_actionCameraPath);
	}

	private void OnDisable()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_playActionCameraPath>(sig_ActionEvent_actionCameraPath);
	}

	private void Start()
	{
		Path = gameObject.SafeAddComponent<CameraPath>();
	}

	public void Simulate()
	{
		if (!_inited)
		{
			_inited = true;
			Singleton<DataHub>.Get().ReloadAll();
			Singleton<PlayerDataCacheManager>.Get().Init();
			DCombatFramePlayer.Init();
		}
		if (Path == null)
		{
			return;
		}
		Character character = Singleton<CharacterManager>.Get().CreateCharacter(CharId);
		if (character == null)
		{
			return;
		}
		character.SetActiveModel(1);
		if (_combater != null)
		{
			Character bindChar = _combater.BindChar;
			Singleton<DCombatManager>.Get().RemoveCombater(_combater.BindChar);
			if (bindChar != null)
			{
				Object.Destroy(bindChar.gameObject);
			}
		}
		_combater = Singleton<DCombatManager>.Get().CreateCombater(character, Camp.Red, 0u);
		if (_combater == null)
		{
			return;
		}
		GameData_SkillAction data = Singleton<DataHub>.Get().GetData<GameData_SkillAction>(SkillActionId);
		if (data == null)
		{
			return;
		}
		List<int> characterSkills = DataMisc.GetCharacterSkills(CharId);
		for (int i = 0; i < characterSkills.Count; i++)
		{
			GameData_Skill data2 = Singleton<DataHub>.Get().GetData<GameData_Skill>(characterSkills.get_Item(i));
			if (data2 != null && data2.action.Contains(SkillActionId))
			{
				Skill owner = new Skill(data2);
				SkillAction skillAction = new SkillAction();
				skillAction.Data = data;
				skillAction.Owner = owner;
				_combater.RequestAttack(skillAction, DCombatDefine.SkillInvoke.AIPress);
				break;
			}
		}
		if (IsButtomPlay && MonoSingleton<ActionCameraPathMgr>.Valid())
		{
			MonoSingleton<ActionCameraPathMgr>.Get().PlayActionCameraPath(ButtomPlayName);
		}
	}

	private void sig_ActionEvent_actionCameraPath(ActionData in_data, string in_assetName)
	{
		if (MonoSingleton<ActionCameraPathMgr>.Valid())
		{
			MonoSingleton<ActionCameraPathMgr>.Get().PlayActionCameraPath(in_assetName);
		}
	}
}
