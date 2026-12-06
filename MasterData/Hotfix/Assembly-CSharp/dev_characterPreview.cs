using System.Collections;
using System.Collections.Generic;
using System.IO;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using UnityEngine;
using UnityEngine.UI;

public class dev_characterPreview : MonoBehaviour
{
	public static readonly string PATH_CHARACTER_FOLDER_RESOURCE = "Prefab/Character/";

	private static readonly string _PATH_CHARACTER_FOLDER = "/Arts/Resources/" + PATH_CHARACTER_FOLDER_RESOURCE;

	public static readonly string _CAMERA_SETTING_SAVE_PATH = "/App/EditorHelper/CharacterPreviewSetting/";

	public Camera uCamera;

	public Light uLight;

	public Transform uTrans_charAddTo;

	public Dropdown uDropDown_character;

	public Toggle uToggle_showAnimation;

	public Text uText_showAnimation;

	public Dropdown uDropDown_characterAnimationAction;

	public Dropdown uDropDown_characterAnimationEmotion;

	public Button uBtn_playAnimationAction;

	public Button uBtn_playAnimationEmotion;

	public Dropdown uDropDown_characterSkill;

	public Button uBtn_playSkill;

	public Dropdown uDropDown_sceneSetting;

	public UIModelDragRotate uModelDragger;

	public Toggle uToggle_modelPhysic;

	public Toggle uToggle_goodShow;

	public BtnShowGridComponent gridComponent;

