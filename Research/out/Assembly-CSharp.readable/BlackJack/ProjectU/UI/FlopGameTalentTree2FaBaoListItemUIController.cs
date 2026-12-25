using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTree2FaBaoListItemUIController : RollScrollItem
{
	private bool m_isListItem;

	private int m_faBaoId;

	private bool m_isUnlock = true;

	private RectTransform m_pointTargetObj;

	private GameObject m_spine;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./ParticleSystem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propertyStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummy;

	[AutoBind("./TitleGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_processText;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./BG/EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectEffectObj;

	public int FaBaoId => m_faBaoId;

	public event Action<RollScrollItem> EventOnFaBaoListItemClick;

	public event Action<int> EventOnFaBaoClick;

	private void Update()
	{
		if (m_isListItem && gameObject.activeSelf)
		{
			UpdatePointer();
		}
	}

	public void Init()
	{
		m_button.onClick.AddListener(OnFaBaoItemClick);
	}

	public void UpdateItem(int p1, RectTransform p2)
	{
		m_faBaoId = p1;
		m_pointTargetObj = p2;
		m_isListItem = false;
		UpdatePointer();
		UpdateInfo();
		SetSelectState(p1: false);
	}

	public void UpdateListItem(int p1, RectTransform p2)
	{
		m_faBaoId = p1;
		m_pointTargetObj = p2;
		m_isListItem = true;
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		m_isUnlock = GameStaticVar.gamePlayer._0024YtD(m_faBaoId)?._0024rOC() ?? false;
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(m_faBaoId);
		if (m_spine == null)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataFaBaoInfo.Spine);
			m_spine = GameObjectInstanteUtil.Instantiate(asset, m_spineDummy.transform);
		}
		if (m_spine != null)
		{
			m_spine.GetComponent<SkeletonGraphic>().color = (m_isUnlock ? Color.white : Color.grey);
		}
		m_nameText.text = ConfigDataUtils._0024Shb(configDataFaBaoInfo.NameStrKey);
		ConfigDataTearlessGateFaBaoFacultyInfo configDataTearlessGateFaBaoFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(m_faBaoId);
		int count = configDataTearlessGateFaBaoFacultyInfo.MissionIds.Count;
		int num = 0;
		foreach (int missionId in configDataTearlessGateFaBaoFacultyInfo.MissionIds)
		{
			if (GameStaticVar.gamePlayer._0024oyD(missionId) == null)
			{
				num++;
			}
		}
		m_processText.text = $"{num}/{count}";
		m_propertyStateCtrl.SetActiveSafely(p2: false);
	}

	public override void SetSelectState(bool p1)
	{
		CharacterUIUtility.ShowSign(ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(m_faBaoId).ActorSign, m_propertyStateCtrl);
		CommonUIStateController selectStateCtrl = m_selectStateCtrl;
		string p2;
		if (m_isUnlock)
		{
			p2 = (p1 ? "Selected" : "UnSelected");
		}
		else
		{
			p2 = "Grey";
		}
		selectStateCtrl.SetToUIStateExtra(p2);
		if (p1 && !m_isUnlock)
		{
			m_selectEffectObj.SetActiveSafely(p2: true);
		}
		if (p1)
		{
			OnFaBaoItemClick();
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (m_spine != null)
		{
			UnityEngine.Object.Destroy(m_spine);
		}
	}

	private void UpdatePointer()
	{
		Vector3 normalized = (m_pointTargetObj.position - m_rect.position).normalized;
		Quaternion rotation = Quaternion.FromToRotation(new Vector3(-1f, 0f), normalized);
		m_rect.rotation = rotation;
	}

	private void OnFaBaoItemClick()
	{
		if (EventOnFaBaoClick != null)
		{
			EventOnFaBaoClick(m_faBaoId);
		}
		else if (EventOnFaBaoListItemClick != null)
		{
			EventOnFaBaoListItemClick(this);
		}
	}
}
