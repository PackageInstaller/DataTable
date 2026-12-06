using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class Component_TopItem : MonoBehaviour
{
	private enum TopItem_Type
	{
		MonthCard,
		NewPlayer
	}

	private static readonly string TEXTURE_PATH = "Shop";

	[Header("总控制器")]
	public UIController uIController;

	public UITexture texture_bg;

	[Header("月卡")]
	public UILabel label_monthCard_price;

	public UILabel label_monthCard_total;

	public UILabel label_monthCard_extra;

	public UILabel label_monthCard_immediate;

	public UILabel label_monthCard_daily;

	public GameObject uiObj_monthCard_active;

	public UILabel label_monthCard_remainTime;

	public GameObject uiObj_monthCard_inactive;

	[Header("新手礼包")]
	public UILabel label_newPlayer_price;

	public UI2DSprite sprite_newPlayer_icon;

	public UILabel label_newPlayer_num;

	private TopItem_Type _type;

	public void RefreshMonthCard()
	{
		_type = TopItem_Type.MonthCard;
		uIController.Switch((int)_type);
		GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture("bannerMonthCard", TEXTURE_PATH));
		if (Singleton<SignRewardManager>.Get().MonthlyCardActive)
		{
			GLMisc.SetActive(uiObj_monthCard_active, in_enable: true);
			GLMisc.SetActive(uiObj_monthCard_inactive, in_enable: false);
			long monthlyCardUntil = Singleton<SignRewardManager>.Get().MonthlyCardUntil;
			GLMisc.SetText(label_monthCard_remainTime, "剩余:" + GLMisc.GetRemainDay(monthlyCardUntil));
		}
		else
		{
			GLMisc.SetActive(uiObj_monthCard_active, in_enable: false);
			GLMisc.SetActive(uiObj_monthCard_inactive, in_enable: true);
		}
	}

	public void RefreshNewPlayer()
	{
		_type = TopItem_Type.NewPlayer;
		uIController.Switch((int)_type);
		GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture("bannerNewPlayer", TEXTURE_PATH));
	}
}