	private NowPreviewCharacter _nowPreviewCharacter = new NowPreviewCharacter();

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
		Singleton<DataHub>.Get().ReloadAll();
		refresh_characterList();
		uDropDown_character.SetValueWithoutNotify(-1);
		refresh_playStatus();
		setDebugGameDataSkill();
		Singleton<PlayerDataCacheManager>.Get().Init();
		DCombatFramePlayer.Init();
		refresh_cameraSettingList();
		uDropDown_sceneSetting.SetValueWithoutNotify(0);
	}

	private void Update()
	{
		GameTimer.Update(Time.deltaTime);
	}

	public void DDBtn_character(int in_idx)
	{
		if (_nowPreviewCharacter.Combater != null && _nowPreviewCharacter.Combater.BindChar != null)
		{
			Singleton<DCombatManager>.Get().RemoveCombater(_nowPreviewCharacter.Combater.BindChar);
		}
		Misc.ClearAllChildren(uTrans_charAddTo);
		MonoSingleton<EffectMgr>.Get().ClearEffects();
		string modelName = _nowPreviewCharacter.GetModelName(uDropDown_character.options.get_Item(uDropDown_character.value).text);
		uModelDragger.ResetRotate();
		_nowPreviewCharacter.Refresh(modelName, uTrans_charAddTo);
		refresh_nowCharacter();
	}

	public void Toggle_showAnimation(bool in_on)
	{
		refresh_playStatus();
	}

	public void Btn_captureEmotion()
	{
		StartCoroutine(coroutineCapture());
	}

	public IEnumerator coroutineCapture()
	{
		yield return null;
	}

	public void Btn_playAnimationAction()
	{
		_nowPreviewCharacter.PlayAnimation(uDropDown_characterAnimationAction.value, in_emotion: false, in_loop: true);
	}

	public void Btn_EmotionGrid()
	{
		int value = uDropDown_character.value;
		List<string> list = new List<string>();
		foreach (Dropdown.OptionData option in uDropDown_characterAnimationEmotion.options)
		{
			list.Add(option.text);
		}
		gridComponent.showContent(_nowPreviewCharacter.GetModelName(uDropDown_character.options.get_Item(value).text), list.ToArray(), callback_selectEmotion);
	}

	private void callback_selectEmotion(int select)
	{
		uDropDown_characterAnimationEmotion.value = select;
	}

	public void Btn_playAnimationEmotion()
	{
		_nowPreviewCharacter.PlayAnimation(uDropDown_characterAnimationEmotion.value, in_emotion: true, in_loop: false);
	}

	public void Btn_playSkill()
	{
		_nowPreviewCharacter.PlaySkill(uDropDown_characterSkill.value);
	}

	public void Btn_sceneSettingSave()
	{
	}

	public void Btn_sceneSettingLoad()
	{
	}

	public void Btn_resetModelPosition()
	{
		if (_nowPreviewCharacter.Model != null)
		{
			_nowPreviewCharacter.Model.PlayDefault(queued: false, 0f);
		}
		_nowPreviewCharacter.ResetModelPosition();
	}

	public void Toggle_modelPhysic(bool in_on)
	{
		if (_nowPreviewCharacter.Model != null)
		{
			_nowPreviewCharacter.Model.EnablePhysicMesh(in_on);
		}
	}

	public void Toggle_goodShow(bool in_on)
	{
		if (_nowPreviewCharacter.Model != null)
		{
			_nowPreviewCharacter.Model.SetGoodVisualShow(in_on);
		}
	}

	private void refresh_characterList()
	{
		uDropDown_character.options.Clear();
		string[] files = Directory.GetFiles(Application.dataPath + _PATH_CHARACTER_FOLDER, "*.prefab", SearchOption.TopDirectoryOnly);
		NowPreviewCharacter.DictNickName.Clear();
		for (int i = 0; i < files.Length; i++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i]);
			uDropDown_character.options.Add(new Dropdown.OptionData(_nowPreviewCharacter.GetModelNickName(fileNameWithoutExtension)));
		}
	}

	private void refresh_nowCharacter()
	{
		List<string> animationNameList_action = _nowPreviewCharacter.GetAnimationNameList_action();
		uDropDown_characterAnimationAction.options.Clear();
		for (int i = 0; i < animationNameList_action.Count; i++)
		{
			uDropDown_characterAnimationAction.options.Add(new Dropdown.OptionData(animationNameList_action.get_Item(i)));
		}
		if (animationNameList_action.Count > 0)
		{
			uDropDown_characterAnimationAction.SetValueWithoutNotify(-1);
			uDropDown_characterAnimationAction.SetValueWithoutNotify(0);
		}
		List<string> animationNameList_emotion = _nowPreviewCharacter.GetAnimationNameList_emotion();
		uDropDown_characterAnimationEmotion.options.Clear();
		for (int j = 0; j < animationNameList_emotion.Count; j++)
		{
			uDropDown_characterAnimationEmotion.options.Add(new Dropdown.OptionData(animationNameList_emotion.get_Item(j)));
		}
		if (animationNameList_emotion.Count > 0)
		{
			uDropDown_characterAnimationEmotion.SetValueWithoutNotify(-1);
			uDropDown_characterAnimationEmotion.SetValueWithoutNotify(0);
		}
		List<string> skillNameList = _nowPreviewCharacter.GetSkillNameList();
		uDropDown_characterSkill.options.Clear();
		for (int k = 0; k < skillNameList.Count; k++)
		{
			uDropDown_characterSkill.options.Add(new Dropdown.OptionData(skillNameList.get_Item(k)));
		}
		if (skillNameList.Count > 0)
		{
			uDropDown_characterSkill.SetValueWithoutNotify(-1);
			uDropDown_characterSkill.SetValueWithoutNotify(0);
		}
		if (skillNameList.Count == 0)
		{
			uToggle_showAnimation.SetIsOnWithoutNotify(value: true);
			refresh_playStatus();
		}
		uToggle_showAnimation.gameObject.SetActive(skillNameList.Count > 0);
		if (_nowPreviewCharacter.Model != null)
		{
			bool flag = (_nowPreviewCharacter.Model.physicBone != null && _nowPreviewCharacter.Model.physicBone.Length != 0) || (_nowPreviewCharacter.Model.physicBoneCollider != null && _nowPreviewCharacter.Model.physicBoneCollider.Length != 0);
			uToggle_modelPhysic.gameObject.SetActive(flag);
			if (flag)
			{
				uToggle_modelPhysic.SetIsOnWithoutNotify(_nowPreviewCharacter.Model.GetPhysicMeshEnable());
			}
			_nowPreviewCharacter.Model.SetGoodVisualShow(in_good: true);
			uToggle_modelPhysic.SetIsOnWithoutNotify(value: true);
		}
	}

	private void refresh_playStatus()
	{
		bool isOn = uToggle_showAnimation.isOn;
		uText_showAnimation.text = (isOn ? "查看动画" : "查看技能");
		uDropDown_characterAnimationAction.gameObject.SetActive(isOn);
		uDropDown_characterAnimationEmotion.gameObject.SetActive(isOn);
		uDropDown_characterSkill.gameObject.SetActive(!isOn);
		uBtn_playAnimationAction.gameObject.SetActive(isOn);
		uBtn_playAnimationEmotion.gameObject.SetActive(isOn);
		uBtn_playSkill.gameObject.SetActive(!isOn);
	}

	private void refresh_cameraSettingList()
	{
		uDropDown_sceneSetting.options.Clear();
		string[] files = Directory.GetFiles(Application.dataPath + _CAMERA_SETTING_SAVE_PATH, "*.asset", SearchOption.TopDirectoryOnly);
		for (int i = 0; i < files.Length; i++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i]);
			uDropDown_sceneSetting.options.Add(new Dropdown.OptionData(fileNameWithoutExtension));
		}
	}

	private void setDebugGameDataSkill()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Skill> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			dataList.get_Item(i).cd = 0;
			dataList.get_Item(i).launchRp = 0;
			dataList.get_Item(i).rp = 0;
			dataList.get_Item(i).slp = 0;
		}
	}
}
