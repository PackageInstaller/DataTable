using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityHeadIndicatorComponent : TReusableEvtComponent
{
	private EntityHeadQuestMarkType _questMarkType;

	private int _indicatorEntityResId;

	private Entity _indicatorEntity;

	private bool _isFocus;

	private Toggle3D _toggle3D;

	private int _questCid;

	private Renderer[] _indicatorRenderers;

	private bool _isQuestRelative;

	private int interactTypeCid => _entity.interactType;

	public bool isQuestRelative => _isQuestRelative;

	public override uint MaxStore => 100u;

	private void Clear()
	{
		TryHideIndicatorEntity();
		_questMarkType = EntityHeadQuestMarkType.None;
		_isQuestRelative = false;
		_questCid = 0;
		_indicatorEntityResId = 0;
		_isFocus = false;
	}

	public override void OnComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		switch (eventType)
		{
		case TComponentEvent.OnEntityObjectLoaded:
			Refresh();
			break;
		case TComponentEvent.OnEntityObjectStartHide:
			Clear();
			break;
		case TComponentEvent.OnEntityObjectHided:
			Clear();
			break;
		case TComponentEvent.OnEntityObjectInvisible:
			RefreshInteractFocus();
			break;
		case TComponentEvent.OnEntityObjectVisible:
			break;
		}
	}

	public void OnInteractTypeChanged()
	{
		RefreshShow();
	}

	public void Refresh()
	{
		RefreshQuestState();
		RefreshShow();
	}

	private void RefreshQuestState()
	{
		_questMarkType = EntityHeadQuestMarkType.None;
		_isQuestRelative = false;
		_questCid = 0;
		bool flag = false;
		int curRegionCid = Singleton<GameplayAreaManager>.Instance.curSceneArea.curRegionCid;
		foreach (QuestData currentQuest in GameDataCenter.PlayerData.quest.currentQuests)
		{
			if (currentQuest.status != QuestStatus.Accepted)
			{
				continue;
			}
			CfgQuest cfgQuest = TableCenter.quest.Get(currentQuest.cid);
			IReadOnlyList<int> readOnlyList = null;
			IReadOnlyList<int> readOnlyList2 = null;
			if (cfgQuest.TargetRegion == curRegionCid)
			{
				readOnlyList = cfgQuest.TargetShowEntity;
				readOnlyList2 = cfgQuest.TargetRangeSize;
			}
			else
			{
				if (cfgQuest.BackupTargetRegion != curRegionCid)
				{
					continue;
				}
				readOnlyList = cfgQuest.BackupTargetShowEntity;
				readOnlyList2 = cfgQuest.BackupTargetRangeSize;
			}
			foreach (int item in readOnlyList)
			{
				if (item == _entity.mcid)
				{
					_isQuestRelative = true;
					if (readOnlyList2.Count == 0)
					{
						flag = true;
						_questCid = cfgQuest.Id;
					}
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		bool flag2 = false;
		if (!flag)
		{
			IReadOnlyList<int> offeredQuests = _entity.offeredQuests;
			if (offeredQuests != null && offeredQuests.Count > 0)
			{
				foreach (int item2 in offeredQuests)
				{
					if (Singleton<QuestModule>.Instance.IsAcceptable(item2, _entity))
					{
						flag2 = true;
						_isQuestRelative = true;
						_questCid = item2;
						break;
					}
				}
			}
		}
		if (flag)
		{
			_questMarkType = EntityHeadQuestMarkType.Target;
		}
		else if (flag2)
		{
			_questMarkType = EntityHeadQuestMarkType.Provider;
		}
	}

	public void RefreshInteractFocus()
	{
		RefreshShow();
	}

	private void RefreshShow()
	{
		RefreshShowAwait().Forget();
	}

	private async UniTaskVoid RefreshShowAwait()
	{
		if (_entity.transform == null || _entity.transform.isValueNull)
		{
			return;
		}
		IGameplaySceneArea curArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		int num = 0;
		if (_questMarkType != EntityHeadQuestMarkType.None)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(_questCid);
			num = APICommon.GetEntityQuestMark(_questMarkType, cfgQuest.Type);
		}
		if (num == 0 && interactTypeCid != 0)
		{
			num = TableCenter.entityInteractType.Get(interactTypeCid).EntityIndicatorRes;
		}
		if (num != _indicatorEntityResId)
		{
			TryHideIndicatorEntity();
			_indicatorEntityResId = num;
			if (_indicatorEntityResId > 0)
			{
				_indicatorEntity = curArea.entityGroupCtrl.CreateEntity(_indicatorEntityResId);
				if (await _indicatorEntity.Load() == EntityLoadState.Error)
				{
					return;
				}
				EntityBindPointComponent entityBindPointComponent = _entity.AddComponentWithPool<EntityBindPointComponent>(ETComponentType.EntityBindPoint);
				Transform parent;
				if (entityBindPointComponent != null)
				{
					parent = entityBindPointComponent.GetBindPoint(EntityBindPointCommonType.Top);
				}
				else
				{
					LogGame.LogError("entity上找不到EntityBindPointComponent。");
					parent = _entity.transform;
				}
				_indicatorEntity.gameObject.transform.SetParent(parent, worldPositionStays: false);
				_toggle3D = _indicatorEntity.gameObject.GetComponent<Toggle3D>();
				_indicatorRenderers = _indicatorEntity.gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
				RefreshVisibility();
			}
		}
		if (_indicatorEntity != null)
		{
			_isFocus = curArea.interactFocusEntity == _entity;
			if (_toggle3D != null && _toggle3D.isOn != _isFocus)
			{
				_toggle3D.isOn = _isFocus;
			}
		}
	}

	private void TryHideIndicatorEntity()
	{
		SetRenderingHidden(hidden: false);
		_indicatorRenderers = null;
		if (_indicatorEntity != null)
		{
			Singleton<GameplayAreaManager>.Instance.curSceneArea.entityGroupCtrl.HideEntity(_indicatorEntity);
			_indicatorEntity = null;
			_toggle3D = null;
		}
	}

	public void RefreshVisibility()
	{
		SetRenderingHidden(_entity.isTemporarilyHidden);
	}

	private void SetRenderingHidden(bool hidden)
	{
		if (_indicatorRenderers == null)
		{
			return;
		}
		Renderer[] indicatorRenderers = _indicatorRenderers;
		foreach (Renderer renderer in indicatorRenderers)
		{
			if (renderer != null)
			{
				renderer.forceRenderingOff = hidden;
			}
		}
	}

	public override void OnPoolReset()
	{
		Clear();
	}
}
