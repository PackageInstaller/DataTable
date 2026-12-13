using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactSkillUIController : UIControllerBase
{
	private int m_slotSum = -1;

	private GameObjectPool<ArtifactSkillIconUIController> m_poolItems = new GameObjectPool<ArtifactSkillIconUIController>();

	private ArtifactSkillIconUIController m_curSkillCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./Detail/ItemGroup/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotBig;

	[AutoBind("./Detail/DetailGroup/NonScroll", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nonScroll;

	[AutoBind("./Detail/DetailGroup/NonScroll/ViewPort/Content/DescItem1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_descItem1;

	[AutoBind("./Detail/DetailGroup/NonScroll/ViewPort/Content/DescItem2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_descItem2;

	[AutoBind("./Detail/DetailGroup/NonScroll/ViewPort/Content/DescItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descItem1Text;

	[AutoBind("./Detail/DetailGroup/NonScroll/ViewPort/Content/DescItem2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descItem2Text;

	[AutoBind("./Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/BGImages/Tip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tip;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1, ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		m_slotSum = -1;
		UpdateBasic(_1, _1);
		ShowList(_1, _1);
		UpdateProp();
	}

	public void UpdateOtherView(int _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, CharSimpleInfo _1)
	{
		m_slotSum = -1;
		UpdateOtherBasic(_1, _1, _1);
		UpdateOtherList(_1, _1, _1);
		UpdateProp();
	}

	public void UpdateOtherView(int _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, CharDivineWeaponSimpleInfo _1, CharInstanceStarCrystalInfo _1)
	{
		m_slotSum = -1;
		UpdateOtherBasic(_1, _1, _1, _1);
		UpdateOtherList(_1, _1, _1);
		UpdateProp();
	}

	public void UpdateFakeActorView(int _1, ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		m_slotSum = -1;
		if (_1 != null)
		{
			int num = ((!(GameStaticVar.gamePlayer._0024ahD(_1) is StaticActor staticActor) || staticActor._0024FJC() <= 0) ? 1 : staticActor._0024FJC());
			ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = ((_1.UnitLevelInfos.Count >= num) ? _1.UnitLevelInfos.get_Item(num - 1) : null);
			m_nameText.text = ((configDataDivineWeaponEnhanceUnitLevelInfo != null) ? ConfigDataUtils._0024kGb(configDataDivineWeaponEnhanceUnitLevelInfo.NameStrKey) : ConfigDataUtils._0024kGb(_1.NameStrKey));
			ShowList(_1, _1);
			if (m_curSkillCtrl != null)
			{
				m_descItem1Text.text = ConfigDataUtils._0024kGb(m_curSkillCtrl.ConfUnitLevelInfo.UnlockDescStrKey);
			}
			UpdateProp();
		}
	}

	public void UpdateOtherView(StaticActor _1, ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		m_slotSum = -1;
		UpdateOtherBasic(_1._0024QeC(), _1, _1._0024QnB(), _1._0024rnB());
		UpdateOtherList(_1._0024QeC(), _1, _1._0024QnB());
		UpdateProp();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_poolItems.Setup(m_slotBig.gameObject, m_itemGroup);
		m_slotBig.SetActiveSafely(_1: false);
	}

	public int GetStarCrystalSlotLevelSum(Dictionary<int, int> _1)
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in _1)
		{
			ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(item.Value);
			if (configDataStarCrystalInfo != null)
			{
				num += configDataStarCrystalInfo.Level;
			}
		}
		return num;
	}

	private void UpdateBasic(int _1, ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		if (!(GameStaticVar.gamePlayer._0024ahD(_1) is StaticActor staticActor))
		{
			Debug.LogError("in ShowItem, staticActor is null!");
			return;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = staticActor._0024rGd(_1.ID);
		int num = ((staticActor._0024FJC() <= 0) ? 1 : staticActor._0024FJC());
		string text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		if (num > 0)
		{
			text = ConfigDataUtils._0024kGb(characterDivineWeaponEnhanceUnitInfo.GetLevelConf(num).NameStrKey);
		}
		m_nameText.text = text;
		m_slotSum = staticActor._0024ikC();
	}

	private void UpdateOtherBasic(int _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, CharSimpleInfo _1)
	{
		if (_1 != null)
		{
			UpdateOtherBasic(_1, _1, _1.DivineWeaponSimpleInfo, _1.CharInstanceStarCrystalInfo);
		}
	}

	private void UpdateOtherBasic(int _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, CharDivineWeaponSimpleInfo _1, CharInstanceStarCrystalInfo _1)
	{
		int num = ((_1.SkillUnitLevel <= 0) ? 1 : _1.SkillUnitLevel);
		string text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		if (num > 0)
		{
			text = ConfigDataUtils._0024kGb(_1.UnitLevelInfos.get_Item(num - 1).NameStrKey);
		}
		m_nameText.text = text;
		if (m_curSkillCtrl != null)
		{
			m_descItem1Text.text = ConfigDataUtils._0024kGb(m_curSkillCtrl.ConfUnitLevelInfo.UnlockDescStrKey);
		}
		m_slotSum = GetStarCrystalSlotLevelSum(_1.StarCrystalSlot);
	}

	private void UpdateProp()
	{
		if (m_curSkillCtrl == null)
		{
			Debug.LogError("in UpdateProp, get prop error !");
			return;
		}
		m_descItem2Text.text = ConfigDataUtils._0024kGb(m_curSkillCtrl.ConfUnitLevelInfo.DescStrKey);
		m_tip.SetActiveSafely(!m_curSkillCtrl.IsUnlock);
		string text = ConfigDataUtils._0024kGb(m_curSkillCtrl.ConfUnitLevelInfo.UnlockDescStrKey);
		if (m_slotSum > 0)
		{
			string text2 = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterGrowSetupTip8), m_slotSum);
			text += text2;
		}
		m_descItem1Text.text = text;
	}

	private void ShowList(int _1, ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		m_poolItems.Deactive();
		StaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1) as StaticActor;
		List<ConfigDataDivineWeaponEnhanceUnitLevelInfo> unitLevelInfos = _1.UnitLevelInfos;
		int num = ((staticActor == null || staticActor._0024FJC() <= 0) ? 1 : staticActor._0024FJC());
		int num2 = staticActor?._0024FJC() ?? 0;
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item in unitLevelInfos)
		{
			bool _2 = false;
			ArtifactSkillIconUIController artifactSkillIconUIController = m_poolItems.Allocate(out _2);
			bool flag = false;
			if (m_curSkillCtrl == null && num == item.Level)
			{
				m_curSkillCtrl = artifactSkillIconUIController;
				flag = true;
			}
			artifactSkillIconUIController.ShowItem(_1, item, flag, num2);
			artifactSkillIconUIController.OnActionClickCb = OnActionClickCb;
		}
	}

	private void UpdateOtherList(int _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, CharSimpleInfo _1)
	{
		if (_1 != null)
		{
			UpdateOtherList(_1, _1, _1.DivineWeaponSimpleInfo);
		}
	}

	private void UpdateOtherList(int _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, CharDivineWeaponSimpleInfo _1)
	{
		m_poolItems.Deactive();
		int num = ((_1.SkillUnitLevel <= 0) ? 1 : _1.SkillUnitLevel);
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelInfo in _1.UnitLevelInfos)
		{
			bool _2 = false;
			ArtifactSkillIconUIController artifactSkillIconUIController = m_poolItems.Allocate(out _2);
			bool flag = false;
			if (m_curSkillCtrl == null && num == unitLevelInfo.Level)
			{
				m_curSkillCtrl = artifactSkillIconUIController;
				flag = true;
			}
			artifactSkillIconUIController.ShowItem(_1, unitLevelInfo, flag, _1.SkillUnitLevel);
			artifactSkillIconUIController.OnActionClickCb = OnActionClickCb;
		}
	}

	private void OnActionClickCb(ArtifactSkillIconUIController _1)
	{
		if (!(_1 == m_curSkillCtrl))
		{
			if ((bool)m_curSkillCtrl)
			{
				m_curSkillCtrl.SetSelect(_1: false);
			}
			m_curSkillCtrl = _1;
			m_curSkillCtrl.SetSelect(_1: true);
			UpdateProp();
		}
	}
}
