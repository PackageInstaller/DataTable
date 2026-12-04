using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class StoryTalkBehaviour : PlayableBehaviour
{
	public int contentsIndex;

	public StoryTalkClip.EStoryTalkType talkType;

	private TimelineAssetInfo _timelineAssetInfo;

	private string _showValue;

	private TimelineAssetInfo.TimelineGameObject _dialogItem;

	private StoryLightDialog _dialog;

	private ulong _dialogLoadVersion;

	private bool _isPaused;

	public static ScriptPlayable<StoryTalkBehaviour> Create(PlayableGraph graph, GameObject gameObject)
	{
		if (gameObject == null)
		{
			return ScriptPlayable<StoryTalkBehaviour>.Null;
		}
		ScriptPlayable<StoryTalkBehaviour> result = ScriptPlayable<StoryTalkBehaviour>.Create(graph);
		StoryTalkBehaviour behaviour = result.GetBehaviour();
		Object referenceValue = graph.GetResolver().GetReferenceValue(1, out var idValid);
		if (idValid)
		{
			behaviour._timelineAssetInfo = (referenceValue as TimelineAssetInfoHandler).assetInfo;
		}
		return result;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (_isPaused)
		{
			return;
		}
		StoryNodeConfig storyNodeConfig = Singleton<StoryManager>.Instance.context?.curNode;
		if (!string.IsNullOrEmpty(_showValue) || storyNodeConfig == null || !storyNodeConfig.customConfig.TryGetValue(EStoryNodeType.TimelineContents, out var value) || !(value is StoryNode_TimelineContents { contents: var contents } storyNode_TimelineContents) || !(contents?.Count > contentsIndex))
		{
			return;
		}
		_showValue = storyNode_TimelineContents.contents.get_Item(contentsIndex);
		if (!string.IsNullOrEmpty(_showValue))
		{
			switch (talkType)
			{
			case StoryTalkClip.EStoryTalkType.CenterContents:
				Singleton<StoryManager>.Instance.playController.curUI?.ShowTimelineContents(_showValue);
				break;
			case StoryTalkClip.EStoryTalkType.LightDialog:
				LoadDialog(_showValue, playerData as GameObject).Forget();
				break;
			}
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		_isPaused = false;
	}

	private async UniTaskVoid LoadDialog(string value, GameObject gameObject)
	{
		TimelineAssetInfo owner = _timelineAssetInfo;
		StoryPlayController controller = Singleton<StoryManager>.Instance.playController;
		if (owner == null || _dialog != null || !gameObject || controller?.curUI == null)
		{
			return;
		}
		ulong version = _dialogLoadVersion;
		TimelineAssetInfo.TimelineGameObject item = null;
		try
		{
			item = await owner.FetchGameObject("Res/03_Prefabs/UI/Story/StoryLightDialog.prefab");
			if (version != _dialogLoadVersion || _isPaused || owner != _timelineAssetInfo || controller != Singleton<StoryManager>.Instance.playController || controller.curUI == null || item == null || !item.gameObject || !gameObject)
			{
				return;
			}
			item.gameObject.transform.SetParent(controller.curUI.dialogPanel);
			if (version != _dialogLoadVersion || _isPaused)
			{
				return;
			}
			RectTransform rectTransform = (RectTransform)item.gameObject.transform;
			if (rectTransform != null)
			{
				rectTransform.localPosition = Vector3.zero;
				rectTransform.anchorMin = Vector2.zero;
				rectTransform.anchorMax = Vector2.one;
				rectTransform.offsetMin = Vector2.zero;
				rectTransform.offsetMax = Vector2.zero;
			}
			item.gameObject.transform.localScale = Vector3.one;
			StoryLightDialog component = item.gameObject.GetComponent<StoryLightDialog>();
			if ((bool)component)
			{
				string speakerName = "";
				if (controller.timelineCtrl.entityNameMap.TryGetValue(gameObject, out var value2))
				{
					speakerName = value2;
				}
				component.SetFllowTarget(BindPointUtil.GetBindPoint(EntityBindPointCommonType.Top, gameObject.transform), Vector3.up, Vector2.zero);
				component.StartTextDialog(speakerName, value, 0f).Forget();
				if (version == _dialogLoadVersion && !_isPaused)
				{
					_dialog = component;
					_dialogItem = item;
					item = null;
				}
			}
		}
		finally
		{
			ReleaseDialog(owner, item);
		}
	}

	private static void ReleaseDialog(TimelineAssetInfo owner, TimelineAssetInfo.TimelineGameObject item)
	{
		if (item != null && owner != null && item.info == owner)
		{
			owner.FreeGameObject(item);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		_dialogLoadVersion++;
		_isPaused = true;
		string showValue = _showValue;
		TimelineAssetInfo.TimelineGameObject dialogItem = _dialogItem;
		TimelineAssetInfo timelineAssetInfo = _timelineAssetInfo;
		_showValue = null;
		_dialog = null;
		_dialogItem = null;
		try
		{
			if (talkType == StoryTalkClip.EStoryTalkType.CenterContents && !string.IsNullOrEmpty(showValue))
			{
				Singleton<StoryManager>.Instance.playController?.curUI?.HideTimelineContents(showValue);
			}
		}
		finally
		{
			ReleaseDialog(timelineAssetInfo, dialogItem);
		}
	}
}
