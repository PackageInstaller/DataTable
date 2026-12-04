using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MemoryTable : UIBaseNode
{
	protected class UIB_UIN_MemoryTable
	{
		public RectTransform panel_Table { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("panel_Table", out var value);
			panel_Table = value;
		}
	}

	private UIGirlMemoryEntity _curTableEntity;

	private Action<int> _onChapterIdSelected;

	protected UIB_UIN_MemoryTable ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MemoryTable();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		Clear();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public async UniTask ShowChapter(UIGirlMemory.ChapterData tableChapter, IReadOnlyList<UIGirlMemory.ChapterData> chapters, int chapterCount, Action<int> onChapterIdSelected, bool fadeIn = false)
	{
		if (tableChapter == null)
		{
			return;
		}
		string memoryTablePath = tableChapter.GetMemoryTablePath();
		if (string.IsNullOrEmpty(memoryTablePath))
		{
			return;
		}
		Clear();
		UIGirlMemoryDissolveUtil.ResetThreshold(gameObject);
		Show();
		_onChapterIdSelected = onChapterIdSelected;
		if (!(ManagerCenter.Entity.Get(memoryTablePath, 20) is UIGirlMemoryEntity rEntity))
		{
			return;
		}
		_curTableEntity = rEntity;
		EntityLoadState entityLoadState = await rEntity.Load();
		if (!isActive || ui == null || _curTableEntity != rEntity || entityLoadState == EntityLoadState.Error)
		{
			if (_curTableEntity == rEntity)
			{
				FreeTableEntity();
			}
			return;
		}
		rEntity.transform.SetParent(ui.panel_Table, worldPositionStays: false);
		rEntity.RegisterTableItemClicked(OnTableItemClicked);
		rEntity.table?.ShowTableList(chapters, chapterCount);
		rEntity.SetFadeAlpha(1f);
		if (fadeIn)
		{
			await rEntity.PlayFadeIn();
		}
	}

	public UniTask PlayFadeOut()
	{
		return _curTableEntity?.PlayFadeOut() ?? UniTask.CompletedTask;
	}

	public void Clear()
	{
		FreeTableEntity();
		_onChapterIdSelected = null;
	}

	private void FreeTableEntity()
	{
		UIGirlMemoryEntity curTableEntity = _curTableEntity;
		_curTableEntity = null;
		if (curTableEntity != null)
		{
			curTableEntity.SetFadeAlpha(1f);
			curTableEntity.UnRegisterTableItemClicked(OnTableItemClicked);
			ManagerCenter.Entity.HideEntity(curTableEntity);
		}
	}

	private void OnTableItemClicked(int chapterId)
	{
		_onChapterIdSelected?.Invoke(chapterId);
	}
}
