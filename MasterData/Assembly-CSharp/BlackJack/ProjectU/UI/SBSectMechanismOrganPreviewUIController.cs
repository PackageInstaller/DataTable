using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganPreviewUIController : UIControllerBase
{
	private class FeatureTabItemUIController : UIControllerBase
	{
		private int m_id;

		[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
		public ButtonEx m_button;

		[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_name;

		[AutoBind("./ImageSelected", AutoBindAttribute.InitState.NotInit, false)]
		public GameObject m_selectedObj;

		public event Action<int> EventOnButtonClick;

		public void Init()
		{
			m_button.onClick.RemoveListener(OnButtonClick);
			m_button.onClick.AddListener(OnButtonClick);
		}

		public void UpdateItem(int _1, int _1)
		{
			m_id = _1;
			m_selectedObj.SetActiveSafely(_1 == _1);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			m_name.text = ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.NameStrKey);
		}

		private void OnButtonClick()
		{
			if (EventOnButtonClick != null)
			{
				EventOnButtonClick(m_id);
			}
		}
	}

	private GameObjectPool<FeatureTabItemUIController> m_featureTabPool = new GameObjectPool<FeatureTabItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/Down/Part1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_requestText;

	[AutoBind("./Detail/Down/Part2/Scroll/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDescText;

	[AutoBind("./Detail/Down/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_featureTabRoot;

	[AutoBind("./Detail/Down/ButtonGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_featureTabObj;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	public event Action<int> EventOnFeatureTabItemClick;

	public event Action<string, string> EventOnContentLinkTextClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<FeatureTabItemUIController>(m_featureTabObj);
		m_featureTabPool.Setup(m_featureTabObj, m_featureTabRoot);
		m_featureTabObj.SetActiveSafely(_1: false);
		m_skillDescText.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, List<int> _1, int _1, int _1)
	{
		m_featureTabPool.Deactive();
		foreach (int item in _1)
		{
			FeatureTabItemUIController featureTabItemUIController = m_featureTabPool.Allocate(out var _2);
			if (_2)
			{
				featureTabItemUIController.Init();
				featureTabItemUIController.EventOnButtonClick += OnFeatureTabItemClick;
			}
			featureTabItemUIController.UpdateItem(item, _1);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectOrganFeatureLopTip), _1);
		stringBuilder.AppendFormat("<color=#{0}>", (_1 >= _1) ? "3EA13BFF" : "FD4C4CFF");
		stringBuilder.Append("(");
		stringBuilder.AppendFormat(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectOrganLevelTip), _1);
		stringBuilder.Append(")");
		stringBuilder.Append("</color>");
		m_requestText.text = stringBuilder.ToString();
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
		m_skillDescText.SetContentText(ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.DescStrKey));
	}

	private void OnFeatureTabItemClick(int _1)
	{
		if (EventOnFeatureTabItemClick != null)
		{
			EventOnFeatureTabItemClick(_1);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (EventOnContentLinkTextClick != null)
		{
			EventOnContentLinkTextClick(_1, _1);
		}
	}
}
