using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactNewQuestUIController : UIControllerBase
{
	public CommonUIStateController tmpUIState;

	public CommonUIStateController m_nextState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/Group/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./Detail/Group/WeaponItem/DetailGroup/WeaponImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_weaponCtrl;

	[AutoBind("./Detail/Group/WeaponItem/DetailGroup/WeaponImage/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/Group/WeaponItem/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./Detail/Group/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText1;

	public bool IsShowUIAniEnd { get; private set; }

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1, int p2)
	{
		if (!(GameStaticVar.gamePlayer._0024snD(p1) is StaticActor staticActor))
		{
			return;
		}
		staticActor._0024vOd();
		IsShowUIAniEnd = false;
		tmpUIState = null;
		m_nextState = null;
		UIUtility.SetHeadIcon(m_heroImage, p1);
		WeaponInfo weaponInfo = staticActor._0024JNd();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = weaponInfo.Config.GradeInfos.get_Item(4);
		m_titleText1.text = ConfigDataUtils._0024Shb(configDataWeaponGradeInfo.NameStrKey);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
		m_weaponCtrl.SetToUIStateExtra((weaponInfo.Grade == 4) ? "Normal" : "Gray");
		RepeatedField<int> achievements = staticActor._0024wmd().Achievements;
		int num = achievements.FindIndex((int num3) => p2 == num3);
		for (int num2 = 0; num2 < 7; num2++)
		{
			CommonUIStateController component = m_itemGroup.transform.Find("Item" + (num2 + 1)).GetComponent<CommonUIStateController>();
			if (!(component != null))
			{
				continue;
			}
			if (num2 < achievements.Count)
			{
				ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(achievements.get_Item(num2));
				DestinyUIUtility.IsAchComplete(configDataCharacterAchievementInfo, staticActor);
				if (!(staticActor._0024mLd(achievements.get_Item(num2)) is LBStaticActorProcessingAchievement))
				{
					component.SetToUIStateExtra("Gray", p2: true);
				}
				else if (p2 == configDataCharacterAchievementInfo.ID)
				{
					tmpUIState = component;
					Singleton<TimerManager>.Instance.Start(1.6f, ActionTimeUp);
					component.SetToUIStateExtra("Light", p2: true);
				}
				else if (num2 < num)
				{
					component.SetToUIStateExtra("Normal", p2: true);
				}
				else if (num2 == num + 1)
				{
					component.SetToUIStateExtra("Gray", p2: true);
					m_nextState = component;
				}
				else
				{
					component.SetToUIStateExtra("Gray", p2: true);
				}
			}
			else
			{
				component.SetActiveSafely(p2: false);
			}
		}
	}

	private void ActionTimeUp()
	{
		if (tmpUIState != null)
		{
			tmpUIState.SetToUIStateExtra("LightAni", p2: false, p3: true, (bool p1) =>
			{
				ActionTimeUp2();
			});
		}
		IsShowUIAniEnd = true;
	}

	private void ActionTimeUp2()
	{
		if (m_nextState != null)
		{
			m_nextState.SetToUIStateExtra("Light");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
