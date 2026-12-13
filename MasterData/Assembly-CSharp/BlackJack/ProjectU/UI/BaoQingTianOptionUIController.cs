using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianOptionUIController : UIControllerBase
{
	public ConfigDataBaoQingTianQuestionClueInfo m_config;

	private Button m_button;

	private Action<BaoQingTianOptionUIController> m_clickAction;

	private GameObject lizi;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_commonUIStateController;

	[AutoBind("./LiziDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_lizi;

	public bool IsUnlock => GameStaticVar.gamePlayer._0024NiD(m_config.CaseId)?.QuestionClueIds.Contains(m_config.ID) ?? false;

	public int ID => m_config.ID;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateItem(ConfigDataBaoQingTianQuestionClueInfo _1, Action<BaoQingTianOptionUIController> _1, GameObject _1)
	{
		m_config = _1;
		m_commonUIStateController.SetToUIStateExtra("CanClick");
		if (m_button == null)
		{
			gameObject.AddComponent<EmptyImage>();
			m_button = gameObject.AddComponent<Button>();
			m_button.onClick.AddListener(OnButtonClick);
			m_clickAction = _1;
		}
		if (lizi == null)
		{
			lizi = UnityEngine.Object.Instantiate(_1);
			lizi.transform.position = Vector3.zero;
			lizi.transform.SetParent(m_lizi.transform, worldPositionStays: false);
			lizi.SetActive(value: false);
		}
	}

	public void OnClick(bool _1, bool _1)
	{
		if (IsUnlock)
		{
			lizi.SetActive(_1);
			if (_1)
			{
				lizi.GetComponent<ParticleSystem>().Play(withChildren: true);
			}
			CommonUIStateController commonUIStateController = m_commonUIStateController;
			string text;
			if (_1)
			{
				text = "OnClick";
			}
			else
			{
				text = (_1 ? "Freezed" : "CanClick");
			}
			commonUIStateController.SetToUIStateExtra(text);
		}
	}

	private void OnButtonClick()
	{
		if (m_clickAction != null)
		{
			m_clickAction(this);
		}
	}
}
