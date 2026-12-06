using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_SingleTeamSmall : MonoBehaviour
{
	public UIComponent_buddy[] arrCom_buddyAdjust = new UIComponent_buddy[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_empty = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_replace = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_forbid = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_buddy = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_assign = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_adapted = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public Animation[] arrAnim_adapted = new Animation[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_fireWeak = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_thunderWeak = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_iceWeak = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_windWeak = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_fireWeakIcon = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_thunderWeakIcon = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_iceWeakIcon = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public GameObject[] arrObj_windWeakIcon = new GameObject[TeamSystem.TEAM_COUNT_MAX];

	public void RefreshTeamMate(int index, CompTeammateData data, bool adapted)
	{
		adapted = false;
		if (index >= arrCom_buddyAdjust.Length)
		{
			return;
		}
		if (data.Valid())
		{
			if (data.state == TeammateState.Special || data.state == TeammateState.Static)
			{
				GLMisc.SetActive(arrObj_assign[index], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(arrObj_assign[index], in_enable: false);
			}
			arrCom_buddyAdjust[index].RefreshData(data.buddy, (UIComponent_buddy com) =>
			{
				if (data.state == TeammateState.Special || data.state == TeammateState.Static)
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
					{
						"UI_Team_CantRemoveAssign",
						string.Empty
					});
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_Team_ClickBuddyStanding>()?.Invoke(com.ID);
				}
			}, (UIComponent_buddy com) =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_ClickBuddyLongPress>()?.Invoke(com.ID);
			}, once: true, !GLMisc.GetActive(arrObj_assign[index]));
			arrCom_buddyAdjust[index].RefreshSelect(select: false, hightLight: false);
			GLMisc.SetActive(arrObj_buddy[index], in_enable: true);
			GLMisc.SetActive(arrObj_empty[index], in_enable: false);
			GLMisc.SetActive(arrObj_forbid[index], in_enable: false);
			if (adapted)
			{
				int num = data.buddy.ElementType.ToInt();
				GLMisc.SetActive(arrObj_fireWeak[index], num == 1);
				GLMisc.SetActive(arrObj_thunderWeak[index], num == 2);
				GLMisc.SetActive(arrObj_iceWeak[index], num == 3);
				GLMisc.SetActive(arrObj_windWeak[index], num == 4);
				GLMisc.SetActive(arrObj_fireWeakIcon[index], num == 1);
				GLMisc.SetActive(arrObj_thunderWeakIcon[index], num == 2);
				GLMisc.SetActive(arrObj_iceWeakIcon[index], num == 3);
				GLMisc.SetActive(arrObj_windWeakIcon[index], num == 4);
				GLMisc.SetActive(arrObj_adapted[index], in_enable: true);
				GLMisc.SetActive(arrCom_buddyAdjust[index].uiSprite_element.gameObject, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(arrObj_adapted[index], in_enable: false);
				GLMisc.SetActive(arrCom_buddyAdjust[index].uiSprite_element.gameObject, in_enable: true);
			}
		}
		else
		{
			if (data.state == TeammateState.Lock)
			{
				GLMisc.SetActive(arrObj_buddy[index], in_enable: false);
				GLMisc.SetActive(arrObj_empty[index], in_enable: false);
				GLMisc.SetActive(arrObj_forbid[index], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(arrObj_buddy[index], in_enable: false);
				GLMisc.SetActive(arrObj_empty[index], in_enable: true);
				GLMisc.SetActive(arrObj_forbid[index], in_enable: false);
			}
			GLMisc.SetActive(arrObj_adapted[index], in_enable: false);
		}
		for (int num2 = 0; num2 < arrAnim_adapted.Length; num2++)
		{
			if (GLMisc.GetActive(arrObj_adapted[num2]))
			{
				arrAnim_adapted[num2].Rewind();
				arrAnim_adapted[num2].Play();
			}
			else
			{
				arrAnim_adapted[num2].Stop();
			}
		}
	}

	public void ShowReplace(bool enabled)
	{
		for (int i = 0; i < arrObj_replace.Length; i++)
		{
			GLMisc.SetActive(arrObj_replace[i], enabled);
		}
	}

	public void SwipeTeam(ESwipeDir dir)
	{
		Singleton<SignalManager>.Get().Find<Signal_UI__SwipeTeam>()?.Invoke(dir);
	}
}
