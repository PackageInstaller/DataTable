using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ReinforceSkillUICtrl : UIControllerBase
{
	private ConfigDataCharacterReInforceInfo m_reinforceConfig;

	private IStaticActor m_staticActor;

	private int m_curSkillId;

	private int m_charId;

	private SkillUIInfo m_skillUIInfo;

	private BufDescInternalUIController m_bufDescCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_bgButton;

	[AutoBind("./MainRoot/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeBtn;

	[AutoBind("./MainRoot/DescGroup/ItemlForceGroup/SkillNodeGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_skillNameText;

	[AutoBind("./MainRoot/DescGroup/ItemlForceGroup/SkillNodeGroup/SkillDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_skillGrayState0;

	[AutoBind("./MainRoot/DescGroup/ItemlForceGroup/SkillNodeGroup/SkillDummy1/SkillItemUIPrefab/SkillIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_skillIcon0;

	[AutoBind("./MainRoot/DescGroup/ItemlForceGroup/SkillNodeGroup/SkillDummy1/SkillItemUIPrefab/SkillIconImageGray", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_skillIconGray0;

	[AutoBind("./MainRoot/DescGroup/ItemlForceGroup/SkillNodeGroup/SkillDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_skillGrayState1;

	[AutoBind("./MainRoot/DescGroup/ItemlForceGroup/SkillNodeGroup/SkillDummy2/SkillItemUIPrefab/SkillIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_skillIcon1;

	[AutoBind("./MainRoot/DescGroup/ItemlForceGroup/SkillNodeGroup/SkillDummy2/SkillItemUIPrefab/SkillIconImageGray", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_skillIconGray1;

	[AutoBind("./MainRoot/DescGroup/ItemlForceGroup/SkillNodeGroup/SkillDummy1/SkillItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_skillBtn0;

	[AutoBind("./MainRoot/DescGroup/ItemlForceGroup/SkillNodeGroup/SkillDummy2/SkillItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_skillBtn1;

	[AutoBind("./MainRoot/DescGroup/ItemlForceGroup/SkillNodeGroup/SkillDummy1/SkillItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_skillSelectState0;

	[AutoBind("./MainRoot/DescGroup/ItemlForceGroup/SkillNodeGroup/SkillDummy2/SkillItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_skillSelectState1;

	[AutoBind("./MainRoot/DescGroup/ActivateDemand/Toggle/Background/Checkmark", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_unlockMark;

	[AutoBind("./MainRoot/DescGroup/ActivateDemand/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_unlockText;

	[AutoBind("./MainRoot/DescGroup/UltimateSkillEffect/Desc/DescView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private UnderscoreLinkText m_descText;

	[AutoBind("./MainRoot/DescGroup/UltimateSkillEffect/InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_categoryText;

	[AutoBind("./MainRoot/DescGroup/UltimateSkillEffect/InfoGroup/ClamDown/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_cdText;

	[AutoBind("./MainRoot/DescGroup/UltimateSkillEffect/InfoGroup/Range/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rangeText;

	[AutoBind("./MainRoot/DescGroup/UltimateSkillEffect/InfoGroup/Scope/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scopeText;

	[AutoBind("./Right", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_bufStateCtrl;

	[AutoBind("./Right/DescGroup/ItemlForceGroup/SkillNodeGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bufNameText;

	[AutoBind("./Right/DescGroup/UltimateSkillEffect/InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bufCategoryText;

	[AutoBind("./Right/DescGroup/UltimateSkillEffect/InfoGroup/ClamDown/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bufCdText;

	[AutoBind("./Right/DescGroup/UltimateSkillEffect/InfoGroup/Range/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bufRangeText;

	[AutoBind("./Right/DescGroup/UltimateSkillEffect/InfoGroup/Scope/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bufScopeText;

	[AutoBind("./Right/DescGroup/UltimateSkillEffect/Desc/DescView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bufDescText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillBtn0.OnClick.AddListener(() =>
		{
			OnSkillSelectClick(0);
		});
		m_skillBtn1.OnClick.AddListener(() =>
		{
			OnSkillSelectClick(1);
		});
		m_bgButton.onClick.AddListener(OnBgClick);
		m_descText.OnLinkClick.AddListener(OnContentLinkTextClick);
		m_bufDescCtrl = m_bufStateCtrl.gameObject.AddPrefabController<BufDescInternalUIController>();
		m_bufDescCtrl.m_skillNameText = m_bufNameText;
		m_bufDescCtrl.m_descText = m_bufDescText;
		m_bufDescCtrl.m_infoText = m_bufCategoryText;
		m_bufDescCtrl.m_dispersedText = m_bufCdText;
		m_bufDescCtrl.m_spreadText = m_bufRangeText;
		m_bufDescCtrl.m_stealText = m_bufScopeText;
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "show" : "close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1, int p2)
	{
		m_bufStateCtrl.SetToUIStateExtra("close", p2: true, p3: false);
		m_reinforceConfig = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(p1);
		if (m_reinforceConfig != null)
		{
			m_charId = p2;
			m_staticActor = GameStaticVar.gamePlayer._0024snD(m_charId);
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_reinforceConfig.Skill4Star);
			m_skillIcon0.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
			m_skillIconGray0.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
			configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_reinforceConfig.Skill56Star);
			m_skillIcon1.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
			m_skillIconGray1.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
			bool flag = m_staticActor._0024aiC().Any();
			bool flag2 = flag && m_staticActor._0024xgC() > 4;
			m_skillGrayState0.SetToUIStateExtra(flag ? "normal" : "gray");
			m_skillGrayState1.SetToUIStateExtra(flag2 ? "normal" : "gray");
			OnSkillSelectClick(flag2 ? 1 : 0);
		}
	}

	private void OnSkillSelectClick(int p1)
	{
		int num = ((p1 == 0) ? m_reinforceConfig.Skill4Star : m_reinforceConfig.Skill56Star);
		if (num != m_curSkillId)
		{
			m_curSkillId = num;
			m_skillSelectState0.SetToUIStateExtra((p1 == 0) ? "select" : "unselect");
			m_skillSelectState1.SetToUIStateExtra((p1 == 1) ? "select" : "unselect");
			UpdateSkillInfo();
		}
	}

	private void UpdateSkillInfo()
	{
		if (m_staticActor == null)
		{
			m_staticActor = GameStaticVar.gamePlayer._0024snD(m_charId);
		}
		if (m_curSkillId == m_reinforceConfig.Skill4Star)
		{
			m_unlockMark.SetActiveSafely(m_staticActor._0024xgC() >= 4);
			m_unlockText.SetTextSafely(StringTableId.StringTableId_ReinforceTips16.GetString());
		}
		else
		{
			m_unlockMark.SetActiveSafely(m_staticActor._0024xgC() >= 5);
			m_unlockText.SetTextSafely(StringTableId.StringTableId_ReinforceTips17.GetString());
		}
		if (m_skillUIInfo == null)
		{
			m_skillUIInfo = new SkillUIInfo(m_curSkillId, SkillTypeEnum.PositiveSkill);
		}
		else
		{
			m_skillUIInfo._0024hTb(m_curSkillId, SkillTypeEnum.PositiveSkill);
		}
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(m_skillUIInfo, null, m_skillNameText, m_descText);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(m_skillUIInfo, m_cdText, m_categoryText, m_scopeText, m_rangeText);
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (p1.Equals("buff") && int.TryParse(p2, out var result))
		{
			m_bufStateCtrl.SetToUIStateExtra("show", p2: false, p3: false);
			m_bufDescCtrl.ShowView(result);
		}
	}

	private void OnBgClick()
	{
		if (m_bufDescCtrl.gameObject.activeSelf)
		{
			m_bufStateCtrl.SetToUIStateExtra("close", p2: false, p3: false);
		}
	}
}
