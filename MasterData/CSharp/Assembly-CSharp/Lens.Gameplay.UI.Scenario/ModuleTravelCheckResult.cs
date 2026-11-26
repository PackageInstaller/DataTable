using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleTravelCheckResult : UIModule
{
	protected const string TXT_VALUE = "txt_value";

	protected const string IMG_VALUE = "img_value";

	protected const string TXT_RESULT = "txt_result";

	protected const string IMG_RESULT = "img_result";

	protected LTextMeshProUGUIBinderWrap<string> m_txtValue;

	protected LImageBinderWrap<string> m_imgValue;

	protected LTextMeshProUGUIBinderWrap<string> m_txtResult;

	protected LImageBinderWrap<string> m_imgResult;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	private string pathDiceImg = "UI/Page/Scenario/tex_cul101010_travel_dec_dot_{0}.png";

	private string pathResultSuccess = "UI/Page/Scenario/tex_cul101010_travel_bg_10.png";

	private string pathResultFailed = "UI/Page/Scenario/tex_cul101010_travel_bg_09.png";

	private string anim_in = "anim_scenario_travel_panel_result_in";

	private string anim_loop = "anim_scenario_travel_panel_result_loop";

	private string anim_out = "anim_scenario_travel_panel_result_out";

	private string anim_success = "anim_scenario_travel_panel_result_success";

	private string anim_failure = "anim_scenario_travel_panel_result_failure";

	protected bool isShowing;

	protected int cachePoint;

	private TimerComponent timer;

	private int currentOptionID;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_txtValue = new LTextMeshProUGUIBinderWrap<string>("txt_value", bind);
		m_imgValue = new LImageBinderWrap<string>("img_value", bind);
		m_txtResult = new LTextMeshProUGUIBinderWrap<string>("txt_result", bind);
		m_imgResult = new LImageBinderWrap<string>("img_result", bind);
	}

	public override void Created()
	{
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTravelEvent, OnTravelEvent);
		timer = AddComponent<TimerComponent>();
	}

	public override void Destroy()
	{
		base.Destroy();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTravelEvent, OnTravelEvent);
	}

	public void SetOptionID(int optionID)
	{
		currentOptionID = optionID;
		cachePoint = GetCheckNeed(optionID);
	}

	public virtual void FadeIn()
	{
		m_anim.PlayQueued(anim_in, QueueMode.PlayNow);
		m_anim.PlayQueued(anim_loop, QueueMode.CompleteOthers);
		AudioManager.Play("Play_SFX_System_UI_Cul_101010_Journey_Difficulty_Check");
		isShowing = true;
		UpdateDifficultyTip();
	}

	public virtual void FadeOut()
	{
		if (isShowing)
		{
			PlayAnimation(anim_out);
		}
		isShowing = false;
	}

	protected virtual void UpdateDifficultyTip(int roll = -1)
	{
		m_txtValue.Value = cachePoint.ToString();
	}

	protected virtual void SetDiceImg(int roll)
	{
		m_imgValue.Value = string.Format(pathDiceImg, roll.ToString());
	}

	protected virtual void SetResultImg(bool success)
	{
		if (success)
		{
			m_imgResult.Value = pathResultSuccess;
		}
		else
		{
			m_imgResult.Value = pathResultFailed;
		}
	}

	private void OnTravelEvent(EScenarioEvent id, VarList args)
	{
		if (!args.GetBool(1) || !(args.GetObject(0) is SCActivityGrowUpEventSelectRsp sCActivityGrowUpEventSelectRsp) || sCActivityGrowUpEventSelectRsp.optionalId != currentOptionID || sCActivityGrowUpEventSelectRsp.checkResult == null)
		{
			return;
		}
		UpdateDifficultyTip(isShowing ? sCActivityGrowUpEventSelectRsp.checkResult.roll : (-1));
		if (!isShowing)
		{
			return;
		}
		SetDiceImg(sCActivityGrowUpEventSelectRsp.checkResult.roll);
		SetResultImg(sCActivityGrowUpEventSelectRsp.checkResult.success);
		m_txtResult.Value = TDWordsTable.Get(sCActivityGrowUpEventSelectRsp.checkResult.success ? "ui_success" : "ui_fail");
		string animationName = (sCActivityGrowUpEventSelectRsp.checkResult.success ? anim_success : anim_failure);
		string sfxName = (sCActivityGrowUpEventSelectRsp.checkResult.success ? "Play_SFX_System_UI_Cul_101010_Training_Adventure_Success" : "Play_SFX_System_UI_Cul_101010_Training_Adventure_Fail");
		PlayAnimation(animationName);
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
		{
			timer.AddTimerOnce((float t) =>
			{
				AudioManager.Play(sfxName);
			}, 1f);
		}
		else
		{
			AudioManager.Play(sfxName);
		}
	}

	private int GetCheckNeed(int optionID)
	{
		TDGameEventsCulEventoption data = TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetData(optionID);
		if (data == null)
		{
			return 0;
		}
		int checkDifficulty = data.checkDifficulty;
		AzurWorld.scenarioManager.RuntimeData.attributeValue.TryGetValue(data.checkType, out var value);
		checkDifficulty -= AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(value).aCBonus;
		foreach (int statusBuff in AzurWorld.scenarioManager.RuntimeData.statusBuffList)
		{
			TDGameEventsCulStatus data2 = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(statusBuff);
			if (!(data2 != null))
			{
				continue;
			}
			AzurWorld.scenarioManager.RuntimeData.TryGetGrowUpStatus(statusBuff, out var growUpStatus);
			int count = growUpStatus?.curCount ?? 0;
			int num = 0;
			foreach (int item in data2.effect)
			{
				num += AzurWorld.scenarioManager.EffectExcuter.GetDiceValue(item, count);
			}
			if (num > 0)
			{
				checkDifficulty -= num;
			}
		}
		return checkDifficulty;
	}
}
