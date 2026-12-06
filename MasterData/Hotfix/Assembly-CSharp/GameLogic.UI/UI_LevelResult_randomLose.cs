using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.WorldModule;
using UnityEngine;

namespace GameLogic.UI;

public class UI_LevelResult_randomLose : MonoBehaviour
{
	public UILabel uiLabel_comboNum;

	public UILabel uiLabel_timeNum;

	public UILabel uiLabel_hitNum;

	public GameObject uiObj_retryBtn;

	public UIWidget uiWidget_BG;

	public UIWidget uiWidget_combo;

	public UIWidget uiWidget_time;

	public UIWidget uiWidget_hit;

	public TweenAlpha tweenAlpha_BG;

	public TweenAlpha tweenAlpha_combo;

	public TweenPosition tweenPos_combo;

	public TweenAlpha tweenAlpha_time;

	public TweenPosition tweenPos_time;

	public TweenAlpha tweenAlpha_hit;

	public TweenPosition tweenPos_hit;

	private void OnEnable()
	{
		uiWidget_BG.alpha = 0f;
		uiWidget_combo.alpha = 0f;
		uiWidget_time.alpha = 0f;
		uiWidget_hit.alpha = 0f;
	}

	public void CB_again()
	{
		MonoSingleton<DungeonSwitchMgr>.Get().LevelAgain();
	}

	public void CB_quit()
	{
		MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
	}

	public void RefreshData(DungeonContext in_context)
	{
		uiLabel_comboNum.text = "0";
		uiLabel_timeNum.text = "0";
		uiLabel_hitNum.text = "0";
		tweenAlpha_BG.ResetToBeginning();
		tweenAlpha_BG.PlayForward();
		tweenAlpha_BG.SetOnFinished(() =>
		{
			setScoreShow(in_context);
		});
		uiObj_retryBtn.SetActive(value: true);
	}

	private void setScoreShow(DungeonContext in_context)
	{
		if (Singleton<DataHub>.Get().GetData<GameData_Dungeon>(in_context.DungeonId) == null)
		{
			return;
		}
		int combo = in_context.MasterCombo;
		int time = in_context.DungeonPassTime;
		int hit = in_context.MasterBeHit;
		string str = "{0}";
		IncreaseNumber icrNum = uiLabel_hitNum.gameObject.SafeAddComponent<IncreaseNumber>();
		if (icrNum != null)
		{
			tweenAlpha_hit.ResetToBeginning();
			tweenAlpha_hit.PlayForward();
			tweenPos_hit.ResetToBeginning();
			tweenPos_hit.PlayForward();
			tweenAlpha_hit.SetOnFinished(() =>
			{
				icrNum.SetNumber(uiLabel_hitNum, str, 0L, hit);
			});
		}
		str = "{0}";
		icrNum = uiLabel_timeNum.gameObject.SafeAddComponent<IncreaseNumber>();
		if (icrNum != null)
		{
			tweenAlpha_time.ResetToBeginning();
			tweenAlpha_time.PlayForward();
			tweenPos_time.ResetToBeginning();
			tweenPos_time.PlayForward();
			tweenAlpha_time.SetOnFinished(() =>
			{
				icrNum.SetTime(uiLabel_timeNum, str, 0, time);
			});
		}
		str = "{0}";
		icrNum = uiLabel_comboNum.gameObject.SafeAddComponent<IncreaseNumber>();
		if (icrNum != null)
		{
			tweenAlpha_combo.ResetToBeginning();
			tweenAlpha_combo.PlayForward();
			tweenPos_combo.ResetToBeginning();
			tweenPos_combo.PlayForward();
			tweenAlpha_combo.SetOnFinished(() =>
			{
				icrNum.SetNumber(uiLabel_comboNum, str, 0L, combo);
			});
		}
	}
}
