using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_CatalogAwaken : UIBase
{
	public Transform trans_awakenNodeList;

	public Transform trans_awakenNodeItem;

	public UIGrid grid_awakenNode;

	public UIPanel panel_awakenNode;

	public TweenPosition tween_awekenNode;

	public UIScrollView scrollView_awakenNode;

	public UILabel uilabel_name;

	public UILabel uilabel_des;

	private float GRID_START_X = 90f;

	private Buddy _curBuddy;

	private List<GameData_CharacterAwaken> awakenList;

	private int _currSelectIndex;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CatalogAwake_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UIPop_CatalogAwakenTitle", PrefabName);
	}

	protected override void showEndProcess(bool withAnim, Action finish)
	{
		base.showEndProcess(withAnim, finish);
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_ShowCharacterMiddle>()?.Invoke(isMiddle: false);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CatalogAwake_RefreshData>(CallBack_RefreshData);
		if (MonoSingleton<UI_CatalogCharacter>.Valid())
		{
			MonoSingleton<UI_CatalogCharacter>.Get().BackRefreshUI();
		}
	}

	private void CallBack_RefreshData(Buddy buddy)
	{
		if (buddy != null)
		{
			_curBuddy = buddy;
			InitParams();
			InitPanel();
		}
	}

	private void InitParams()
	{
		GRID_START_X = trans_awakenNodeList.localPosition.x;
		scrollView_awakenNode.onDragFinished = OnScrollViewDragFinish;
	}

	public void InitPanel()
	{
		if (_curBuddy == null)
		{
			closeMe();
		}
		else
		{
			RefreshList();
		}
	}

	public void RefreshList()
	{
		int in_buddyId = 0;
		if (_curBuddy != null)
		{
			in_buddyId = ((_curBuddy.Data.opposed <= 0) ? _curBuddy.ID : _curBuddy.Data.opposed);
		}
		awakenList = DataMisc.GetCharacterAwakenDataList(in_buddyId);
		GLMisc.HideAllChild(trans_awakenNodeList);
		for (int i = 0; i < awakenList.Count; i++)
		{
			GameData_CharacterAwaken gameData_CharacterAwaken = awakenList.get_Item(i);
			Transform childWithClone = GLMisc.GetChildWithClone(trans_awakenNodeList, i.ToString(), trans_awakenNodeItem);
			if (childWithClone != null && gameData_CharacterAwaken != null)
			{
				Transform child = GLMisc.GetChild(childWithClone, "Click");
				Transform child2;
				if (_curBuddy.Awaken < gameData_CharacterAwaken.level)
				{
					child2 = GLMisc.GetChild(child, "Content/Inactive", isActive: true);
					GLMisc.SetActive(child, "Content/Active", in_enable: false);
					GLMisc.SetSpriteGray(GLMisc.GetChild(child2, "spriteCircle").gameObject, in_gray: true);
					GLMisc.SetSpriteGray(GLMisc.GetChild(child2, "spriteLozenge").gameObject, in_gray: true);
				}
				else
				{
					child2 = GLMisc.GetChild(child, "Content/Active", isActive: true);
					GLMisc.SetActive(child, "Content/Inactive", in_enable: false);
				}
				if (gameData_CharacterAwaken.stageType == 1)
				{
					GLMisc.SetActive(child2, "spriteCircle", in_enable: false);
					GLMisc.SetActive(child2, "spriteLozenge", in_enable: true);
					GLMisc.SetUI2DSprite(child2.Find("spriteLozenge").GetComponent<UI2DSprite>(), MonoSingleton<UIAtlasMgr>.Get().AwakenIcon.GetSprite(_curBuddy.BindChar.Data.icon));
				}
				else
				{
					GLMisc.SetActive(child2, "spriteCircle", in_enable: true);
					GLMisc.SetActive(child2, "spriteLozenge", in_enable: false);
				}
				int i2 = i;
				GLMisc.AddButtonListener(child, () =>
				{
					ClickAwakenNodeItem(i2);
				});
			}
		}
		grid_awakenNode.Reposition();
		_currSelectIndex = GetDefaultSelectIndex();
		ScrollToIndex();
		RefreshAwakenStageData();
	}

	private int GetDefaultSelectIndex()
	{
		if (_curBuddy.Awaken > awakenList.Count - 1)
		{
			return awakenList.Count - 1;
		}
		return _curBuddy.Awaken;
	}

	private void ClickAwakenNodeItem(int index)
	{
		_currSelectIndex = index;
		ScrollToIndex();
		RefreshAwakenStageData();
	}

	private void ScrollToIndex()
	{
		float x = GRID_START_X - (float)_currSelectIndex * grid_awakenNode.cellWidth + panel_awakenNode.clipOffset.x;
		TweenPosition.Begin(pos: new Vector3(x, 0f, 0f), go: trans_awakenNodeList.gameObject, duration: tween_awekenNode.duration);
	}

	private void OnScrollViewDragFinish()
	{
		scrollView_awakenNode.DisableSpring();
		float x = trans_awakenNodeList.localPosition.x;
		int num = Mathf.RoundToInt((GRID_START_X + panel_awakenNode.clipOffset.x - x) / grid_awakenNode.cellWidth);
		if (num < 0)
		{
			num = 0;
		}
		if (num > awakenList.Count - 1)
		{
			num = awakenList.Count - 1;
		}
		ClickAwakenNodeItem(num);
	}

	private void RefreshAwakenStageData()
	{
		GameData_CharacterAwaken gameData_CharacterAwaken = awakenList.get_Item(_currSelectIndex);
		if (gameData_CharacterAwaken != null)
		{
			GLMisc.SetText(uilabel_name, gameData_CharacterAwaken.name);
			GLMisc.SetText(uilabel_des, gameData_CharacterAwaken.description);
		}
	}

	public void ClickBtnLeft()
	{
		if (_currSelectIndex > 0)
		{
			_currSelectIndex--;
			ClickAwakenNodeItem(_currSelectIndex);
		}
	}

	public void ClickBtnRight()
	{
		if (_currSelectIndex < awakenList.Count - 1)
		{
			_currSelectIndex++;
			ClickAwakenNodeItem(_currSelectIndex);
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	private void LateUpdate()
	{
		if (_curBuddy != null && awakenList != null)
		{
			CheckGridMove();
		}
	}

	public void CheckGridMove()
	{
		List<Transform> childList = grid_awakenNode.GetChildList();
		float cellWidth = grid_awakenNode.cellWidth;
		float num = scrollView_awakenNode.transform.localPosition.x + grid_awakenNode.transform.localPosition.x;
		for (int i = 0; i < childList.Count; i++)
		{
			Transform transform = childList.get_Item(i);
			GLMisc.SetActive(transform.Find("Select"), i == _currSelectIndex);
			if (awakenList.get_Item(i).stageType == 1)
			{
				float num2 = transform.localPosition.x + num;
				if (num2 <= cellWidth && num2 >= 0f)
				{
					float num3 = (cellWidth - num2) / cellWidth;
					transform.localScale = Vector3.one + new Vector3(0.5f * num3, 0.5f * num3, 1f);
					transform.localPosition = new Vector3(transform.localPosition.x, num3 * 50f, transform.localPosition.z);
				}
				else if (num2 >= 0f - cellWidth && num2 < 0f)
				{
					float num4 = (cellWidth + num2) / cellWidth;
					transform.localScale = Vector3.one + new Vector3(0.5f * num4, 0.5f * num4, 1f);
					transform.localPosition = new Vector3(transform.localPosition.x, num4 * 50f, transform.localPosition.z);
				}
				else
				{
					transform.localScale = Vector3.one;
					transform.localPosition = new Vector3(transform.localPosition.x, 0f, transform.localPosition.z);
				}
			}
			else
			{
				transform.localScale = Vector3.one;
			}
		}
	}
}
