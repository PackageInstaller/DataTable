using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[RequireComponent(typeof(ExButton))]
public class HeroPreviewJumpMono : MonoBehaviour
{
	public int heroCid;

	private ExButton _button;

	private void Awake()
	{
		_button = GetComponent<ExButton>();
		_button.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		if (GameDataCenter.PlayerData.hero.FindHeroDataByCid(heroCid, out var heroData))
		{
			UD_HeroInfo data = UD_HeroInfo.NewFromPool().Sync(heroData, isShowList: false);
			ManagerCenter.UI.ShowWindow<UIHeroInfo>(data);
		}
		else
		{
			LogGame.LogError($"抽奖组件配置错误：heroCid: {heroCid}对应的HeroData不存在。");
		}
	}
}
