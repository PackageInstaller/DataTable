using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenLoopBattleUIController : UIControllerBase
{
	private CommonSkillDescUIControllder m_skillDescCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/HeroDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_monsterSpine;

	[AutoBind("./Root/RightGroup/UnderGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeButton;

	[AutoBind("./Root/RightGroup/UnderGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fabao1Button;

	[AutoBind("./Root/RightGroup/UnderGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fabao2Button;

	[AutoBind("./Root/ButtonR/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Root/ButtonR/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleCtrl;

	[AutoBind("./Root/ButtonR/BattleButton/Time/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleTimerTxt;

	[AutoBind("./Root/RightGroup/DescribeGroup/TopicText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sceneNameText;

	[AutoBind("./Root/RightGroup/DescribeGroup/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossNameText;

	[AutoBind("./Root/RightGroup/DescribeGroup/NameGroup/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Root/RightGroup/DescribeGroup/ContentGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Root/RightGroup/DescribeGroup/NameGroup/JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_actorSignImg;

	[AutoBind("./Root/RightGroup/DescribeGroup/NameGroup/JobImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobImg;

	[AutoBind("./Root/RightGroup/DescribeGroup/TalentGroup/TalentPassiveSkill", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button1;

	[AutoBind("./Root/RightGroup/DescribeGroup/TalentGroup/SkillContainer/ActiveSkill3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button2;

	[AutoBind("./Root/RightGroup/DescribeGroup/TalentGroup/SkillContainer/ActiveSkill2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button3;

	[AutoBind("./Root/RightGroup/DescribeGroup/TalentGroup/SkillContainer/ActiveSkill1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button4;

	[AutoBind("./SkillDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath));
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
		gameObject.transform.SetParent(m_skillDescDummy.transform, worldPositionStays: false);
		m_skillDescCtrl.SetNeedExcuteEvent(_1: false);
		m_skillDescCtrl.SetActiveSafely(_1: false);
		m_monsterSpine.Init(null);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		bool flag = FengShenGameUtil.IsBattleDay();
		m_battleCtrl.SetToUIStateExtra(flag ? "Normal" : "Lock");
		m_battleButton.interactable = flag;
		if (!flag)
		{
			m_battleTimerTxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FengShenTip5), FengShenGameUtil.GetBattleDayTimer());
		}
		int battleSceneId = FengShenGameUtil.GetBattleSceneId();
		ConfigDataFengShenBattleSceneInfo configDataFengShenBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataFengShenBattleSceneInfo(battleSceneId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
		int num = configDataFengShenBattleSceneInfo?.Monster ?? 0;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		m_bossNameText.text = ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey);
		m_actorSignImg.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(configDataCharacterInfo.ActorSign));
		m_jobImg.sprite = AssetUtility.GetSprite(CommonUtility.GetCareerPath(configDataCharacterInfo.Career));
		m_levelText.text = string.Format(StringTableId.StringTableId_LevelFormat.GetString(), configDataFengShenBattleSceneInfo.MonsterLevel);
		m_descText.text = ConfigDataUtils._0024MGb(configDataFengShenBattleSceneInfo.DescStrKey);
		m_sceneNameText.text = ConfigDataUtils._0024MGb(configDataBattleSceneInfo.SceneNameStrKey);
		UpdateSkillInfo(configDataCharacterInfo);
		UpdateSpine(configDataCharacterInfo);
		UpdateSelectFabaoInfo();
	}

	private void UpdateSpine(ConfigDataCharacterInfo _1)
	{
		if (_1 != null)
		{
			m_monsterSpine.SetActor(_1.CharacterShowId, EFlatActorRootType.FengShen, EFlatActorResourceType.CharacterShow);
			m_monsterSpine.SetNormalColor();
			m_monsterSpine.Stop(0f);
			m_monsterSpine.SetParticleActive(_1: true);
		}
	}

	private void UpdateSkillInfo(ConfigDataCharacterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = ((_1.StarSkillIdList.Count > 0) ? _1.StarSkillIdList.get_Item(0) : 0);
		UpdateSkillIcon(m_button1, num, SBSectMechanismUIUtil.GetSkillType(num));
		Button[] array = new Button[3] { m_button2, m_button3, m_button4 };
		int num2 = 3;
		int num3 = 0;
		foreach (int initSkillId in _1.InitSkillIdList)
		{
			if (num3 >= num2)
			{
				break;
			}
			UpdateSkillIcon(array[num3], initSkillId, SBSectMechanismUIUtil.GetSkillType(initSkillId));
			num3++;
		}
		foreach (int initPassiveSkillId in _1.InitPassiveSkillIdList)
		{
			if (num3 >= num2)
			{
				break;
			}
			UpdateSkillIcon(array[num3], initPassiveSkillId, SBSectMechanismUIUtil.GetSkillType(initPassiveSkillId));
			num3++;
		}
		if (num3 < 3)
		{
			for (int i = num3; i < 3; i++)
			{
				UpdateSkillIcon(array[i], 0, SkillTypeEnum.PassiveSkill);
			}
		}
	}

	private void UpdateSkillIcon(Button _1, int _1, SkillTypeEnum _1)
	{
		string text = ((_1 > 0) ? SBSectMechanismUIUtil.GetSkillIconPath(_1) : string.Empty);
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		if (null != component)
		{
			string text2;
			if (_1 != 0)
			{
				text2 = ((_1 == SkillTypeEnum.PassiveSkill) ? "Passive" : "Skill");
			}
			else
			{
				text2 = "Empty";
			}
			component.SetToUIStateExtra(text2);
		}
		_1.onClick.RemoveAllListeners();
		_1.onClick.AddListener(() =>
		{
			OnSkillItemClick(_1, _1);
		});
		_1.transform.Find("Icon").GetComponent<Image>().sprite = AssetUtility.GetSprite(text);
	}

	private void OnSkillItemClick(int _1, SkillTypeEnum _1)
	{
		if (_1 > 0)
		{
			m_skillDescCtrl.ShowSkillDesc(_1, _1);
		}
	}

	private void UpdateSelectFabaoInfo()
	{
		bool fabaoSkillIconPath = GetFabaoSkillIconPath(0, out var );
		CommonUIStateController component = m_fabao1Button.GetComponent<CommonUIStateController>();
		component.SetToUIStateExtra(fabaoSkillIconPath ? "Normal" : "Add");
		component.transform.Find("IconImage").GetComponent<Image>().sprite = AssetUtility.GetSprite();
		bool fabaoSkillIconPath2 = GetFabaoSkillIconPath(1, out var _2);
		CommonUIStateController component2 = m_fabao2Button.GetComponent<CommonUIStateController>();
		component2.SetToUIStateExtra(fabaoSkillIconPath2 ? "Normal" : "Add");
		component2.transform.Find("IconImage").GetComponent<Image>().sprite = AssetUtility.GetSprite(_2);
	}

	private bool GetFabaoSkillIconPath(int _1, out string _1)
	{
		_1 = string.Empty;
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			return false;
		}
		int num = ((roundInfo.SelectedFaBao.Count > _1) ? roundInfo.SelectedFaBao.get_Item(_1) : 0);
		int num2 = ((num > 0) ? ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(num) : null)?.GetLevelInfo(1).SkillId ?? 0;
		_1 = SBSectMechanismUIUtil.GetSkillIconPath(num2);
		return num2 > 0;
	}
}
