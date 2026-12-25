using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpBannedBannerUIController : UIControllerBase
{
	private GameObjectPool<PeakArenaPlusBpBannedCharUIController> m_bannerCharPool = new GameObjectPool<PeakArenaPlusBpBannedCharUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bannerCtrl;

	[AutoBind("./TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bannedBannerTitle;

	[AutoBind("./CharacterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bannerCharRoot;

	[AutoBind("./CharacterGroup/BanCharacterUIPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_bannerCharProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bannerCharPool.Setup(m_bannerCharProto, m_bannerCharRoot);
	}

	public void ShowBanner(PeakArenaPlayerType p1, List<int> p2)
	{
		m_bannedBannerTitle.SetTextSafely((p1 == PeakArenaPlayerType.Blue) ? StringTableId.StringTableId_PeakArenaPlusBanTip1.GetString() : StringTableId.StringTableId_PeakArenaPlusBanTip2.GetString());
		m_bannerCharPool.Deactive();
		foreach (int item in p2)
		{
			m_bannerCharPool.Allocate().FillInfo(item);
		}
		m_bannerCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				Singleton<TimerManager>.Instance.Start(1f, () =>
				{
					m_bannerCtrl.SetToUIStateExtra("Close");
				});
			}
		});
	}
}
