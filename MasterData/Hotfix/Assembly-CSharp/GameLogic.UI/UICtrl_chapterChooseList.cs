using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_chapterChooseList : MonoBehaviour
{
	private static readonly int CELL_WIDTH = 850;

	private static readonly int CELL_START = -5;

	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	public UIGrid uiGrid;

	public BoxCollider uiCollider_scroll;

	private List<UIComponent_chapterChoose> _listComponent = new List<UIComponent_chapterChoose>();

	private bool _inited;

	private int _chapterId = -1;

	private void Update()
	{
		UpdateSelect();
	}

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_hori(component);
		}
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void RefreshData(UI_ChapterChoose chapterChoose, List<CompChapter> listChapter)
	{
		_chapterId = -1;
		ClearComponent();
		ResetPanelPosition();
		UpdateUI(listChapter);
		_inited = true;
	}

	public void FocusOnCurrent(GameData_DungeonChapter chapter)
	{
		if (chapter == null)
		{
			return;
		}
		UIComponent_chapterChoose uIComponent_chapterChoose = null;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (_listComponent.get_Item(i).CompChapter.Chapter.ID == chapter.ID)
			{
				uIComponent_chapterChoose = _listComponent.get_Item(i);
				break;
			}
		}
		if (!(uIComponent_chapterChoose != null))
		{
			return;
		}
		uiCollider_scroll.enabled = false;
		Vector3 localPosition = uiPanel.transform.localPosition;
		localPosition.x = 0f - (uIComponent_chapterChoose.transform.localPosition.x + uiTrans_addTo.localPosition.x);
		SpringPanel.Begin(uiPanel.gameObject, localPosition, 8f).onFinished = () =>
		{
			if (uiCollider_scroll != null)
			{
				uiCollider_scroll.enabled = true;
			}
			if (_listComponent != null)
			{
				for (int j = 0; j < _listComponent.Count; j++)
				{
					if (!(_listComponent.get_Item(j) == null) && !GLMisc.CheckChapterLock(_listComponent.get_Item(j).CompChapter.Chapter) && !GLMisc.CheckChapterLockPlay(_listComponent.get_Item(j).CompChapter.Chapter.ID))
					{
						GLMisc.CacheChapterLockPlay(_listComponent.get_Item(j).CompChapter.Chapter.ID);
						_listComponent.get_Item(j).PlayUnlockAnim();
					}
				}
			}
		};
	}

	public void MovePre()
	{
		SpringPanel.Stop(uiPanel.gameObject);
		int currentIndex = GetCurrentIndex();
		Vector3 localPosition = uiPanel.transform.localPosition;
		localPosition.x = (currentIndex - 1) * -CELL_WIDTH + CELL_START;
		localPosition.x = Mathf.Min(localPosition.x, CELL_START);
		SpringPanel.Begin(uiPanel.gameObject, localPosition, 8f);
	}

	public void MoveNext()
	{
		SpringPanel.Stop(uiPanel.gameObject);
		int currentIndex = GetCurrentIndex();
		Vector3 localPosition = uiPanel.transform.localPosition;
		localPosition.x = (currentIndex + 1) * -CELL_WIDTH + CELL_START;
		localPosition.x = Mathf.Max(localPosition.x, -(_listComponent.Count - 1) * CELL_WIDTH + CELL_START);
		SpringPanel.Begin(uiPanel.gameObject, localPosition, 8f);
	}

	public void UpdatePosition(Vector2 drag)
	{
		SpringPanel.Stop(uiPanel.gameObject);
		Vector3 localPosition = uiPanel.transform.localPosition;
		localPosition.x += drag.x;
		localPosition.x = Mathf.Min(localPosition.x, CELL_START);
		localPosition.x = Mathf.Max(localPosition.x, -(_listComponent.Count - 1) * CELL_WIDTH + CELL_START);
		uiPanel.transform.localPosition = localPosition;
		Vector2 clipOffset = uiPanel.clipOffset;
		clipOffset.x = 0f - localPosition.x;
		uiPanel.clipOffset = clipOffset;
	}

	public void EnterChapter()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (_listComponent.get_Item(i).CompChapter.Valid() && _listComponent.get_Item(i).CompChapter.Chapter.chapterId == _chapterId)
			{
				_listComponent.get_Item(i).DoClick();
				break;
			}
		}
	}

	public void AutoMediate()
	{
		SpringPanel.Stop(uiPanel.gameObject);
		int currentIndex = GetCurrentIndex();
		Vector3 localPosition = uiPanel.transform.localPosition;
		localPosition.x = currentIndex * -CELL_WIDTH + CELL_START;
		localPosition.x = Mathf.Min(localPosition.x, CELL_START);
		localPosition.x = Mathf.Max(localPosition.x, -(_listComponent.Count - 1) * CELL_WIDTH + CELL_START);
		SpringPanel.Begin(uiPanel.gameObject, localPosition, 8f);
	}

	private void UpdateSelect()
	{
		if (_inited)
		{
			float x = uiPanel.clipOffset.x;
			int value = Mathf.RoundToInt(x / (float)CELL_WIDTH);
			value = Mathf.Clamp(value, 0, _listComponent.Count - 1);
			if (_listComponent.get_Item(value).CompChapter.Valid() && _chapterId != _listComponent.get_Item(value).CompChapter.Chapter.chapterId)
			{
				_chapterId = _listComponent.get_Item(value).CompChapter.Chapter.chapterId;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Chapter_UpdateChapterInfo>()?.Invoke(_listComponent.get_Item(value).CompChapter.Chapter, value, _listComponent.Count);
			}
			for (int i = 0; i < _listComponent.Count; i++)
			{
				float num = Mathf.Clamp(Mathf.Abs(x - (float)(CELL_WIDTH * i)), 0f, CELL_WIDTH);
				float rate = Mathf.Lerp(1f, 0.9f, num / (float)CELL_WIDTH);
				_listComponent.get_Item(i).RefreshSize(rate);
			}
		}
	}

	private void UpdateUI(List<CompChapter> listChapter)
	{
		if (listChapter != null)
		{
			for (int i = 0; i < listChapter.Count; i++)
			{
				CreateComponent(listChapter.get_Item(i));
			}
			uiGrid.Reposition();
		}
	}

	private void CreateComponent(CompChapter chapterData)
	{
		if (!chapterData.Valid())
		{
			return;
		}
		UIComponent_chapterChoose uIComponent = GLMisc.GetUIComponent<UIComponent_chapterChoose>(Name_UIComponent.UIComponent_chapterChoose, uiTrans_addTo);
		if (uIComponent == null)
		{
			return;
		}
		uIComponent.gameObject.name = Name_UIComponent.UIComponent_chapterChoose + "_" + _listComponent.Count + "(" + chapterData.Chapter.ID + ")";
		uIComponent.Init(chapterData);
		if (!GLMisc.CheckChapterLock(chapterData.Chapter))
		{
			if (GLMisc.CheckChapterLockPlay(chapterData.Chapter.ID))
			{
				uIComponent.RefreshLockState(isLock: false, prepare: false, chapterData.Chapter);
			}
			else
			{
				uIComponent.RefreshLockState(isLock: false, prepare: true, chapterData.Chapter);
			}
		}
		else
		{
			uIComponent.RefreshLockState(isLock: true, prepare: false, chapterData.Chapter);
		}
		_listComponent.Add(uIComponent);
	}

	private int GetCurrentIndex()
	{
		int result = 0;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (_chapterId == _listComponent.get_Item(i).CompChapter.Chapter.chapterId)
			{
				result = i;
				break;
			}
		}
		return result;
	}
}
