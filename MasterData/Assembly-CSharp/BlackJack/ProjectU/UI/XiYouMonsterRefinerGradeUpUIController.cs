using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouMonsterRefinerGradeUpUIController : UIControllerBase
{
	private int m_currentSelectedId;

	private XiYouMonsterRefinerGradeUpItemUIController m_curSelectedChooseCtrl;

	private readonly GameObjectPool<XiYouMonsterRefinerGradeUpItemUIController> m_gradeUpItemPool = new GameObjectPool<XiYouMonsterRefinerGradeUpItemUIController>();

	private UISceneLayer m_rootLayer;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detail/FullScreenButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_continueButton;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/TopPanel/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDesc;

	[AutoBind("./Detail/TopPanel/XiYouJiRefinerSkillItemPrefab/SkillIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./Detail/TopPanel/XiYouJiRefinerSkillItemPrefab/PassiveTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passiveTag;

	[AutoBind("./Detail/TopPanel/XiYouJiRefinerSkillItemPrefab/FireGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	[AutoBind("./Detail/TopPanel/XiYouJiRefinerSkillItemPrefab/FireGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costNumText;

	[AutoBind("./Detail/ItemsDetail/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_gradeUpItemTemplate;

	[AutoBind("./Detail/SelectGroup/CanChooseGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chooseCountText;

	[AutoBind("./Detail/SelectGroup/SelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	public int CurrentSelectedId => m_currentSelectedId;

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateContinueUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, "Show1");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_gradeUpItemPool.Setup(m_gradeUpItemTemplate, m_gradeUpItemTemplate.transform.parent.gameObject);
		if (m_skillDesc != null)
		{
			m_skillDesc.OnLinkClick.AddListener((string text, string text2) =>
			{
				OnContentLinkTextClick(m_skillDesc, text, text2);
			});
			m_skillDesc.NeedPassClickEvent = true;
		}
	}

	public void UpdateView(XiyouChooseEventInfo _1)
	{
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024TUD();
		if (xiyouGameInfo == null || xiyouGameInfo.CardGroupInfo == null)
		{
			return;
		}
		ConfigDataXiyouMonsterRefinerInfo configDataXiyouMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataXiyouMonsterRefinerInfo(xiyouGameInfo.MonsterRefinerId);
		if (configDataXiyouMonsterRefinerInfo == null || _1 == null || _1.EventType != XiyouEventType.XiyouEventType_Choose)
		{
			return;
		}
		ConfigDataXiyouChooseEventInfo configDataXiyouChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(_1.EventId);
		if (configDataXiyouChooseEventInfo == null)
		{
			return;
		}
		m_gradeUpItemPool.Deactive();
		for (int i = 0; i < configDataXiyouChooseEventInfo.XiyouEffectList.Count; i++)
		{
			int num = configDataXiyouChooseEventInfo.XiyouEffectList.get_Item(i);
			ConfigDataXiyouChooseEffectInfo configDataXiyouChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEffectInfo(num);
			ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = null;
			foreach (XiyouChooseEffectItemInfo effect in configDataXiyouChooseEffectInfo.EffectList)
			{
				if (effect.Type == XiyouChooseEffectType.XiyouChooseEffectType_UpgradeMonsterRefinerSkill && i < configDataXiyouMonsterRefinerInfo.ReplaceMonsterRefinerList.Count)
				{
					configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(configDataXiyouMonsterRefinerInfo.ReplaceMonsterRefinerList.get_Item(i));
					if (configDataSouShenMonsterRefinerInfo != null)
					{
						break;
					}
				}
			}
			if (configDataSouShenMonsterRefinerInfo == null)
			{
				continue;
			}
			XiYouMonsterRefinerGradeUpItemUIController ctrl = m_gradeUpItemPool.Allocate(out var _2);
			ctrl.UpdateView(configDataXiyouChooseEffectInfo, configDataSouShenMonsterRefinerInfo);
			ctrl.SetSelected(m_currentSelectedId == num, _1: true);
			if (!_2)
			{
				continue;
			}
			ctrl.SetButtonClickListener("m_button", OnClickGradeUpItem);
			if (ctrl.m_skillDesc != null)
			{
				ctrl.m_skillDesc.OnLinkClick.AddListener((string text, string text2) =>
				{
					OnContentLinkTextClick(ctrl.m_skillDesc, text, text2);
				});
				ctrl.m_skillDesc.NeedPassClickEvent = true;
			}
		}
		UpdateChooseCount();
		UpdateRefinerSkillInfo(xiyouGameInfo.CardGroupInfo._0024nLb());
	}

	private void UpdateChooseCount()
	{
		m_chooseCountText.text = ((m_curSelectedChooseCtrl != null) ? "1/1" : "0/1");
	}

	private void UpdateRefinerSkillInfo(int _1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1);
		if (configDataSouShenMonsterRefinerInfo != null)
		{
			bool flag = !configDataSouShenMonsterRefinerInfo.SpellEffects.IsNullOrEmpty();
			m_costGroup.SetActiveSafely(flag);
			m_passiveTag.SetActiveSafely(!flag);
			m_skillImage.SetSpriteSafely(configDataSouShenMonsterRefinerInfo.SepllIcon);
			m_skillDesc.SetTextSafely(configDataSouShenMonsterRefinerInfo.SpellEffectDesc);
			m_costNumText.SetTextSafely(configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost);
		}
	}

	private void OnClickGradeUpItem(UIControllerBase _1)
	{
		XiYouMonsterRefinerGradeUpItemUIController xiYouMonsterRefinerGradeUpItemUIController = _1 as XiYouMonsterRefinerGradeUpItemUIController;
		if (!(xiYouMonsterRefinerGradeUpItemUIController == null) && xiYouMonsterRefinerGradeUpItemUIController.EffectInfo != null)
		{
			if (m_curSelectedChooseCtrl != null)
			{
				m_curSelectedChooseCtrl.SetSelected(false, false);
			}
			m_curSelectedChooseCtrl = xiYouMonsterRefinerGradeUpItemUIController;
			m_curSelectedChooseCtrl.SetSelected(true, false);
			m_currentSelectedId = m_curSelectedChooseCtrl.EffectInfo.ID;
			UpdateChooseCount();
		}
	}

	private void OnContentLinkTextClick(Text _1, string _1, string _1)
	{
		if (null == m_rootLayer)
		{
			m_rootLayer = transform.GetComponentInParent<UISceneLayer>();
		}
		RectTransform component = _1.GetComponent<RectTransform>();
		Vector3 vector = m_rootLayer.transform.worldToLocalMatrix.MultiplyPoint3x4(component.position);
		Vector2 vector2 = ((vector.x < 0f) ? new Vector2(vector.x + 450f, 0f) : new Vector2(vector.x - 450f, 0f));
		if (_1.Equals("skill"))
		{
			CommonSkillSimpleDescUIController.ShowSkillDesc(_1, m_rootLayer.transform, vector2);
		}
		else if (_1.Equals("buff"))
		{
			CommonSkillSimpleDescUIController.ShowBuffDesc(_1, m_rootLayer.transform, vector2);
		}
		else if (_1.Equals("soushenCard"))
		{
			int num = int.Parse(_1);
			SouShenCardDetailUITask.StartUITask(null, 0, num, false, false, true);
		}
	}
}
