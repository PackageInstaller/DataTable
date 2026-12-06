using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UINode_BountyEvent : MonoBehaviour
{
	public UIWidget uIWidget;

	public GameObject uiObj_locked;

	public GameObject uiObj_unlcok;

	public Transform trans_grade;

	public UILabel label_grade;

	public UI2DSprite sprite_icon;

	public UI2DSprite sprite_item;

	public UILabel label_name;

	private Action _clickAction;

	private Action _refreshAction;

	public void Init(ProtoData_BountyEvent bountyEvent, Action clickAction, Action refreshAction)
	{
		if (bountyEvent != null)
		{
			_clickAction = clickAction;
			_refreshAction = refreshAction;
			RefreshGrade(bountyEvent.grade);
			GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(bountyEvent.wantedId);
			if (data != null)
			{
				GLMisc.SetText(label_name, data.Name);
				GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().BountyEvent.GetSprite(data.BigIcon));
				RefreshItemIcon(data.OutputType, data.Icon);
			}
		}
	}

	public void RefreshLock(bool isLock)
	{
		GLMisc.SetActive(uiObj_unlcok, !isLock);
		GLMisc.SetActive(uiObj_locked, isLock);
	}

	public void PlayAnim()
	{
		GLMisc.PlayAnimation(transform, "UI_BountyEvent_DungeonList_Open");
	}

	public void PlayLoopAnim()
	{
		GLMisc.PlayAnimation(trans_grade, "UI_BountyEvent_DungeonList_Loop");
	}

	public void ShowContent(bool show)
	{
		uIWidget.alpha = (show ? 1 : 0);
	}

	private void RefreshGrade(int grade)
	{
		switch (grade)
		{
		case 2:
			GLMisc.SetText(label_grade, "S");
			GLMisc.SetColor(label_grade, CommonColor.C_Card_SSR);
			break;
		case 1:
			GLMisc.SetText(label_grade, "A");
			GLMisc.SetColor(label_grade, CommonColor.C_Card_SR);
			break;
		default:
			GLMisc.SetText(label_grade, "B");
			GLMisc.SetColor(label_grade, CommonColor.C_Card_R);
			break;
		}
	}

	private void RefreshItemIcon(int type, string iconName)
	{
		GLMisc.SetUI2DSprite_Item(sprite_item, iconName);
	}

	public void CB_Click()
	{
		_clickAction?.Invoke();
	}

	public void CB_Refresh()
	{
		_refreshAction?.Invoke();
	}
}
