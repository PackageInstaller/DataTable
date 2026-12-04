using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class IngameSpeakerModePanelController : APanelController
{
	private MonoIngameSpeakerModePanelController monoData;

	private List<(uint, uint, uint, bool)> _playerInfoList;

	protected override void OnOpen()
	{
		_playerInfoList = CollectionPool<List<(uint, uint, uint, bool)>, (uint, uint, uint, bool)>.Get();
		IMessageSystem messageService = MonoSingleton<UIViewManager>.Instance.GetMessageService();
		messageService.AddListenerCB<uint>(7000u, OnPlayerEnter);
		messageService.AddListenerCB<uint>(7001u, OnPlayerExit);
	}

	protected override void OnClose()
	{
		_playerInfoList.Clear();
		CollectionPool<List<(uint, uint, uint, bool)>, (uint, uint, uint, bool)>.Release(_playerInfoList);
		IMessageSystem messageService = MonoSingleton<UIViewManager>.Instance.GetMessageService();
		messageService.RemoveListenerCB<uint>(7000u, OnPlayerEnter);
		messageService.RemoveListenerCB<uint>(7001u, OnPlayerExit);
	}

	protected override void OnShow()
	{
		ReloadPlayers();
		RefreshPosition();
		ReloadButtons();
	}

	protected override void OnHide()
	{
	}

	private void ReloadPlayers()
	{
		_playerInfoList.Clear();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		if (entity != null)
		{
			uint groupId = entity.GetComponent<PlayerPropertyAvartarComponent>().GroupId;
			Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(CommonMatcher.AllPawnNotOBMatcher);
			foreach (Entity entity2 in entities)
			{
				PlayerPropertyAvartarComponent component = entity2.GetComponent<PlayerPropertyAvartarComponent>();
				PlayerIdComponent component2 = entity2.GetComponent<PlayerIdComponent>();
				if (component.GroupId == groupId && entity2.ID != entity.ID)
				{
					_playerInfoList.Add((entity2.ID, component.PlayerIndex, component2.PlayerId, entity2.HasTag(35)));
				}
			}
			_playerInfoList.Sort(((uint, uint, uint, bool) a, (uint, uint, uint, bool) b) => a.Item2.CompareTo(b.Item2));
		}
		ReloadSliders();
	}

	private void OnPlayerEnter(uint entityId)
	{
		Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(entityId);
		PlayerPropertyAvartarComponent component = entity.GetComponent<PlayerPropertyAvartarComponent>();
		PlayerIdComponent component2 = entity.GetComponent<PlayerIdComponent>();
		int index = _playerInfoList.Count;
		for (int num = _playerInfoList.Count - 1; num >= 0; num--)
		{
			if (_playerInfoList.get_Item(num).Item1 == entityId)
			{
				return;
			}
			if (_playerInfoList.get_Item(num).Item2 <= component.PlayerIndex)
			{
				break;
			}
			index = num;
		}
		_playerInfoList.Insert(index, (entityId, component.PlayerIndex, component2.PlayerId, entity.HasTag(35)));
		ReloadSliders();
	}

	private void OnPlayerExit(uint entityId)
	{
		for (int num = _playerInfoList.Count - 1; num >= 0; num--)
		{
			if (_playerInfoList.get_Item(num).Item2 == entityId)
			{
				_playerInfoList.RemoveAt(num);
				ReloadSliders();
				break;
			}
		}
	}

	private void RefreshPosition()
	{
		RectTransform rectTransform = monoData.toggleClose.transform.parent as RectTransform;
		bool flag = ModelFacade4All.GetModel<ModelGME>().CurrentEnterBattleState == ModelGME.EnterBattleState.TeamMultiPlayer;
		rectTransform.sizeDelta = new Vector2(370f, (flag ? 180 : 120) + ((_playerInfoList.Count > 0) ? 24 : 0) + _playerInfoList.Count * 70);
		(monoData.listTeammateVolume.transform.parent as RectTransform).anchoredPosition = new Vector2(0f, flag ? (-180) : (-120));
		(monoData.toggleAll.transform as RectTransform).anchoredPosition = new Vector2(0f, flag ? (-120) : (-60));
		UIUtils.CalculateUIPanelPosition(rectTransform.parent as RectTransform, rectTransform, (Data as ChangeAudioModePanelControllerData).AnchorTransform);
	}

	private void ReloadButtons()
	{
		ModelGME model = ModelFacade4All.GetModel<ModelGME>();
		bool flag = model.CurrentEnterBattleState == ModelGME.EnterBattleState.TeamMultiPlayer;
		monoData.toggleTeam.gameObject.SetActive(flag);
		RefreshToggle(monoData.toggleClose, 2635, 2300uL, model.currentSpeakerState == ModelGME.AudioState.Off);
		if (flag)
		{
			RefreshToggle(monoData.toggleTeam, 2636, 2301uL, model.currentSpeakerState == ModelGME.AudioState.Team);
		}
		RefreshToggle(monoData.toggleAll, 2637, 2302uL, model.currentSpeakerState == ModelGME.AudioState.All);
		static void RefreshToggle(UIToggleEx target, int iconId, ulong labelId, bool isOn)
		{
			target.SetIcon(iconId);
			LocalizationManager.Instance.TryGetLanguage(labelId, out var value);
			target.SetText(value);
			target.SetIsOnWithoutNotify(isOn);
		}
	}

	private void ReloadSliders()
	{
		monoData.listTeammateVolume.IdleAll();
		ModelGME model = ModelFacade4All.GetModel<ModelGME>();
		for (int i = 0; i < _playerInfoList.Count; i++)
		{
			GameObject gameObject = monoData.listTeammateVolume.AddListItem();
			RectTransform component = gameObject.GetComponent<RectTransform>();
			UIListTeammateVolumeTemplateItemView component2 = gameObject.GetComponent<UIListTeammateVolumeTemplateItemView>();
			int speakerVolumeByUserID = model.GetSpeakerVolumeByUserID(_playerInfoList.get_Item(i).Item3, _playerInfoList.get_Item(i).Item4);
			component2.RefreshValue(speakerVolumeByUserID);
			component2.SetData(i, _playerInfoList.get_Item(i).Item2);
			component2.BindOnValueChangedEvent(OnValueChanged);
			component.anchoredPosition = new Vector2(0f, -70 * i);
		}
	}

	private void OnValueChanged(float value, int index)
	{
		uint item = _playerInfoList.get_Item(index).Item3;
		ModelFacade4All.GetModel<ModelGME>().SetSpeakerVolumeByUserID(item, (int)value, _playerInfoList.get_Item(index).Item4);
	}

	private void ChangeModeAndClosePanel(ModelGME.AudioState newMode)
	{
		Close();
		ModelGME model = ModelFacade4All.GetModel<ModelGME>();
		model.SetAudioState(newMode, model.currentMicState);
		Signals.Get<GMEOnSwitchSpeakerMode>().Dispatch();
	}

	private void OnToggleCloseValueChanged(bool isOn)
	{
		ChangeModeAndClosePanel(ModelGME.AudioState.Off);
	}

	private void OnToggleTeamValueChanged(bool isOn)
	{
		ChangeModeAndClosePanel(ModelGME.AudioState.Team);
	}

	private void OnToggleAllValueChanged(bool isOn)
	{
		ChangeModeAndClosePanel(ModelGME.AudioState.All);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoIngameSpeakerModePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.toggleClose.onValueChanged.AddListener(OnToggleCloseValueChanged);
		monoData.toggleTeam.onValueChanged.AddListener(OnToggleTeamValueChanged);
		monoData.toggleAll.onValueChanged.AddListener(OnToggleAllValueChanged);
	}

	protected override void RemoveListeners()
	{
		monoData.toggleClose.onValueChanged.RemoveAllListeners();
		monoData.toggleTeam.onValueChanged.RemoveAllListeners();
		monoData.toggleAll.onValueChanged.RemoveAllListeners();
	}
}
