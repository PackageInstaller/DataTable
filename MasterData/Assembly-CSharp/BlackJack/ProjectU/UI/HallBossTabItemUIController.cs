using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallBossTabItemUIController : UIControllerBase
{
	private int m_bossChallengeId;

	private Action<int> EventOnClick;

	[AutoBind("./NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText1;

	[AutoBind("./NameGroup/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText2;

	[AutoBind("./Score/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_highestScoreText;

	[AutoBind("./Lock/LockGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockStateCtrl;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./NameGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_actorSignImage;

	[AutoBind("./PropertyState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propertyStateCtrl;

	public void Init(Action<int> p1)
	{
		EventOnClick = p1;
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateSelectState(int p1)
	{
		m_selectStateCtrl.SetToUIStateExtra((m_bossChallengeId == p1) ? "Select" : "Unselect");
	}

	public void UpdateItem(SouShenBossChallengeInfo p1)
	{
		ConfigDataSouShenBossChallengeInfo bossChallengeInfoConf = p1.BossChallengeInfoConf;
		m_bossChallengeId = bossChallengeInfoConf.ID;
		bool unlocked = p1.Unlocked;
		m_lockStateCtrl.SetToUIStateExtra(unlocked ? "Normal" : "Lock");
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(bossChallengeInfoConf.ShowBossId);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
		string text = configDataCharacterInfo.Name;
		m_nameText1.text = text.Substring(0, 1);
		m_nameText2.text = text.Substring(1);
		m_image.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
		CharacterUIUtility.ShowSign(configDataCharacterInfo.ActorSign, m_propertyStateCtrl);
		m_actorSignImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath);
		m_highestScoreText.text = SoulAbyssUtility.GetFormatDamageNum(p1.DamageMax);
		if (!unlocked)
		{
			m_lockText.text = bossChallengeInfoConf.UnlockTip;
		}
	}

	private void OnButtonClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_bossChallengeId);
		}
	}
}
