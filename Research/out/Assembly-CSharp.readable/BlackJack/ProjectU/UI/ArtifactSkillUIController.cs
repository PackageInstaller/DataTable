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

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1, ConfigDataDivineWeaponEnhanceUnitInfo p2)
	{
		m_slotSum = -1;
		UpdateBasic(p1, p2);
		ShowList(p1, p2);
		UpdateProp();
	}

	public void UpdateOtherView(int p1, ConfigDataDivineWeaponEnhanceUnitInfo p2, CharSimpleInfo p3)
	{
		m_slotSum = -1;
		UpdateOtherBasic(p1, p2, p3);
		UpdateOtherList(p1, p2, p3);
		UpdateProp();
	}

	public void UpdateOtherView(int p1, ConfigDataDivineWeaponEnhanceUnitInfo p2, CharDivineWeaponSimpleInfo p3, CharInstanceStarCrystalInfo p4)
	{
		m_slotSum = -1;
		UpdateOtherBasic(p1, p2, p3, p4);
		UpdateOtherList(p1, p2, p3);
		UpdateProp();
	}

	public void UpdateFakeActorView(int p1, ConfigDataDivineWeaponEnhanceUnitInfo p2)
	{
		m_slotSum = -1;
		if (p2 != null)
		{
			int num = ((!(GameStaticVar.gamePlayer._0024snD(p1) is StaticActor staticActor) || staticActor._0024ApC() <= 0) ? 1 : staticActor._0024ApC());
			ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = ((p2.UnitLevelInfos.Count >= num) ? p2.UnitLevelInfos.get_Item(num - 1) : null);
			m_nameText.text = ((configDataDivineWeaponEnhanceUnitLevelInfo != null) ? ConfigDataUtils._0024Shb(configDataDivineWeaponEnhanceUnitLevelInfo.NameStrKey) : ConfigDataUtils._0024Shb(p2.NameStrKey));
			ShowList(p1, p2);
			if (m_curSkillCtrl != null)
			{
				m_descItem1Text.text = ConfigDataUtils._0024Shb(m_curSkillCtrl.ConfUnitLevelInfo.UnlockDescStrKey);
			}
			UpdateProp();
		}
	}

	public void UpdateOtherView(StaticActor p1, ConfigDataDivineWeaponEnhanceUnitInfo p2)
	{
		m_slotSum = -1;
		UpdateOtherBasic(p1._0024IJC(), p2, p1._0024uOB(), p1._0024UOB());
		UpdateOtherList(p1._0024IJC(), p2, p1._0024uOB());
		UpdateProp();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_poolItems.Setup(m_slotBig.gameObject, m_itemGroup);
		m_slotBig.SetActiveSafely(p2: false);
	}

	public int GetStarCrystalSlotLevelSum(Dictionary<int, int> p1)
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in p1)
		{
			ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(item.Value);
			if (configDataStarCrystalInfo != null)
			{
				num += configDataStarCrystalInfo.Level;
			}
		}
		return num;
	}

	private void UpdateBasic(int p1, ConfigDataDivineWeaponEnhanceUnitInfo p2)
	{
		if (!(GameStaticVar.gamePlayer._0024snD(p1) is StaticActor staticActor))
		{
			Debug.LogError("in ShowItem, staticActor is null!");
			return;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = staticActor._0024Vmd(p2.ID);
		int num = ((staticActor._0024ApC() <= 0) ? 1 : staticActor._0024ApC());
		string text = ConfigDataUtils._0024Shb(p2.NameStrKey);
		if (num > 0)
		{
			text = ConfigDataUtils._0024Shb(characterDivineWeaponEnhanceUnitInfo.GetLevelConf(num).NameStrKey);
		}
		m_nameText.text = text;
		m_slotSum = staticActor._0024dPC();
	}

	private void UpdateOtherBasic(int p1, ConfigDataDivineWeaponEnhanceUnitInfo p2, CharSimpleInfo p3)
	{
		if (p3 != null)
		{
			UpdateOtherBasic(p1, p2, p3.DivineWeaponSimpleInfo, p3.CharInstanceStarCrystalInfo);
		}
	}

	private void UpdateOtherBasic(int p1, ConfigDataDivineWeaponEnhanceUnitInfo p2, CharDivineWeaponSimpleInfo p3, CharInstanceStarCrystalInfo p4)
	{
		int num = ((p3.SkillUnitLevel <= 0) ? 1 : p3.SkillUnitLevel);
		string text = ConfigDataUtils._0024Shb(p2.NameStrKey);
		if (num > 0)
		{
			text = ConfigDataUtils._0024Shb(p2.UnitLevelInfos.get_Item(num - 1).NameStrKey);
		}
		m_nameText.text = text;
		if (m_curSkillCtrl != null)
		{
			m_descItem1Text.text = ConfigDataUtils._0024Shb(m_curSkillCtrl.ConfUnitLevelInfo.UnlockDescStrKey);
		}
		m_slotSum = GetStarCrystalSlotLevelSum(p4.StarCrystalSlot);
	}

	private void UpdateProp()
	{
		if (m_curSkillCtrl == null)
		{
			Debug.LogError("in UpdateProp, get prop error !");
			return;
		}
		m_descItem2Text.text = ConfigDataUtils._0024Shb(m_curSkillCtrl.ConfUnitLevelInfo.DescStrKey);
		m_tip.SetActiveSafely(!m_curSkillCtrl.IsUnlock);
		string text = ConfigDataUtils._0024Shb(m_curSkillCtrl.ConfUnitLevelInfo.UnlockDescStrKey);
		if (m_slotSum > 0)
		{
			string text2 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterGrowSetupTip8), m_slotSum);
			text += text2;
		}
		m_descItem1Text.text = text;
	}

	private void ShowList(int p1, ConfigDataDivineWeaponEnhanceUnitInfo p2)
	{
		m_poolItems.Deactive();
		StaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1) as StaticActor;
		List<ConfigDataDivineWeaponEnhanceUnitLevelInfo> unitLevelInfos = p2.UnitLevelInfos;
		int num = ((staticActor == null || staticActor._0024ApC() <= 0) ? 1 : staticActor._0024ApC());
		int p3 = staticActor?._0024ApC() ?? 0;
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item in unitLevelInfos)
		{
			bool p4 = false;
			ArtifactSkillIconUIController artifactSkillIconUIController = m_poolItems.Allocate(out p4);
			bool p5 = false;
			if (m_curSkillCtrl == null && num == item.Level)
			{
				m_curSkillCtrl = artifactSkillIconUIController;
				p5 = true;
			}
			artifactSkillIconUIController.ShowItem(p1, item, p5, p3);
			artifactSkillIconUIController.OnActionClickCb = OnActionClickCb;
		}
	}

	private void UpdateOtherList(int p1, ConfigDataDivineWeaponEnhanceUnitInfo p2, CharSimpleInfo p3)
	{
		if (p3 != null)
		{
			UpdateOtherList(p1, p2, p3.DivineWeaponSimpleInfo);
		}
	}

	private void UpdateOtherList(int p1, ConfigDataDivineWeaponEnhanceUnitInfo p2, CharDivineWeaponSimpleInfo p3)
	{
		m_poolItems.Deactive();
		int num = ((p3.SkillUnitLevel <= 0) ? 1 : p3.SkillUnitLevel);
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelInfo in p2.UnitLevelInfos)
		{
			bool p4 = false;
			ArtifactSkillIconUIController artifactSkillIconUIController = m_poolItems.Allocate(out p4);
			bool p5 = false;
			if (m_curSkillCtrl == null && num == unitLevelInfo.Level)
			{
				m_curSkillCtrl = artifactSkillIconUIController;
				p5 = true;
			}
			artifactSkillIconUIController.ShowItem(p1, unitLevelInfo, p5, p3.SkillUnitLevel);
			artifactSkillIconUIController.OnActionClickCb = OnActionClickCb;
		}
	}

	private void OnActionClickCb(ArtifactSkillIconUIController p1)
	{
		if (!(p1 == m_curSkillCtrl))
		{
			if ((bool)m_curSkillCtrl)
			{
				m_curSkillCtrl.SetSelect(p1: false);
			}
			m_curSkillCtrl = p1;
			m_curSkillCtrl.SetSelect(p1: true);
			UpdateProp();
		}
	}
}
