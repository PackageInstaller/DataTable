using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSkillUIController : UIControllerBase
{
	private Text m_descText;

	private FaBaoSkillBufUIController m_bufCtrl;

	private int m_skillId;

	public ConfigDataSkillInfo m_skillConf;

	public ConfigDataFaBaoSkillInfo m_faBaoSkillConf;

	public FaBaoActor m_faBaoActor;

	public ConfigDataFaBaoInfo m_fabaoConf;

	private GameObjectPoolIns m_itemPool = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBG;

	[AutoBind("./Root/PanelGroup/Detail/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Root/PanelGroup/Detail/TitleGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Root/PanelGroup/Detail/MiddleGroup/CategoGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_categoGroupText;

	[AutoBind("./Root/PanelGroup/Detail/MiddleGroup/ScopeGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scopeGroupText;

	[AutoBind("./Root/PanelGroup/Detail/MiddleGroup/CoolGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_coolGrouptext;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView/Mask/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_textGroup;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView/Mask/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./Root/PanelGroup/Detail/TitleGroup/UpLeftGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Root/PanelGroup/Detail/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_conditionText;

	[AutoBind("./Root/PanelGroup/ButtonLeft", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttonLeft;

	[AutoBind("./Root/PanelGroup/ButtonRight", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttonRight;

	[AutoBind("./Root/PanelGroup/BuffDescPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buffDescPanel;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView/RemindText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remindText;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int _1, FaBaoActor _1)
	{
		m_skillId = _1;
		m_faBaoActor = _1;
		m_fabaoConf = m_faBaoActor._0024Dpd();
		m_faBaoSkillConf = ConfigDataLoader.Instance.GetConfigDataFaBaoSkillInfo(_1);
		m_skillConf = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		ShowInfo();
		ResetScrollRect();
	}

	protected override void OnBindFiledsCompleted()
	{
		m_itemPool.Setup(m_text.gameObject, m_textGroup);
		m_text.SetActiveSafely(_1: false);
		m_buttonLeft.onClick.AddListener(OnPreSkillCb);
		m_buttonRight.onClick.AddListener(OnAfterSkillCb);
		bool  = false;
		GameObject gameObject = m_itemPool.Allocate(out );
		m_descText = gameObject.GetComponent<Text>();
		if (m_descText as UnderscoreLinkText != null)
		{
			(m_descText as UnderscoreLinkText).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
		m_bufCtrl = GameObjectUtility.AddControllerToGameObject<FaBaoSkillBufUIController>(m_buffDescPanel.gameObject);
	}

	private void OnPreSkillCb()
	{
		ShowNextOrPreSkill(-1);
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (!_1.Equals("skill") && _1.Equals("buff") && int.TryParse(_1, out var result))
		{
			m_bufCtrl.ShowView(result);
		}
	}

	private void OnAfterSkillCb()
	{
		ShowNextOrPreSkill(1);
	}

	private void ShowNextOrPreSkill(int _1)
	{
		int key = GetCurlevel() + _1;
		if (m_fabaoConf.SkillGroupInfo.ContainsKey(key))
		{
			m_fabaoConf.SkillGroupInfo.TryGetValue(key, out m_faBaoSkillConf);
			m_skillId = m_faBaoSkillConf.ID;
			m_skillConf = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
			ShowInfo();
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_scrollRect.transform as RectTransform);
			m_descText.gameObject.SetActive(value: false);
			Singleton<TimerManager>.Instance.Start(0f, () =>
			{
				m_descText.gameObject.SetActive(value: true);
			});
		}
	}

	private int GetCurlevel()
	{
		foreach (KeyValuePair<int, ConfigDataFaBaoSkillInfo> item in m_fabaoConf.SkillGroupInfo)
		{
			if (item.Value.Equals(m_faBaoSkillConf))
			{
				return item.Key;
			}
		}
		return 1;
	}

	private void ShowInfo()
	{
		ShowDesc();
		SkillUIInfo skillUIInfo = new SkillUIInfo(m_skillId, SkillTypeEnum.PositiveSkill);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_coolGrouptext, m_categoGroupText, m_scopeGroupText, null);
		m_titleText.text = skillUIInfo.m_name;
		if (m_faBaoSkillConf != null)
		{
			m_valueText.text = m_faBaoSkillConf.SkillEnergyCost.ToString();
			m_conditionText.text = ConfigDataUtils._0024MGb(m_faBaoSkillConf.UnLockTipKey);
		}
		int curlevel = GetCurlevel();
		m_levelText.text = UIUtility.GetComplexChineseNumber(curlevel);
		int key = curlevel - 1;
		bool flag = m_fabaoConf.SkillGroupInfo.ContainsKey(key);
		m_buttonLeft.SetActiveSafely(flag);
		int key2 = curlevel + 1;
		flag = m_fabaoConf.SkillGroupInfo.ContainsKey(key2);
		m_buttonRight.SetActiveSafely(flag);
		m_buffDescPanel.SetActiveSafely(_1: false);
		BattleFaBaoHelper.GetFaBaoEquipSlotId(m_faBaoActor);
		m_remindText.SetActiveSafely(_1: false);
		m_faBaoActor._0024UNC();
	}

	public void ResetScrollRect()
	{
		m_scrollRect.normalizedPosition = Vector2.one;
	}

	private void ShowDesc()
	{
		m_textGroup.SetActiveSafely(_1: true);
		m_itemPool.Deactive();
		string text = ConfigDataUtils._0024MGb(m_skillConf.SkillDescStrKey);
		m_descText.SetActiveSafely(_1: true);
		List<FaBaoSoulSlotInfo> list = new List<FaBaoSoulSlotInfo>();
		if (m_faBaoActor != null)
		{
			foreach (int soulSlot in m_faBaoActor._0024Dpd().SoulSlots)
			{
				ConfigDataLoader.Instance.GetConfigDataFaBaoSoulSlotInfo(soulSlot);
				FaBaoSoulSlotInfo faBaoSoulSlotInfo = m_faBaoActor._0024wNC(soulSlot, out var );
				if (faBaoSoulSlotInfo != null &&  == FaBaoSoulType.FaBaoSoulType_Linbao && faBaoSoulSlotInfo.LinbaoId != 0)
				{
					list.Add(faBaoSoulSlotInfo);
				}
			}
		}
		foreach (FaBaoSoulSlotInfo item in list)
		{
			if (item != null && ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(item.LinbaoId) != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.LinbaoId);
				string text2 = $"[{ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey)}]{ConfigDataUtils._0024MGb(configDataItemInfo.ItemDescStrKey)}";
				text = text + "\n\n" + text2;
			}
		}
		if (m_descText is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_descText).SetContentText(text);
		}
		else
		{
			m_descText.text = UnderscoreLinkText.ReplaceLink(text);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_descText.transform as RectTransform);
	}
}
