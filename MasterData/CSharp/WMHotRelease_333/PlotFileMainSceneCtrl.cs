using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlotFileMainSceneCtrl : WMBaseScene
{
	public Text AllCount;

	public Transform Group;

	private List<string> _trunkStory = new List<string>();

	private List<string> _extraStory = new List<string>();

	private List<string> _activityStory = new List<string>();

	private string cancleId = "10067";

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		List<IReadOnlyDictionary<string, string>> trunkConfig = LogicCache.DicSynopsisByTypeConfig.get_Item(1.ToString());
		List<IReadOnlyDictionary<string, string>> extraConfig = LogicCache.DicSynopsisByTypeConfig.get_Item(4.ToString());
		RpcClient.inst.RpcWait("main.logic_chapter.on_getStory", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			List<object> list = dictionary.get_Item("storyArry") as List<object>;
			for (int i = 0; i < list.Count; i++)
			{
				string text = list.get_Item(i).ToString();
				if (LogicCache.DicSynopsisConfig.ContainsKey(text) && !(text == cancleId))
				{
					IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicSynopsisConfig.get_Item(text);
					switch (int.Parse(readOnlyDictionary.get_Item("type")))
					{
					case 1:
						_trunkStory.Add(text);
						break;
					case 4:
						_extraStory.Add(text);
						break;
					case 14:
						_activityStory.Add(text);
						break;
					}
				}
			}
			AllCount.text = "<color=#ff7000>" + (_trunkStory.Count + _extraStory.Count) + "</color>/" + (trunkConfig.Count - 1 + extraConfig.Count);
			PlotTypeItemCtrl item = PlotTypeItemCtrl.GetItem(Group);
			item.Init(1, HotBehaviour.LANG("1559"), "STORY", _trunkStory.Count, trunkConfig.Count - 1, isLock: false, EnterFile);
			PlotTypeItemCtrl item2 = PlotTypeItemCtrl.GetItem(Group);
			item2.Init(4, HotBehaviour.LANG("1560"), "EXTRA", _extraStory.Count, extraConfig.Count, _extraStory.Count == 0, EnterFile);
			PlotTypeItemCtrl item3 = PlotTypeItemCtrl.GetItem(Group);
			item3.Init(14, HotBehaviour.LANG("1561"), "SECRET", _activityStory.Count, 0, isLock: true, EnterFile);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void EnterFile(int type)
	{
		WMSceneManager.inst.Forward(Scenes.PlotFileScene, type);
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
