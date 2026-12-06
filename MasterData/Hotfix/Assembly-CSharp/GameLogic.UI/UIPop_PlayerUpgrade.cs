using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_PlayerUpgrade : UIBase
{
	public UILabel uiLabel_level;

	public UILabel uiLabel_Gain;

	public UILabel uiLabel_Max;

	public DEffect_Letter de_letterLevel;

	public DEffect_Letter de_letterGain;

	public DEffect_Letter de_letterMax;

	public GameObject uiObj_btnClose;

	private int _gain;

	private int _max;

	private int _oriLevel;

	private int _currentLevel;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PopPlayerUpdate_PlayUpgrade>(CallBack_SetAction);
		GLMisc.SetActive(uiObj_btnClose, in_enable: false);
	}

	public override void RequestData()
	{
		base.RequestData();
		uiLabel_Gain.text = "0";
		uiLabel_Max.text = "0";
	}

	public override void ShowUIContent()
	{
		base.ShowUIContent();
		PlayOpenTween();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PopPlayerUpdate_PlayUpgrade>(CallBack_SetAction);
	}

	public void CB_Close()
	{
		closeMe();
	}

	private void CallBack_SetAction(int ori, int current, int stamina, int max)
	{
		_oriLevel = ori;
		_currentLevel = current;
		_gain = stamina;
		_max = max;
		uiLabel_level.text = Singleton<PlayerManager>.Get().Master.OriLevel.ToString();
		SSReport.player_upgrade_level(_currentLevel);
		PlayOpenTween();
	}

	private void PlayOpenTween()
	{
		de_letterLevel.Begin(_oriLevel, _currentLevel, 0.2f, 0.1f, null, null, () =>
		{
			de_letterGain.Begin(0f, _gain, 0.6f, 0.01f, null, null, () =>
			{
				de_letterMax.Begin(0f, _max, 0.6f, 0.01f, null, null, () =>
				{
					DelayInvoke(1f, null, () =>
					{
						GLMisc.SetActive(uiObj_btnClose, in_enable: true);
					});
				});
			});
		});
	}
}
