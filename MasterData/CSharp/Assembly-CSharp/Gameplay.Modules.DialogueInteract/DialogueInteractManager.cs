using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Gameplay.Modules.DialogueInteract.Datas;
using Lens.Gameplay.Story;

namespace Gameplay.Modules.DialogueInteract;

public class DialogueInteractManager : BasePlay<EDialogueInteractEvents>
{
	private const string TimelineClipCustomDialogueInteractEventName = "dialogueInteract";

	public int curInteractHeroId;

	private int m_curDialogueInteractId = -1;

	private DialogueInteractData m_headDialogueInteractData;

	private AssetOperation m_dialogueInteractGraphDataAssetOperation;

	private DialogueInteractGraphData m_dialogueInteractGraphData;

	private HashSet<string> m_triggerForbidReasonSet = new HashSet<string>();

	public bool CanTriggerInteract => m_triggerForbidReasonSet.Count == 0;

	protected override void OnCreate()
	{
		RegisterEvents();
	}

	protected override void OnDispose()
	{
		ResetCurDialogueInteractData();
		UnregisterEvents();
	}

	private void RegisterEvents()
	{
		UIManager.RegisterEvent(EUIStatus.Closed, OnUIClosed);
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.TimelineClipCustomEvent, OnTimelineClipCustomEventDispatch);
		RegisterEvent(EDialogueInteractEvents.OnPageDialogueInteractClose, OnPageDialogueInteractClose);
	}

	private void UnregisterEvents()
	{
		UIManager.UnregisterEvent(EUIStatus.Closed, OnUIClosed);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.TimelineClipCustomEvent, OnTimelineClipCustomEventDispatch);
		UnregisterEvent(EDialogueInteractEvents.OnPageDialogueInteractClose, OnPageDialogueInteractClose);
	}

	private void OnUIClosed(EUIStatus euiStatus, VarList varList)
	{
		if (!(varList.GetString(0) != "dialogNpcWindow_NewStory") && UIManager.GetPage("PageDialogueInteract") != null)
		{
			UIManager.Close("PageDialogueInteract");
		}
	}

	private void OnTimelineClipCustomEventDispatch(EStoryEvent eStoryEvent, VarList varList)
	{
		string text = varList.GetString(0);
		StoryCustomEventBehaviour.StoryCustomEventParam storyCustomEventParam = varList.GetObject(1) as StoryCustomEventBehaviour.StoryCustomEventParam;
		if (!varList.GetBool(2) || text != "dialogueInteract")
		{
			return;
		}
		if (storyCustomEventParam == null)
		{
			MJLog.LogError("对话交互事件传参 param is null, eventName:{0}", text);
			return;
		}
		m_curDialogueInteractId = storyCustomEventParam.intValue1;
		m_headDialogueInteractData = null;
		string text2 = $"Config/DialogueInteract/ast_dialogueInteract_{m_curDialogueInteractId}.asset";
		m_dialogueInteractGraphDataAssetOperation = AssetManager.Instance.LoadAssetSync<DialogueInteractGraphData>(text2, EAssetOperationModule.Home);
		m_dialogueInteractGraphData = m_dialogueInteractGraphDataAssetOperation.GetAsset<DialogueInteractGraphData>();
		if (m_dialogueInteractGraphData == null)
		{
			m_dialogueInteractGraphDataAssetOperation.Dispose();
			MJLog.LogError("对话交互资源加载异常，dialogueInteractId:{0}, graphDataPath:{1}", m_curDialogueInteractId, text2);
		}
		else
		{
			EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnStoryDialogueShowEnd, OnStoryDialogueWriterEnd);
			OnStoryDialogueWriterEnd(EWorldEvent.OnStoryDialogueShowEnd, null);
		}
	}

	private void OnStoryDialogueWriterEnd(EWorldEvent eWorldEvent, VarList varList)
	{
		if (HasDialogueInteract() && UIManager.GetPage("PageDialogueInteract") == null)
		{
			UIManager.Open("PageDialogueInteract");
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnStoryDialogueShowEnd, OnStoryDialogueWriterEnd);
		}
	}

	public void OnPageDialogueInteractClose(EDialogueInteractEvents eDialogueInteractEvents, VarList varList)
	{
		ResetCurDialogueInteractData();
	}

	public void StepToNextDialogueInteractBranch(DialogueInteractData dialogueInteractData)
	{
		m_headDialogueInteractData = dialogueInteractData;
		Dispatch(EDialogueInteractEvents.OnCurDialogueInteractLayerChanged);
	}

	public void ResetCurDialogueInteractData()
	{
		curInteractHeroId = -1;
		m_curDialogueInteractId = -1;
		m_headDialogueInteractData = null;
		m_dialogueInteractGraphData = null;
		m_dialogueInteractGraphDataAssetOperation.Dispose();
	}

	public bool HasDialogueInteract()
	{
		return m_curDialogueInteractId != -1;
	}

	public int GetCurDialogueInteractId()
	{
		return m_curDialogueInteractId;
	}

	public DialogueInteractData GetHeadDialogueInteractData()
	{
		return m_headDialogueInteractData;
	}

	public List<DialogueInteractData> GetCurDialogueInteractDataList()
	{
		if (m_headDialogueInteractData == null)
		{
			if (m_dialogueInteractGraphData == null)
			{
				MJLog.LogError("dialogueInteractGraphData为空，dialogueInteractId:{0}", m_curDialogueInteractId);
				return new List<DialogueInteractData>();
			}
			return m_dialogueInteractGraphData.FirstLayerDialogueInteractDataList;
		}
		return m_headDialogueInteractData.NextDialogueInteractDataList;
	}

	public void AddTriggerForbidReason(string triggerName)
	{
		m_triggerForbidReasonSet.Add(triggerName);
	}

	public void RemoveTriggerForbidReason(string triggerName)
	{
		m_triggerForbidReasonSet.Remove(triggerName);
	}
}
