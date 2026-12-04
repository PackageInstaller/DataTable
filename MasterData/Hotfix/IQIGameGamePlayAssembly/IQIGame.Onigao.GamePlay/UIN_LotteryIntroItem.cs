using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LotteryIntroItem : UIBaseNode
{
	protected class UIB_UIN_LotteryIntroItem
	{
		public ExImage imgQuality { get; protected set; }

		public ExImage icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imgQuality", out var value);
			imgQuality = value;
			__binding.TryGetVariableValue<ExImage>("icon", out var value2);
			icon = value2;
		}
	}

	protected UIB_UIN_LotteryIntroItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LotteryIntroItem();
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

	public void Show(CfgLotteryCard cfgCard)
	{
		string text = null;
		int num = 0;
		if (cfgCard.HeroId != 0)
		{
			CfgHero cfgHero = TableCenter.hero.Get(cfgCard.HeroId);
			_ = TableCenter.soul.Get(cfgHero.SoulId).Name;
			num = cfgHero.GetDefaultBigStar();
			int skinIdByGender = Singleton<SkinModule>.Instance.GetSkinIdByGender(cfgHero.DefaultSkin);
			text = TableCenter.skin.Get(skinIdByGender).HeadIcon_fullPath;
		}
		else
		{
			CfgItem cfgItem = TableCenter.item.Get(cfgCard.ItemId);
			_ = cfgItem.Name;
			num = cfgItem.Quality;
			text = cfgItem.Icon_fullPath;
		}
		SetImageSprite(ui.icon, text);
		SetImageSprite(ui.imgQuality, APIUILotteryTips.GetItemQualityBg(num, cfgCard.HeroId != 0));
	}
}
