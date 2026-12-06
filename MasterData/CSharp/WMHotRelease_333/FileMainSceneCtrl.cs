using System.Collections.Generic;
using UnityEngine.UI;

public class FileMainSceneCtrl : WMBaseScene
{
	public WmCommonButton CharacterBtn;

	public WmCommonButton EnemyBtn;

	public WmCommonButton PreviousBtn;

	public WmCommonButton MusicBtn;

	public WmCommonButton InformationBtn;

	public Text Count;

	public Text MaxCount;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
	}

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(CharacterBtn.GetComponent<RawImage>(), "Textures/FileScene/ui-da-title-rw.png");
		WMClientLanguage.SetLanguageTexture(EnemyBtn.GetComponent<RawImage>(), "Textures/FileScene/ui-da-title-df.png");
		WMClientLanguage.SetLanguageTexture(PreviousBtn.GetComponent<RawImage>(), "Textures/FileScene/ui-da-title-jq.png");
		WMClientLanguage.SetLanguageTexture(MusicBtn.GetComponent<RawImage>(), "Textures/FileScene/ui-da-title-ls.png");
	}

	private void Start()
	{
		CharacterBtn.onClick.AddListener(OnClickCharacter);
		EnemyBtn.onClick.AddListener(OnClickEnemy);
		PreviousBtn.onClick.AddListener(OnClickPrevious);
		MusicBtn.onClick.AddListener(OnClickMusic);
		InformationBtn.onClick.AddListener(OnClickInformation);
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardConfig = LogicCache.DicCardConfig;
		int num = 0;
		foreach (KeyValuePair<int, CardBaseModel> dicCardIdCard in CardManager.Inst.DicCardIdCards)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(dicCardIdCard.Key);
			if (readOnlyDictionary.get_Item("is_open") == "1")
			{
				num++;
			}
		}
		Count.text = num.ToString();
		int num2 = 0;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicCardConfig)
		{
			if (item.Value.get_Item("is_open") == "1")
			{
				num2++;
			}
		}
		MaxCount.text = num2.ToString();
	}

	private void OnDestroy()
	{
		CharacterBtn.onClick.RemoveAllListeners();
		EnemyBtn.onClick.RemoveAllListeners();
		PreviousBtn.onClick.RemoveAllListeners();
		MusicBtn.onClick.RemoveAllListeners();
		InformationBtn.onClick.RemoveAllListeners();
	}

	public void OnClickCharacter()
	{
		WMSceneManager.inst.Forward(Scenes.CharacterFilesScene);
	}

	public void OnClickEnemy()
	{
		WMSceneManager.inst.Forward(Scenes.EnemyFilesScene);
	}

	public void OnClickPrevious()
	{
		WMSceneManager.inst.Forward(Scenes.PlotFileMainScene);
	}

	public void OnClickMusic()
	{
		WMSceneManager.inst.Forward(Scenes.MusicFileScene);
	}

	public void OnClickInformation()
	{
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene(sceneData.objParam);
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}
}
