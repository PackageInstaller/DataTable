using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GodDemonChangeJoinSlotCharUIController : UIControllerBase
{
	public Action<GodDemonChangeJoinSlotCharUIController> EventOnSlotClick;

	private bool m_isLock;

	private bool m_canEdit;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_selectCtrl;

	[AutoBind("./PropertyRoot/PropertyIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyImage;

	[AutoBind("./PropertyRoot/PropertyIcon", AutoBindAttribute.InitState.NotInit, false)]
	public ColorWeaknessComp m_propertyWeak;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./Loecked/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockTxt;

	[AutoBind("./Empty", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyObj;

	public int SlotId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		m_clickBtn.onClick.AddListener(OnClick);
		m_lockTxt.text = string.Empty;
	}

	public void UpdateView(StaticActor _1, int _1, StaticActor _1 = null, bool _1 = false)
	{
		SlotId = _1;
		m_isLock = _1;
		SetCanEdit(_1: true);
		string text = ((_1 || _1 == null) ? "Empty" : "Normal");
		ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(_1);
		if (configDataCharGodDemonLinkSlotInfo != null && !_1)
		{
			m_isLock = !GodDemonUIUtil.IsSlotUnlock(_1, _1);
			text = (m_isLock ? "Locked" : text);
			if (m_isLock && string.IsNullOrEmpty(m_lockTxt.text))
			{
				m_lockTxt.text = string.Format(StringTableId.StringTableId_GodDemonUnlock.GetString(), configDataCharGodDemonLinkSlotInfo.UnLockStar);
			}
		}
		m_stateCtrl.SetToUIStateExtra(text);
		if (_1 != null)
		{
			m_propertyImage.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(_1._0024cFC()));
			m_propertyWeak.ChangeSprite();
			int num = _1?._0024NIC() ?? 0;
			m_heroImg.sprite = AssetUtility.GetSprite(_1._0024Old().GetCharacterCircleHeadIconPath(num));
			UIUtility.SetCircleRarityImgByCharId(_1._0024MIC(), _1._0024EFC(), m_qualityImg);
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_starGroup, _1._0024BFC());
		}
	}

	public void Select(bool _1)
	{
		if (!m_isLock)
		{
			m_selectCtrl.SetToUIStateExtra(_1 ? "Select" : "Normal");
		}
	}

	public void SetCanEdit(bool _1)
	{
		m_canEdit = _1;
		m_emptyObj.SetActiveSafely(_1);
	}

	private void OnClick()
	{
		if (!m_isLock && m_canEdit && EventOnSlotClick != null)
		{
			EventOnSlotClick(this);
		}
	}
}
