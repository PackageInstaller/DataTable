using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_AwakenDetail : UIBase
{
	public UILabel[] labels_skillLevel = new UILabel[5];

	public UILayoutTable uILayoutTable;

	public Transform trans_skillEffectItem;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_UIPop_AwakenDetail_InitPanel>(InitPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_UIPop_AwakenDetail_InitPanel>(InitPanel);
	}

	private void InitPanel(Buddy in_buddy)
	{
		if (in_buddy == null)
		{
			return;
		}
		int awaken = in_buddy.Awaken;
		List<GameData_CharacterAwaken> characterAwakenDataList = DataMisc.GetCharacterAwakenDataList(in_buddy.ID);
		int[] array = new int[5];
		int[] array2 = new int[5];
		List<GameData_CharacterAwaken> list = new List<GameData_CharacterAwaken>();
		for (int i = 0; i < characterAwakenDataList.Count; i++)
		{
			bool flag = characterAwakenDataList.get_Item(i).level <= awaken;
			if (characterAwakenDataList.get_Item(i).skillType == 1)
			{
				array[0]++;
				if (flag)
				{
					array2[0]++;
				}
			}
			else if (characterAwakenDataList.get_Item(i).skillType == 2)
			{
				array[1]++;
				if (flag)
				{
					array2[1]++;
				}
			}
			else if (characterAwakenDataList.get_Item(i).skillType == 3)
			{
				array[2]++;
				if (flag)
				{
					array2[2]++;
				}
			}
			else if (characterAwakenDataList.get_Item(i).skillType == 4)
			{
				array[3]++;
				if (flag)
				{
					array2[3]++;
				}
			}
			else if (characterAwakenDataList.get_Item(i).skillType == 5)
			{
				array[4]++;
				if (flag)
				{
					array2[4]++;
				}
			}
			else if (characterAwakenDataList.get_Item(i).skillType == 6)
			{
				list.Add(characterAwakenDataList.get_Item(i));
			}
		}
		RefreshSkilLevel(array, array2);
		RefreshSkillEffect(list, awaken);
	}

	private void RefreshSkilLevel(int[] levelList, int[] activeList)
	{
		for (int i = 0; i < labels_skillLevel.Length; i++)
		{
			if (i < levelList.Length && i < activeList.Length)
			{
				int num = activeList[i];
				int num2 = levelList[i];
				if (num >= num2)
				{
					GLMisc.SetText(labels_skillLevel[i], $"[ff8560]+{activeList[i]}/{levelList[i]}[-]");
				}
				else
				{
					GLMisc.SetText(labels_skillLevel[i], $"+{activeList[i]}/{levelList[i]}");
				}
			}
		}
	}

	private void RefreshSkillEffect(List<GameData_CharacterAwaken> effectList, int awakenLevel)
	{
		GLMisc.HideAllChild(uILayoutTable.transform);
		for (int i = 0; i < effectList.Count; i++)
		{
			UINode_SkillEffectItem component = GLMisc.GetChildWithClone(uILayoutTable.transform, i.ToString(), trans_skillEffectItem).GetComponent<UINode_SkillEffectItem>();
			if (component != null)
			{
				component.RefreshData(effectList.get_Item(i), awakenLevel);
			}
		}
		uILayoutTable.Reposition();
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
}
