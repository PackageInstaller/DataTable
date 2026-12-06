using System.Collections;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using UnityEngine;

public class dev_scenarioPreview : MonoBehaviour
{
	public static int ManualSex = -1;

	public static string ManualName = "花花";

	public string Language = "";

	public string NowScrollScript = string.Empty;

	private void Start()
	{
		Singleton<DataHub>.Get().ReloadAll();
		Singleton<ScenarioManager>.Get().Init(Language);
		StartCoroutine("WaitPlay");
		Localization.LoadCSV(Singleton<AssetsManager>.Get().Load<TextAsset>("String/String").bytes);
		Localization.LoadCSV(Singleton<AssetsManager>.Get().Load<TextAsset>("String/String_csv").bytes, merge: true);
		Localization.LoadCSV(Singleton<AssetsManager>.Get().Load<TextAsset>("String/MessageString").bytes, merge: true);
		Localization.language = "zh-CN";
		MonoSingleton<WwiseAudioMgr>.Get().LoadWwiseBankTxt();
	}

	private void Update()
	{
		GameTimer.Update(Time.deltaTime);
	}

	public IEnumerator WaitPlay()
	{
		cuComicPage.ClearCurrentPage();
		Singleton<SignalManager>.Get().Find<Signal_Scenario__end>()?.Invoke();
		yield return new WaitForSeconds(0.5f);
		Singleton<ScenarioManager>.Get().PlayScenario(NowScrollScript);
	}
}
