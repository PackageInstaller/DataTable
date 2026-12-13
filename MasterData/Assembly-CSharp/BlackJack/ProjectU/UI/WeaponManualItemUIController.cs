using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WeaponManualItemUIController : UIControllerBase
{
	public bool m_isOpen;

	protected int m_showGrade;

	protected ConfigDataWeaponGradeInfo m_gradeInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redPoint;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_deailButton;

	[AutoBind("./DetailGroup/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./DetailGroup/WeaponImage/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./DetailGroup/WeaponImage/GrayIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_grayIconImage;

	[AutoBind("./DetailGroup/DesText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desText;

	[AutoBind("./DetailGroup/Direction", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_directionCtrl;

	public bool IsOpen
	{
		get
		{
			return m_isOpen;
		}
		set
		{
			m_isOpen = value;
		}
	}

	public int NeedRecipeId { get; protected set; }

	public WeaponInfo WeaponInfo { get; protected set; }

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<ConfigDataWeaponGradeInfo, int, int> EventOnDetail;

	public void ShowView(ConfigDataWeaponGradeInfo _1, int _1, WeaponInfo _1, int _1)
	{
		m_gradeInfo = _1;
		m_showGrade = _1;
		WeaponInfo = _1;
		NeedRecipeId = _1;
		gameObject.SetActiveSafely(_1: true);
		ShowItemInternal();
	}

	public void ShowDirection(bool _1)
	{
		m_isOpen = _1;
		m_directionCtrl.SetToUIStateExtra(m_isOpen ? "Right" : "Left");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_deailButton.onClick.AddListener(DetailCb);
	}

	protected virtual void ShowItemInternal()
	{
		m_nameText.text = ConfigDataUtils._0024MGb(m_gradeInfo.NameStrKey);
		if (!string.IsNullOrEmpty(m_gradeInfo.Image))
		{
			m_iconImage.sprite = AssetUtility.GetSprite(m_gradeInfo.Image);
			m_grayIconImage.sprite = AssetUtility.GetSprite(m_gradeInfo.Image);
		}
		ShowDirection(_1: false);
		if (WeaponInfo.Grade >= m_showGrade)
		{
			m_stateCtrl.SetToUIStateExtra("Get");
		}
		else
		{
			int num = m_playerContext.GamePlayer._0024Qtd(NeedRecipeId, ItemType.ItemType_WeaponRecipe);
			m_stateCtrl.SetToUIStateExtra((num > 0) ? "Info" : "NoRecord");
		}
		m_redPoint._0024hpb(0, WeaponInfo.CharacterId, _1: false);
		m_redPoint._0024hpb(1, NeedRecipeId);
		m_redPoint._0024Fpb();
	}

	public void DetailCb()
	{
		Singleton<FunctionAchTipManager>.Instance.RemoveWeaponReciptGainById(NeedRecipeId);
		CharacterUtil.UpdateWeaponUpgrade(m_playerContext.GamePlayer._0024qmD(m_gradeInfo.CharId) as StaticActor);
		m_redPoint._0024Fpb();
		if (EventOnDetail != null)
		{
			EventOnDetail(m_gradeInfo, m_showGrade, NeedRecipeId);
		}
	}
}
